using MES.Application.Interfaces;
using MES.Application.Models.Calculations;

namespace MES.Application.Services;

public sealed class KpiCalculationService : IKpiCalculationService
{
    private const int DecimalPlaces = 3;

    public KpiCalculationResult Calculate(KpiCalculationInput input)
    {
        var productivity = input.TargetQty > 0 ? input.TotalQty / input.TargetQty : 0m;
        var fttq = input.TotalQty > 0 ? input.GoodQty / input.TotalQty : 0m;

        return new KpiCalculationResult(
            decimal.Round(productivity, DecimalPlaces, MidpointRounding.AwayFromZero),
            decimal.Round(fttq, DecimalPlaces, MidpointRounding.AwayFromZero),
            decimal.Round(input.LastShiftQty, DecimalPlaces, MidpointRounding.AwayFromZero),
            decimal.Round(input.AvgLotSizeWeek, DecimalPlaces, MidpointRounding.AwayFromZero),
            Math.Max(0, input.LastChangeoverMinutes),
            Math.Max(0, input.AvgChangeoverMinutesWeek));
    }
}
