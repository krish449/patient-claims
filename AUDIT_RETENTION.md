# Audit Trail — Retention, Archival & Partitioning Policy

## 1. Retention Tiers

| Tier | Table | Age | Storage | Behaviour |
|---|---|---|---|---|
| **HOT** | `AuditLogs` | 0 → 90 days | Primary filegroup (fast SSD) | Fully indexed, served to UI via `/api/audit` |
| **COLD** | `AuditLogsArchive` | 90 days → 7 years | Archive filegroup (slow HDD / Azure Cool) | Queryable for compliance audits; not shown in UI by default |
| **PURGED** | — | > 7 years | — | Hard-deleted; satisfies HIPAA 6-year minimum with 1-year safety buffer |

> **Regulatory baseline** — HIPAA §164.312(b) requires audit logs to be retained for **6 years**
> from creation or last use.  This policy defaults to **7 years** (2555 days) to provide a buffer.
> Adjust `PurgeAfterDays` in `appsettings.json` if your state or payer requires longer retention
> (e.g., Texas requires 10 years for certain medical records).

---

## 2. How the Retention Job Works (`AuditRetentionService`)

The `AuditRetentionService` is an `IHostedService` registered in `Program.cs`.
It wakes once per day at the configured hour (default **02:00 UTC**) and:

```
AuditLogs (hot)
    │
    │  ChangedAt < ArchiveAfterDays (90 d)
    │  batch=500 rows, one DB transaction per batch
    ▼
AuditLogsArchive (cold)
    │
    │  ChangedAt < PurgeAfterDays (2555 d = ~7 years)
    │  batch=500 rows, DELETE from archive
    ▼
    ∅  (permanently deleted)
```

### Configuration (`appsettings.json`)

```json
"AuditRetention": {
  "ArchiveAfterDays": 90,    // move to archive after 3 months
  "PurgeAfterDays":  2555,   // hard-delete after ~7 years
  "RunAtHour":       2       // UTC hour; 2 = 02:00 AM
}
```

### What each run does

1. **Archive pass** — reads up to N × 500 rows from `AuditLogs` where `ChangedAt < now − 90d`,
   inserts them into `AuditLogsArchive` (preserving the original `Id`), then deletes the source rows.
   Each batch is wrapped in a single transaction.

2. **Purge pass** — deletes up to N × 500 rows from `AuditLogsArchive` where `ChangedAt < now − 7yr`.

Both passes are **batched** (500 rows each) to keep individual transactions short and avoid
blocking the main application.

---

## 3. Partitioning Strategy (Production SQL Server)

> See `scripts/AUDIT_PARTITION_PRODUCTION.sql` for the full runnable DBA script.

### Why partition `AuditLogs`?

The audit table will grow at ~1 row per API call. For a practice with 50 users doing
200 calls/day, that is **≈ 4 million rows per year**. Without partitioning, a DELETE of
old rows requires a table scan + row-by-row delete. With partitioning it becomes
a metadata swap (< 1 ms).

### Partition key

Column: `ChangedAt` (datetime2)
Strategy: **RANGE RIGHT** by year boundary

```
Partition 1:  [MIN,        2024-01-01)   → AuditFG_Archive
Partition 2:  [2024-01-01, 2025-01-01)   → AuditFG_Archive
Partition 3:  [2025-01-01, 2026-01-01)   → AuditFG_Archive
Partition 4:  [2026-01-01, 2027-01-01)   → AuditFG_Hot     ← current year
Partition 5:  [2027-01-01, ∞)            → AuditFG_Hot     ← next year (pre-split)
```

### Sliding-window maintenance (annually, Jan 1)

```sql
EXEC usp_AuditLogs_SlideWindow;   -- adds next-year boundary, rolls off oldest partition
```

Step-by-step what it does:

1. Adds next-year boundary (e.g., `2028-01-01`) into the partition function
2. Creates an aligned **staging table** on `AuditFG_Archive`
3. Performs `ALTER TABLE … SWITCH PARTITION 1 TO staging` — **O(1) metadata operation**
4. Inserts the staged rows into `AuditLogsArchive`
5. Drops the staging table
6. Merges the vacated boundary to keep the partition count clean

### Nightly purge

```sql
EXEC usp_AuditLogs_Purge;         -- deletes rows older than 7 years from AuditLogsArchive
```

### Clustered index change

EF Core creates `PK_AuditLogs` as a clustered index on `Id` (bigint).
For partitioned tables SQL Server requires the partition column in every unique index key.
The production script converts the table to:

| Index | Type | Columns | Filegroup |
|---|---|---|---|
| `CIX_AuditLogs_ChangedAt_Id` | Clustered | `(ChangedAt, Id)` | `ps_AuditLogs` (partition-aligned) |
| `PK_AuditLogs` | Unique non-clustered | `(Id)` | `AuditFG_Hot` |

---

## 4. Schema Summary

### `AuditLogs` (hot — queried by API)

| Column | Retention role |
|---|---|
| `ChangedAt` | Partition key + archive cutoff |
| `EntityType`, `EntityId` | Entity lookup |
| `Action` | Create / Update / Delete / ReadList / ReadById |
| `OldValues`, `NewValues` | JSON diff for compliance review |
| `Username`, `UserGuid` | Who made the change |
| `CompanyId` | Multi-tenant isolation |
| `Notes` | Optional free-text reason |

### `AuditLogsArchive` (cold — HIPAA compliance)

Identical schema plus one extra column:

| Column | Purpose |
|---|---|
| `ArchivedAt` | UTC timestamp when this row was moved from `AuditLogs` |

---

## 5. Deployment Checklist

| Step | Owner | When |
|---|---|---|
| Run `AUDIT_PARTITION_PRODUCTION.sql` Sections 1–4 | DBA | Initial deploy |
| Schedule `usp_AuditLogs_Purge` via SQL Agent (nightly 02:00) | DBA | Initial deploy |
| Schedule `usp_AuditLogs_SlideWindow` (Jan 1 annually) | DBA | Initial deploy |
| Set `AuditRetention:PurgeAfterDays` per state law | DevOps | Per client |
| Back up `AuditLogsArchive` filegroup separately (cheaper backup tier) | DBA | Monthly |
| Review partition row counts (Section 8 of SQL script) | DBA | Quarterly |

---

## 6. Monitoring Query

```sql
-- Row counts & sizes by partition (run on production SQL Server)
SELECT
    p.partition_number,
    prv.value      AS partition_from,
    p.rows         AS row_count,
    au.total_pages * 8 / 1024 AS size_mb,
    fg.name        AS filegroup
FROM   sys.partitions p
JOIN   sys.indexes i            ON p.object_id = i.object_id AND p.index_id = i.index_id
JOIN   sys.partition_schemes ps ON i.data_space_id = ps.data_space_id
JOIN   sys.partition_functions pf ON ps.function_id = pf.function_id
LEFT   JOIN sys.partition_range_values prv
    ON prv.function_id = pf.function_id AND prv.boundary_id = p.partition_number - 1
JOIN   sys.destination_data_spaces dds
    ON dds.partition_scheme_id = ps.data_space_id AND dds.destination_id = p.partition_number
JOIN   sys.filegroups fg ON dds.data_space_id = fg.data_space_id
JOIN   sys.allocation_units au ON p.partition_id = au.container_id
WHERE  OBJECT_NAME(p.object_id) = 'AuditLogs'
  AND  i.type_desc = 'CLUSTERED'
ORDER  BY p.partition_number;
```
