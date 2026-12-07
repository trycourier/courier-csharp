using System.Collections.Generic;
using System.Text.Json;
using TryCourier.Core;
using TryCourier.Models;

namespace TryCourier.Tests.Models;

public class AudienceFilterConfigTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new AudienceFilterConfig
        {
            Filters =
            [
                new()
                {
                    Operator = "operator",
                    Filters = [],
                    Path = "path",
                    Value = "string",
                },
            ],
            Operator = "operator",
            Path = "path",
            Value = "string",
        };

        List<FilterConfig> expectedFilters =
        [
            new()
            {
                Operator = "operator",
                Filters = [],
                Path = "path",
                Value = "string",
            },
        ];
        string expectedOperator = "operator";
        string expectedPath = "path";
        FilterValue expectedValue = "string";

        Assert.NotNull(model.Filters);
        Assert.Equal(expectedFilters.Count, model.Filters.Count);
        for (int i = 0; i < expectedFilters.Count; i++)
        {
            Assert.Equal(expectedFilters[i], model.Filters[i]);
        }
        Assert.Equal(expectedOperator, model.Operator);
        Assert.Equal(expectedPath, model.Path);
        Assert.Equal(expectedValue, model.Value);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new AudienceFilterConfig
        {
            Filters =
            [
                new()
                {
                    Operator = "operator",
                    Filters = [],
                    Path = "path",
                    Value = "string",
                },
            ],
            Operator = "operator",
            Path = "path",
            Value = "string",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AudienceFilterConfig>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new AudienceFilterConfig
        {
            Filters =
            [
                new()
                {
                    Operator = "operator",
                    Filters = [],
                    Path = "path",
                    Value = "string",
                },
            ],
            Operator = "operator",
            Path = "path",
            Value = "string",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AudienceFilterConfig>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<FilterConfig> expectedFilters =
        [
            new()
            {
                Operator = "operator",
                Filters = [],
                Path = "path",
                Value = "string",
            },
        ];
        string expectedOperator = "operator";
        string expectedPath = "path";
        FilterValue expectedValue = "string";

        Assert.NotNull(deserialized.Filters);
        Assert.Equal(expectedFilters.Count, deserialized.Filters.Count);
        for (int i = 0; i < expectedFilters.Count; i++)
        {
            Assert.Equal(expectedFilters[i], deserialized.Filters[i]);
        }
        Assert.Equal(expectedOperator, deserialized.Operator);
        Assert.Equal(expectedPath, deserialized.Path);
        Assert.Equal(expectedValue, deserialized.Value);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new AudienceFilterConfig
        {
            Filters =
            [
                new()
                {
                    Operator = "operator",
                    Filters = [],
                    Path = "path",
                    Value = "string",
                },
            ],
            Operator = "operator",
            Path = "path",
            Value = "string",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new AudienceFilterConfig { };

        Assert.Null(model.Filters);
        Assert.False(model.RawData.ContainsKey("filters"));
        Assert.Null(model.Operator);
        Assert.False(model.RawData.ContainsKey("operator"));
        Assert.Null(model.Path);
        Assert.False(model.RawData.ContainsKey("path"));
        Assert.Null(model.Value);
        Assert.False(model.RawData.ContainsKey("value"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new AudienceFilterConfig { };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new AudienceFilterConfig
        {
            // Null should be interpreted as omitted for these properties
            Filters = null,
            Operator = null,
            Path = null,
            Value = null,
        };

        Assert.Null(model.Filters);
        Assert.False(model.RawData.ContainsKey("filters"));
        Assert.Null(model.Operator);
        Assert.False(model.RawData.ContainsKey("operator"));
        Assert.Null(model.Path);
        Assert.False(model.RawData.ContainsKey("path"));
        Assert.Null(model.Value);
        Assert.False(model.RawData.ContainsKey("value"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new AudienceFilterConfig
        {
            // Null should be interpreted as omitted for these properties
            Filters = null,
            Operator = null,
            Path = null,
            Value = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new AudienceFilterConfig
        {
            Filters =
            [
                new()
                {
                    Operator = "operator",
                    Filters = [],
                    Path = "path",
                    Value = "string",
                },
            ],
            Operator = "operator",
            Path = "path",
            Value = "string",
        };

        AudienceFilterConfig copied = new(model);

        Assert.Equal(model, copied);
    }
}
