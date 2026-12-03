using FiveSmartFarmCreators.Ichu.Platform.Planning.Application.Internal.OutboundServices;
using FiveSmartFarmCreators.Ichu.Platform.Planning.Application.Model;
using FiveSmartFarmCreators.Ichu.Platform.Planning.Application.QueryServices;
using FiveSmartFarmCreators.Ichu.Platform.Planning.Domain.Model.Queries;
using FiveSmartFarmCreators.Ichu.Platform.Planning.Domain.Model.ValueObjects;
using FiveSmartFarmCreators.Ichu.Platform.Planning.Domain.Repositories;
using FiveSmartFarmCreators.Ichu.Platform.Planning.Domain.Services;
using FiveSmartFarmCreators.Ichu.Platform.Shared.Application.Model;

namespace FiveSmartFarmCreators.Ichu.Platform.Planning.Application.Internal.QueryServices;

/// <summary>
/// Lists the planned activities that are due for a reminder for accounts that may read their ranch. The window starts at the clock's instant, so past activities are not reminded.
/// </summary>
public sealed class PlanningReminderQueryService(
    IPlannedActivityRepository activities,
    IPlanningCampaignRepository campaigns,
    IPlanningCattleLookup cattleLookup,
    PlanningGuard guard,
    PlanningReminderPolicy policy,
    TimeProvider clock) : IPlanningReminderQueryService
{
    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<PlanningReminder>>> HandleAsync(GetPlanningRemindersQuery query, CancellationToken cancellationToken)
    {
        var access = await guard.EnsureRanchAccessAsync(query.RanchId, PlanningPermission.ReadPlanning, cancellationToken);
        if (access.IsFailure)
        {
            return Result<IReadOnlyList<PlanningReminder>>.Failure(access.DomainError);
        }

        var leadTime = ReminderLeadTime.Create(query.LeadDays);
        if (leadTime.IsFailure)
        {
            return Result<IReadOnlyList<PlanningReminder>>.Failure(leadTime.DomainError);
        }

        var lead = leadTime.Value!;
        var now = clock.GetUtcNow();
        var scheduled = await activities.FindByRanchAndPeriodAsNoTrackingAsync(query.RanchId, now, now.AddDays(lead.Days), cancellationToken);

        // Only activities that are not tied to one animal need the herd size.
        var herdSize = scheduled.Any(activity => activity.CattleId is null)
            ? await cattleLookup.CountActiveCattleAsync(query.RanchId, cancellationToken)
            : 0;
        var campaignKinds = (await campaigns.FindByRanchAsNoTrackingAsync(query.RanchId, cancellationToken))
            .ToDictionary(campaign => campaign.Id, campaign => campaign.Kind);

        var reminders = new List<PlanningReminder>();
        foreach (var activity in scheduled)
        {
            var pendingCattleCount = activity.PendingCattleCount(herdSize);
            if (!policy.IsDue(activity.ScheduledAt, pendingCattleCount, now, lead))
            {
                continue;
            }

            var campaignKind = activity.CampaignId is { } campaignId && campaignKinds.TryGetValue(campaignId, out var kind)
                ? kind
                : (CampaignKind?)null;
            reminders.Add(new PlanningReminder(
                activity.Id,
                activity.Title,
                activity.CampaignId,
                campaignKind,
                activity.ScheduledAt,
                pendingCattleCount));
        }

        return Result<IReadOnlyList<PlanningReminder>>.Success(reminders);
    }
}
