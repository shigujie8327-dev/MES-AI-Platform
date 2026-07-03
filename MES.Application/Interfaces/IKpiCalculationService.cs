using MES.Application.Models.Calculations;

namespace MES.Application.Interfaces;

public interface IKpiCalculationService
{
    KpiCalculationResult Calculate(KpiCalculationInput input);
}
