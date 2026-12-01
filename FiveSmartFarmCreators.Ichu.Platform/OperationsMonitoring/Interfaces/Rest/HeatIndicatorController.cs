using System.Net.Mime;
using FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Application.QueryServices;
using FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Domain.Model.Queries;
using FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Interfaces.Rest.Resources;
using FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Interfaces.Rest.Transform;
using FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Interfaces.Rest;

/// <summary>
///     Exposes the possible-heat indicator of an authorized animal. The indicator is a hypothesis that needs professional assessment.
/// </summary>
[ApiController]
[Authorize]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Livestock Operations")]
public sealed class HeatIndicatorController(
    IHeatIndicatorQueryService heatIndicatorQueryService,
    IStringLocalizer<OperationsMonitoringMessages> localizer) : ControllerBase
{
    [HttpGet("api/v1/ranches/{ranchId:guid}/cattle/{cattleId:guid}/heat-indicator")]
    [EndpointSummary("Get the possible heat indicator of an animal")]
    [EndpointDescription("Compares the last 24 hours of a female heifer or milking cow with the seven days before them. Activity and body temperature that rise together return PossibleHeat with the estimated onset and up to 20 supporting readings. The indicator is a hypothesis that needs professional assessment. Other animals return NotEligible, and too few baseline readings return InsufficientBaseline; both answer 200 without an indicator.")]
    [ProducesResponseType(typeof(HeatIndicatorResource), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetHeatIndicator(Guid ranchId, Guid cattleId, CancellationToken cancellationToken)
    {
        var result = await heatIndicatorQueryService.Handle(new GetHeatIndicatorQuery(ranchId, cattleId), cancellationToken);
        return OperationsMonitoringActionResultAssembler.ToActionResult(this, result, localizer,
            indicator => Ok(HeatIndicatorResourceFromEntityAssembler.ToResourceFromEntity(indicator)));
    }
}
