using FiveSmartFarmCreators.Ichu.Platform.Planning.Domain.Model.Errors;
using FiveSmartFarmCreators.Ichu.Platform.Shared.Application.Model;

namespace FiveSmartFarmCreators.Ichu.Platform.Planning.Domain.Model.ValueObjects;

/// <summary>
/// Whole days before a planned activity in which its reminder starts. The range keeps reminders close enough to act on.
/// </summary>
public sealed record ReminderLeadTime
{
    public const int MinimumDays = 1;
    public const int MaximumDays = 30;

    private ReminderLeadTime(int days)
    {
        Days = days;
    }

    public int Days { get; }

    public static Result<ReminderLeadTime> Create(int days)
    {
        if (days < MinimumDays || days > MaximumDays)
        {
            return Result<ReminderLeadTime>.Failure(PlanningErrors.ReminderLeadTimeInvalid);
        }

        return Result<ReminderLeadTime>.Success(new ReminderLeadTime(days));
    }
}
