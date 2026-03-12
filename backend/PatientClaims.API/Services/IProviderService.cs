using PatientClaims.API.DTOs;

namespace PatientClaims.API.Services
{
    public interface IProviderService
    {
        Task<PagedResult<ProviderListDto>> GetAllAsync(string? search, bool? isActive, int page, int pageSize);
        Task<ProviderDto?> GetByIdAsync(Guid id);
        Task<ProviderDto> CreateAsync(CreateProviderDto dto, string createdBy);
        Task<ProviderDto?> UpdateAsync(Guid id, UpdateProviderDto dto, string updatedBy);
        Task<bool> DeleteAsync(Guid id);
    }
}
