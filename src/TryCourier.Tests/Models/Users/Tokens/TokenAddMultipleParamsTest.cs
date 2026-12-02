using System;
using System.Collections.Generic;
using System.Text.Json;
using TryCourier.Models.Users.Tokens;

namespace TryCourier.Tests.Models.Users.Tokens;

public class TokenAddMultipleParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new TokenAddMultipleParams
        {
            UserID = "user_id",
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
        };

        string expectedUserID = "user_id";
        List<UserToken> expectedTokens =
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
        ];

        Assert.Equal(expectedUserID, parameters.UserID);
        Assert.Equal(expectedTokens.Count, parameters.Tokens.Count);
        for (int i = 0; i < expectedTokens.Count; i++)
        {
            Assert.Equal(expectedTokens[i], parameters.Tokens[i]);
        }
    }

    [Fact]
    public void Url_Works()
    {
        TokenAddMultipleParams parameters = new()
        {
            UserID = "user_id",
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
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(new Uri("https://api.courier.com/users/user_id/tokens"), url)
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new TokenAddMultipleParams
        {
            UserID = "user_id",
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
        };

        TokenAddMultipleParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
