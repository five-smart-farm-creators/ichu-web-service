using FiveSmartFarmCreators.Ichu.Platform.IntegrationTests.Harness;
using Reqnroll;

namespace FiveSmartFarmCreators.Ichu.Platform.IntegrationTests.Steps.OperationsMonitoring;

/// <summary>
///     Reads the possible-heat indicator of a cattle of the ranch.
/// </summary>
[Binding]
public sealed class HeatIndicatorSteps(ApiScenarioContext context)
{
    [When("the ranch manager requests the possible heat indicator of the cattle {string}")]
    public async Task WhenManagerRequestsHeatIndicator(string cattleAlias) =>
        await context.RecordAsync(context.Actor("manager").GetAsync(
            $"api/v1/ranches/{context.Id("ranch")}/cattle/{context.Id(cattleAlias)}/heat-indicator"));
}
