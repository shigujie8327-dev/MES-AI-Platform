using MES.Application.DTOs;
using MES.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MES.Api.Controllers;

[ApiController]
[Route("api/dashboard")]
public sealed class DashboardController(
    IDashboardService dashboardService,
    IDashboardCalculationService dashboardCalculationService) : ControllerBase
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

    [HttpPost("recalculate")]
    [ProducesResponseType<RecalculateDashboardResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RecalculateDashboardResponse>> Recalculate(
        [FromBody] RecalculateDashboardRequest request,
        CancellationToken cancellationToken)
    {
        if (request.ProductionRunId == Guid.Empty)
        {
            return BadRequest(new { message = "productionRunId is required." });
        }

        var result = await dashboardCalculationService.RecalculateAsync(
            request.ProductionRunId,
            cancellationToken);

        if (result is null)
        {
            return NotFound(new
            {
                message = $"Production run '{request.ProductionRunId}' was not found."
            });
        }

        return Ok(new RecalculateDashboardResponse(
            result.ProductionRunId,
            result.RecalculatedAt,
            result.Availability,
            result.Performance,
            result.Quality,
            result.Oee,
            "Dashboard calculations were updated successfully."));
    }
}
