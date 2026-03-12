using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PatientClaims.API.Data;
using PatientClaims.API.DTOs;

namespace PatientClaims.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuditController : ControllerBase
    {
        private readonly AppDbContext _db;

        public AuditController(AppDbContext db) => _db = db;

        /// <summary>
        /// Get audit logs. Filter by entity type, entityId, username, or companyId.
        /// Example: GET /api/audit?entity=Patient&amp;entityId=abc-123&amp;page=1&amp;pageSize=20
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<PagedResult<AuditLogDto>>> GetAuditLogs(
            [FromQuery] string? entity,
            [FromQuery] string? entityId,
            [FromQuery] string? username,
            [FromQuery] Guid? companyId,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            if (page < 1) page = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 20;

            var query = _db.AuditLogs.AsQueryable();

            if (!string.IsNullOrWhiteSpace(entity))
                query = query.Where(a => a.EntityType == entity);

            if (!string.IsNullOrWhiteSpace(entityId))
                query = query.Where(a => a.EntityId == entityId);

            if (!string.IsNullOrWhiteSpace(username))
                query = query.Where(a => a.Username == username);

            if (companyId.HasValue)
                query = query.Where(a => a.CompanyId == companyId);

            var total = await query.CountAsync();
            var items = await query
                .OrderByDescending(a => a.ChangedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(a => new AuditLogDto
                {
                    Id            = a.Id,
                    EntityType    = a.EntityType,
                    EntityId      = a.EntityId,
                    Action        = a.Action,
                    OldValues     = a.OldValues,
                    NewValues     = a.NewValues,
                    ChangedFields = a.ChangedFields,
                    Username      = a.Username,
                    UserGuid      = a.UserGuid,
                    CompanyId     = a.CompanyId,
                    Notes         = a.Notes,
                    IPAddress     = a.IPAddress,
                    ChangedAt     = a.ChangedAt
                })
                .ToListAsync();

            return Ok(new PagedResult<AuditLogDto>
            {
                Items = items,
                TotalCount = total,
                Page = page,
                PageSize = pageSize
            });
        }
    }
}
