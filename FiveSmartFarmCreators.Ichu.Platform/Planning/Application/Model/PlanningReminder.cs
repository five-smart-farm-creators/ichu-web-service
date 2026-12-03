using FiveSmartFarmCreators.Ichu.Platform.Planning.Domain.Model.ValueObjects;

namespace FiveSmartFarmCreators.Ichu.Platform.Planning.Application.Model;

/// <summary>
/// A planned activity that is due for a reminder, with the number of animals that still lack its application.
/// </summary>
public sealed record PlanningReminder(
    PlannedActivityId ActivityId,
    string Title,
    PlanningCampaignId? CampaignId,
    CampaignKind? CampaignKind,
    DateTimeOffset ScheduledAt,
    int PendingCattleCount);
