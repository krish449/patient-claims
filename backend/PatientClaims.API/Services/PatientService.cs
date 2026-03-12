using Microsoft.EntityFrameworkCore;
using PatientClaims.API.Data;
using PatientClaims.API.DTOs;
using PatientClaims.API.Models;

namespace PatientClaims.API.Services
{
    public class PatientService : IPatientService
    {
        private readonly AppDbContext _db;

        public PatientService(AppDbContext db) => _db = db;

        public async Task<PagedResult<PatientListDto>> GetAllAsync(string? search, bool? isActive, int page, int pageSize)
        {
            var query = _db.Patients.Include(p => p.InsuranceInfos).AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.ToLower();
                query = query.Where(p =>
                    p.FirstName.ToLower().Contains(search) ||
                    p.LastName.ToLower().Contains(search) ||
                    (p.SSN != null && p.SSN.Contains(search)) ||
                    (p.Phone != null && p.Phone.Contains(search)));
            }

            if (isActive.HasValue)
                query = query.Where(p => p.IsActive == isActive.Value);

            var total = await query.CountAsync();
            var items = await query
                .OrderBy(p => p.LastName).ThenBy(p => p.FirstName)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new PatientListDto
                {
                    Id = p.Id,
                    FullName = $"{p.FirstName} {p.MiddleName ?? ""} {p.LastName}".Replace("  ", " ").Trim(),
                    DateOfBirth = p.DateOfBirth,
                    Phone = p.Phone,
                    Email = p.Email,
                    PrimaryInsurance = p.InsuranceInfos
                        .Where(i => i.InsuranceType == "Primary")
                        .Select(i => i.InsuranceCompanyName)
                        .FirstOrDefault(),
                    IsActive = p.IsActive
                })
                .ToListAsync();

            return new PagedResult<PatientListDto>
            {
                Items = items,
                TotalCount = total,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<PatientDto?> GetByIdAsync(Guid id)
        {
            var p = await _db.Patients
                .Include(p => p.InsuranceInfos)
                .FirstOrDefaultAsync(p => p.Id == id);

            return p == null ? null : MapToDto(p);
        }

        public async Task<PatientDto> CreateAsync(CreatePatientDto dto, string createdBy)
        {
            var patient = new Patient
            {
                FirstName = dto.FirstName,
                MiddleName = dto.MiddleName,
                LastName = dto.LastName,
                DateOfBirth = dto.DateOfBirth,
                Gender = dto.Gender,
                SSN = dto.SSN,
                AddressLine1 = dto.AddressLine1,
                AddressLine2 = dto.AddressLine2,
                City = dto.City,
                State = dto.State,
                ZipCode = dto.ZipCode,
                Phone = dto.Phone,
                Email = dto.Email,
                EmergencyContactName = dto.EmergencyContactName,
                EmergencyContactPhone = dto.EmergencyContactPhone,
                EmergencyContactRelationship = dto.EmergencyContactRelationship,
                CreatedBy = createdBy,
                InsuranceInfos = dto.InsuranceInfos.Select(i => new InsuranceInfo
                {
                    InsuranceType = i.InsuranceType,
                    InsuranceCompanyName = i.InsuranceCompanyName,
                    PolicyNumber = i.PolicyNumber,
                    GroupNumber = i.GroupNumber,
                    PolicyHolderName = i.PolicyHolderName,
                    PolicyHolderDOB = i.PolicyHolderDOB,
                    PolicyHolderRelationship = i.PolicyHolderRelationship,
                    EffectiveDate = i.EffectiveDate,
                    TerminationDate = i.TerminationDate
                }).ToList()
            };

            _db.Patients.Add(patient);
            await _db.SaveChangesAsync();
            return MapToDto(patient);
        }

        public async Task<PatientDto?> UpdateAsync(Guid id, UpdatePatientDto dto, string updatedBy)
        {
            var patient = await _db.Patients
                .Include(p => p.InsuranceInfos)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (patient == null) return null;

            patient.FirstName = dto.FirstName;
            patient.MiddleName = dto.MiddleName;
            patient.LastName = dto.LastName;
            patient.DateOfBirth = dto.DateOfBirth;
            patient.Gender = dto.Gender;
            patient.SSN = dto.SSN;
            patient.AddressLine1 = dto.AddressLine1;
            patient.AddressLine2 = dto.AddressLine2;
            patient.City = dto.City;
            patient.State = dto.State;
            patient.ZipCode = dto.ZipCode;
            patient.Phone = dto.Phone;
            patient.Email = dto.Email;
            patient.EmergencyContactName = dto.EmergencyContactName;
            patient.EmergencyContactPhone = dto.EmergencyContactPhone;
            patient.EmergencyContactRelationship = dto.EmergencyContactRelationship;
            patient.UpdatedAt = DateTime.UtcNow;
            patient.UpdatedBy = updatedBy;

            // Replace insurance infos
            _db.InsuranceInfos.RemoveRange(patient.InsuranceInfos);
            patient.InsuranceInfos = dto.InsuranceInfos.Select(i => new InsuranceInfo
            {
                PatientId = patient.Id,
                InsuranceType = i.InsuranceType,
                InsuranceCompanyName = i.InsuranceCompanyName,
                PolicyNumber = i.PolicyNumber,
                GroupNumber = i.GroupNumber,
                PolicyHolderName = i.PolicyHolderName,
                PolicyHolderDOB = i.PolicyHolderDOB,
                PolicyHolderRelationship = i.PolicyHolderRelationship,
                EffectiveDate = i.EffectiveDate,
                TerminationDate = i.TerminationDate
            }).ToList();

            await _db.SaveChangesAsync();
            return MapToDto(patient);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var patient = await _db.Patients.FindAsync(id);
            if (patient == null) return false;

            // Soft delete
            patient.IsActive = false;
            patient.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return true;
        }

        private static PatientDto MapToDto(Patient p) => new()
        {
            Id = p.Id,
            FirstName = p.FirstName,
            MiddleName = p.MiddleName,
            LastName = p.LastName,
            DateOfBirth = p.DateOfBirth,
            Gender = p.Gender,
            SSN = p.SSN,
            AddressLine1 = p.AddressLine1,
            AddressLine2 = p.AddressLine2,
            City = p.City,
            State = p.State,
            ZipCode = p.ZipCode,
            Phone = p.Phone,
            Email = p.Email,
            EmergencyContactName = p.EmergencyContactName,
            EmergencyContactPhone = p.EmergencyContactPhone,
            EmergencyContactRelationship = p.EmergencyContactRelationship,
            IsActive = p.IsActive,
            CreatedAt = p.CreatedAt,
            CreatedBy = p.CreatedBy,
            UpdatedAt = p.UpdatedAt,
            UpdatedBy = p.UpdatedBy,
            InsuranceInfos = p.InsuranceInfos.Select(i => new InsuranceInfoDto
            {
                Id = i.Id,
                InsuranceType = i.InsuranceType,
                InsuranceCompanyName = i.InsuranceCompanyName,
                PolicyNumber = i.PolicyNumber,
                GroupNumber = i.GroupNumber,
                PolicyHolderName = i.PolicyHolderName,
                PolicyHolderDOB = i.PolicyHolderDOB,
                PolicyHolderRelationship = i.PolicyHolderRelationship,
                EffectiveDate = i.EffectiveDate,
                TerminationDate = i.TerminationDate
            }).ToList()
        };
    }
}
