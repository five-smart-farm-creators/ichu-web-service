using FiveSmartFarmCreators.Ichu.Platform.Planning.Domain.Model.ValueObjects;

namespace FiveSmartFarmCreators.Ichu.Platform.Planning.Domain.Services;

/// <summary>
/// Decides whether a planned activity needs a reminder: it is scheduled from now until the lead time ends and some animals still lack its application.
/// </summary>
public sealed class PlanningReminderPolicy
{
    public bool IsDue(DateTimeOffset scheduledAt, int pendingCattleCount, DateTimeOffset now, ReminderLeadTime leadTime) =>
        pendingCattleCount > 0 && scheduledAt >= now && scheduledAt <= now.AddDays(leadTime.Days);
}
