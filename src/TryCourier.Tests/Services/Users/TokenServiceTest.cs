using System.Text.Json;
using System.Threading.Tasks;
using TryCourier.Models.Users.Tokens;

namespace TryCourier.Tests.Services.Users;

public class TokenServiceTest : TestBase
{
    [Fact(Skip = "Mock server tests are disabled")]
    public async Task Retrieve_Works()
    {
        var token = await this.client.Users.Tokens.Retrieve(
            "token",
            new() { UserID = "user_id" },
            TestContext.Current.CancellationToken
        );
        token.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task Update_Works()
    {
        await this.client.Users.Tokens.Update(
            "token",
            new()
            {
                UserID = "user_id",
                Patch =
                [
                    new()
                    {
                        Op = "replace",
                        Path = "/expiry_date",
                        Value = "2024-12-31T00:00:00.000Z",
                    },
                ],
            },
            TestContext.Current.CancellationToken
        );
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task List_Works()
    {
        var tokens = await this.client.Users.Tokens.List(
            "user_id",
            new(),
            TestContext.Current.CancellationToken
        );
        tokens.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task Delete_Works()
    {
        await this.client.Users.Tokens.Delete(
            "token",
            new() { UserID = "user_id" },
            TestContext.Current.CancellationToken
        );
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task AddMultiple_Works()
    {
        await this.client.Users.Tokens.AddMultiple(
            "user_id",
            new()
            {
                Tokens =
                [
                    new()
                    {
                        Token = "token",
                        ProviderKey = UserTokenProviderKey.FirebaseFcm,
                        Device = new()
                        {
                            AdID = "ad_id",
                            AppID = "app_id",
                            DeviceID = "device_id",
                            Manufacturer = "manufacturer",
                            Model = "model",
                            Platform = "platform",
                        },
                        ExpiryDate = "string",
                        Properties = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Tracking = new()
                        {
                            IP = "ip",
                            Lat = "lat",
                            Long = "long",
                            OsVersion = "os_version",
                        },
                    },
                ],
            },
            TestContext.Current.CancellationToken
        );
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task AddSingle_Works()
    {
        await this.client.Users.Tokens.AddSingle(
            "token",
            new() { UserID = "user_id", ProviderKey = ProviderKey.FirebaseFcm },
            TestContext.Current.CancellationToken
        );
    }
}
