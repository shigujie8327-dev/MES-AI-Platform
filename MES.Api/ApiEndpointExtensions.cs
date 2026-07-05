using MES.Domain.Alarm;
using MES.Domain.Common;
using MES.Domain.Downtime;
using MES.Domain.MasterData;
using MES.Domain.Maintenance;
using MES.Domain.OEE;
using MES.Domain.Organization;
using MES.Domain.Production;
using MES.Domain.Quality;
using MES.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace MES.Api;

public static class ApiEndpointExtensions
{
    public static IEndpointRouteBuilder MapMesApi(this IEndpointRouteBuilder endpoints)
    {
        var api = endpoints.MapGroup("/api");

        api.MapGet("/health", () => Results.Ok(new
        {
            status = "healthy",
            service = "MES-AI-Platform",
            timestamp = DateTime.UtcNow
        }));

        api.MapCrud<Factory>("/factories");
        api.MapCrud<Plant>("/plants");
        api.MapCrud<ProductionLine>("/production-lines");
        api.MapCrud<WorkCenter>("/work-centers");
        api.MapCrud<Machine>("/machines");
        api.MapCrud<Material>("/materials");
        api.MapCrud<Shift>("/shifts");
        api.MapCrud<ShiftCalendar>("/shift-calendars");
        api.MapGet("/shift-options", async (AppDbContext db, CancellationToken cancellationToken) =>
            Results.Ok(await db.ShiftCalendars.AsNoTracking()
                .Include(calendar => calendar.Shift)
                .OrderByDescending(calendar => calendar.WorkDate)
                .Take(200)
                .Select(calendar => new { id = calendar.Id, code = calendar.Shift.Code, name = calendar.Shift.Name + " · " + calendar.WorkDate })
                .ToListAsync(cancellationToken)));
        api.MapCrud<ProductionOrder>("/production-orders");
        api.MapCrud<ProductionRun>("/production-runs");
        api.MapCrud<OeeRecord>("/oee-records");
        api.MapCrud<HourlyProduction>("/hourly-productions");
        api.MapCrud<DowntimeReason>("/downtime-reasons");
        api.MapCrud<DowntimeEvent>("/downtime-events");
        api.MapCrud<LineStatusSnapshot>("/line-status-snapshots");
        api.MapCrud<KpiSummary>("/kpi-summaries");
        api.MapCrud<DefectReason>("/defect-reasons");
        api.MapCrud<AlarmDefinition>("/alarm-definitions");
        api.MapCrud<QualityInspection>("/quality-inspections");
        api.MapCrud<DefectRecord>("/defect-records");
        api.MapCrud<AlarmEvent>("/alarm-events");
        api.MapCrud<MaintenanceRequest>("/maintenance-requests");
        api.MapCrud<MaintenanceWorkOrder>("/maintenance-work-orders");

        api.MapGet("/quality-inspection-options", async (AppDbContext db, CancellationToken cancellationToken) =>
            Results.Ok(await db.QualityInspections.AsNoTracking().OrderByDescending(x => x.InspectionTime).Take(200)
                .Select(x => new { id = x.Id, code = x.InspectionTime.ToString("yyyy-MM-dd HH:mm"), name = x.Result }).ToListAsync(cancellationToken)));
        api.MapGet("/maintenance-request-options", async (AppDbContext db, CancellationToken cancellationToken) =>
            Results.Ok(await db.MaintenanceRequests.AsNoTracking().OrderByDescending(x => x.RequestTime).Take(200)
                .Select(x => new { id = x.Id, code = x.RequestType, name = x.Description }).ToListAsync(cancellationToken)));

        return endpoints;
    }

    private static RouteGroupBuilder MapCrud<TEntity>(
        this RouteGroupBuilder api,
        string pattern) where TEntity : BaseEntity
    {
        var group = api.MapGroup(pattern).WithTags(typeof(TEntity).Name);

        group.MapGet("", async (HttpRequest request, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var records = await db.Set<TEntity>()
                .AsNoTracking()
                .OrderBy(entity => entity.Id)
                .Take(2000)
                .ToListAsync(cancellationToken);

            static object? Value(TEntity entity, string name) => typeof(TEntity).GetProperty(name)?.GetValue(entity);
            foreach (var (queryName, propertyName) in new[]
            {
                ("status", "Status"), ("severity", "Severity"), ("priority", "Priority"),
                ("alarmLevel", "AlarmLevel"), ("machineId", "MachineId"), ("productionRunId", "ProductionRunId")
            })
            {
                if (request.Query.TryGetValue(queryName, out var expected) && !string.IsNullOrWhiteSpace(expected))
                    records = records.Where(entity => string.Equals(Convert.ToString(Value(entity, propertyName)), expected, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            if (request.Query.TryGetValue("search", out var search) && !string.IsNullOrWhiteSpace(search))
            {
                var stringProperties = typeof(TEntity).GetProperties().Where(property => property.PropertyType == typeof(string)).ToArray();
                records = records.Where(entity => stringProperties.Any(property =>
                    Convert.ToString(property.GetValue(entity))?.Contains(search!, StringComparison.OrdinalIgnoreCase) == true)).ToList();
            }

            var dateProperty = new[] { "InspectionTime", "AlarmTime", "RequestTime", "PlannedStartTime", "CreatedAt" }
                .Select(name => typeof(TEntity).GetProperty(name)).FirstOrDefault(property => property is not null);
            if (dateProperty is not null)
            {
                if (DateTime.TryParse(request.Query["dateFrom"], out var dateFrom)) records = records.Where(entity => Convert.ToDateTime(dateProperty.GetValue(entity)) >= dateFrom).ToList();
                if (DateTime.TryParse(request.Query["dateTo"], out var dateTo)) records = records.Where(entity => Convert.ToDateTime(dateProperty.GetValue(entity)) <= dateTo).ToList();
            }

            var page = int.TryParse(request.Query["page"], out var requestedPage) ? Math.Max(1, requestedPage) : 1;
            var pageSize = int.TryParse(request.Query["pageSize"], out var requestedSize) ? Math.Clamp(requestedSize, 1, 200) : 200;
            return Results.Ok(records.Skip((page - 1) * pageSize).Take(pageSize));
        });

        group.MapGet("/{id:guid}", async (Guid id, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var entity = await db.Set<TEntity>()
                .AsNoTracking()
                .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

            return entity is null ? Results.NotFound() : Results.Ok(entity);
        });

        group.MapPost("", async (TEntity entity, AppDbContext db, CancellationToken cancellationToken) =>
        {
            entity.Id = Guid.NewGuid();
            entity.CreatedAt = DateTime.UtcNow;
            entity.UpdatedAt = DateTime.UtcNow;

            db.Set<TEntity>().Add(entity);
            await db.SaveChangesAsync(cancellationToken);

            return Results.Created($"/api{pattern}/{entity.Id}", entity);
        });

        group.MapPut("/{id:guid}", async (
            Guid id,
            TEntity input,
            AppDbContext db,
            CancellationToken cancellationToken) =>
        {
            var entity = await db.Set<TEntity>().FindAsync([id], cancellationToken);
            if (entity is null)
            {
                return Results.NotFound();
            }

            var entry = db.Entry(entity);
            foreach (var property in entry.Metadata.GetProperties())
            {
                if (property.IsPrimaryKey()
                    || property.Name is nameof(BaseEntity.CreatedAt)
                        or "CreatedBy"
                        or nameof(BaseEntity.UpdatedAt)
                        or "UpdatedBy")
                {
                    continue;
                }

                entry.Property(property.Name).CurrentValue = property.PropertyInfo?.GetValue(input);
            }

            entity.UpdatedAt = DateTime.UtcNow;
            await db.SaveChangesAsync(cancellationToken);

            return Results.Ok(entity);
        });

        group.MapDelete("/{id:guid}", async (
            Guid id,
            AppDbContext db,
            CancellationToken cancellationToken) =>
        {
            var entity = await db.Set<TEntity>().FindAsync([id], cancellationToken);
            if (entity is null)
            {
                return Results.NotFound();
            }

            db.Set<TEntity>().Remove(entity);
            await db.SaveChangesAsync(cancellationToken);
            return Results.NoContent();
        });

        return group;
    }
}
