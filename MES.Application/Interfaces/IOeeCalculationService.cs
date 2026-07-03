using MES.Application.Models.Calculations;

namespace MES.Application.Interfaces;

public interface IOeeCalculationService
{
    OeeCalculationResult Calculate(OeeCalculationInput input);
}
