using Microsoft.EntityFrameworkCore;
using PatientClaims.API.Data;
using PatientClaims.API.DTOs;
using PatientClaims.API.Models;

namespace PatientClaims.API.Services
{
    public class ProviderService : IProviderService
    {
        private readonly AppDbContext _db;

        public ProviderService(AppDbContext db) => _db = db;

        public async Task<PagedResult<ProviderListDto>> GetAllAsync(string? search, bool? isActive, int page, int pageSize)
        {
            var query = _db.Providers.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.ToLower();
                query = query.Where(p =>
                    p.FirstName.ToLower().Contains(search) ||
                    p.LastName.ToLower().Contains(search) ||
                    p.NPI.Contains(search) ||
                    (p.Specialty != null && p.Specialty.ToLower().Contains(search)));
            }

            if (isActive.HasValue)
                query = query.Where(p => p.IsActive == isActive.Value);

            var total = await query.CountAsync();
            var items = await query
                .OrderBy(p => p.LastName).ThenBy(p => p.FirstName)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new ProviderListDto
                {
                    Id = p.Id,
                    FullName = $"{p.FirstName} {p.LastName}".Trim(),
                    Credentials = p.Credentials,
                    NPI = p.NPI,
                    Specialty = p.Specialty,
                    ProviderType = p.ProviderType,
                    Phone = p.Phone,
                    IsActive = p.IsActive
                })
                .ToListAsync();

            return new PagedResult<ProviderListDto>
            {
                Items = items,
                TotalCount = total,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<ProviderDto?> GetByIdAsync(Guid id)
        {
            var p = await _db.Providers.FindAsync(id);
            return p == null ? null : MapToDto(p);
        }

        public async Task<ProviderDto> CreateAsync(CreateProviderDto dto, string createdBy)
        {
            var provider = new Provider
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Credentials = dto.Credentials,
                NPI = dto.NPI,
                Specialty = dto.Specialty,
                TaxId = dto.TaxId,
                ProviderType = dto.ProviderType,
                Phone = dto.Phone,
                Fax = dto.Fax,
                Email = dto.Email,
                AddressLine1 = dto.AddressLine1,
                City = dto.City,
                State = dto.State,
                ZipCode = dto.ZipCode,
                LicenseNumber = dto.LicenseNumber,
                LicenseState = dto.LicenseState,
                CreatedBy = createdBy
            };

            _db.Providers.Add(provider);
            await _db.SaveChangesAsync();
            return MapToDto(provider);
        }

        public async Task<ProviderDto?> UpdateAsync(Guid id, UpdateProviderDto dto, string updatedBy)
        {
            var provider = await _db.Providers.FindAsync(id);
            if (provider == null) return null;

            provider.FirstName = dto.FirstName;
            provider.LastName = dto.LastName;
            provider.Credentials = dto.Credentials;
            provider.NPI = dto.NPI;
            provider.Specialty = dto.Specialty;
            provider.TaxId = dto.TaxId;
            provider.ProviderType = dto.ProviderType;
            provider.Phone = dto.Phone;
            provider.Fax = dto.Fax;
            provider.Email = dto.Email;
            provider.AddressLine1 = dto.AddressLine1;
            provider.City = dto.City;
            provider.State = dto.State;
            provider.ZipCode = dto.ZipCode;
            provider.LicenseNumber = dto.LicenseNumber;
            provider.LicenseState = dto.LicenseState;
            provider.UpdatedAt = DateTime.UtcNow;
            provider.UpdatedBy = updatedBy;

            await _db.SaveChangesAsync();
            return MapToDto(provider);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var provider = await _db.Providers.FindAsync(id);
            if (provider == null) return false;

            provider.IsActive = false;
            provider.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return true;
        }

        private static ProviderDto MapToDto(Provider p) => new()
        {
            Id = p.Id,
            FirstName = p.FirstName,
            LastName = p.LastName,
            Credentials = p.Credentials,
            NPI = p.NPI,
            Specialty = p.Specialty,
            TaxId = p.TaxId,
            ProviderType = p.ProviderType,
            Phone = p.Phone,
            Fax = p.Fax,
            Email = p.Email,
            AddressLine1 = p.AddressLine1,
            City = p.City,
            State = p.State,
            ZipCode = p.ZipCode,
            LicenseNumber = p.LicenseNumber,
            LicenseState = p.LicenseState,
            IsActive = p.IsActive,
            CreatedAt = p.CreatedAt,
            CreatedBy = p.CreatedBy,
            UpdatedAt = p.UpdatedAt,
            UpdatedBy = p.UpdatedBy
        };
    }
}
