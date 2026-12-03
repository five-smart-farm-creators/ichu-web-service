using FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Domain.Model.ValueObjects;
using FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Interfaces.Rest.Resources;

namespace FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Interfaces.Rest.Transform;

/// <summary>
///     Projects the possible-heat evaluation to the REST contract. Baseline and recent values are omitted when the evaluation did not reach them.
/// </summary>
public static class HeatIndicatorResourceFromEntityAssembler
{
    public static HeatIndicatorResource ToResourceFromEntity(HeatIndicator indicator) =>
        new(
            indicator.Status,
            indicator.EstimatedOnsetAt,
            new HeatDetectionCriterionResource(
                indicator.Criterion.ActivitySigma,
                indicator.Criterion.TemperatureRiseC,
                indicator.Criterion.MinReadingsPerDay),
            indicator.Baseline is { } baseline
                ? new HeatBaselineResource(baseline.ActivityMean, baseline.ActivityStdDev, baseline.TemperatureMean, baseline.Days)
                : null,
            indicator.Recent is { } recent
                ? new HeatRecentWindowResource(recent.ActivityMean, recent.TemperatureMean, recent.ReadingCount)
                : null,
            indicator.SupportingReadings
                .Select(reading => new HeatSupportingReadingResource(
                    reading.RecordedAt,
                    reading.ActivityIndex.Value!.Value,
                    reading.BodyTemperature.Value!.Value))
                .ToList());
}
