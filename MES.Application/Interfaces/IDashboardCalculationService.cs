using MES.Application.Models.Calculations;

namespace MES.Application.Interfaces;

public interface IDashboardCalculationService
{
    Task<DashboardCalculationResult?> RecalculateAsync(
        Guid productionRunId,
        CancellationToken cancellationToken = default);
}
