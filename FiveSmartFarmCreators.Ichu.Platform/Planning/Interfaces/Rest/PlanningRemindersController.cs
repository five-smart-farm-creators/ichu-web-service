using System.Net.Mime;
using FiveSmartFarmCreators.Ichu.Platform.Planning.Application.QueryServices;
using FiveSmartFarmCreators.Ichu.Platform.Planning.Domain.Model.Queries;
using FiveSmartFarmCreators.Ichu.Platform.Planning.Interfaces.Rest.Resources;
using FiveSmartFarmCreators.Ichu.Platform.Planning.Interfaces.Rest.Transform;
using FiveSmartFarmCreators.Ichu.Platform.Planning.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace FiveSmartFarmCreators.Ichu.Platform.Planning.Interfaces.Rest;

/// <summary>
///     Exposes the planned activities of an authorized ranch that are due for a reminder.
/// </summary>
[ApiController]
[Authorize]
[Route("api/v1/ranches/{ranchId:guid}/planning-reminders")]
[Produces(MediaTypeNames.Application.Json)]
public sealed class PlanningRemindersController(
    IPlanningReminderQueryService queryService,
    IStringLocalizer<PlanningMessages> localizer) : ControllerBase
{
    private const int DefaultLeadDays = 3;

    [HttpGet]
    [EndpointSummary("List the planning reminders of a ranch")]
    [EndpointDescription("Requires read access to ranchId. Lists the planned activities scheduled from now until leadDays later whose animals still lack an application, ordered by schedule. leadDays is a whole number of days from 1 to 30 and defaults to 3; other values return 400.")]
    [ProducesResponseType<IReadOnlyList<PlanningReminderResource>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetRemindersAsync(
        Guid ranchId,
        [FromQuery] int leadDays = DefaultLeadDays,
        CancellationToken cancellationToken = default)
    {
        var result = await queryService.HandleAsync(new GetPlanningRemindersQuery(ranchId, leadDays), cancellationToken);
        if (result.IsFailure)
        {
            return PlanningActionResultAssembler.ToProblem(this, result.DomainError, localizer);
        }

        return Ok(result.Value!.Select(PlanningReminderResourceFromEntityAssembler.ToResourceFromEntity).ToList());
    }
}
