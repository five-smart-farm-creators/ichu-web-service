using FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Domain.Model.Aggregates;

namespace FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Domain.Model.ValueObjects;

/// <summary>
///     The possible-heat evaluation of one animal. It is a hypothesis for a professional to assess, never a diagnosis.
/// </summary>
public sealed record HeatIndicator(
    HeatIndicatorStatus Status,
    HeatDetectionCriterion Criterion,
    DateTimeOffset? EstimatedOnsetAt,
    HeatBaseline? Baseline,
    HeatRecentWindow? Recent,
    IReadOnlyList<TelemetryReading> SupportingReadings)
{
    public static HeatIndicator NotEligible(HeatDetectionCriterion criterion) =>
        new(HeatIndicatorStatus.NotEligible, criterion, null, null, null, []);
}
