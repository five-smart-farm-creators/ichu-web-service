using System.Net;
using System.Text.Json;
using FiveSmartFarmCreators.Ichu.Platform.IntegrationTests.Harness;

namespace FiveSmartFarmCreators.Ichu.Platform.IntegrationTests.OperationsMonitoring;

[Collection(ApiCollection.Name)]
public sealed class HeatIndicatorApiTests(IchuApiFactory factory)
{
    [Fact]
    public async Task HeatIndicator_ForAHeiferWithoutReadings_ReturnsTheCriterionWithoutAnIndicator()
    {
        using var client = factory.CreateClient(TestIdentity.Create());
        var ranchId = await client.RegisterManagerAsync();
        var cattleId = (await Arrange.RegisterCattleAsync(client, ranchId, "PE-0500")).GetProperty("id").GetGuid();

        using var response = await client.GetAsync($"api/v1/ranches/{ranchId}/cattle/{cattleId}/heat-indicator");

        var indicator = await response.ReadJsonAsync(HttpStatusCode.OK);
        Assert.Equal("InsufficientBaseline", indicator.GetProperty("status").GetString());
        Assert.Equal(JsonValueKind.Null, indicator.GetProperty("baseline").ValueKind);
        Assert.Equal(JsonValueKind.Null, indicator.GetProperty("recent").ValueKind);
        var criterion = indicator.GetProperty("criterion");
        Assert.Equal(2.0, criterion.GetProperty("activitySigma").GetDouble());
        Assert.Equal(0.3, criterion.GetProperty("temperatureRiseC").GetDouble());
        Assert.Equal(1, criterion.GetProperty("minReadingsPerDay").GetInt32());
        Assert.Empty(indicator.GetProperty("supportingReadings").EnumerateArray());
    }
}
