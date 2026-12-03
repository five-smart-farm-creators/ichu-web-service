using FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Domain.Model.Queries;
using FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Domain.Model.ValueObjects;
using FiveSmartFarmCreators.Ichu.Platform.Shared.Application.Model;

namespace FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Application.QueryServices;

/// <summary>
/// Evaluates the possible-heat indicator of an animal for accounts that may read its ranch monitoring.
/// </summary>
public interface IHeatIndicatorQueryService
{
    Task<Result<HeatIndicator>> Handle(GetHeatIndicatorQuery query, CancellationToken cancellationToken);
}
