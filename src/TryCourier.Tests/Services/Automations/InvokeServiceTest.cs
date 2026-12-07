using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using TryCourier.Models.Automations.Invoke;

namespace TryCourier.Tests.Services.Automations;

public class InvokeServiceTest : TestBase
{
    [Fact(Skip = "Mock server tests are disabled")]
    public async Task InvokeAdHoc_Works()
    {
        var automationInvokeResponse = await this.client.Automations.Invoke.InvokeAdHoc(
            new()
            {
                Automation = new()
                {
                    Steps =
                    [
                        new AutomationDelayStep()
                        {
                            Action = Action.Delay,
                            Duration = "duration",
                            If = "if",
                            Ref = "ref",
                            Until = "20240408T080910.123",
                        },
                        new AutomationSendStep()
                        {
                            Action = AutomationSendStepAction.Send,
                            Brand = "brand",
                            Data = new Dictionary<string, JsonElement>()
                            {
                                { "foo", JsonSerializer.SerializeToElement("bar") },
                            },
                            IdempotencyExpiry = "idempotency_expiry",
                            IdempotencyKey = "idempotency_key",
                            If = "if",
                            Override = new Dictionary<string, JsonElement>()
                            {
                                { "foo", JsonSerializer.SerializeToElement("bar") },
                            },
                            Profile = new Dictionary<string, JsonElement>()
                            {
                                { "foo", JsonSerializer.SerializeToElement("bar") },
                            },
                            Recipient = "recipient",
                            Ref = "ref",
                            Template = "64TP5HKPFTM8VTK1Y75SJDQX9JK0",
                        },
                    ],
                    CancelationToken = "delay-send--user-yes--abc-123",
                },
            },
            TestContext.Current.CancellationToken
        );
        automationInvokeResponse.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task InvokeByTemplate_Works()
    {
        var automationInvokeResponse = await this.client.Automations.Invoke.InvokeByTemplate(
            "templateId",
            new() { Recipient = "user_abc" },
            TestContext.Current.CancellationToken
        );
        automationInvokeResponse.Validate();
    }
}
