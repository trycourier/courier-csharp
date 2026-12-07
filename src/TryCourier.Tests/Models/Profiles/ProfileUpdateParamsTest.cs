using System;
using System.Collections.Generic;
using System.Text.Json;
using TryCourier.Core;
using TryCourier.Models.Profiles;

namespace TryCourier.Tests.Models.Profiles;

public class ProfileUpdateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new ProfileUpdateParams
        {
            UserID = "user_id",
            Patch =
            [
                new()
                {
                    Op = "replace",
                    Path = "/email",
                    From = "from",
                    Value = JsonSerializer.SerializeToElement("jdoe@example.com"),
                },
            ],
        };

        string expectedUserID = "user_id";
        List<Patch> expectedPatch =
        [
            new()
            {
                Op = "replace",
                Path = "/email",
                From = "from",
                Value = JsonSerializer.SerializeToElement("jdoe@example.com"),
            },
        ];

        Assert.Equal(expectedUserID, parameters.UserID);
        Assert.Equal(expectedPatch.Count, parameters.Patch.Count);
        for (int i = 0; i < expectedPatch.Count; i++)
        {
            Assert.Equal(expectedPatch[i], parameters.Patch[i]);
        }
    }

    [Fact]
    public void Url_Works()
    {
        ProfileUpdateParams parameters = new()
        {
            UserID = "user_id",
            Patch =
            [
                new()
                {
                    Op = "replace",
                    Path = "/email",
                    From = "from",
                    Value = JsonSerializer.SerializeToElement("jdoe@example.com"),
                },
            ],
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(TestBase.UrisEqual(new Uri("https://api.courier.com/profiles/user_id"), url));
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new ProfileUpdateParams
        {
            UserID = "user_id",
            Patch =
            [
                new()
                {
                    Op = "replace",
                    Path = "/email",
                    From = "from",
                    Value = JsonSerializer.SerializeToElement("jdoe@example.com"),
                },
            ],
        };

        ProfileUpdateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class PatchTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Patch
        {
            Op = "op",
            Path = "path",
            From = "from",
            Value = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        string expectedOp = "op";
        string expectedPath = "path";
        string expectedFrom = "from";
        JsonElement expectedValue = JsonSerializer.Deserialize<JsonElement>("{}");

        Assert.Equal(expectedOp, model.Op);
        Assert.Equal(expectedPath, model.Path);
        Assert.Equal(expectedFrom, model.From);
        Assert.NotNull(model.Value);
        Assert.True(JsonElement.DeepEquals(expectedValue, model.Value.Value));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Patch
        {
            Op = "op",
            Path = "path",
            From = "from",
            Value = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Patch>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Patch
        {
            Op = "op",
            Path = "path",
            From = "from",
            Value = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Patch>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedOp = "op";
        string expectedPath = "path";
        string expectedFrom = "from";
        JsonElement expectedValue = JsonSerializer.Deserialize<JsonElement>("{}");

        Assert.Equal(expectedOp, deserialized.Op);
        Assert.Equal(expectedPath, deserialized.Path);
        Assert.Equal(expectedFrom, deserialized.From);
        Assert.NotNull(deserialized.Value);
        Assert.True(JsonElement.DeepEquals(expectedValue, deserialized.Value.Value));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Patch
        {
            Op = "op",
            Path = "path",
            From = "from",
            Value = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Patch { Op = "op", Path = "path" };

        Assert.Null(model.From);
        Assert.False(model.RawData.ContainsKey("from"));
        Assert.Null(model.Value);
        Assert.False(model.RawData.ContainsKey("value"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Patch { Op = "op", Path = "path" };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Patch
        {
            Op = "op",
            Path = "path",

            // Null should be interpreted as omitted for these properties
            From = null,
            Value = null,
        };

        Assert.Null(model.From);
        Assert.False(model.RawData.ContainsKey("from"));
        Assert.Null(model.Value);
        Assert.False(model.RawData.ContainsKey("value"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Patch
        {
            Op = "op",
            Path = "path",

            // Null should be interpreted as omitted for these properties
            From = null,
            Value = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Patch
        {
            Op = "op",
            Path = "path",
            From = "from",
            Value = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        Patch copied = new(model);

        Assert.Equal(model, copied);
    }
}
