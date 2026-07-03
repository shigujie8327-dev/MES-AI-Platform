using MES.Application.Models.Calculations;

namespace MES.Application.Interfaces;

public interface IKpiStatusService
{
    KpiHealthStatus Evaluate(decimal? value);
}
