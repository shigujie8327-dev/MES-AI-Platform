using MES.Application.DTOs;
using MES.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MES.Api.Controllers;

[ApiController]
[Route("api/dashboard")]
public sealed class DashboardController(IDashboardService dashboardService) : ControllerBase
{
    [HttpGet("filters")]
    [ProducesResponseType<DashboardFiltersDto>(StatusCodes.Status200OK)]
    public async Task<ActionResult<DashboardFiltersDto>> GetFilters(
        CancellationToken cancellationToken) =>
        Ok(await dashboardService.GetFiltersAsync(cancellationToken));

    [HttpGet("line-overview")]
    [ProducesResponseType<LineOverviewDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LineOverviewDto>> GetLineOverview(
        [FromQuery] Guid? lineId,
        [FromQuery] Guid? shiftCalendarId,
        CancellationToken cancellationToken)
    {
        if (lineId.HasValue != shiftCalendarId.HasValue)
        {
            return BadRequest(new
            {
                message = "lineId and shiftCalendarId must be provided together."
            });
        }

        var overview = await dashboardService.GetLineOverviewAsync(
            lineId,
            shiftCalendarId,
            cancellationToken);

        return overview is null
            ? NotFound(new { message = "No production run was found for the selected line and shift." })
            : Ok(overview);
    }
}
