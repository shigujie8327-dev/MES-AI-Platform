using MES.Application.Models.Calculations;
using MES.Application.Services;
using Xunit;

namespace MES.Application.Tests.Services;

public sealed class KpiStatusServiceTests
{
    private readonly KpiStatusService _service = new();

    [Theory]
    [InlineData("0.90", KpiHealthStatus.Good)]
    [InlineData("1.25", KpiHealthStatus.Good)]
    [InlineData("0.899", KpiHealthStatus.Warning)]
    [InlineData("0.75", KpiHealthStatus.Warning)]
    [InlineData("0.749", KpiHealthStatus.Critical)]
    [InlineData("0", KpiHealthStatus.Critical)]
    [InlineData("-0.001", KpiHealthStatus.Unknown)]
    public void Evaluate_ClassifiesRatioUsingDefaultThresholds(
        string value,
        KpiHealthStatus expected)
    {
        Assert.Equal(expected, _service.Evaluate(decimal.Parse(value)));
    }

    [Fact]
    public void Evaluate_ReturnsUnknownForNull()
    {
        Assert.Equal(KpiHealthStatus.Unknown, _service.Evaluate(null));
    }
}
