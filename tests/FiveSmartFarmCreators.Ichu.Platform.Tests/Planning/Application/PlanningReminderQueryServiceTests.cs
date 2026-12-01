using FiveSmartFarmCreators.Ichu.Platform.Planning.Application.Internal.OutboundServices;
using FiveSmartFarmCreators.Ichu.Platform.Planning.Application.Internal.QueryServices;
using FiveSmartFarmCreators.Ichu.Platform.Planning.Application.Model;
using FiveSmartFarmCreators.Ichu.Platform.Planning.Domain.Model.Aggregates;
using FiveSmartFarmCreators.Ichu.Platform.Planning.Domain.Model.Errors;
using FiveSmartFarmCreators.Ichu.Platform.Planning.Domain.Model.Queries;
using FiveSmartFarmCreators.Ichu.Platform.Planning.Domain.Model.ValueObjects;
using FiveSmartFarmCreators.Ichu.Platform.Planning.Domain.Services;
using FiveSmartFarmCreators.Ichu.Platform.Shared.Application.Model;
using Microsoft.Extensions.Time.Testing;

namespace FiveSmartFarmCreators.Ichu.Platform.Tests.Planning.Application;

public class PlanningReminderQueryServiceTests
{
    private static readonly Guid RanchId = Guid.Parse("11111111-1111-4111-8111-111111111111");
    private static readonly Guid AccountId = Guid.Parse("44444444-4444-4444-8444-444444444444");
    private static readonly Guid CattleA = Guid.Parse("33333333-3333-4333-8333-333333333333");
    private static readonly Guid CattleB = Guid.Parse("55555555-5555-4555-8555-555555555555");
    private static readonly Guid CattleC = Guid.Parse("66666666-6666-4666-8666-666666666666");
    private static readonly DateTimeOffset Now = new(2026, 11, 20, 8, 0, 0, TimeSpan.Zero);

    private readonly FakePlanningAccess _access = new() { AccountId = AccountId };
    private readonly FakeActivities _activities = new();
    private readonly FakeCampaigns _campaigns = new();
    private readonly FakeCattleLookup _cattle = new();

    [Fact]
    public async Task Reminders_ForAnAnimalActivityInsideTheLeadTime_ListItsPendingAnimal()
    {
        _cattle.Members.Add((RanchId, CattleA));
        var activity = PlannedActivity.Create(RanchId, null, CattleA, "Deworming", Now.AddDays(2)).Value!;
        _activities.Items.Add(activity);

        var result = await Query();

        var reminder = Assert.Single(result.Value!);
        Assert.Equal(activity.Id, reminder.ActivityId);
        Assert.Equal("Deworming", reminder.Title);
        Assert.Equal(1, reminder.PendingCattleCount);
    }

    [Fact]
    public async Task Reminders_ForAnAnimalActivityAlreadyApplied_AreNotListed()
    {
        _cattle.Members.Add((RanchId, CattleA));
        var activity = PlannedActivity.Create(RanchId, null, CattleA, "Deworming", Now.AddDays(2)).Value!;
        activity.RecordApplication(CattleA, Now.AddHours(1), null);
        _activities.Items.Add(activity);

        var result = await Query();

        Assert.Empty(result.Value!);
    }

    [Fact]
    public async Task Reminders_ForARanchActivityPartlyApplied_CountTheAnimalsStillPending()
    {
        _cattle.Members.Add((RanchId, CattleA));
        _cattle.Members.Add((RanchId, CattleB));
        _cattle.Members.Add((RanchId, CattleC));
        var activity = PlannedActivity.Create(RanchId, null, null, "Vaccinate the herd", Now.AddDays(1)).Value!;
        activity.RecordApplication(CattleA, Now.AddHours(1), null);
        _activities.Items.Add(activity);

        var result = await Query();

        Assert.Equal(2, Assert.Single(result.Value!).PendingCattleCount);
    }

    [Fact]
    public async Task Reminders_OutsideTheLeadTimeOrBeforeNow_AreNotListed()
    {
        _cattle.Members.Add((RanchId, CattleA));
        _activities.Items.Add(PlannedActivity.Create(RanchId, null, CattleA, "Later", Now.AddDays(4)).Value!);
        _activities.Items.Add(PlannedActivity.Create(RanchId, null, CattleA, "Earlier", Now.AddHours(-1)).Value!);

        var result = await Query(leadDays: 3);

        Assert.Empty(result.Value!);
    }

    [Fact]
    public async Task Reminders_OfACampaign_CarryItsKind()
    {
        _cattle.Members.Add((RanchId, CattleA));
        var campaign = PlanningCampaign.Create(RanchId, "Pregnancy checks", CampaignKind.Reproductive,
            new DateOnly(2026, 11, 1), new DateOnly(2026, 11, 30)).Value!;
        _campaigns.Items.Add(campaign);
        _activities.Items.Add(PlannedActivity.Create(RanchId, campaign.Id, CattleA, "Pregnancy check", Now.AddDays(2)).Value!);

        var result = await Query();

        var reminder = Assert.Single(result.Value!);
        Assert.Equal(campaign.Id, reminder.CampaignId);
        Assert.Equal(CampaignKind.Reproductive, reminder.CampaignKind);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(31)]
    public async Task Reminders_WithLeadDaysOutsideOneToThirty_AreRejected(int leadDays)
    {
        var result = await Query(leadDays);

        Assert.Equal(PlanningErrors.ReminderLeadTimeInvalid.Code, result.DomainError.Code);
    }

    [Fact]
    public async Task Reminders_WithoutReadAccess_AreForbidden()
    {
        _access.Grants = [];

        var result = await Query();

        Assert.Equal(PlanningErrors.RanchAccessDenied.Code, result.DomainError.Code);
    }

    private Task<Result<IReadOnlyList<PlanningReminder>>> Query(int leadDays = 3) =>
        Service().HandleAsync(new GetPlanningRemindersQuery(RanchId, leadDays), CancellationToken.None);

    private PlanningReminderQueryService Service()
    {
        var guard = new PlanningGuard(_access, _cattle, new FakeInterventionLookup(), new FakeLotLookup());
        return new PlanningReminderQueryService(_activities, _campaigns, _cattle, guard, new PlanningReminderPolicy(), new FakeTimeProvider(Now));
    }
}
