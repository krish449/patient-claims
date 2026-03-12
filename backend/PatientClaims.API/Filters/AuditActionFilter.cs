using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using PatientClaims.API.Data;
using PatientClaims.API.Models;
using System.Text.Json;

namespace PatientClaims.API.Filters
{
    /// <summary>
    /// Global action filter — writes one AuditLog row for EVERY action that
    /// touches PatientsController or ProvidersController.
    ///
    ///   GET  /api/patients         → Action = "ReadList"
    ///   GET  /api/patients/{id}    → Action = "ReadById"
    ///   POST /api/patients         → Action = "Create"   (NewValues = created record)
    ///   PUT  /api/patients/{id}    → Action = "Update"   (OldValues = before, NewValues = after)
    ///   DELETE /api/patients/{id}  → Action = "Delete"   (OldValues = deleted record)
    /// </summary>
    public class AuditActionFilter : IAsyncActionFilter
    {
        private static readonly HashSet<string> AuditedControllers =
            new(StringComparer.OrdinalIgnoreCase) { "patients", "providers" };

        private readonly AppDbContext _db;

        public AuditActionFilter(AppDbContext db) => _db = db;

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var controller = context.RouteData.Values["controller"]?.ToString() ?? "";

            if (!AuditedControllers.Contains(controller))
            {
                await next();
                return;
            }

            var httpMethod = context.HttpContext.Request.Method.ToUpper();
            var entityId   = context.RouteData.Values["id"]?.ToString() ?? "";

            // ── BEFORE: snapshot current record for PUT / DELETE ──────────────────
            string? oldValues = null;
            if (httpMethod is "PUT" or "DELETE" && Guid.TryParse(entityId, out var gid))
                oldValues = await SnapshotAsync(controller, gid);

            // ── Execute the controller action ─────────────────────────────────────
            var executed = await next();

            // Don't audit failed requests
            if (executed.Exception != null) return;
            if (IsFailedResult(executed.Result))  return;

            // ── AFTER: capture response body as NewValues for write operations ────
            string? newValues = null;
            if (httpMethod is "POST" or "PUT" && executed.Result is ObjectResult { Value: not null } ok)
                newValues = Serialize(ok.Value);

            // ── Build audit log entry ─────────────────────────────────────────────
            var entityType = ToEntityType(controller);
            var action     = ToAction(httpMethod, entityId);
            var (username, userGuid, companyId, notes) = ExtractCallerInfo(context);

            var log = new AuditLog
            {
                EntityType = entityType,
                EntityId   = entityId,
                Action     = action,
                OldValues  = oldValues,
                NewValues  = newValues,
                Username   = username,
                UserGuid   = userGuid,
                CompanyId  = companyId,
                Notes      = notes,
                IPAddress  = context.HttpContext.Connection.RemoteIpAddress?.ToString(),
                ChangedAt  = DateTime.UtcNow
            };

            _db.AuditLogs.Add(log);
            await _db.SaveChangesAsync(); // AuditLog is excluded from recursive override
        }

        // ── Helpers ───────────────────────────────────────────────────────────────

        private async Task<string?> SnapshotAsync(string controller, Guid id)
        {
            object? entity = controller.ToLower() switch
            {
                "patients"  => await _db.Patients.AsNoTracking()
                                    .Include(p => p.InsuranceInfos)
                                    .FirstOrDefaultAsync(p => p.Id == id),
                "providers" => await _db.Providers.AsNoTracking()
                                    .FirstOrDefaultAsync(p => p.Id == id),
                _           => null
            };
            return entity == null ? null : Serialize(entity);
        }

        private static string ToEntityType(string controller)
        {
            // "patients" → "Patient",  "providers" → "Provider"
            var s = controller.TrimEnd('s');
            return char.ToUpper(s[0]) + s[1..];
        }

        private static string ToAction(string method, string entityId) => method switch
        {
            "GET"    => string.IsNullOrEmpty(entityId) ? "ReadList" : "ReadById",
            "POST"   => "Create",
            "PUT"    => "Update",
            "DELETE" => "Delete",
            _        => method
        };

        private static (string username, Guid? userGuid, Guid? companyId, string? notes)
            ExtractCallerInfo(ActionExecutingContext ctx)
        {
            var username  = ctx.HttpContext.User?.Identity?.Name ?? "api-user";
            var ugRaw     = ctx.HttpContext.Request.Headers["X-User-Guid"].FirstOrDefault();
            var cidRaw    = ctx.HttpContext.Request.Headers["X-Company-Id"].FirstOrDefault();
            var notes     = ctx.HttpContext.Request.Headers["X-Audit-Notes"].FirstOrDefault();

            Guid? userGuid  = Guid.TryParse(ugRaw,  out var ug)  ? ug  : null;
            Guid? companyId = Guid.TryParse(cidRaw, out var cid) ? cid : null;

            return (username, userGuid, companyId, notes);
        }

        private static bool IsFailedResult(IActionResult? result) => result switch
        {
            ObjectResult    { StatusCode: >= 400 } => true,
            StatusCodeResult { StatusCode: >= 400 } => true,
            _                                       => false
        };

        private static readonly JsonSerializerOptions _jsonOptions =
            new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

        private static string Serialize(object obj) =>
            JsonSerializer.Serialize(obj, _jsonOptions);
    }
}
