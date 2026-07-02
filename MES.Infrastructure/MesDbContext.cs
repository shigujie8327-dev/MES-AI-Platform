using MES.Domain.Dashboard;
using MES.Domain.Downtime;
using MES.Domain.OEE;
using MES.Domain.Production;
using Microsoft.EntityFrameworkCore;

namespace MES.Infrastructure;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<ProductionLine> ProductionLines => Set<ProductionLine>();
    public DbSet<Material> Materials => Set<Material>();
    public DbSet<Shift> Shifts => Set<Shift>();
    public DbSet<ProductionOrder> ProductionOrders => Set<ProductionOrder>();
    public DbSet<OeeMetrics> OeeMetrics => Set<OeeMetrics>();
    public DbSet<LineStatusSnapshot> LineStatusSnapshots => Set<LineStatusSnapshot>();
    public DbSet<CycleTimeRecord> CycleTimeRecords => Set<CycleTimeRecord>();
    public DbSet<DowntimeEvent> DowntimeEvents => Set<DowntimeEvent>();
    public DbSet<KpiSummary> KpiSummaries => Set<KpiSummary>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ProductionLine>().ToTable("ProductionLines");
        modelBuilder.Entity<Material>().ToTable("Materials");
        modelBuilder.Entity<ProductionOrder>().ToTable("ProductionOrders");
        modelBuilder.Entity<Shift>().ToTable("Shifts");
        modelBuilder.Entity<OeeMetrics>().ToTable("OeeMetrics");
        modelBuilder.Entity<LineStatusSnapshot>().ToTable("LineStatusSnapshots");
        modelBuilder.Entity<CycleTimeRecord>().ToTable("CycleTimeRecords");
        modelBuilder.Entity<DowntimeEvent>().ToTable("DowntimeEvents");
        modelBuilder.Entity<KpiSummary>().ToTable("KpiSummaries");

        modelBuilder.Entity<ProductionLine>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Code).IsRequired().HasMaxLength(100);
            entity.Property(x => x.Name).IsRequired().HasMaxLength(200);
            entity.Property(x => x.Area).HasMaxLength(200);
            entity.Property(x => x.CurrentStatus).HasMaxLength(100);
            entity.Property(x => x.CreatedAt).IsRequired();
            entity.Property(x => x.UpdatedAt).IsRequired();
        });

        modelBuilder.Entity<Material>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.MaterialNumber).IsRequired().HasMaxLength(100);
            entity.Property(x => x.Description).IsRequired().HasMaxLength(500);
            entity.Property(x => x.Unit).HasMaxLength(50);
            entity.Property(x => x.Specification).HasMaxLength(500);
            entity.Property(x => x.CreatedAt).IsRequired();
            entity.Property(x => x.UpdatedAt).IsRequired();
        });

        modelBuilder.Entity<Shift>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ShiftName).IsRequired().HasMaxLength(100);
            entity.Property(x => x.StartTime).IsRequired();
            entity.Property(x => x.EndTime).IsRequired();
            entity.Property(x => x.Date).IsRequired();
            entity.Property(x => x.CreatedAt).IsRequired();
            entity.Property(x => x.UpdatedAt).IsRequired();

            entity.HasOne(x => x.ProductionLine)
                .WithMany(x => x.Shifts)
                .HasForeignKey(x => x.ProductionLineId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ProductionOrder>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ProductionVersion).IsRequired().HasMaxLength(100);
            entity.Property(x => x.Status).HasMaxLength(100);
            entity.Property(x => x.CreatedAt).IsRequired();
            entity.Property(x => x.UpdatedAt).IsRequired();

            entity.HasOne(x => x.ProductionLine)
                .WithMany(x => x.ProductionOrders)
                .HasForeignKey(x => x.ProductionLineId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Material)
                .WithMany(x => x.ProductionOrders)
                .HasForeignKey(x => x.MaterialId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<OeeMetrics>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.RecordTime).IsRequired();
            entity.Property(x => x.Availability).HasPrecision(5, 2);
            entity.Property(x => x.Performance).HasPrecision(5, 2);
            entity.Property(x => x.Quality).HasPrecision(5, 2);
            entity.Property(x => x.Oee).HasPrecision(5, 2);
            entity.Property(x => x.CreatedAt).IsRequired();
            entity.Property(x => x.UpdatedAt).IsRequired();

            entity.HasOne(x => x.ProductionLine)
                .WithMany(x => x.OeeMetrics)
                .HasForeignKey(x => x.ProductionLineId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Shift)
                .WithMany(x => x.OeeMetrics)
                .HasForeignKey(x => x.ShiftId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<LineStatusSnapshot>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.SnapshotTime).IsRequired();
            entity.Property(x => x.Status).IsRequired().HasMaxLength(100);
            entity.Property(x => x.CreatedAt).IsRequired();
            entity.Property(x => x.UpdatedAt).IsRequired();

            entity.HasOne(x => x.ProductionLine)
                .WithMany(x => x.LineStatusSnapshots)
                .HasForeignKey(x => x.ProductionLineId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CycleTimeRecord>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.RecordTime).IsRequired();
            entity.Property(x => x.Remarks).HasMaxLength(500);
            entity.Property(x => x.CreatedAt).IsRequired();
            entity.Property(x => x.UpdatedAt).IsRequired();

            entity.HasOne(x => x.ProductionLine)
                .WithMany(x => x.CycleTimeRecords)
                .HasForeignKey(x => x.ProductionLineId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<DowntimeEvent>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.StartTime).IsRequired();
            entity.Property(x => x.EndTime).IsRequired();
            entity.Property(x => x.DowntimeType).IsRequired().HasMaxLength(100);
            entity.Property(x => x.Reason).IsRequired().HasMaxLength(500);
            entity.Property(x => x.Category).HasMaxLength(100);
            entity.Property(x => x.CreatedBy).HasMaxLength(100);
            entity.Property(x => x.CreatedAt).IsRequired();
            entity.Property(x => x.UpdatedAt).IsRequired();

            entity.HasOne(x => x.ProductionLine)
                .WithMany(x => x.DowntimeEvents)
                .HasForeignKey(x => x.ProductionLineId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Shift)
                .WithMany(x => x.DowntimeEvents)
                .HasForeignKey(x => x.ShiftId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<KpiSummary>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Date).IsRequired();
            entity.Property(x => x.Productivity).HasPrecision(5, 2);
            entity.Property(x => x.Fttq).HasPrecision(5, 2);
            entity.Property(x => x.LastChangeoverDuration).HasMaxLength(50);
            entity.Property(x => x.AvgChangeoverDuration).HasMaxLength(50);
            entity.Property(x => x.CreatedAt).IsRequired();
            entity.Property(x => x.UpdatedAt).IsRequired();

            entity.HasOne(x => x.ProductionLine)
                .WithMany(x => x.KpiSummaries)
                .HasForeignKey(x => x.ProductionLineId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Shift)
                .WithMany(x => x.KpiSummaries)
                .HasForeignKey(x => x.ShiftId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }
}
