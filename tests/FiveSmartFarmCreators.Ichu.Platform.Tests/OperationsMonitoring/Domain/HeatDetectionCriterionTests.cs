using FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Domain.Model.Errors;
using FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Domain.Model.ValueObjects;

namespace FiveSmartFarmCreators.Ichu.Platform.Tests.OperationsMonitoring.Domain;

public class HeatDetectionCriterionTests
{
    [Fact]
    public void Create_WithTheDefaultThresholds_KeepsThem()
    {
        var result = HeatDetectionCriterion.Create(2.0, 0.3, 1);

        Assert.True(result.IsSuccess);
        Assert.Equal(2.0, result.Value!.ActivitySigma);
        Assert.Equal(0.3, result.Value.TemperatureRiseC);
        Assert.Equal(1, result.Value.MinReadingsPerDay);
    }

    [Theory]
    [InlineData(0, 0.3, 1)]
    [InlineData(-1, 0.3, 1)]
    [InlineData(double.NaN, 0.3, 1)]
    [InlineData(2, -0.1, 1)]
    [InlineData(2, double.PositiveInfinity, 1)]
    [InlineData(2, 0.3, 0)]
    public void Create_WithAThresholdOutOfRange_IsRejected(double activitySigma, double temperatureRiseC, int minReadingsPerDay)
    {
        var result = HeatDetectionCriterion.Create(activitySigma, temperatureRiseC, minReadingsPerDay);

        Assert.True(result.IsFailure);
        Assert.Equal(OperationsMonitoringErrors.HeatDetectionCriterionInvalid.Code, result.DomainError.Code);
    }
}
