namespace FiveSmartFarmCreators.Ichu.Platform.Planning.Application.Internal.OutboundServices;

/// <summary>
/// Anti-corruption port towards Cattle Information, which answers whether an animal exists in a ranch and how many of its animals are active.
/// </summary>
public interface IPlanningCattleLookup
{
    Task<bool> CattleBelongsToRanchAsync(Guid ranchId, Guid cattleId, CancellationToken cancellationToken);

    Task<int> CountActiveCattleAsync(Guid ranchId, CancellationToken cancellationToken);
}
