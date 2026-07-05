using MES.Api;
using MES.Infrastructure;
using MES.Infrastructure.Seeding;
using MES.Application.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Postgres") ?? "Host=localhost;Port=5432;Database=mesdb;Username=postgres;Password=postgres";
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));
builder.Services.AddMesRepositories();
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

using var scope = app.Services.CreateScope();
var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
await dbContext.Database.MigrateAsync();
var oeeCalculationService = scope.ServiceProvider.GetRequiredService<IOeeCalculationService>();
await DemoDashboardDataSeeder.SeedAsync(dbContext, oeeCalculationService);

app.MapGet("/", () => Results.Ok(new
{
    name = "MES-AI-Platform API",
    health = "/api/health",
    resources = new[]
    {
        "/api/dashboard/line-overview",
        "/api/dashboard/recalculate",
        "/api/factories",
        "/api/plants",
        "/api/production-lines",
        "/api/work-centers",
        "/api/machines",
        "/api/materials",
        "/api/shifts",
        "/api/shift-calendars",
        "/api/production-orders",
        "/api/production-runs",
        "/api/oee-records",
        "/api/hourly-productions",
        "/api/downtime-reasons",
        "/api/downtime-events",
        "/api/line-status-snapshots",
        "/api/kpi-summaries",
        "/api/defect-reasons",
        "/api/alarm-definitions",
        "/api/quality-inspections",
        "/api/defect-records",
        "/api/alarm-events",
        "/api/maintenance-requests",
        "/api/maintenance-work-orders",
        "/api/quality-inspection-options",
        "/api/maintenance-request-options"
    }
}));
app.MapMesApi();
app.MapControllers();

app.Run();
