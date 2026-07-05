using MES.Domain.Alarm;
using MES.Domain.Common;
using MES.Domain.Downtime;
using MES.Domain.Maintenance;
using MES.Domain.MasterData;
using MES.Domain.OEE;
using MES.Domain.Organization;
using MES.Domain.Production;
using MES.Domain.Quality;
using Microsoft.EntityFrameworkCore;

namespace MES.Infrastructure;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Factory> Factories => Set<Factory>();
    public DbSet<Plant> Plants => Set<Plant>();
    public DbSet<ProductionLine> ProductionLines => Set<ProductionLine>();
    public DbSet<WorkCenter> WorkCenters => Set<WorkCenter>();
    public DbSet<Machine> Machines => Set<Machine>();
    public DbSet<Material> Materials => Set<Material>();
    public DbSet<Shift> Shifts => Set<Shift>();
    public DbSet<ShiftCalendar> ShiftCalendars => Set<ShiftCalendar>();
    public DbSet<ProductionOrder> ProductionOrders => Set<ProductionOrder>();
    public DbSet<ProductionRun> ProductionRuns => Set<ProductionRun>();
    public DbSet<OeeRecord> OeeRecords => Set<OeeRecord>();
    public DbSet<HourlyProduction> HourlyProductions => Set<HourlyProduction>();
    public DbSet<DowntimeReason> DowntimeReasons => Set<DowntimeReason>();
    public DbSet<DowntimeEvent> DowntimeEvents => Set<DowntimeEvent>();
    public DbSet<LineStatusSnapshot> LineStatusSnapshots => Set<LineStatusSnapshot>();
    public DbSet<KpiSummary> KpiSummaries => Set<KpiSummary>();
    public DbSet<QualityInspection> QualityInspections => Set<QualityInspection>();
    public DbSet<DefectRecord> DefectRecords => Set<DefectRecord>();
    public DbSet<DefectReason> DefectReasons => Set<DefectReason>();
    public DbSet<AlarmDefinition> AlarmDefinitions => Set<AlarmDefinition>();
    public DbSet<AlarmEvent> AlarmEvents => Set<AlarmEvent>();
    public DbSet<MaintenanceRequest> MaintenanceRequests => Set<MaintenanceRequest>();
    public DbSet<MaintenanceWorkOrder> MaintenanceWorkOrders => Set<MaintenanceWorkOrder>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        foreach (var entityType in modelBuilder.Model.GetEntityTypes()
                     .Where(type => typeof(BaseEntity).IsAssignableFrom(type.ClrType)))
        {
            var entity = modelBuilder.Entity(entityType.ClrType);
            entity.HasKey(nameof(BaseEntity.Id));
            entity.Property(nameof(BaseEntity.CreatedAt)).IsRequired();
            entity.Property(nameof(BaseEntity.UpdatedAt)).IsRequired();
        }

        foreach (var entityType in modelBuilder.Model.GetEntityTypes()
                     .Where(type => typeof(AuditableEntity).IsAssignableFrom(type.ClrType)))
        {
            var entity = modelBuilder.Entity(entityType.ClrType);
            entity.Property(nameof(AuditableEntity.CreatedBy)).HasMaxLength(100);
            entity.Property(nameof(AuditableEntity.UpdatedBy)).HasMaxLength(100);
        }

        modelBuilder.Entity<Factory>(entity =>
        {
            entity.ToTable("Factories");
            entity.Property(x => x.Code).IsRequired().HasMaxLength(50);
            entity.Property(x => x.Name).IsRequired().HasMaxLength(200);
            entity.Property(x => x.Location).HasMaxLength(500);
            entity.HasIndex(x => x.Code).IsUnique();
        });

        modelBuilder.Entity<Plant>(entity =>
        {
            entity.ToTable("Plants");
            entity.Property(x => x.Code).IsRequired().HasMaxLength(50);
            entity.Property(x => x.Name).IsRequired().HasMaxLength(200);
            entity.Property(x => x.Location).HasMaxLength(500);
            entity.Property(x => x.TimeZone).IsRequired().HasMaxLength(100);
            entity.HasIndex(x => new { x.FactoryId, x.Code }).IsUnique();
            entity.HasOne(x => x.Factory).WithMany(x => x.Plants)
                .HasForeignKey(x => x.FactoryId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ProductionLine>(entity =>
        {
            entity.ToTable("ProductionLines");
            entity.Property(x => x.Code).IsRequired().HasMaxLength(100);
            entity.Property(x => x.ShortName).IsRequired().HasMaxLength(100);
            entity.Property(x => x.Name).IsRequired().HasMaxLength(200);
            entity.Property(x => x.Description).HasMaxLength(500);
            entity.Property(x => x.ProcessType).IsRequired().HasMaxLength(50);
            entity.Property(x => x.LineType).IsRequired().HasMaxLength(50);
            entity.Property(x => x.Area).IsRequired().HasMaxLength(100);
            entity.Property(x => x.LineGroup).IsRequired().HasMaxLength(100);
            entity.Property(x => x.IntervalMode).IsRequired().HasMaxLength(50);
            entity.Property(x => x.CurrentStatus).IsRequired().HasMaxLength(50);
            entity.HasIndex(x => new { x.PlantId, x.Code }).IsUnique();
            entity.HasOne(x => x.Plant).WithMany(x => x.ProductionLines)
                .HasForeignKey(x => x.PlantId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<WorkCenter>(entity =>
        {
            entity.ToTable("WorkCenters");
            entity.Property(x => x.Code).IsRequired().HasMaxLength(100);
            entity.Property(x => x.Name).IsRequired().HasMaxLength(200);
            entity.Property(x => x.Description).HasMaxLength(500);
            entity.HasIndex(x => new { x.ProductionLineId, x.Code }).IsUnique();
            entity.HasOne(x => x.ProductionLine).WithMany(x => x.WorkCenters)
                .HasForeignKey(x => x.ProductionLineId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Machine>(entity =>
        {
            entity.ToTable("Machines");
            entity.Property(x => x.Code).IsRequired().HasMaxLength(100);
            entity.Property(x => x.Name).IsRequired().HasMaxLength(200);
            entity.Property(x => x.Model).HasMaxLength(100);
            entity.Property(x => x.SerialNumber).HasMaxLength(100);
            entity.Property(x => x.Status).IsRequired().HasMaxLength(50);
            entity.HasIndex(x => new { x.ProductionLineId, x.Code }).IsUnique();
            entity.HasOne(x => x.ProductionLine).WithMany(x => x.Machines)
                .HasForeignKey(x => x.ProductionLineId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.WorkCenter).WithMany(x => x.Machines)
                .HasForeignKey(x => x.WorkCenterId).OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Material>(entity =>
        {
            entity.ToTable("Materials");
            entity.Property(x => x.Code).IsRequired().HasMaxLength(100);
            entity.Property(x => x.Name).IsRequired().HasMaxLength(200);
            entity.Property(x => x.Description).HasMaxLength(500);
            entity.Property(x => x.Uom).IsRequired().HasMaxLength(20);
            entity.Property(x => x.MaterialType).IsRequired().HasMaxLength(20);
            entity.HasIndex(x => x.Code).IsUnique();
        });

        modelBuilder.Entity<Shift>(entity =>
        {
            entity.ToTable("Shifts");
            entity.Property(x => x.Code).IsRequired().HasMaxLength(50);
            entity.Property(x => x.Name).IsRequired().HasMaxLength(100);
            entity.HasIndex(x => new { x.PlantId, x.Code }).IsUnique();
            entity.HasOne(x => x.Plant).WithMany(x => x.Shifts)
                .HasForeignKey(x => x.PlantId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ShiftCalendar>(entity =>
        {
            entity.ToTable("ShiftCalendars");
            entity.HasIndex(x => new { x.PlantId, x.ShiftId, x.WorkDate }).IsUnique();
            entity.HasOne(x => x.Plant).WithMany(x => x.ShiftCalendars)
                .HasForeignKey(x => x.PlantId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Shift).WithMany(x => x.Calendars)
                .HasForeignKey(x => x.ShiftId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ProductionOrder>(entity =>
        {
            entity.ToTable("ProductionOrders");
            entity.Property(x => x.OrderNo).IsRequired().HasMaxLength(100);
            entity.Property(x => x.Quantity).HasPrecision(18, 3);
            entity.Property(x => x.Uom).IsRequired().HasMaxLength(20);
            entity.Property(x => x.Status).IsRequired().HasMaxLength(50);
            entity.HasIndex(x => x.OrderNo).IsUnique();
            entity.HasOne(x => x.Material).WithMany()
                .HasForeignKey(x => x.MaterialId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ProductionRun>(entity =>
        {
            entity.ToTable("ProductionRuns");
            entity.Property(x => x.RunNo).IsRequired().HasMaxLength(100);
            entity.HasIndex(x => x.RunNo).IsUnique();
            entity.Property(x => x.ProductionVersion).IsRequired().HasMaxLength(50);
            entity.Property(x => x.Status).IsRequired().HasMaxLength(50);
            ConfigureQuantities(entity);
            entity.HasOne(x => x.ProductionOrder).WithMany(x => x.ProductionRuns)
                .HasForeignKey(x => x.ProductionOrderId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.ProductionLine).WithMany()
                .HasForeignKey(x => x.ProductionLineId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Machine).WithMany()
                .HasForeignKey(x => x.MachineId).OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(x => x.ShiftCalendar).WithMany()
                .HasForeignKey(x => x.ShiftCalendarId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<HourlyProduction>(entity =>
        {
            entity.ToTable("HourlyProductions");
            entity.HasIndex(x => new { x.ProductionRunId, x.PeriodStart }).IsUnique();
            ConfigureQuantities(entity);
            entity.HasOne(x => x.ProductionRun).WithMany()
                .HasForeignKey(x => x.ProductionRunId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.ProductionLine).WithMany()
                .HasForeignKey(x => x.ProductionLineId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Machine).WithMany()
                .HasForeignKey(x => x.MachineId).OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<OeeRecord>(entity =>
        {
            entity.ToTable("OeeRecords");
            entity.HasIndex(x => new { x.ProductionRunId, x.RecordTime });
            ConfigureQuantities(entity);
            entity.Property(x => x.Availability).HasPrecision(6, 3);
            entity.Property(x => x.Performance).HasPrecision(6, 3);
            entity.Property(x => x.Quality).HasPrecision(6, 3);
            entity.Property(x => x.Oee).HasPrecision(6, 3);
            ConfigureRunDimensions(entity);
        });

        modelBuilder.Entity<DowntimeReason>(entity =>
        {
            entity.ToTable("DowntimeReasons");
            entity.Property(x => x.Code).IsRequired().HasMaxLength(50);
            entity.Property(x => x.Name).IsRequired().HasMaxLength(200);
            entity.Property(x => x.Category).IsRequired().HasMaxLength(50);
            entity.HasIndex(x => x.Code).IsUnique();
        });

        modelBuilder.Entity<DowntimeEvent>(entity =>
        {
            entity.ToTable("DowntimeEvents");
            entity.Property(x => x.Comment).HasMaxLength(1000);
            entity.HasIndex(x => new { x.ProductionRunId, x.StartTime });
            ConfigureRunDimensions(entity);
            entity.HasOne(x => x.DowntimeReason).WithMany(x => x.DowntimeEvents)
                .HasForeignKey(x => x.DowntimeReasonId).OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<LineStatusSnapshot>(entity =>
        {
            entity.ToTable("LineStatusSnapshots");
            entity.Property(x => x.Status).IsRequired().HasMaxLength(50);
            entity.Property(x => x.CycleTimeTargetSeconds).HasPrecision(10, 3);
            entity.Property(x => x.CycleTimeActualSeconds).HasPrecision(10, 3);
            entity.HasIndex(x => new { x.ProductionLineId, x.ShiftCalendarId, x.SnapshotTime });
            ConfigureSnapshotDimensions(entity);
        });

        modelBuilder.Entity<KpiSummary>(entity =>
        {
            entity.ToTable("KpiSummaries");
            entity.Property(x => x.Productivity).HasPrecision(6, 3);
            entity.Property(x => x.Fttq).HasPrecision(6, 3);
            entity.Property(x => x.LastShiftQty).HasPrecision(18, 3);
            entity.Property(x => x.AvgLotSizeWeek).HasPrecision(18, 3);
            entity.HasIndex(x => new { x.ProductionLineId, x.ShiftCalendarId, x.SnapshotTime });
            ConfigureSnapshotDimensions(entity);
        });

        modelBuilder.Entity<QualityInspection>(entity =>
        {
            entity.ToTable("QualityInspections");
            entity.Property(x => x.Result).IsRequired().HasMaxLength(50);
            entity.Property(x => x.QtyInspected).HasPrecision(18, 3);
            entity.Property(x => x.QtyDefective).HasPrecision(18, 3);
            entity.Property(x => x.Comment).HasMaxLength(1000);
            entity.HasIndex(x => new { x.ProductionRunId, x.InspectionTime });
            entity.HasOne(x => x.ProductionRun).WithMany()
                .HasForeignKey(x => x.ProductionRunId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Material).WithMany()
                .HasForeignKey(x => x.MaterialId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<DefectReason>(entity =>
        {
            entity.ToTable("DefectReasons");
            entity.Property(x => x.Code).IsRequired().HasMaxLength(50);
            entity.Property(x => x.Name).IsRequired().HasMaxLength(200);
            entity.Property(x => x.Category).IsRequired().HasMaxLength(50);
            entity.Property(x => x.Description).HasMaxLength(1000);
            entity.HasIndex(x => x.Code).IsUnique();
        });

        modelBuilder.Entity<DefectRecord>(entity =>
        {
            entity.ToTable("DefectRecords");
            entity.Property(x => x.DefectCode).IsRequired().HasMaxLength(50);
            entity.Property(x => x.DefectType).IsRequired().HasMaxLength(50);
            entity.Property(x => x.Quantity).HasPrecision(18, 3);
            entity.Property(x => x.Severity).IsRequired().HasMaxLength(20);
            entity.Property(x => x.Comment).HasMaxLength(1000);
            entity.HasIndex(x => x.QualityInspectionId);
            entity.HasOne(x => x.QualityInspection).WithMany(x => x.DefectRecords)
                .HasForeignKey(x => x.QualityInspectionId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.DefectReason).WithMany(x => x.DefectRecords)
                .HasForeignKey(x => x.DefectReasonId).OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<AlarmDefinition>(entity =>
        {
            entity.ToTable("AlarmDefinitions");
            entity.Property(x => x.Code).IsRequired().HasMaxLength(100);
            entity.Property(x => x.Name).IsRequired().HasMaxLength(200);
            entity.Property(x => x.AlarmLevel).IsRequired().HasMaxLength(20);
            entity.Property(x => x.Category).IsRequired().HasMaxLength(50);
            entity.Property(x => x.Description).HasMaxLength(1000);
            entity.Property(x => x.PossibleCause).HasMaxLength(2000);
            entity.Property(x => x.RecommendedAction).HasMaxLength(2000);
            entity.HasIndex(x => x.Code).IsUnique();
        });

        modelBuilder.Entity<AlarmEvent>(entity =>
        {
            entity.ToTable("AlarmEvents");
            entity.Property(x => x.AlarmCode).IsRequired().HasMaxLength(100);
            entity.Property(x => x.AlarmLevel).IsRequired().HasMaxLength(20);
            entity.Property(x => x.Message).IsRequired().HasMaxLength(1000);
            entity.HasIndex(x => new { x.MachineId, x.AlarmTime });
            entity.HasOne(x => x.AlarmDefinition).WithMany(x => x.AlarmEvents)
                .HasForeignKey(x => x.AlarmDefinitionId).OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(x => x.Machine).WithMany()
                .HasForeignKey(x => x.MachineId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.ProductionRun).WithMany()
                .HasForeignKey(x => x.ProductionRunId).OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<MaintenanceRequest>(entity =>
        {
            entity.ToTable("MaintenanceRequests");
            entity.Property(x => x.RequestType).IsRequired().HasMaxLength(50);
            entity.Property(x => x.Priority).IsRequired().HasMaxLength(20);
            entity.Property(x => x.Status).IsRequired().HasMaxLength(50);
            entity.Property(x => x.Description).IsRequired().HasMaxLength(2000);
            entity.HasIndex(x => new { x.MachineId, x.RequestTime });
            entity.HasOne(x => x.Machine).WithMany()
                .HasForeignKey(x => x.MachineId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.ProductionRun).WithMany()
                .HasForeignKey(x => x.ProductionRunId).OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<MaintenanceWorkOrder>(entity =>
        {
            entity.ToTable("MaintenanceWorkOrders");
            entity.Property(x => x.WorkOrderNo).IsRequired().HasMaxLength(100);
            entity.Property(x => x.Status).IsRequired().HasMaxLength(50);
            entity.Property(x => x.Resolution).HasMaxLength(2000);
            entity.HasIndex(x => x.WorkOrderNo).IsUnique();
            entity.HasOne(x => x.MaintenanceRequest).WithMany(x => x.WorkOrders)
                .HasForeignKey(x => x.MaintenanceRequestId).OnDelete(DeleteBehavior.Cascade);
        });
    }

    private static void ConfigureQuantities<TEntity>(
        Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<TEntity> entity)
        where TEntity : AuditableEntity
    {
        foreach (var propertyName in new[] { "TargetQty", "TotalQty", "ActualQty", "GoodQty", "ScrapQty" })
        {
            if (typeof(TEntity).GetProperty(propertyName) is not null)
            {
                entity.Property<decimal>(propertyName).HasPrecision(18, 3);
            }
        }
    }

    private static void ConfigureRunDimensions<TEntity>(
        Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<TEntity> entity)
        where TEntity : AuditableEntity
    {
        entity.HasOne(typeof(ProductionRun), nameof(OeeRecord.ProductionRun)).WithMany()
            .HasForeignKey(nameof(OeeRecord.ProductionRunId)).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne(typeof(ProductionLine), nameof(OeeRecord.ProductionLine)).WithMany()
            .HasForeignKey(nameof(OeeRecord.ProductionLineId)).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(typeof(Machine), nameof(OeeRecord.Machine)).WithMany()
            .HasForeignKey(nameof(OeeRecord.MachineId)).OnDelete(DeleteBehavior.SetNull);
        entity.HasOne(typeof(ShiftCalendar), nameof(OeeRecord.ShiftCalendar)).WithMany()
            .HasForeignKey(nameof(OeeRecord.ShiftCalendarId)).OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureSnapshotDimensions<TEntity>(
        Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<TEntity> entity)
        where TEntity : AuditableEntity
    {
        entity.HasOne(typeof(ProductionLine), nameof(LineStatusSnapshot.ProductionLine)).WithMany()
            .HasForeignKey(nameof(LineStatusSnapshot.ProductionLineId)).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(typeof(ProductionRun), nameof(LineStatusSnapshot.ProductionRun)).WithMany()
            .HasForeignKey(nameof(LineStatusSnapshot.ProductionRunId)).OnDelete(DeleteBehavior.SetNull);
        entity.HasOne(typeof(ShiftCalendar), nameof(LineStatusSnapshot.ShiftCalendar)).WithMany()
            .HasForeignKey(nameof(LineStatusSnapshot.ShiftCalendarId)).OnDelete(DeleteBehavior.Restrict);
    }
}
