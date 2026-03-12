# Audit Trail — Flow Diagram

## 1. How Audit Records Are Created (Every API Call)

```mermaid
flowchart TD
    subgraph CLIENT["Angular UI  (http://localhost:4200)"]
        A1[User opens Patient List] --> R1[GET /api/patients]
        A2[User opens Patient Detail] --> R2[GET /api/patients/:id]
        A3[User creates Patient] --> R3[POST /api/patients]
        A4[User edits Patient] --> R4[PUT /api/patients/:id]
        A5[User deactivates Patient] --> R5[DELETE /api/patients/:id]
    end

    subgraph FILTER["AuditActionFilter  ← registered globally in Program.cs"]
        direction TB
        F1{HTTP Method?}

        F_BEFORE["BEFORE action runs:\nFor PUT / DELETE →\nSnapshotAsync() reads current\nrecord from DB as OldValues"]

        F_EXEC["Controller Action Executes\n(PatientService / ProviderService)"]

        F_AFTER["AFTER action runs:\nCapture response body\nas NewValues for POST / PUT"]

        F_MAP["Map to AuditLog row:\n• EntityType  = 'Patient'\n• EntityId    = route {id}\n• Action      = ReadList / ReadById /\n                Create / Update / Delete\n• OldValues   = JSON before change\n• NewValues   = JSON after change\n• Username    = from JWT / identity\n• UserGuid    = X-User-Guid header\n• CompanyId   = X-Company-Id header\n• Notes       = X-Audit-Notes header\n• IPAddress   = RemoteIpAddress\n• ChangedAt   = DateTime.UtcNow"]

        F_SAVE["db.AuditLogs.Add(log)\ndb.SaveChangesAsync()"]
    end

    subgraph DB["SQL Server  →  PatientClaimsDb"]
        T1[(AuditLogs Table)]
        T2[(Patients Table)]
        T3[(Providers Table)]
    end

    R1 & R2 & R3 & R4 & R5 --> F1
    F1 -->|PUT or DELETE| F_BEFORE
    F_BEFORE --> F_EXEC
    F1 -->|GET or POST| F_EXEC
    F_EXEC --> F_AFTER
    F_AFTER --> F_MAP
    F_MAP --> F_SAVE
    F_SAVE --> T1
    F_EXEC --> T2
    F_EXEC --> T3
```

---

## 2. What Gets Recorded per Action

```mermaid
flowchart LR
    subgraph GET_LIST["GET /api/patients"]
        GL1["Action = ReadList\nEntityId = empty\nOldValues = null\nNewValues = null"]
    end

    subgraph GET_ID["GET /api/patients/:id"]
        GI1["Action = ReadById\nEntityId = {id}\nOldValues = null\nNewValues = null"]
    end

    subgraph POST["POST /api/patients"]
        PO1["Action = Create\nEntityId = new GUID\nOldValues = null\nNewValues = full record JSON"]
    end

    subgraph PUT["PUT /api/patients/:id"]
        PU1["Action = Update\nEntityId = {id}\nOldValues = record BEFORE save\nNewValues = record AFTER save"]
    end

    subgraph DELETE["DELETE /api/patients/:id"]
        DE1["Action = Delete\nEntityId = {id}\nOldValues = record BEFORE delete\nNewValues = null"]
    end

    AuditLog --> GET_LIST & GET_ID & POST & PUT & DELETE
```

---

## 3. How Admins View Audit Records

```mermaid
flowchart TD
    subgraph ADMIN["Admin / Biller  (Angular UI)"]
        V1[Opens Patient Detail page]
        V2[Clicks 'Audit Trail' tab]
        V3[Sees chronological log table:\n Timestamp · Action · Changed By · Fields]
        V4[Hover tooltip shows full\nOldValues or NewValues JSON]
    end

    subgraph API["REST API  →  AuditController"]
        E1["GET /api/audit\n?entity=Patient\n&entityId={id}\n&page=1&pageSize=20"]
        E2["Optional filters:\n&username=\n&companyId="]
        E3["Returns PagedResult of AuditLogDto\nordered by ChangedAt DESC"]
    end

    subgraph DB2["SQL Server"]
        Q1["SELECT * FROM AuditLogs\nWHERE EntityType = 'Patient'\n  AND EntityId = '{id}'\nORDER BY ChangedAt DESC"]
    end

    V1 --> V2 --> |Angular calls| E1
    E2 -.->|additional filters| E1
    E1 --> Q1 --> E3 --> V3 --> V4
```

---

## 4. End-to-End Sequence for a Patient Update

```mermaid
sequenceDiagram
    actor Admin
    participant UI as Angular UI
    participant Filter as AuditActionFilter
    participant Svc as PatientService
    participant DB as SQL Server

    Admin->>UI: Edit patient, click Save
    UI->>Filter: PUT /api/patients/{id}  [headers: X-User-Guid, X-Company-Id]

    Note over Filter: BEFORE: SnapshotAsync()
    Filter->>DB: SELECT * FROM Patients WHERE Id = {id}
    DB-->>Filter: OldValues JSON

    Filter->>Svc: Execute UpdateAsync(id, dto)
    Svc->>DB: UPDATE Patients SET ...
    DB-->>Svc: updated record
    Svc-->>Filter: PatientDto (response)

    Note over Filter: AFTER: capture response as NewValues
    Filter->>DB: INSERT INTO AuditLogs (EntityType='Patient', EntityId='{id}',\n  Action='Update', OldValues=..., NewValues=...,\n  Username='api-user', ChangedAt=UTC_NOW, ...)
    DB-->>Filter: saved

    Filter-->>UI: 200 OK  PatientDto

    Admin->>UI: Open Audit Trail tab
    UI->>DB: GET /api/audit?entity=Patient&entityId={id}
    DB-->>UI: [ { action:'Update', changedAt:'...', username:'api-user', ... } ]
    UI->>Admin: Shows audit row in table
```

---

## 5. AuditLogs Table Schema

| Column | Type | Description |
|---|---|---|
| `Id` | `bigint IDENTITY` | Auto-increment PK |
| `EntityType` | `nvarchar(100)` | `"Patient"` or `"Provider"` |
| `EntityId` | `nvarchar(50)` | GUID of the record touched |
| `Action` | `nvarchar(20)` | `ReadList / ReadById / Create / Update / Delete` |
| `OldValues` | `nvarchar(max)` | Full JSON snapshot **before** change |
| `NewValues` | `nvarchar(max)` | Full JSON snapshot **after** change |
| `ChangedFields` | `nvarchar(max)` | JSON array of changed field names |
| `Username` | `nvarchar(200)` | Authenticated user login |
| `UserGuid` | `uniqueidentifier` | User GUID from `X-User-Guid` header |
| `CompanyId` | `uniqueidentifier` | Tenant GUID from `X-Company-Id` header |
| `Notes` | `nvarchar(1000)` | Free text from `X-Audit-Notes` header |
| `IPAddress` | `nvarchar(50)` | Caller's remote IP |
| `ChangedAt` | `datetime2` | UTC timestamp |

**Indexes**: `(EntityType, EntityId)`, `ChangedAt`, `CompanyId`, `UserGuid`
