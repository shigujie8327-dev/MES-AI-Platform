using MES.Application.Interfaces;
using MES.Application.Models.Calculations;

namespace MES.Application.Services;

public sealed class OeeCalculationService(IKpiStatusService kpiStatusService) : IOeeCalculationService
{
    private const int DecimalPlaces = 3;

    public OeeCalculationResult Calculate(OeeCalculationInput input)
    {
        var availability = input.PlannedTimeMinutes > 0
            ? (decimal)input.RunTimeMinutes / input.PlannedTimeMinutes
            : 0m;
        var performance = input.TargetQty > 0 ? input.TotalQty / input.TargetQty : 0m;
        var quality = input.TotalQty > 0 ? input.GoodQty / input.TotalQty : 0m;

        var roundedAvailability = Round(availability);
        var roundedPerformance = Round(performance);
        var roundedQuality = Round(quality);
        var roundedOee = Round(availability * performance * quality);

        return new(
            roundedAvailability,
            roundedPerformance,
            roundedQuality,
            roundedOee,
            kpiStatusService.Evaluate(roundedOee),
            kpiStatusService.Evaluate(roundedAvailability),
            kpiStatusService.Evaluate(roundedPerformance),
            kpiStatusService.Evaluate(roundedQuality));
    }

    private static decimal Round(decimal value) =>
        decimal.Round(value, DecimalPlaces, MidpointRounding.AwayFromZero);
}
