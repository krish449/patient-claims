using Microsoft.EntityFrameworkCore;
using PatientClaims.API.Data;
using PatientClaims.API.Models;

namespace PatientClaims.API.Services
{
    /// <summary>
    /// Background service that enforces the two-tier audit retention policy:
    ///
    ///   Tier 1 — HOT   (0 → ArchiveAfterDays, default 90 d)
    ///            Lives in AuditLogs.  Fast queries, fully indexed.
    ///
    ///   Tier 2 — COLD  (ArchiveAfterDays → PurgeAfterDays, default 7 years)
    ///            Moved to AuditLogsArchive.  Cheaper storage, HIPAA compliant.
    ///
    ///   PURGE          (> PurgeAfterDays)
    ///            Hard-deleted from AuditLogsArchive.
    ///            Satisfies HIPAA 6-year minimum; default is 7 years.
    ///
    /// The job fires once per day at the configured RunAtHour (default: 02:00 UTC).
    /// All archive / purge operations use batched SQL to avoid long-running transactions.
    /// </summary>
    public class AuditRetentionService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<AuditRetentionService> _logger;
        private readonly AuditRetentionSettings _settings;

        // batch size for INSERT-DELETE to keep transactions short
        private const int BatchSize = 500;

        public AuditRetentionService(
            IServiceScopeFactory scopeFactory,
            ILogger<AuditRetentionService> logger,
            IConfiguration config)
        {
            _scopeFactory = scopeFactory;
            _logger       = logger;
            _settings     = config
                                .GetSection("AuditRetention")
                                .Get<AuditRetentionSettings>()
                            ?? new AuditRetentionSettings();
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation(
                "AuditRetentionService starting. " +
                "Archive after {ArchiveDays} days, purge after {PurgeDays} days, " +
                "runs daily at {Hour:00}:00 UTC.",
                _settings.ArchiveAfterDays, _settings.PurgeAfterDays, _settings.RunAtHour);

            while (!stoppingToken.IsCancellationRequested)
            {
                var delay = TimeUntilNextRun(_settings.RunAtHour);
                _logger.LogDebug("Next retention run in {Delay}.", delay);

                try { await Task.Delay(delay, stoppingToken); }
                catch (OperationCanceledException) { break; }

                await RunRetentionJobAsync(stoppingToken);
            }

            _logger.LogInformation("AuditRetentionService stopped.");
        }

        // ── Main job ──────────────────────────────────────────────────────────────

        private async Task RunRetentionJobAsync(CancellationToken ct)
        {
            _logger.LogInformation("Audit retention job starting at {Now:u}.", DateTime.UtcNow);

            try
            {
                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                var archiveCutoff = DateTime.UtcNow.AddDays(-_settings.ArchiveAfterDays);
                var purgeCutoff   = DateTime.UtcNow.AddDays(-_settings.PurgeAfterDays);

                int archived = await ArchiveBatchAsync(db, archiveCutoff, ct);
                int purged   = await PurgeBatchAsync(db, purgeCutoff, ct);

                _logger.LogInformation(
                    "Audit retention job complete. Archived: {Archived}, Purged: {Purged}.",
                    archived, purged);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Audit retention job failed.");
            }
        }

        // ── Archive: copy AuditLogs → AuditLogsArchive then delete ───────────────

        private async Task<int> ArchiveBatchAsync(
            AppDbContext db, DateTime cutoff, CancellationToken ct)
        {
            int totalArchived = 0;

            while (!ct.IsCancellationRequested)
            {
                // Read one batch of hot records older than cutoff
                var batch = await db.AuditLogs
                    .Where(a => a.ChangedAt < cutoff)
                    .OrderBy(a => a.ChangedAt)
                    .Take(BatchSize)
                    .ToListAsync(ct);

                if (batch.Count == 0) break;

                // Map to archive rows (preserves original Id)
                var archiveRows = batch.Select(a => new AuditLogArchive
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
                    ChangedAt     = a.ChangedAt,
                    ArchivedAt    = DateTime.UtcNow
                }).ToList();

                // Insert into archive, then delete from hot table — single transaction
                await using var tx = await db.Database.BeginTransactionAsync(ct);

                db.AuditLogsArchive.AddRange(archiveRows);
                await db.SaveChangesAsync(ct);

                db.AuditLogs.RemoveRange(batch);
                await db.SaveChangesAsync(ct);

                await tx.CommitAsync(ct);

                totalArchived += batch.Count;

                _logger.LogDebug(
                    "Archived batch of {Count} records (oldest: {Oldest:u}).",
                    batch.Count, batch[0].ChangedAt);

                if (batch.Count < BatchSize) break; // last batch
            }

            return totalArchived;
        }

        // ── Purge: hard-delete from AuditLogsArchive ─────────────────────────────

        private async Task<int> PurgeBatchAsync(
            AppDbContext db, DateTime cutoff, CancellationToken ct)
        {
            int totalPurged = 0;

            while (!ct.IsCancellationRequested)
            {
                var batch = await db.AuditLogsArchive
                    .Where(a => a.ChangedAt < cutoff)
                    .OrderBy(a => a.ChangedAt)
                    .Take(BatchSize)
                    .ToListAsync(ct);

                if (batch.Count == 0) break;

                db.AuditLogsArchive.RemoveRange(batch);
                await db.SaveChangesAsync(ct);

                totalPurged += batch.Count;

                _logger.LogDebug(
                    "Purged batch of {Count} archive records (oldest: {Oldest:u}).",
                    batch.Count, batch[0].ChangedAt);

                if (batch.Count < BatchSize) break;
            }

            return totalPurged;
        }

        // ── Scheduling helper ─────────────────────────────────────────────────────

        private static TimeSpan TimeUntilNextRun(int targetHour)
        {
            var now  = DateTime.UtcNow;
            var next = now.Date.AddHours(targetHour);
            if (next <= now) next = next.AddDays(1);
            return next - now;
        }
    }

    // ── Settings ──────────────────────────────────────────────────────────────────

    public class AuditRetentionSettings
    {
        /// <summary>
        /// Records older than this many days are moved from AuditLogs → AuditLogsArchive.
        /// Default: 90 days (3 months of hot data).
        /// </summary>
        public int ArchiveAfterDays { get; set; } = 90;

        /// <summary>
        /// Records older than this many days are hard-deleted from AuditLogsArchive.
        /// Default: 2555 days ≈ 7 years (exceeds HIPAA 6-year minimum).
        /// </summary>
        public int PurgeAfterDays { get; set; } = 2555;

        /// <summary>UTC hour (0-23) at which the daily job runs. Default: 2 (2:00 AM).</summary>
        public int RunAtHour { get; set; } = 2;
    }
}
