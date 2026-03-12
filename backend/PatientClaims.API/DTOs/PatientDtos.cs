using System.ComponentModel.DataAnnotations;

namespace PatientClaims.API.DTOs
{
    // ─── Response ─────────────────────────────────────────────────────────────────

    public class PatientDto
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string? MiddleName { get; set; }
        public string LastName { get; set; } = string.Empty;
        public string FullName => $"{FirstName} {MiddleName} {LastName}".Replace("  ", " ").Trim();
        public DateTime DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public string? SSN { get; set; }
        public string? AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? ZipCode { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? EmergencyContactName { get; set; }
        public string? EmergencyContactPhone { get; set; }
        public string? EmergencyContactRelationship { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public List<InsuranceInfoDto> InsuranceInfos { get; set; } = new();
    }

    public class InsuranceInfoDto
    {
        public Guid Id { get; set; }
        public string InsuranceType { get; set; } = string.Empty;
        public string InsuranceCompanyName { get; set; } = string.Empty;
        public string? PolicyNumber { get; set; }
        public string? GroupNumber { get; set; }
        public string? PolicyHolderName { get; set; }
        public DateTime? PolicyHolderDOB { get; set; }
        public string? PolicyHolderRelationship { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public DateTime? TerminationDate { get; set; }
    }

    // ─── Requests ─────────────────────────────────────────────────────────────────

    public class CreatePatientDto
    {
        [Required, MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? MiddleName { get; set; }

        [Required, MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        public DateTime DateOfBirth { get; set; }

        [MaxLength(10)]
        public string? Gender { get; set; }

        [MaxLength(11)]
        public string? SSN { get; set; }

        [MaxLength(200)]
        public string? AddressLine1 { get; set; }

        [MaxLength(200)]
        public string? AddressLine2 { get; set; }

        [MaxLength(100)]
        public string? City { get; set; }

        [MaxLength(50)]
        public string? State { get; set; }

        [MaxLength(10)]
        public string? ZipCode { get; set; }

        [MaxLength(20)]
        public string? Phone { get; set; }

        [EmailAddress, MaxLength(200)]
        public string? Email { get; set; }

        [MaxLength(100)]
        public string? EmergencyContactName { get; set; }

        [MaxLength(20)]
        public string? EmergencyContactPhone { get; set; }

        [MaxLength(50)]
        public string? EmergencyContactRelationship { get; set; }

        public List<CreateInsuranceInfoDto> InsuranceInfos { get; set; } = new();
    }

    public class UpdatePatientDto : CreatePatientDto { }

    public class CreateInsuranceInfoDto
    {
        [Required, MaxLength(20)]
        public string InsuranceType { get; set; } = "Primary";

        [Required, MaxLength(200)]
        public string InsuranceCompanyName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? PolicyNumber { get; set; }

        [MaxLength(100)]
        public string? GroupNumber { get; set; }

        [MaxLength(200)]
        public string? PolicyHolderName { get; set; }

        public DateTime? PolicyHolderDOB { get; set; }

        [MaxLength(50)]
        public string? PolicyHolderRelationship { get; set; }

        public DateTime? EffectiveDate { get; set; }
        public DateTime? TerminationDate { get; set; }
    }

    // ─── Pagination ───────────────────────────────────────────────────────────────

    public class PatientListDto
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? PrimaryInsurance { get; set; }
        public bool IsActive { get; set; }
    }

    public class PagedResult<T>
    {
        public List<T> Items { get; set; } = new();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    }
}
