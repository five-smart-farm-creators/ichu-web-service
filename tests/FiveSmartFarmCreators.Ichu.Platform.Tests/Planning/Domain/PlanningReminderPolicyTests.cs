using FiveSmartFarmCreators.Ichu.Platform.Planning.Domain.Model.ValueObjects;
using FiveSmartFarmCreators.Ichu.Platform.Planning.Domain.Services;

namespace FiveSmartFarmCreators.Ichu.Platform.Tests.Planning.Domain;

public class PlanningReminderPolicyTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 20, 8, 0, 0, TimeSpan.Zero);
    private static readonly ReminderLeadTime ThreeDays = ReminderLeadTime.Create(3).Value!;

    private readonly PlanningReminderPolicy _policy = new();

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(3)]
    public void IsDue_ForAPendingActivityFromNowUntilTheLeadTimeEnds_IsTrue(int daysAhead)
    {
        Assert.True(_policy.IsDue(Now.AddDays(daysAhead), 2, Now, ThreeDays));
    }

    [Fact]
    public void IsDue_ForAnActivityAfterTheLeadTime_IsFalse()
    {
        Assert.False(_policy.IsDue(Now.AddDays(3).AddTicks(1), 2, Now, ThreeDays));
    }

    [Fact]
    public void IsDue_ForAnActivityBeforeNow_IsFalse()
    {
        Assert.False(_policy.IsDue(Now.AddTicks(-1), 2, Now, ThreeDays));
    }

    [Fact]
    public void IsDue_WhenNoAnimalIsPending_IsFalse()
    {
        Assert.False(_policy.IsDue(Now.AddDays(1), 0, Now, ThreeDays));
    }
}
