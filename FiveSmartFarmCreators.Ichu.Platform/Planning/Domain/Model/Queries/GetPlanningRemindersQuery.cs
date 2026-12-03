namespace FiveSmartFarmCreators.Ichu.Platform.Planning.Domain.Model.Queries;

public sealed record GetPlanningRemindersQuery(Guid RanchId, int LeadDays);
