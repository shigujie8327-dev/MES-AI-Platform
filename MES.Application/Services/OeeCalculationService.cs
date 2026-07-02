using MES.Application.Interfaces;

namespace MES.Application.Services;

public sealed class OeeCalculationService : IOeeCalculationService
{
    public OeeCalculationResult Calculate(
        int plannedTimeMinutes,
        int runTimeMinutes,
        decimal targetQty,
        decimal totalQty,
        decimal goodQty)
    {
        var availability = plannedTimeMinutes > 0
            ? (decimal)runTimeMinutes / plannedTimeMinutes
            : 0m;
        var performance = targetQty > 0 ? totalQty / targetQty : 0m;
        var quality = totalQty > 0 ? goodQty / totalQty : 0m;

        return new(
            decimal.Round(availability, 3),
            decimal.Round(performance, 3),
            decimal.Round(quality, 3),
            decimal.Round(availability * performance * quality, 3));
    }
}
