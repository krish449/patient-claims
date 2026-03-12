using System.ComponentModel.DataAnnotations;

namespace PatientClaims.API.Models
{
    public class InsuranceInfo
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        [Required, MaxLength(20)]
        public string InsuranceType { get; set; } = "Primary"; // Primary, Secondary, Tertiary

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
}
