using MES.Application.Interfaces;
using MES.Application.Models.Calculations;
using MES.Domain.Downtime;
using MES.Domain.MasterData;
using MES.Domain.OEE;
using MES.Domain.Organization;
using MES.Domain.Production;
using Microsoft.EntityFrameworkCore;

namespace MES.Infrastructure.Seeding;

public static class DemoDashboardDataSeeder
{
    public static readonly Guid LineId = Guid.Parse("07060189-0000-4000-8000-000000000001");
    public static readonly Guid ShiftCalendarId = Guid.Parse("07060189-0000-4000-8000-000000000002");

    public static async Task SeedAsync(
        AppDbContext dbContext,
        IOeeCalculationService oeeCalculationService,
        CancellationToken cancellationToken = default)
    {
        if (await dbContext.Factories.AnyAsync(x => x.Code == "DEMO", cancellationToken))
        {
            await ApplyShopfloorScenarioAsync(dbContext, oeeCalculationService, cancellationToken);
            return;
        }

        var now = DateTime.UtcNow;
        var workDate = DateOnly.FromDateTime(now);
        var shiftStart = DateTime.SpecifyKind(workDate.ToDateTime(new TimeOnly(7, 0)), DateTimeKind.Utc);
        var shiftEnd = DateTime.SpecifyKind(workDate.ToDateTime(new TimeOnly(19, 0)), DateTimeKind.Utc);

        var factory = new Factory
        {
            Id = Guid.Parse("10000000-0000-4000-8000-000000000001"),
            Code = "DEMO",
            Name = "Demo Factory",
            Location = "China",
            CreatedBy = "Seed"
        };
        var plant = new Plant
        {
            Id = Guid.Parse("10000000-0000-4000-8000-000000000002"),
            FactoryId = factory.Id,
            Code = "SHA",
            Name = "Shanghai Plant",
            Location = "Shanghai",
            TimeZone = "Asia/Shanghai",
            CreatedBy = "Seed"
        };
        var line = new ProductionLine
        {
            Id = LineId,
            PlantId = plant.Id,
            Code = "07060189",
            Name = "CMA Welding Line",
            Description = "CMA welding demo production line",
            CurrentStatus = "Running",
            CreatedBy = "Seed"
        };
        var workCenter = new WorkCenter
        {
            Id = Guid.Parse("10000000-0000-4000-8000-000000000004"),
            ProductionLineId = line.Id,
            Code = "WC-WELD-01",
            Name = "Main Welding Work Center",
            CreatedBy = "Seed"
        };
        var machine = new Machine
        {
            Id = Guid.Parse("10000000-0000-4000-8000-000000000005"),
            ProductionLineId = line.Id,
            WorkCenterId = workCenter.Id,
            Code = "WELD-RBT-01",
            Name = "Welding Robot 01",
            Model = "CMA-WR1000",
            SerialNumber = "SH-CMA-0001",
            Status = "Running",
            CreatedBy = "Seed"
        };
        var material = new Material
        {
            Id = Guid.Parse("10000000-0000-4000-8000-000000000006"),
            Code = "90134561",
            Name = "DX11 op60总成",
            Description = "DX11 op60总成",
            Uom = "PC",
            MaterialType = "FG",
            CreatedBy = "Seed"
        };
        var shift = new Shift
        {
            Id = Guid.Parse("10000000-0000-4000-8000-000000000007"),
            PlantId = plant.Id,
            Code = "THIS-SHIFT",
            Name = "This Shift",
            StartTime = new TimeOnly(7, 0),
            EndTime = new TimeOnly(19, 0),
            CreatedBy = "Seed"
        };
        var shiftCalendar = new ShiftCalendar
        {
            Id = ShiftCalendarId,
            PlantId = plant.Id,
            ShiftId = shift.Id,
            WorkDate = workDate,
            StartDateTime = shiftStart,
            EndDateTime = shiftEnd,
            CreatedBy = "Seed"
        };
        var order = new ProductionOrder
        {
            Id = Guid.Parse("10000000-0000-4000-8000-000000000009"),
            OrderNo = $"PO-{workDate:yyyyMMdd}-001",
            MaterialId = material.Id,
            Quantity = 720,
            Uom = "PC",
            Status = "Running",
            PlannedStartTime = shiftStart,
            PlannedEndTime = shiftEnd,
            CreatedBy = "Seed"
        };
        var run = new ProductionRun
        {
            Id = Guid.Parse("10000000-0000-4000-8000-000000000010"),
            ProductionOrderId = order.Id,
            ProductionLineId = line.Id,
            MachineId = machine.Id,
            ShiftCalendarId = shiftCalendar.Id,
            ProductionVersion = "0001",
            StartTime = shiftStart,
            TargetQty = 720,
            TotalQty = 690,
            GoodQty = 680,
            ScrapQty = 10,
            Status = "Running",
            CreatedBy = "Seed"
        };

        var calculatedOee = oeeCalculationService.Calculate(
            new OeeCalculationInput(720, 650, 70, 720, 690, 680, 10));
        var oee = new OeeRecord
        {
            Id = Guid.Parse("10000000-0000-4000-8000-000000000011"),
            ProductionRunId = run.Id,
            ProductionLineId = line.Id,
            MachineId = machine.Id,
            ShiftCalendarId = shiftCalendar.Id,
            RecordTime = now,
            PlannedTimeMinutes = 720,
            RunTimeMinutes = 650,
            StopTimeMinutes = 70,
            TargetQty = run.TargetQty,
            TotalQty = run.TotalQty,
            GoodQty = run.GoodQty,
            ScrapQty = run.ScrapQty,
            Availability = calculatedOee.Availability,
            Performance = calculatedOee.Performance,
            Quality = calculatedOee.Quality,
            Oee = calculatedOee.Oee,
            CreatedBy = "Seed"
        };
        var status = new LineStatusSnapshot
        {
            Id = Guid.Parse("10000000-0000-4000-8000-000000000012"),
            ProductionLineId = line.Id,
            ProductionRunId = run.Id,
            ShiftCalendarId = shiftCalendar.Id,
            SnapshotTime = now,
            Status = "Running",
            StatusDurationMinutes = 95,
            CycleTimeTargetSeconds = 60,
            CycleTimeActualSeconds = 62.6m,
            ManPowerTarget = 8,
            ManPowerActual = 8,
            IssuesCount = 2,
            ExceptionsCount = 1,
            MaintenanceRequestCount = 1,
            CreatedBy = "Seed"
        };
        var kpi = new KpiSummary
        {
            Id = Guid.Parse("10000000-0000-4000-8000-000000000013"),
            ProductionLineId = line.Id,
            ProductionRunId = run.Id,
            ShiftCalendarId = shiftCalendar.Id,
            SnapshotTime = now,
            Productivity = calculatedOee.Performance,
            Fttq = calculatedOee.Quality,
            LastShiftQty = 672,
            AvgLotSizeWeek = 705,
            LastChangeoverMinutes = 28,
            AvgChangeoverMinutesWeek = 32,
            CreatedBy = "Seed"
        };

        var hourlyActual = new decimal[] { 54, 59, 0, 57, 61, 58, 60, 55, 62, 59, 57, 58 };
        var hourly = hourlyActual.Select((actual, index) => new HourlyProduction
        {
            Id = Guid.Parse($"20000000-0000-4000-8000-{index + 1:000000000000}"),
            ProductionRunId = run.Id,
            ProductionLineId = line.Id,
            MachineId = machine.Id,
            PeriodStart = shiftStart.AddHours(index),
            PeriodEnd = shiftStart.AddHours(index + 1),
            TargetQty = 60,
            ActualQty = actual,
            GoodQty = actual == 0 ? 0 : actual - (index % 4 == 0 ? 1 : 0),
            ScrapQty = actual == 0 ? 0 : (index % 4 == 0 ? 1 : 0),
            CreatedBy = "Seed"
        }).ToList();

        var unplanned = new DowntimeReason
        {
            Id = Guid.Parse("10000000-0000-4000-8000-000000000014"),
            Code = "EQ-FAULT",
            Name = "Equipment Fault",
            Category = "Maintenance",
            IsPlanned = false,
            CreatedBy = "Seed"
        };
        var planned = new DowntimeReason
        {
            Id = Guid.Parse("10000000-0000-4000-8000-000000000015"),
            Code = "CHANGEOVER",
            Name = "Planned Changeover",
            Category = "Planned",
            IsPlanned = true,
            CreatedBy = "Seed"
        };
        var downtimes = new[]
        {
            CreateDowntime("30000000-0000-4000-8000-000000000001", run, line, machine, shiftCalendar, unplanned, shiftStart.AddHours(2), 22, "Robot safety interlock"),
            CreateDowntime("30000000-0000-4000-8000-000000000002", run, line, machine, shiftCalendar, planned, shiftStart.AddHours(5.5), 28, "Scheduled fixture change"),
            CreateDowntime("30000000-0000-4000-8000-000000000003", run, line, machine, shiftCalendar, unplanned, shiftStart.AddHours(9), 20, "Welding tip replacement")
        };

        dbContext.AddRange(factory, plant, line, workCenter, machine, material, shift,
            shiftCalendar, order, run, oee, status, kpi, unplanned, planned);
        dbContext.HourlyProductions.AddRange(hourly);
        dbContext.DowntimeEvents.AddRange(downtimes);
        await dbContext.SaveChangesAsync(cancellationToken);
        await ApplyShopfloorScenarioAsync(dbContext, oeeCalculationService, cancellationToken);
    }

    private static async Task ApplyShopfloorScenarioAsync(
        AppDbContext dbContext,
        IOeeCalculationService oeeCalculationService,
        CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var material = await dbContext.Materials
            .FirstAsync(x => x.Id == Guid.Parse("10000000-0000-4000-8000-000000000006"), cancellationToken);
        var order = await dbContext.ProductionOrders
            .FirstAsync(x => x.Id == Guid.Parse("10000000-0000-4000-8000-000000000009"), cancellationToken);
        var run = await dbContext.ProductionRuns
            .FirstAsync(x => x.Id == Guid.Parse("10000000-0000-4000-8000-000000000010"), cancellationToken);
        var line = await dbContext.ProductionLines
            .FirstAsync(x => x.Id == LineId, cancellationToken);
        var oeeRecord = await dbContext.OeeRecords
            .Where(x => x.ProductionRunId == run.Id)
            .OrderByDescending(x => x.RecordTime)
            .FirstAsync(cancellationToken);
        var lineStatus = await dbContext.LineStatusSnapshots
            .Where(x => x.ProductionRunId == run.Id)
            .OrderByDescending(x => x.SnapshotTime)
            .FirstAsync(cancellationToken);
        var kpi = await dbContext.KpiSummaries
            .Where(x => x.ProductionRunId == run.Id)
            .OrderByDescending(x => x.SnapshotTime)
            .FirstAsync(cancellationToken);

        material.Code = "90134558";
        material.Name = "FWD K316 op60总成";
        material.Description = "FWD K316 op60总成";
        material.UpdatedAt = now;
        material.UpdatedBy = "ShopfloorScenarioSeed";

        order.Quantity = 42m;
        order.UpdatedAt = now;
        order.UpdatedBy = "ShopfloorScenarioSeed";

        run.TargetQty = 42m;
        run.TotalQty = 36m;
        run.GoodQty = 36m;
        run.ScrapQty = 0m;
        run.Status = "Running";
        run.UpdatedAt = now;
        run.UpdatedBy = "ShopfloorScenarioSeed";

        line.ShortName = "CMA Welding";
        line.ProcessType = "By PLC";
        line.LineType = "Welding / Assembly";
        line.Area = "Body Shop";
        line.LineGroup = "CMA";
        line.IntervalMode = "Hour";
        line.UpdatedAt = now;
        line.UpdatedBy = "ShopfloorScenarioSeed";

        var calculatedOee = oeeCalculationService.Calculate(
            new OeeCalculationInput(201, 139, 61, 42m, 36m, 36m, 0m));
        oeeRecord.RecordTime = now;
        oeeRecord.PlannedTimeMinutes = 201;
        oeeRecord.RunTimeMinutes = 139;
        oeeRecord.StopTimeMinutes = 61;
        oeeRecord.TargetQty = 42m;
        oeeRecord.TotalQty = 36m;
        oeeRecord.GoodQty = 36m;
        oeeRecord.ScrapQty = 0m;
        oeeRecord.Availability = calculatedOee.Availability;
        oeeRecord.Performance = calculatedOee.Performance;
        oeeRecord.Quality = calculatedOee.Quality;
        oeeRecord.Oee = calculatedOee.Oee;
        oeeRecord.UpdatedAt = now;
        oeeRecord.UpdatedBy = "ShopfloorScenarioSeed";

        lineStatus.SnapshotTime = now;
        lineStatus.Status = "Running";
        lineStatus.StatusDurationMinutes = 25;
        lineStatus.CycleTimeTargetSeconds = 200m;
        lineStatus.CycleTimeActualSeconds = 259.44m;
        lineStatus.ManPowerTarget = 8;
        lineStatus.ManPowerActual = 7;
        lineStatus.IssuesCount = 0;
        lineStatus.ExceptionsCount = 0;
        lineStatus.MaintenanceRequestCount = 118;
        lineStatus.UpdatedAt = now;
        lineStatus.UpdatedBy = "ShopfloorScenarioSeed";

        kpi.SnapshotTime = now;
        kpi.Productivity = 1.53m;
        kpi.Fttq = 1m;
        kpi.LastShiftQty = 174m;
        kpi.AvgLotSizeWeek = 624m;
        kpi.LastChangeoverMinutes = 294;
        kpi.AvgChangeoverMinutesWeek = 57;
        kpi.UpdatedAt = now;
        kpi.UpdatedBy = "ShopfloorScenarioSeed";

        var hourly = await dbContext.HourlyProductions
            .Where(x => x.ProductionRunId == run.Id)
            .OrderBy(x => x.PeriodStart)
            .ToListAsync(cancellationToken);
        var targetByHour = new decimal[] { 10m, 11m, 11m, 10m };
        var actualByHour = new decimal[] { 8m, 10m, 9m, 9m };
        for (var index = 0; index < hourly.Count; index++)
        {
            if (index >= targetByHour.Length)
            {
                dbContext.HourlyProductions.Remove(hourly[index]);
                continue;
            }

            hourly[index].TargetQty = targetByHour[index];
            hourly[index].ActualQty = actualByHour[index];
            hourly[index].GoodQty = actualByHour[index];
            hourly[index].ScrapQty = 0m;
            hourly[index].UpdatedAt = now;
            hourly[index].UpdatedBy = "ShopfloorScenarioSeed";
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static DowntimeEvent CreateDowntime(
        string id,
        ProductionRun run,
        ProductionLine line,
        Machine machine,
        ShiftCalendar shiftCalendar,
        DowntimeReason reason,
        DateTime start,
        int duration,
        string comment) => new()
        {
            Id = Guid.Parse(id),
            ProductionRunId = run.Id,
            ProductionLineId = line.Id,
            MachineId = machine.Id,
            ShiftCalendarId = shiftCalendar.Id,
            DowntimeReasonId = reason.Id,
            StartTime = start,
            EndTime = start.AddMinutes(duration),
            DurationMinutes = duration,
            IsPlanned = reason.IsPlanned,
            Comment = comment,
            CreatedBy = "Seed"
        };
}
