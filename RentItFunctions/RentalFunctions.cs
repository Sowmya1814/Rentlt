using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.DurableTask;
using Microsoft.DurableTask.Client;

namespace RentItFunctions;

public class RentalFunctions
{
    [Function("BookingReminder")]
    public async Task Reminder(
        [TimerTrigger("0 */5 * * * *")] TimerInfo timer,
        [DurableClient] DurableTaskClient client,
        FunctionContext context)
    {
        var logger = context.GetLogger("BookingReminder");

        logger.LogInformation("Starting rental reminder workflow.");

        var instanceId = await client
            .ScheduleNewOrchestrationInstanceAsync(
                "RentalWorkflow");

        logger.LogInformation(
            "Workflow started: {Id}", instanceId);
    }

    [Function("RentalWorkflow")]
    public async Task<string> Workflow(
        [OrchestrationTrigger] TaskOrchestrationContext context)
    {
        var result = await context.CallActivityAsync<string>(
            "CheckRentalStatus", "Rental reminder");

        return await context.CallActivityAsync<string>(
            "PrepareReminder", result);
    }

    [Function("CheckRentalStatus")]
    public string CheckStatus(
        [ActivityTrigger] string input)
    {
        return "Rental reminder check requested";
    }

    [Function("PrepareReminder")]
    public string PrepareReminder(
        [ActivityTrigger] string input,
        FunctionContext context)
    {
        context.GetLogger("PrepareReminder")
            .LogInformation("{Message}", input);

        return "Reminder workflow completed";
    }
}
