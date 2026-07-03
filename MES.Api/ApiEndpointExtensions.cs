using MES.Domain.Alarm;
using MES.Domain.Common;
using MES.Domain.Downtime;
using MES.Domain.MasterData;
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

        return endpoints;
    }

    private static RouteGroupBuilder MapCrud<TEntity>(
        this RouteGroupBuilder api,
        string pattern) where TEntity : BaseEntity
    {
        var group = api.MapGroup(pattern);

        group.MapGet("/", async (AppDbContext db, CancellationToken cancellationToken) =>
            Results.Ok(await db.Set<TEntity>()
                .AsNoTracking()
                .OrderBy(entity => entity.Id)
                .Take(200)
                .ToListAsync(cancellationToken)));

        group.MapGet("/{id:guid}", async (Guid id, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var entity = await db.Set<TEntity>()
                .AsNoTracking()
                .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

            return entity is null ? Results.NotFound() : Results.Ok(entity);
        });

        group.MapPost("/", async (TEntity entity, AppDbContext db, CancellationToken cancellationToken) =>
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
