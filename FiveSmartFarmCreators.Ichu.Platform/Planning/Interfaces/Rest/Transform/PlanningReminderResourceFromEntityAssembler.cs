using FiveSmartFarmCreators.Ichu.Platform.Planning.Application.Model;
using FiveSmartFarmCreators.Ichu.Platform.Planning.Interfaces.Rest.Resources;

namespace FiveSmartFarmCreators.Ichu.Platform.Planning.Interfaces.Rest.Transform;

/// <summary>
///     Projects a planning reminder to the REST contract.
/// </summary>
public static class PlanningReminderResourceFromEntityAssembler
{
    public static PlanningReminderResource ToResourceFromEntity(PlanningReminder reminder) =>
        new(
            reminder.ActivityId.Value,
            reminder.Title,
            reminder.CampaignId?.Value,
            reminder.CampaignKind,
            reminder.ScheduledAt,
            reminder.PendingCattleCount);
}
