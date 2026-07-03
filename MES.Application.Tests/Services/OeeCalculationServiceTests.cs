using MES.Application.Models.Calculations;
using MES.Application.Services;
using Xunit;

namespace MES.Application.Tests.Services;

public sealed class OeeCalculationServiceTests
{
    private readonly OeeCalculationService _service = new(new KpiStatusService());

    [Fact]
    public void Calculate_ReturnsExpectedValues_ForDashboardDemoScenario()
    {
        var input = new OeeCalculationInput(
            PlannedTimeMinutes: 720,
            RunTimeMinutes: 650,
            StopTimeMinutes: 70,
            TargetQty: 720m,
            TotalQty: 690m,
            GoodQty: 680m,
            ScrapQty: 10m);

        var result = _service.Calculate(input);

        Assert.Equal(0.903m, result.Availability);
        Assert.Equal(0.958m, result.Performance);
        Assert.Equal(0.986m, result.Quality);
        Assert.Equal(0.853m, result.Oee);
        Assert.Equal(KpiHealthStatus.Warning, result.OeeStatus);
        Assert.Equal(KpiHealthStatus.Good, result.AvailabilityStatus);
        Assert.Equal(KpiHealthStatus.Good, result.PerformanceStatus);
        Assert.Equal(KpiHealthStatus.Good, result.QualityStatus);
    }

    [Fact]
    public void Calculate_ReturnsExpectedValues_ForRealShopfloorScenario()
    {
        var input = new OeeCalculationInput(
            PlannedTimeMinutes: 201,
            RunTimeMinutes: 139,
            StopTimeMinutes: 61,
            TargetQty: 42m,
            TotalQty: 36m,
            GoodQty: 36m,
            ScrapQty: 0m);

        var result = _service.Calculate(input);

        Assert.Equal(0.692m, result.Availability);
        Assert.Equal(0.857m, result.Performance);
        Assert.Equal(1.000m, result.Quality);
        Assert.Equal(0.593m, result.Oee);
        Assert.Equal(KpiHealthStatus.Critical, result.OeeStatus);
        Assert.Equal(KpiHealthStatus.Critical, result.AvailabilityStatus);
        Assert.Equal(KpiHealthStatus.Warning, result.PerformanceStatus);
        Assert.Equal(KpiHealthStatus.Good, result.QualityStatus);
    }
}
