using System.ComponentModel.DataAnnotations;

namespace PatientClaims.API.Models
{
    public class AuditLog
    {
        public long Id { get; set; }

        // ─── What was changed ────────────────────────────────────────────────────

        [Required, MaxLength(100)]
        public string EntityType { get; set; } = string.Empty;  // "Patient", "Provider"

        [Required, MaxLength(50)]
        public string EntityId { get; set; } = string.Empty;    // GUID of the changed record

        [Required, MaxLength(20)]
        public string Action { get; set; } = string.Empty;      // "Create", "Update", "Delete"

        public string? OldValues { get; set; }      // JSON snapshot before change
        public string? NewValues { get; set; }      // JSON snapshot after change
        public string? ChangedFields { get; set; }  // JSON array of changed field names

        // ─── Who changed it ──────────────────────────────────────────────────────

        [MaxLength(200)]
        public string Username { get; set; } = "system";   // Display name / login

        public Guid? UserGuid { get; set; }                // User's unique identifier

        // ─── Context ─────────────────────────────────────────────────────────────

        public Guid? CompanyId { get; set; }               // Multi-tenant company

        [MaxLength(1000)]
        public string? Notes { get; set; }                 // Optional free-text note

        [MaxLength(50)]
        public string? IPAddress { get; set; }

        public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
    }
}
