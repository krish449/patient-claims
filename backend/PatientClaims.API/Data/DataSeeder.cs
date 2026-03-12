using Microsoft.EntityFrameworkCore;
using PatientClaims.API.DTOs;
using PatientClaims.API.Models;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PatientClaims.API.Data
{
    public static class DataSeeder
    {
        private static readonly JsonSerializerOptions _jsonOpts = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            ReferenceHandler = ReferenceHandler.IgnoreCycles
        };

        // ── Demo identity constants ────────────────────────────────────────────────
        private static readonly Guid _companyId   = Guid.Parse("a1b2c3d4-e5f6-7890-abcd-ef1234567890");
        private static readonly Guid _adminGuid   = Guid.Parse("11111111-1111-1111-1111-111111111111");
        private static readonly Guid _billingGuid = Guid.Parse("22222222-2222-2222-2222-222222222222");

        public static async Task SeedAsync(AppDbContext db)
        {
            // ── Base records: only seed if tables are empty ────────────────────────
            if (!db.Patients.Any() && !db.Providers.Any())
            {
                // ─── Providers ────────────────────────────────────────────────────
                var providers = new List<Provider>
                {
                    new()
                    {
                        Id = Guid.NewGuid(),
                        FirstName = "James", LastName = "Harrison", Credentials = "MD",
                        NPI = "1234567890", Specialty = "Internal Medicine", ProviderType = "Physician",
                        TaxId = "12-3456789", Phone = "214-555-0101", Fax = "214-555-0102",
                        Email = "j.harrison@clinichealth.com",
                        AddressLine1 = "500 Medical Plaza Dr", City = "Dallas", State = "TX", ZipCode = "75201",
                        LicenseNumber = "TX-MD-44291", LicenseState = "TX",
                        IsActive = true, CreatedBy = "seed"
                    },
                    new()
                    {
                        Id = Guid.NewGuid(),
                        FirstName = "Sarah", LastName = "Mitchell", Credentials = "DO",
                        NPI = "9876543210", Specialty = "Family Medicine", ProviderType = "Physician",
                        TaxId = "98-7654321", Phone = "214-555-0201", Fax = "214-555-0202",
                        Email = "s.mitchell@clinichealth.com",
                        AddressLine1 = "500 Medical Plaza Dr", City = "Dallas", State = "TX", ZipCode = "75201",
                        LicenseNumber = "TX-DO-58102", LicenseState = "TX",
                        IsActive = true, CreatedBy = "seed"
                    },
                    new()
                    {
                        Id = Guid.NewGuid(),
                        FirstName = "Carlos", LastName = "Rivera", Credentials = "NP",
                        NPI = "1122334455", Specialty = "Cardiology", ProviderType = "Nurse Practitioner",
                        Phone = "214-555-0301",
                        Email = "c.rivera@clinichealth.com",
                        AddressLine1 = "200 Heart Center Blvd", City = "Plano", State = "TX", ZipCode = "75024",
                        LicenseNumber = "TX-NP-20831", LicenseState = "TX",
                        IsActive = true, CreatedBy = "seed"
                    }
                };

                db.Providers.AddRange(providers);

                // ─── Patients ──────────────────────────────────────────────────────
                var patients = new List<Patient>
                {
                    new()
                    {
                        Id = Guid.NewGuid(),
                        FirstName = "Michael", MiddleName = "Alan", LastName = "Thompson",
                        DateOfBirth = new DateTime(1978, 4, 12),
                        Gender = "Male", SSN = "123-45-6789",
                        AddressLine1 = "1420 Oak Creek Ln", City = "Dallas", State = "TX", ZipCode = "75204",
                        Phone = "469-555-9999",   // already updated phone
                        Email = "m.thompson@email.com",
                        EmergencyContactName = "Linda Thompson", EmergencyContactPhone = "469-555-1002",
                        EmergencyContactRelationship = "Spouse",
                        IsActive = true, CreatedBy = "seed",
                        UpdatedBy = "billing.mgr", UpdatedAt = DateTime.UtcNow.AddDays(-20),
                        InsuranceInfos = new List<InsuranceInfo>
                        {
                            new()
                            {
                                InsuranceType = "Primary",
                                InsuranceCompanyName = "Blue Cross Blue Shield",
                                PolicyNumber = "BCBS-881234", GroupNumber = "GRP-44901",
                                PolicyHolderName = "Michael A Thompson",
                                PolicyHolderRelationship = "Self",
                                EffectiveDate = new DateTime(2024, 1, 1)
                            },
                            new()
                            {
                                InsuranceType = "Secondary",
                                InsuranceCompanyName = "Medicare",
                                PolicyNumber = "MCR-123456789A",
                                PolicyHolderName = "Michael A Thompson",
                                PolicyHolderRelationship = "Self",
                                EffectiveDate = new DateTime(2024, 1, 1)
                            }
                        }
                    },
                    new()
                    {
                        Id = Guid.NewGuid(),
                        FirstName = "Jennifer", LastName = "Nakamura",
                        DateOfBirth = new DateTime(1990, 9, 3),
                        Gender = "Female", SSN = "987-65-4321",
                        AddressLine1 = "88 Willow Way", City = "Plano", State = "TX", ZipCode = "75025",
                        Phone = "972-555-2001",
                        Email = "jennifer.nakamura@gmail.com",  // already updated email
                        EmergencyContactName = "Tom Nakamura", EmergencyContactPhone = "972-555-2002",
                        EmergencyContactRelationship = "Spouse",
                        IsActive = true, CreatedBy = "seed",
                        UpdatedBy = "billing.mgr", UpdatedAt = DateTime.UtcNow.AddDays(-15),
                        InsuranceInfos = new List<InsuranceInfo>
                        {
                            new()
                            {
                                InsuranceType = "Primary",
                                InsuranceCompanyName = "Aetna",
                                PolicyNumber = "AET-556677", GroupNumber = "GRP-22140",
                                PolicyHolderName = "Tom Nakamura",
                                PolicyHolderRelationship = "Spouse",
                                EffectiveDate = new DateTime(2023, 6, 1)
                            }
                        }
                    },
                    new()
                    {
                        Id = Guid.NewGuid(),
                        FirstName = "Robert", MiddleName = "Lee", LastName = "Garcia",
                        DateOfBirth = new DateTime(1955, 11, 28),
                        Gender = "Male", SSN = "456-78-9012",
                        AddressLine1 = "3301 Sunset Blvd", AddressLine2 = "Apt 12C",  // updated address
                        City = "Irving", State = "TX", ZipCode = "75039",              // updated zip
                        Phone = "214-555-3001", Email = "r.garcia@email.com",
                        EmergencyContactName = "Maria Garcia", EmergencyContactPhone = "214-555-3002",
                        EmergencyContactRelationship = "Daughter",
                        IsActive = true, CreatedBy = "seed",
                        UpdatedBy = "admin.user", UpdatedAt = DateTime.UtcNow.AddDays(-12),
                        InsuranceInfos = new List<InsuranceInfo>
                        {
                            new()
                            {
                                InsuranceType = "Primary",
                                InsuranceCompanyName = "UnitedHealthcare",
                                PolicyNumber = "UHC-779900", GroupNumber = "GRP-55012",
                                PolicyHolderName = "Robert L Garcia",
                                PolicyHolderRelationship = "Self",
                                EffectiveDate = new DateTime(2024, 1, 1)
                            }
                        }
                    },
                    new()
                    {
                        Id = Guid.NewGuid(),
                        FirstName = "Emily", LastName = "Chen",
                        DateOfBirth = new DateTime(2001, 5, 17),
                        Gender = "Female",
                        AddressLine1 = "760 Pine Crest Dr", City = "Frisco", State = "TX", ZipCode = "75034",
                        Phone = "469-555-4001", Email = "e.chen@email.com",
                        EmergencyContactName = "Wei Chen", EmergencyContactPhone = "469-555-4002",
                        EmergencyContactRelationship = "Parent",
                        IsActive = true, CreatedBy = "seed",
                        InsuranceInfos = new List<InsuranceInfo>
                        {
                            new()
                            {
                                InsuranceType = "Primary",
                                InsuranceCompanyName = "Cigna",
                                PolicyNumber = "CGN-334455", GroupNumber = "GRP-88700",
                                PolicyHolderName = "Wei Chen",
                                PolicyHolderRelationship = "Parent",
                                EffectiveDate = new DateTime(2023, 1, 1)
                            }
                        }
                    },
                    new()
                    {
                        Id = Guid.NewGuid(),
                        FirstName = "Dorothy", LastName = "Williams",
                        DateOfBirth = new DateTime(1948, 2, 9),
                        Gender = "Female", SSN = "321-54-9876",
                        AddressLine1 = "1115 Elmwood Ave", City = "Richardson", State = "TX", ZipCode = "75080",
                        Phone = "972-555-5001",
                        EmergencyContactName = "Paul Williams", EmergencyContactPhone = "972-555-5002",
                        EmergencyContactRelationship = "Son",
                        IsActive = false, CreatedBy = "seed",   // soft-deleted
                        UpdatedBy = "admin.user", UpdatedAt = DateTime.UtcNow.AddDays(-5),
                        InsuranceInfos = new List<InsuranceInfo>
                        {
                            new()
                            {
                                InsuranceType = "Primary",
                                InsuranceCompanyName = "Medicare",
                                PolicyNumber = "MCR-987654321B",
                                PolicyHolderName = "Dorothy Williams",
                                PolicyHolderRelationship = "Self",
                                EffectiveDate = new DateTime(2013, 2, 1)
                            },
                            new()
                            {
                                InsuranceType = "Secondary",
                                InsuranceCompanyName = "Medicaid",
                                PolicyNumber = "MCD-TX-112233",
                                PolicyHolderName = "Dorothy Williams",
                                PolicyHolderRelationship = "Self",
                                EffectiveDate = new DateTime(2013, 2, 1)
                            }
                        }
                    }
                };

                db.Patients.AddRange(patients);
                await db.SaveChangesAsync();
            }

            // ── Audit records: seed demo trail if table is empty ───────────────────
            if (!db.AuditLogs.Any())
                await SeedAuditLogsAsync(db);
        }

        // ── Audit log seeding ──────────────────────────────────────────────────────

        private static async Task SeedAuditLogsAsync(AppDbContext db)
        {
            var patients  = await db.Patients.AsNoTracking().Include(p => p.InsuranceInfos).ToListAsync();
            var providers = await db.Providers.AsNoTracking().ToListAsync();

            var now  = DateTime.UtcNow;
            var logs = new List<AuditLog>();

            // ── PATIENTS ──────────────────────────────────────────────────────────

            // Create record for every patient (simulates initial registration 30 days ago)
            foreach (var p in patients)
            {
                // For Create OldValues=null, NewValues=DTO snapshot
                var dto = PatientToDto(p);
                dto.Phone = p.FirstName == "Michael" ? "469-555-1001"       // original phone before update
                          : p.FirstName == "Jennifer" ? "972-555-2001"
                          : p.Phone;
                dto.Email = p.FirstName == "Jennifer" ? "j.nakamura@email.com"  // original email before update
                          : p.Email;
                dto.AddressLine2 = p.FirstName == "Robert" ? "Apt 4B" : p.AddressLine2; // original apt
                dto.ZipCode      = p.FirstName == "Robert" ? "75038"  : p.ZipCode;
                dto.IsActive     = true;  // all were active at creation
                dto.UpdatedAt    = null;
                dto.UpdatedBy    = null;

                logs.Add(new AuditLog
                {
                    EntityType = "Patient", EntityId = p.Id.ToString(), Action = "Create",
                    OldValues  = null, NewValues = Serialize(dto),
                    Username   = "admin.user", UserGuid = _adminGuid, CompanyId = _companyId,
                    IPAddress  = "10.0.0.45", ChangedAt = now.AddDays(-30)
                });
            }

            // ── Michael Thompson — ReadById then phone update ──────────────────────
            var michael = patients.First(p => p.FirstName == "Michael");

            logs.Add(new AuditLog
            {
                EntityType = "Patient", EntityId = michael.Id.ToString(), Action = "ReadById",
                Username   = "billing.mgr", UserGuid = _billingGuid, CompanyId = _companyId,
                IPAddress  = "10.0.0.62", ChangedAt = now.AddDays(-25)
            });

            {
                var old = PatientToDto(michael);
                old.Phone     = "469-555-1001";   // before change
                old.UpdatedAt = null; old.UpdatedBy = null;

                var upd = PatientToDto(michael);
                upd.Phone = "469-555-9999";       // after change
                upd.UpdatedAt = now.AddDays(-20); upd.UpdatedBy = "billing.mgr";

                logs.Add(new AuditLog
                {
                    EntityType    = "Patient", EntityId = michael.Id.ToString(), Action = "Update",
                    OldValues     = Serialize(old), NewValues = Serialize(upd),
                    ChangedFields = Serialize(new[] { "phone", "updatedAt", "updatedBy" }),
                    Username      = "billing.mgr", UserGuid = _billingGuid, CompanyId = _companyId,
                    Notes         = "Patient called to update cell phone number",
                    IPAddress     = "10.0.0.62", ChangedAt = now.AddDays(-20)
                });
            }

            // ── Jennifer Nakamura — email update ──────────────────────────────────
            var jennifer = patients.First(p => p.FirstName == "Jennifer");
            {
                var old = PatientToDto(jennifer);
                old.Email = "j.nakamura@email.com";  // before change
                old.UpdatedAt = null; old.UpdatedBy = null;

                var upd = PatientToDto(jennifer);
                upd.Email = "jennifer.nakamura@gmail.com"; // after change
                upd.UpdatedAt = now.AddDays(-15); upd.UpdatedBy = "billing.mgr";

                logs.Add(new AuditLog
                {
                    EntityType    = "Patient", EntityId = jennifer.Id.ToString(), Action = "Update",
                    OldValues     = Serialize(old), NewValues = Serialize(upd),
                    ChangedFields = Serialize(new[] { "email", "updatedAt", "updatedBy" }),
                    Username      = "billing.mgr", UserGuid = _billingGuid, CompanyId = _companyId,
                    Notes         = "Patient requested preferred email update",
                    IPAddress     = "10.0.0.62", ChangedAt = now.AddDays(-15)
                });
            }

            // ── Robert Garcia — address/apt update ────────────────────────────────
            var robert = patients.First(p => p.FirstName == "Robert");
            {
                var old = PatientToDto(robert);
                old.AddressLine2 = "Apt 4B"; old.ZipCode = "75038";
                old.UpdatedAt = null; old.UpdatedBy = null;

                var upd = PatientToDto(robert);
                upd.AddressLine2 = "Apt 12C"; upd.ZipCode = "75039";
                upd.UpdatedAt = now.AddDays(-12); upd.UpdatedBy = "admin.user";

                logs.Add(new AuditLog
                {
                    EntityType    = "Patient", EntityId = robert.Id.ToString(), Action = "Update",
                    OldValues     = Serialize(old), NewValues = Serialize(upd),
                    ChangedFields = Serialize(new[] { "addressLine2", "zipCode", "updatedAt", "updatedBy" }),
                    Username      = "admin.user", UserGuid = _adminGuid, CompanyId = _companyId,
                    Notes         = "Patient moved to a new apartment unit",
                    IPAddress     = "10.0.0.45", ChangedAt = now.AddDays(-12)
                });
            }

            // ── Dorothy Williams — Delete (soft deactivation) ─────────────────────
            var dorothy = patients.First(p => p.FirstName == "Dorothy");
            {
                var old = PatientToDto(dorothy);
                old.IsActive = true;            // she was active before deletion
                old.UpdatedAt = null; old.UpdatedBy = null;

                logs.Add(new AuditLog
                {
                    EntityType = "Patient", EntityId = dorothy.Id.ToString(), Action = "Delete",
                    OldValues  = Serialize(old), NewValues = null,
                    Username   = "admin.user", UserGuid = _adminGuid, CompanyId = _companyId,
                    Notes      = "Patient requested account deactivation — relocated to another state",
                    IPAddress  = "10.0.0.45", ChangedAt = now.AddDays(-5)
                });
            }

            // ── Patient ReadList (recent) ──────────────────────────────────────────
            logs.Add(new AuditLog
            {
                EntityType = "Patient", EntityId = "", Action = "ReadList",
                Username   = "admin.user", UserGuid = _adminGuid, CompanyId = _companyId,
                IPAddress  = "10.0.0.45", ChangedAt = now.AddHours(-2)
            });

            // ── PROVIDERS ─────────────────────────────────────────────────────────

            // Create record for every provider
            foreach (var p in providers)
            {
                var dto = ProviderToDto(p);
                dto.Specialty  = p.FirstName == "James" ? "Internal Medicine" : p.Specialty; // original specialty
                dto.UpdatedAt  = null; dto.UpdatedBy = null;

                logs.Add(new AuditLog
                {
                    EntityType = "Provider", EntityId = p.Id.ToString(), Action = "Create",
                    OldValues  = null, NewValues = Serialize(dto),
                    Username   = "admin.user", UserGuid = _adminGuid, CompanyId = _companyId,
                    IPAddress  = "10.0.0.45", ChangedAt = now.AddDays(-30)
                });
            }

            // ── James Harrison — specialty update ─────────────────────────────────
            var harrison = providers.First(p => p.FirstName == "James");
            {
                var old = ProviderToDto(harrison);
                old.Specialty = "Internal Medicine";  // before change
                old.UpdatedAt = null; old.UpdatedBy = null;

                var upd = ProviderToDto(harrison);
                upd.Specialty = "General Practice & Internal Medicine"; // after change
                upd.UpdatedAt = now.AddDays(-18); upd.UpdatedBy = "admin.user";

                logs.Add(new AuditLog
                {
                    EntityType    = "Provider", EntityId = harrison.Id.ToString(), Action = "Update",
                    OldValues     = Serialize(old), NewValues = Serialize(upd),
                    ChangedFields = Serialize(new[] { "specialty", "updatedAt", "updatedBy" }),
                    Username      = "admin.user", UserGuid = _adminGuid, CompanyId = _companyId,
                    Notes         = "Updated per new board certification documentation",
                    IPAddress     = "10.0.0.45", ChangedAt = now.AddDays(-18)
                });
            }

            // ── Carlos Rivera — Delete (resigned from practice) ───────────────────
            var carlos = providers.First(p => p.FirstName == "Carlos");
            {
                var old = ProviderToDto(carlos);
                old.IsActive  = true;   // was active before deletion
                old.UpdatedAt = null; old.UpdatedBy = null;

                logs.Add(new AuditLog
                {
                    EntityType = "Provider", EntityId = carlos.Id.ToString(), Action = "Delete",
                    OldValues  = Serialize(old), NewValues = null,
                    Username   = "admin.user", UserGuid = _adminGuid, CompanyId = _companyId,
                    Notes      = "Provider resigned — last day 2026-02-28",
                    IPAddress  = "10.0.0.45", ChangedAt = now.AddDays(-8)
                });
            }

            // ── Provider ReadList (yesterday) ─────────────────────────────────────
            logs.Add(new AuditLog
            {
                EntityType = "Provider", EntityId = "", Action = "ReadList",
                Username   = "billing.mgr", UserGuid = _billingGuid, CompanyId = _companyId,
                IPAddress  = "10.0.0.62", ChangedAt = now.AddDays(-1)
            });

            db.AuditLogs.AddRange(logs);
            await db.SaveChangesAsync();
        }

        // ── DTO mapping helpers ────────────────────────────────────────────────────

        private static PatientDto PatientToDto(Patient p) => new()
        {
            Id                          = p.Id,
            FirstName                   = p.FirstName,
            MiddleName                  = p.MiddleName,
            LastName                    = p.LastName,
            DateOfBirth                 = p.DateOfBirth,
            Gender                      = p.Gender,
            SSN                         = p.SSN,
            AddressLine1                = p.AddressLine1,
            AddressLine2                = p.AddressLine2,
            City                        = p.City,
            State                       = p.State,
            ZipCode                     = p.ZipCode,
            Phone                       = p.Phone,
            Email                       = p.Email,
            EmergencyContactName        = p.EmergencyContactName,
            EmergencyContactPhone       = p.EmergencyContactPhone,
            EmergencyContactRelationship = p.EmergencyContactRelationship,
            IsActive                    = p.IsActive,
            CreatedAt                   = p.CreatedAt,
            CreatedBy                   = p.CreatedBy,
            UpdatedAt                   = p.UpdatedAt,
            UpdatedBy                   = p.UpdatedBy,
            InsuranceInfos              = p.InsuranceInfos.Select(i => new InsuranceInfoDto
            {
                Id                      = i.Id,
                InsuranceType           = i.InsuranceType,
                InsuranceCompanyName    = i.InsuranceCompanyName,
                PolicyNumber            = i.PolicyNumber,
                GroupNumber             = i.GroupNumber,
                PolicyHolderName        = i.PolicyHolderName,
                PolicyHolderRelationship = i.PolicyHolderRelationship,
                EffectiveDate           = i.EffectiveDate,
                TerminationDate         = i.TerminationDate
            }).ToList()
        };

        private static ProviderDto ProviderToDto(Provider p) => new()
        {
            Id            = p.Id,
            FirstName     = p.FirstName,
            LastName      = p.LastName,
            Credentials   = p.Credentials,
            NPI           = p.NPI,
            Specialty     = p.Specialty,
            TaxId         = p.TaxId,
            ProviderType  = p.ProviderType,
            Phone         = p.Phone,
            Fax           = p.Fax,
            Email         = p.Email,
            AddressLine1  = p.AddressLine1,
            City          = p.City,
            State         = p.State,
            ZipCode       = p.ZipCode,
            LicenseNumber = p.LicenseNumber,
            LicenseState  = p.LicenseState,
            IsActive      = p.IsActive,
            CreatedAt     = p.CreatedAt,
            CreatedBy     = p.CreatedBy,
            UpdatedAt     = p.UpdatedAt,
            UpdatedBy     = p.UpdatedBy
        };

        private static string Serialize(object obj) =>
            JsonSerializer.Serialize(obj, _jsonOpts);
    }
}
