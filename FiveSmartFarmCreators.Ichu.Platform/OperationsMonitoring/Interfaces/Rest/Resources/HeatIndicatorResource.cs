using FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Domain.Model.ValueObjects;

namespace FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Interfaces.Rest.Resources;

public sealed record HeatIndicatorResource(
    HeatIndicatorStatus Status,
    DateTimeOffset? EstimatedOnsetAt,
    HeatDetectionCriterionResource Criterion,
    HeatBaselineResource? Baseline,
    HeatRecentWindowResource? Recent,
    IReadOnlyList<HeatSupportingReadingResource> SupportingReadings);
