using MES.Application.Interfaces;
using MES.Application.Models.Calculations;

namespace MES.Application.Services;

public sealed class KpiStatusService : IKpiStatusService
{
    public KpiHealthStatus Evaluate(decimal? value)
    {
        if (!value.HasValue || value.Value < 0m)
        {
            return KpiHealthStatus.Unknown;
        }

        if (value.Value >= 0.90m)
        {
            return KpiHealthStatus.Good;
        }

        return value.Value >= 0.75m
            ? KpiHealthStatus.Warning
            : KpiHealthStatus.Critical;
    }
}
