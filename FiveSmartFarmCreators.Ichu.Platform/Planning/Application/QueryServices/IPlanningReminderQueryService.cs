using FiveSmartFarmCreators.Ichu.Platform.Planning.Application.Model;
using FiveSmartFarmCreators.Ichu.Platform.Planning.Domain.Model.Queries;
using FiveSmartFarmCreators.Ichu.Platform.Shared.Application.Model;

namespace FiveSmartFarmCreators.Ichu.Platform.Planning.Application.QueryServices;

/// <summary>
/// Lists the planned activities due for a reminder after checking the caller's read permission on their ranch.
/// </summary>
public interface IPlanningReminderQueryService
{
    Task<Result<IReadOnlyList<PlanningReminder>>> HandleAsync(GetPlanningRemindersQuery query, CancellationToken cancellationToken);
}
