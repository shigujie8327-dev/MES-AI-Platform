namespace MES.Application.Interfaces;

public interface IOeeCalculationService
{
    OeeCalculationResult Calculate(
        int plannedTimeMinutes,
        int runTimeMinutes,
        decimal targetQty,
        decimal totalQty,
        decimal goodQty);
}

public sealed record OeeCalculationResult(
    decimal Availability,
    decimal Performance,
    decimal Quality,
    decimal Oee);
