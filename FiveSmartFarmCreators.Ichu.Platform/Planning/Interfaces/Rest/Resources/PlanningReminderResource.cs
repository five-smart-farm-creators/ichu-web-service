using FiveSmartFarmCreators.Ichu.Platform.Planning.Domain.Model.ValueObjects;

namespace FiveSmartFarmCreators.Ichu.Platform.Planning.Interfaces.Rest.Resources;

public sealed record PlanningReminderResource(
    Guid ActivityId,
    string Title,
    Guid? CampaignId,
    CampaignKind? CampaignKind,
    DateTimeOffset ScheduledAt,
    int PendingCattleCount);
