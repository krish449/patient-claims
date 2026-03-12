using Microsoft.EntityFrameworkCore;
using PatientClaims.API.Data;
using PatientClaims.API.Filters;
using PatientClaims.API.Services;

var builder = WebApplication.CreateBuilder(args);

// ─── Services ─────────────────────────────────────────────────────────────────

// Register AuditActionFilter globally — fires on every Patient/Provider controller action
builder.Services.AddScoped<AuditActionFilter>();
builder.Services.AddControllers(options =>
    options.Filters.AddService<AuditActionFilter>());
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title = "PatientClaims API",
        Version = "v1",
        Description = "Medical Billing — Patient & Provider Management with Audit Trail"
    });
});

builder.Services.AddHttpContextAccessor();

// EF Core — SQL Server
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Application services
builder.Services.AddScoped<IPatientService, PatientService>();
builder.Services.AddScoped<IProviderService, ProviderService>();

// Audit retention background service
// — archives hot records after AuditRetention:ArchiveAfterDays (default 90)
// — purges archived records after AuditRetention:PurgeAfterDays (default 7 years)
builder.Services.AddHostedService<AuditRetentionService>();

// CORS — allow Angular dev server
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

// ─── Pipeline ─────────────────────────────────────────────────────────────────

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "PatientClaims API v1"));
}

app.UseCors("AllowAngular");
app.UseAuthorization();
app.MapControllers();

// Auto-apply migrations on startup in dev
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
    await DataSeeder.SeedAsync(db);
}

app.Run();
