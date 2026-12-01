namespace FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Domain.Model.Queries;

/// <summary>
///     Reads the possible-heat indicator of an animal, evaluated at the server time.
/// </summary>
public sealed record GetHeatIndicatorQuery(Guid RanchId, Guid CattleId);
