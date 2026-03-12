using PatientClaims.API.DTOs;

namespace PatientClaims.API.Services
{
    public interface IPatientService
    {
        Task<PagedResult<PatientListDto>> GetAllAsync(string? search, bool? isActive, int page, int pageSize);
        Task<PatientDto?> GetByIdAsync(Guid id);
        Task<PatientDto> CreateAsync(CreatePatientDto dto, string createdBy);
        Task<PatientDto?> UpdateAsync(Guid id, UpdatePatientDto dto, string updatedBy);
        Task<bool> DeleteAsync(Guid id);
    }
}
