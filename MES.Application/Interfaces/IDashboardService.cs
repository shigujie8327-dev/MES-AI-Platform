using MES.Application.DTOs;

namespace MES.Application.Interfaces;

public interface IDashboardService
{
    Task<DashboardFiltersDto> GetFiltersAsync(
        CancellationToken cancellationToken = default);

    Task<LineOverviewDto?> GetLineOverviewAsync(
        Guid? lineId = null,
        Guid? shiftCalendarId = null,
        CancellationToken cancellationToken = default);
}
