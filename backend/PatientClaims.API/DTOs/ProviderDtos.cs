using System.ComponentModel.DataAnnotations;

namespace PatientClaims.API.DTOs
{
    public class ProviderDto
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FullName => $"{FirstName} {LastName}".Trim();
        public string? Credentials { get; set; }
        public string NPI { get; set; } = string.Empty;
        public string? Specialty { get; set; }
        public string? TaxId { get; set; }
        public string? ProviderType { get; set; }
        public string? Phone { get; set; }
        public string? Fax { get; set; }
        public string? Email { get; set; }
        public string? AddressLine1 { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? ZipCode { get; set; }
        public string? LicenseNumber { get; set; }
        public string? LicenseState { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
    }

    public class CreateProviderDto
    {
        [Required, MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Credentials { get; set; }

        [Required, MaxLength(10), MinLength(10)]
        public string NPI { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Specialty { get; set; }

        [MaxLength(20)]
        public string? TaxId { get; set; }

        [MaxLength(50)]
        public string? ProviderType { get; set; }

        [MaxLength(20)]
        public string? Phone { get; set; }

        [MaxLength(20)]
        public string? Fax { get; set; }

        [EmailAddress, MaxLength(200)]
        public string? Email { get; set; }

        [MaxLength(200)]
        public string? AddressLine1 { get; set; }

        [MaxLength(100)]
        public string? City { get; set; }

        [MaxLength(50)]
        public string? State { get; set; }

        [MaxLength(10)]
        public string? ZipCode { get; set; }

        [MaxLength(50)]
        public string? LicenseNumber { get; set; }

        [MaxLength(50)]
        public string? LicenseState { get; set; }
    }

    public class UpdateProviderDto : CreateProviderDto { }

    public class ProviderListDto
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? Credentials { get; set; }
        public string NPI { get; set; } = string.Empty;
        public string? Specialty { get; set; }
        public string? ProviderType { get; set; }
        public string? Phone { get; set; }
        public bool IsActive { get; set; }
    }

    public class AuditLogDto
    {
        public long Id { get; set; }
        public string EntityType { get; set; } = string.Empty;
        public string EntityId { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public string? OldValues { get; set; }
        public string? NewValues { get; set; }
        public string? ChangedFields { get; set; }
        public string Username { get; set; } = string.Empty;
        public Guid? UserGuid { get; set; }
        public Guid? CompanyId { get; set; }
        public string? Notes { get; set; }
        public string? IPAddress { get; set; }
        public DateTime ChangedAt { get; set; }
    }
}
