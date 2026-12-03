using FiveSmartFarmCreators.Ichu.Platform.Planning.Domain.Model.Errors;
using FiveSmartFarmCreators.Ichu.Platform.Planning.Domain.Model.ValueObjects;

namespace FiveSmartFarmCreators.Ichu.Platform.Tests.Planning.Domain;

public class ReminderLeadTimeTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    [InlineData(30)]
    public void Create_WithWholeDaysInRange_IsKept(int days)
    {
        var result = ReminderLeadTime.Create(days);

        Assert.True(result.IsSuccess);
        Assert.Equal(days, result.Value!.Days);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(31)]
    public void Create_OutsideOneToThirtyDays_IsRejected(int days)
    {
        var result = ReminderLeadTime.Create(days);

        Assert.True(result.IsFailure);
        Assert.Equal(PlanningErrors.ReminderLeadTimeInvalid.Code, result.DomainError.Code);
    }
}
