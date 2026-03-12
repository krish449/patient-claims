using System.ComponentModel.DataAnnotations;

namespace PatientClaims.API.Models
{
    /// <summary>
    /// Identical schema to AuditLog but lives in a separate table.
    /// Records are moved here by AuditRetentionService once they are older
    /// than the configured ArchiveAfterDays (default: 90).
    /// This table is retained for PurgeAfterDays (default: 2555 = ~7 years).
    ///
    /// Production tip: place this table on a separate filegroup (slower / cheaper
    /// storage) using the partition script in scripts/AUDIT_PARTITION_PRODUCTION.sql.
    /// </summary>
    public class AuditLogArchive
    {
        /// <summary>Original Id from AuditLogs — preserved for traceability.</summary>
        public long Id { get; set; }

        [Required, MaxLength(100)]
        public string EntityType { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string EntityId { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        public string Action { get; set; } = string.Empty;

        public string? OldValues { get; set; }
        public string? NewValues { get; set; }
        public string? ChangedFields { get; set; }

        [MaxLength(200)]
        public string Username { get; set; } = "system";

        public Guid? UserGuid { get; set; }
        public Guid? CompanyId { get; set; }

        [MaxLength(1000)]
        public string? Notes { get; set; }

        [MaxLength(50)]
        public string? IPAddress { get; set; }

        public DateTime ChangedAt { get; set; }

        /// <summary>UTC timestamp when this record was moved to the archive.</summary>
        public DateTime ArchivedAt { get; set; } = DateTime.UtcNow;
    }
}
