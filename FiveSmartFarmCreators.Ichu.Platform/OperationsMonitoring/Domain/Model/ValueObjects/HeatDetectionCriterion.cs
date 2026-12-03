using FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Domain.Model.Errors;
using FiveSmartFarmCreators.Ichu.Platform.Shared.Application.Model;

namespace FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Domain.Model.ValueObjects;

/// <summary>
///     The thresholds of the possible-heat indicator. They are validated once, when they are created, so the calculator never meets an invalid threshold.
/// </summary>
public sealed record HeatDetectionCriterion
{
    private HeatDetectionCriterion(double activitySigma, double temperatureRiseC, int minReadingsPerDay)
    {
        ActivitySigma = activitySigma;
        TemperatureRiseC = temperatureRiseC;
        MinReadingsPerDay = minReadingsPerDay;
    }

    /// <summary>How many baseline standard deviations the recent activity mean must exceed the baseline mean by.</summary>
    public double ActivitySigma { get; }

    /// <summary>How many degrees Celsius the recent temperature mean must exceed the baseline mean by.</summary>
    public double TemperatureRiseC { get; }

    /// <summary>The valid readings each baseline day needs before the baseline is trusted.</summary>
    public int MinReadingsPerDay { get; }

    public static Result<HeatDetectionCriterion> Create(double activitySigma, double temperatureRiseC, int minReadingsPerDay)
    {
        if (!double.IsFinite(activitySigma) || activitySigma <= 0
            || !double.IsFinite(temperatureRiseC) || temperatureRiseC < 0
            || minReadingsPerDay < 1)
        {
            return Result<HeatDetectionCriterion>.Failure(OperationsMonitoringErrors.HeatDetectionCriterionInvalid);
        }

        return Result<HeatDetectionCriterion>.Success(new HeatDetectionCriterion(activitySigma, temperatureRiseC, minReadingsPerDay));
    }
}
