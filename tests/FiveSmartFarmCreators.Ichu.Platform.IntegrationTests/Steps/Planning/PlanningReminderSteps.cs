using System.Net;
using FiveSmartFarmCreators.Ichu.Platform.IntegrationTests.Harness;
using Reqnroll;
using Xunit;

namespace FiveSmartFarmCreators.Ichu.Platform.IntegrationTests.Steps.Planning;

/// <summary>
///     Schedules planned activities and records their applications, and reads the planning reminders of the ranch.
/// </summary>
[Binding]
public sealed class PlanningReminderSteps(ApiScenarioContext context)
{
    [When("the ranch manager schedules the planned activity {string} for the monitored cattle in {int} days")]
    public async Task WhenManagerSchedulesPlannedActivity(string title, int days)
    {
        await context.RecordAsync(context.Actor("manager").PostJsonAsync($"api/v1/ranches/{context.Id("ranch")}/planned-activities", new
        {
            cattleId = context.Id("monitored cattle"),
            title,
            scheduledAt = DateTimeOffset.UtcNow.AddDays(days)
        }));
        Assert.Equal(HttpStatusCode.Created, context.LastStatus);
        context.Remember(title, context.RequireBody().GetProperty("id").GetGuid());
    }

    [When("the ranch manager records the application of the planned activity {string} to the monitored cattle")]
    public async Task WhenManagerRecordsApplication(string title) =>
        await context.RecordAsync(context.Actor("manager").PostJsonAsync($"api/v1/planned-activities/{context.Id(title)}/applications", new
        {
            cattleId = context.Id("monitored cattle"),
            appliedAt = DateTimeOffset.UtcNow
        }));

    [When("the ranch manager requests the planning reminders of the ranch with {int} lead days")]
    public async Task WhenManagerRequestsPlanningReminders(int leadDays) =>
        await context.RecordAsync(context.Actor("manager").GetAsync($"api/v1/ranches/{context.Id("ranch")}/planning-reminders?leadDays={leadDays}"));

    [Then("the planning reminder {string} has:")]
    public void ThenPlanningReminderHas(string title, DataTable table) =>
        TableAssertions.AssertFields(context, TableAssertions.FindByText(context.RequireBody(), "title", title), table);
}
