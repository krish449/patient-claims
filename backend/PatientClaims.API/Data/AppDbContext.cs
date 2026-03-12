using Microsoft.EntityFrameworkCore;
using PatientClaims.API.Models;

namespace PatientClaims.API.Data
{
    /// <summary>
    /// EF Core DbContext.
    /// Audit logging is handled entirely by AuditActionFilter (Filters/AuditActionFilter.cs),
    /// which fires on every controller action — reads AND writes.
    /// </summary>
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Patient> Patients => Set<Patient>();
        public DbSet<InsuranceInfo> InsuranceInfos => Set<InsuranceInfo>();
        public DbSet<Provider> Providers => Set<Provider>();
        public DbSet<AuditLog>        AuditLogs        => Set<AuditLog>();
        public DbSet<AuditLogArchive> AuditLogsArchive => Set<AuditLogArchive>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Patient>(e =>
            {
                e.HasKey(p => p.Id);
                e.HasIndex(p => p.SSN).IsUnique().HasFilter("[SSN] IS NOT NULL");
                e.HasMany(p => p.InsuranceInfos)
                 .WithOne(i => i.Patient)
                 .HasForeignKey(i => i.PatientId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Provider>(e =>
            {
                e.HasKey(p => p.Id);
                e.HasIndex(p => p.NPI).IsUnique().HasFilter("[NPI] IS NOT NULL AND [NPI] != ''");
            });

            modelBuilder.Entity<AuditLog>(e =>
            {
                e.HasKey(a => a.Id);
                e.HasIndex(a => new { a.EntityType, a.EntityId });
                e.HasIndex(a => a.ChangedAt);
                e.HasIndex(a => a.CompanyId);
                e.HasIndex(a => a.UserGuid);
            });

            modelBuilder.Entity<AuditLogArchive>(e =>
            {
                // Id is preserved from AuditLogs — not auto-generated here
                e.HasKey(a => a.Id);
                e.Property(a => a.Id).ValueGeneratedNever();

                // Query patterns: by entity, by date range, by company/user
                e.HasIndex(a => new { a.EntityType, a.EntityId });
                e.HasIndex(a => a.ChangedAt);
                e.HasIndex(a => a.ArchivedAt);
                e.HasIndex(a => a.CompanyId);
            });
        }
    }
}
