using MES.Application.Interfaces;
using MES.Application.Models.Calculations;
using MES.Domain.Alarm;
using MES.Domain.Downtime;
using MES.Domain.Maintenance;
using MES.Domain.MasterData;
using MES.Domain.OEE;
using MES.Domain.Organization;
using MES.Domain.Production;
using MES.Domain.Quality;
using Microsoft.EntityFrameworkCore;

namespace MES.Infrastructure.Seeding;

public static class DemoDashboardDataSeeder
{
    public static readonly Guid LineId = Guid.Parse("07060189-0000-4000-8000-000000000001");
    public static readonly Guid ShiftCalendarId = Guid.Parse("07060189-0000-4000-8000-000000000002");

    private static readonly Guid FactoryId = Guid.Parse("10000000-0000-4000-8000-000000000001");
    private static readonly Guid PlantId = Guid.Parse("10000000-0000-4000-8000-000000000002");
    private static readonly Guid WorkCenterId = Guid.Parse("10000000-0000-4000-8000-000000000004");
    private static readonly Guid MachineId = Guid.Parse("10000000-0000-4000-8000-000000000005");
    private static readonly Guid MaterialId = Guid.Parse("10000000-0000-4000-8000-000000000006");
    private static readonly Guid ShiftId = Guid.Parse("10000000-0000-4000-8000-000000000007");
    private static readonly Guid ProductionOrderId = Guid.Parse("10000000-0000-4000-8000-000000000009");
    private static readonly Guid ProductionRunId = Guid.Parse("10000000-0000-4000-8000-000000000010");
    private static readonly Guid OeeRecordId = Guid.Parse("10000000-0000-4000-8000-000000000011");
    private static readonly Guid LineStatusSnapshotId = Guid.Parse("10000000-0000-4000-8000-000000000012");
    private static readonly Guid KpiSummaryId = Guid.Parse("10000000-0000-4000-8000-000000000013");
    private static readonly Guid UnplannedDowntimeReasonId = Guid.Parse("10000000-0000-4000-8000-000000000014");
    private static readonly Guid PlannedDowntimeReasonId = Guid.Parse("10000000-0000-4000-8000-000000000015");
    private static readonly Guid DefectReasonId = Guid.Parse("10000000-0000-4000-8000-000000000016");
    private static readonly Guid AlarmDefinitionId = Guid.Parse("10000000-0000-4000-8000-000000000017");
    private static readonly Guid QualityInspectionId = Guid.Parse("10000000-0000-4000-8000-000000000018");
    private static readonly Guid DefectRecordId = Guid.Parse("10000000-0000-4000-8000-000000000019");
    private static readonly Guid AlarmEventId = Guid.Parse("10000000-0000-4000-8000-000000000020");
    private static readonly Guid MaintenanceRequestId = Guid.Parse("10000000-0000-4000-8000-000000000021");
    private static readonly Guid MaintenanceWorkOrderId = Guid.Parse("10000000-0000-4000-8000-000000000022");

    public static async Task SeedAsync(
        AppDbContext dbContext,
        IOeeCalculationService oeeCalculationService,
        CancellationToken cancellationToken = default)
    {
        await ResetExistingDashboardDemoDataAsync(dbContext, cancellationToken);

        var now = DateTime.UtcNow;
        var workDate = DateOnly.FromDateTime(now);
        var shiftStart = DateTime.SpecifyKind(workDate.ToDateTime(new TimeOnly(8, 0)), DateTimeKind.Utc);
        var shiftEnd = DateTime.SpecifyKind(workDate.ToDateTime(new TimeOnly(20, 0)), DateTimeKind.Utc);

        var factory = await dbContext.Factories.FindAsync([FactoryId], cancellationToken);
        if (factory is null)
        {
            factory = new Factory
            {
                Id = FactoryId,
                Code = "DEMO",
                CreatedBy = "Seed"
            };
            dbContext.Factories.Add(factory);
        }

        factory.Name = "Demo Smart Factory";
        factory.Location = "Wuhan";

        var plant = await dbContext.Plants.FindAsync([PlantId], cancellationToken);
        if (plant is null)
        {
            plant = new Plant
            {
                Id = PlantId,
                FactoryId = factory.Id,
                Code = "WH-BAT",
                CreatedBy = "Seed"
            };
            dbContext.Plants.Add(plant);
        }

        plant.Name = "Wuhan Battery Plant";
        plant.Location = "Wuhan";
        plant.TimeZone = "Asia/Shanghai";

        var line = new ProductionLine
        {
            Id = LineId,
            PlantId = plant.Id,
            Code = "BAT-PACK-02",
            ShortName = "Battery Pack 02",
            Name = "EV Battery Pack Assembly Line 02",
            Description = "Battery pack final assembly and EOL test demo line",
            ProcessType = "By PLC",
            LineType = "Assembly / Test",
            Area = "Battery Pack",
            LineGroup = "EV Platform",
            IntervalMode = "Hour",
            CurrentStatus = "Running",
            CreatedBy = "Seed"
        };
        var workCenter = new WorkCenter
        {
            Id = WorkCenterId,
            ProductionLineId = line.Id,
            Code = "WC-BAT-EOL-02",
            Name = "Battery Pack EOL Work Center",
            Description = "End-of-line torque, leak and electrical test",
            CreatedBy = "Seed"
        };
        var machine = new Machine
        {
            Id = MachineId,
            ProductionLineId = line.Id,
            WorkCenterId = workCenter.Id,
            Code = "EOL-TEST-02",
            Name = "Battery Pack EOL Tester 02",
            Model = "BPK-EOL-500",
            SerialNumber = "WH-BAT-2026-002",
            Status = "Running",
            CreatedBy = "Seed"
        };
        var material = new Material
        {
            Id = MaterialId,
            Code = "BAT-PACK-240KWH",
            Name = "EV Battery Pack 240kWh",
            Description = "EV battery pack 240kWh final assembly",
            Uom = "PC",
            MaterialType = "Finished Good",
            CreatedBy = "Seed"
        };
        var shift = new Shift
        {
            Id = ShiftId,
            PlantId = plant.Id,
            Code = "DAY-12H",
            Name = "Day Shift 08:00-20:00",
            StartTime = new TimeOnly(8, 0),
            EndTime = new TimeOnly(20, 0),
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
            Id = ProductionOrderId,
            OrderNo = $"PO-BAT-{workDate:yyyyMMdd}-002",
            MaterialId = material.Id,
            Quantity = 960,
            Uom = "PC",
            Status = "Running",
            PlannedStartTime = shiftStart,
            PlannedEndTime = shiftEnd,
            CreatedBy = "Seed"
        };
        var run = new ProductionRun
        {
            Id = ProductionRunId,
            RunNo = $"RUN-BAT-{workDate:yyyyMMdd}-002",
            ProductionOrderId = order.Id,
            ProductionLineId = line.Id,
            MachineId = machine.Id,
            ShiftCalendarId = shiftCalendar.Id,
            ProductionVersion = "BPK-02",
            StartTime = shiftStart,
            TargetQty = 960,
            TotalQty = 902,
            GoodQty = 884,
            ScrapQty = 18,
            Status = "Running",
            CreatedBy = "Seed"
        };

        var calculatedOee = oeeCalculationService.Calculate(
            new OeeCalculationInput(480, 418, 62, 960, 902, 884, 18));
        var oee = new OeeRecord
        {
            Id = OeeRecordId,
            ProductionRunId = run.Id,
            ProductionLineId = line.Id,
            MachineId = machine.Id,
            ShiftCalendarId = shiftCalendar.Id,
            RecordTime = now,
            PlannedTimeMinutes = 480,
            RunTimeMinutes = 418,
            StopTimeMinutes = 62,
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
            Id = LineStatusSnapshotId,
            ProductionLineId = line.Id,
            ProductionRunId = run.Id,
            ShiftCalendarId = shiftCalendar.Id,
            SnapshotTime = now,
            Status = "Running",
            StatusDurationMinutes = 47,
            CycleTimeTargetSeconds = 30,
            CycleTimeActualSeconds = 31.9m,
            ManPowerTarget = 10,
            ManPowerActual = 9,
            IssuesCount = 1,
            ExceptionsCount = 0,
            MaintenanceRequestCount = 0,
            CreatedBy = "Seed"
        };
        var kpi = new KpiSummary
        {
            Id = KpiSummaryId,
            ProductionLineId = line.Id,
            ProductionRunId = run.Id,
            ShiftCalendarId = shiftCalendar.Id,
            SnapshotTime = now,
            Productivity = calculatedOee.Performance,
            Fttq = calculatedOee.Quality,
            LastShiftQty = 856,
            AvgLotSizeWeek = 918,
            LastChangeoverMinutes = 42,
            AvgChangeoverMinutesWeek = 38,
            CreatedBy = "Seed"
        };

        var actualByHour = new decimal[] { 110, 118, 114, 106, 120, 112, 115, 107 };
        var scrapByHour = new decimal[] { 2, 3, 1, 4, 2, 2, 1, 3 };
        var hourly = actualByHour.Select((actual, index) => new HourlyProduction
        {
            Id = Guid.Parse($"20000000-0000-4000-8000-{index + 1:000000000000}"),
            ProductionRunId = run.Id,
            ProductionLineId = line.Id,
            MachineId = machine.Id,
            PeriodStart = shiftStart.AddHours(index),
            PeriodEnd = shiftStart.AddHours(index + 1),
            TargetQty = 120,
            ActualQty = actual,
            GoodQty = actual - scrapByHour[index],
            ScrapQty = scrapByHour[index],
            CreatedBy = "Seed"
        }).ToList();

        var unplanned = new DowntimeReason
        {
            Id = UnplannedDowntimeReasonId,
            Code = "BAT-EOL-FAULT",
            Name = "EOL Tester Fault",
            Category = "Equipment",
            IsPlanned = false,
            CreatedBy = "Seed"
        };
        var planned = new DowntimeReason
        {
            Id = PlannedDowntimeReasonId,
            Code = "PACK-MODEL-CHANGE",
            Name = "Battery Pack Model Change",
            Category = "Planned",
            IsPlanned = true,
            CreatedBy = "Seed"
        };
        var downtimes = new[]
        {
            CreateDowntime("30000000-0000-4000-8000-000000000001", run, line, machine, shiftCalendar, unplanned, shiftStart.AddHours(1.75), 15, "Leak test fixture sensor cleaning"),
            CreateDowntime("30000000-0000-4000-8000-000000000002", run, line, machine, shiftCalendar, planned, shiftStart.AddHours(4.25), 27, "Planned pallet and recipe change"),
            CreateDowntime("30000000-0000-4000-8000-000000000003", run, line, machine, shiftCalendar, unplanned, shiftStart.AddHours(6.5), 20, "Torque tool communication retry")
        };
        var defectReason = new DefectReason
        {
            Id = DefectReasonId,
            Code = "LEAK-SEAL-NG",
            Name = "Leak seal abnormal",
            Category = "Functional",
            Description = "Battery pack leak-test seal does not meet inspection limit.",
        };
        var alarmDefinition = new AlarmDefinition
        {
            Id = AlarmDefinitionId,
            Code = "EOL-LEAK-LOW-PRESSURE",
            Name = "EOL leak-test pressure low",
            AlarmLevel = "Warning",
            Category = "Equipment",
            Description = "Leak-test station pressure dropped below the configured threshold.",
            PossibleCause = "Fixture seal wear, air-line leakage, or pressure regulator drift.",
            RecommendedAction = "Check seal ring, confirm air pressure and rerun leak-test calibration.",
        };
        var qualityInspection = new QualityInspection
        {
            Id = QualityInspectionId,
            ProductionRunId = run.Id,
            MaterialId = material.Id,
            InspectionTime = shiftStart.AddHours(3.5),
            Result = "Fail",
            QtyInspected = 120,
            QtyDefective = 2,
            Comment = "Two packs failed first-pass leak test and were sent to rework.",
        };
        var defectRecord = new DefectRecord
        {
            Id = DefectRecordId,
            QualityInspectionId = qualityInspection.Id,
            DefectReasonId = defectReason.Id,
            DefectCode = "DF-BAT-LEAK-001",
            DefectType = "Functional",
            Quantity = 2,
            Severity = "Medium",
            Comment = "Leak value exceeded station threshold during EOL inspection.",
        };
        var alarmEvent = new AlarmEvent
        {
            Id = AlarmEventId,
            AlarmDefinitionId = alarmDefinition.Id,
            MachineId = machine.Id,
            ProductionRunId = run.Id,
            AlarmTime = shiftStart.AddHours(3.42),
            ClearedTime = shiftStart.AddHours(3.55),
            AlarmCode = alarmDefinition.Code,
            AlarmLevel = alarmDefinition.AlarmLevel,
            Message = "Leak-test pressure dropped below threshold during pack verification.",
            IsAcknowledged = true,
            AcknowledgedTime = shiftStart.AddHours(3.45),
        };
        var maintenanceRequest = new MaintenanceRequest
        {
            Id = MaintenanceRequestId,
            MachineId = machine.Id,
            ProductionRunId = run.Id,
            RequestTime = shiftStart.AddHours(3.6),
            RequestType = "Corrective",
            Priority = "Medium",
            Status = "InProgress",
            Description = "Inspect EOL leak-test fixture seal after repeated low-pressure warning.",
        };
        var maintenanceWorkOrder = new MaintenanceWorkOrder
        {
            Id = MaintenanceWorkOrderId,
            MaintenanceRequestId = maintenanceRequest.Id,
            WorkOrderNo = $"MWO-BAT-{workDate:yyyyMMdd}-001",
            Status = "Open",
            PlannedStartTime = shiftStart.AddHours(4),
            PlannedEndTime = shiftStart.AddHours(5),
            Resolution = "Pending seal inspection and pressure calibration.",
        };

        dbContext.AddRange(line, workCenter, machine, material, shift,
            shiftCalendar, order, run, oee, status, kpi, unplanned, planned);
        dbContext.HourlyProductions.AddRange(hourly);
        dbContext.DowntimeEvents.AddRange(downtimes);
        dbContext.AddRange(defectReason, alarmDefinition, qualityInspection, defectRecord,
            alarmEvent, maintenanceRequest, maintenanceWorkOrder);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static async Task ResetExistingDashboardDemoDataAsync(
        AppDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var runIds = new[] { ProductionRunId };
        var productionLineIds = new[] { LineId };
        var machineIds = new[] { MachineId };
        var shiftCalendarIds = new[] { ShiftCalendarId };
        var downtimeReasonIds = new[] { UnplannedDowntimeReasonId, PlannedDowntimeReasonId };

        var qualityInspectionIds = await dbContext.QualityInspections
            .Where(x => runIds.Contains(x.ProductionRunId))
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);
        var maintenanceRequestIds = await dbContext.MaintenanceRequests
            .Where(x => x.ProductionRunId.HasValue && runIds.Contains(x.ProductionRunId.Value))
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);

        dbContext.DefectRecords.RemoveRange(await dbContext.DefectRecords
            .Where(x => qualityInspectionIds.Contains(x.QualityInspectionId))
            .ToListAsync(cancellationToken));
        dbContext.QualityInspections.RemoveRange(await dbContext.QualityInspections
            .Where(x => qualityInspectionIds.Contains(x.Id))
            .ToListAsync(cancellationToken));
        dbContext.MaintenanceWorkOrders.RemoveRange(await dbContext.MaintenanceWorkOrders
            .Where(x => maintenanceRequestIds.Contains(x.MaintenanceRequestId))
            .ToListAsync(cancellationToken));
        dbContext.MaintenanceRequests.RemoveRange(await dbContext.MaintenanceRequests
            .Where(x => maintenanceRequestIds.Contains(x.Id))
            .ToListAsync(cancellationToken));
        dbContext.AlarmEvents.RemoveRange(await dbContext.AlarmEvents
            .Where(x => (x.ProductionRunId.HasValue && runIds.Contains(x.ProductionRunId.Value))
                || machineIds.Contains(x.MachineId))
            .ToListAsync(cancellationToken));
        dbContext.DefectReasons.RemoveRange(await dbContext.DefectReasons
            .Where(x => x.Id == DefectReasonId || x.Code == "LEAK-SEAL-NG")
            .ToListAsync(cancellationToken));
        dbContext.AlarmDefinitions.RemoveRange(await dbContext.AlarmDefinitions
            .Where(x => x.Id == AlarmDefinitionId || x.Code == "EOL-LEAK-LOW-PRESSURE")
            .ToListAsync(cancellationToken));
        dbContext.DowntimeEvents.RemoveRange(await dbContext.DowntimeEvents
            .Where(x => runIds.Contains(x.ProductionRunId))
            .ToListAsync(cancellationToken));
        dbContext.HourlyProductions.RemoveRange(await dbContext.HourlyProductions
            .Where(x => runIds.Contains(x.ProductionRunId))
            .ToListAsync(cancellationToken));
        dbContext.OeeRecords.RemoveRange(await dbContext.OeeRecords
            .Where(x => runIds.Contains(x.ProductionRunId))
            .ToListAsync(cancellationToken));
        dbContext.KpiSummaries.RemoveRange(await dbContext.KpiSummaries
            .Where(x => x.ProductionRunId.HasValue && runIds.Contains(x.ProductionRunId.Value))
            .ToListAsync(cancellationToken));
        dbContext.LineStatusSnapshots.RemoveRange(await dbContext.LineStatusSnapshots
            .Where(x => x.ProductionRunId.HasValue && runIds.Contains(x.ProductionRunId.Value))
            .ToListAsync(cancellationToken));

        await dbContext.SaveChangesAsync(cancellationToken);

        dbContext.ProductionRuns.RemoveRange(await dbContext.ProductionRuns
            .Where(x => runIds.Contains(x.Id))
            .ToListAsync(cancellationToken));
        await dbContext.SaveChangesAsync(cancellationToken);

        dbContext.ProductionOrders.RemoveRange(await dbContext.ProductionOrders
            .Where(x => x.Id == ProductionOrderId)
            .ToListAsync(cancellationToken));
        await dbContext.SaveChangesAsync(cancellationToken);

        dbContext.Machines.RemoveRange(await dbContext.Machines
            .Where(x => machineIds.Contains(x.Id))
            .ToListAsync(cancellationToken));
        await dbContext.SaveChangesAsync(cancellationToken);

        dbContext.WorkCenters.RemoveRange(await dbContext.WorkCenters
            .Where(x => x.Id == WorkCenterId)
            .ToListAsync(cancellationToken));
        await dbContext.SaveChangesAsync(cancellationToken);

        dbContext.ShiftCalendars.RemoveRange(await dbContext.ShiftCalendars
            .Where(x => shiftCalendarIds.Contains(x.Id))
            .ToListAsync(cancellationToken));
        await dbContext.SaveChangesAsync(cancellationToken);

        dbContext.Shifts.RemoveRange(await dbContext.Shifts
            .Where(x => x.Id == ShiftId)
            .ToListAsync(cancellationToken));
        await dbContext.SaveChangesAsync(cancellationToken);

        dbContext.ProductionLines.RemoveRange(await dbContext.ProductionLines
            .Where(x => productionLineIds.Contains(x.Id))
            .ToListAsync(cancellationToken));
        await dbContext.SaveChangesAsync(cancellationToken);

        dbContext.DowntimeReasons.RemoveRange(await dbContext.DowntimeReasons
            .Where(x => downtimeReasonIds.Contains(x.Id)
                || x.Code == "EQ-FAULT"
                || x.Code == "CHANGEOVER"
                || x.Code == "BAT-EOL-FAULT"
                || x.Code == "PACK-MODEL-CHANGE")
            .ToListAsync(cancellationToken));
        await dbContext.SaveChangesAsync(cancellationToken);

        dbContext.Materials.RemoveRange(await dbContext.Materials
            .Where(x => x.Id == MaterialId)
            .ToListAsync(cancellationToken));
        await dbContext.SaveChangesAsync(cancellationToken);

        // Keep the demo Factory and Plant because users may create additional master-data records under them.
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
