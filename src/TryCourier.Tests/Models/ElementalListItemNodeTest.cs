using System.Collections.Generic;
using System.Text.Json;
using TryCourier.Core;
using TryCourier.Exceptions;
using TryCourier.Models;

namespace TryCourier.Tests.Models;

public class ElementalListItemNodeTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new ElementalListItemNode
        {
            Elements =
            [
                new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            ],
            Type = ElementalListItemNodeType.ListItem,
            ID = "id",
            BackgroundColor = "background_color",
            BorderColor = "border_color",
            BorderSize = "border_size",
            If = "if",
            Locales = new Dictionary<string, LocalesItem>()
            {
                {
                    "foo",
                    new()
                    {
                        Content = "content",
                        Elements =
                        [
                            new Dictionary<string, JsonElement>()
                            {
                                { "foo", JsonSerializer.SerializeToElement("bar") },
                            },
                        ],
                        Href = "href",
                        Raw = new Dictionary<string, JsonElement>()
                        {
                            { "foo", JsonSerializer.SerializeToElement("bar") },
                        },
                        Src = "src",
                        Title = "title",
                    }
                },
            },
            Loop = "loop",
            Padding = "padding",
        };

        List<Dictionary<string, JsonElement>> expectedElements =
        [
            new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
        ];
        ApiEnum<string, ElementalListItemNodeType> expectedType =
            ElementalListItemNodeType.ListItem;
        string expectedID = "id";
        string expectedBackgroundColor = "background_color";
        string expectedBorderColor = "border_color";
        string expectedBorderSize = "border_size";
        string expectedIf = "if";
        Dictionary<string, LocalesItem> expectedLocales = new()
        {
            {
                "foo",
                new()
                {
                    Content = "content",
                    Elements =
                    [
                        new Dictionary<string, JsonElement>()
                        {
                            { "foo", JsonSerializer.SerializeToElement("bar") },
                        },
                    ],
                    Href = "href",
                    Raw = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                    Src = "src",
                    Title = "title",
                }
            },
        };
        string expectedLoop = "loop";
        string expectedPadding = "padding";

        Assert.Equal(expectedElements.Count, model.Elements.Count);
        for (int i = 0; i < expectedElements.Count; i++)
        {
            Assert.Equal(expectedElements[i].Count, model.Elements[i].Count);
            foreach (var item in expectedElements[i])
            {
                Assert.True(model.Elements[i].TryGetValue(item.Key, out var value));

                Assert.True(JsonElement.DeepEquals(value, model.Elements[i][item.Key]));
            }
        }
        Assert.Equal(expectedType, model.Type);
        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedBackgroundColor, model.BackgroundColor);
        Assert.Equal(expectedBorderColor, model.BorderColor);
        Assert.Equal(expectedBorderSize, model.BorderSize);
        Assert.Equal(expectedIf, model.If);
        Assert.NotNull(model.Locales);
        Assert.Equal(expectedLocales.Count, model.Locales.Count);
        foreach (var item in expectedLocales)
        {
            Assert.True(model.Locales.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Locales[item.Key]);
        }
        Assert.Equal(expectedLoop, model.Loop);
        Assert.Equal(expectedPadding, model.Padding);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new ElementalListItemNode
        {
            Elements =
            [
                new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            ],
            Type = ElementalListItemNodeType.ListItem,
            ID = "id",
            BackgroundColor = "background_color",
            BorderColor = "border_color",
            BorderSize = "border_size",
            If = "if",
            Locales = new Dictionary<string, LocalesItem>()
            {
                {
                    "foo",
                    new()
                    {
                        Content = "content",
                        Elements =
                        [
                            new Dictionary<string, JsonElement>()
                            {
                                { "foo", JsonSerializer.SerializeToElement("bar") },
                            },
                        ],
                        Href = "href",
                        Raw = new Dictionary<string, JsonElement>()
                        {
                            { "foo", JsonSerializer.SerializeToElement("bar") },
                        },
                        Src = "src",
                        Title = "title",
                    }
                },
            },
            Loop = "loop",
            Padding = "padding",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ElementalListItemNode>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new ElementalListItemNode
        {
            Elements =
            [
                new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            ],
            Type = ElementalListItemNodeType.ListItem,
            ID = "id",
            BackgroundColor = "background_color",
            BorderColor = "border_color",
            BorderSize = "border_size",
            If = "if",
            Locales = new Dictionary<string, LocalesItem>()
            {
                {
                    "foo",
                    new()
                    {
                        Content = "content",
                        Elements =
                        [
                            new Dictionary<string, JsonElement>()
                            {
                                { "foo", JsonSerializer.SerializeToElement("bar") },
                            },
                        ],
                        Href = "href",
                        Raw = new Dictionary<string, JsonElement>()
                        {
                            { "foo", JsonSerializer.SerializeToElement("bar") },
                        },
                        Src = "src",
                        Title = "title",
                    }
                },
            },
            Loop = "loop",
            Padding = "padding",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ElementalListItemNode>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<Dictionary<string, JsonElement>> expectedElements =
        [
            new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
        ];
        ApiEnum<string, ElementalListItemNodeType> expectedType =
            ElementalListItemNodeType.ListItem;
        string expectedID = "id";
        string expectedBackgroundColor = "background_color";
        string expectedBorderColor = "border_color";
        string expectedBorderSize = "border_size";
        string expectedIf = "if";
        Dictionary<string, LocalesItem> expectedLocales = new()
        {
            {
                "foo",
                new()
                {
                    Content = "content",
                    Elements =
                    [
                        new Dictionary<string, JsonElement>()
                        {
                            { "foo", JsonSerializer.SerializeToElement("bar") },
                        },
                    ],
                    Href = "href",
                    Raw = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                    Src = "src",
                    Title = "title",
                }
            },
        };
        string expectedLoop = "loop";
        string expectedPadding = "padding";

        Assert.Equal(expectedElements.Count, deserialized.Elements.Count);
        for (int i = 0; i < expectedElements.Count; i++)
        {
            Assert.Equal(expectedElements[i].Count, deserialized.Elements[i].Count);
            foreach (var item in expectedElements[i])
            {
                Assert.True(deserialized.Elements[i].TryGetValue(item.Key, out var value));

                Assert.True(JsonElement.DeepEquals(value, deserialized.Elements[i][item.Key]));
            }
        }
        Assert.Equal(expectedType, deserialized.Type);
        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedBackgroundColor, deserialized.BackgroundColor);
        Assert.Equal(expectedBorderColor, deserialized.BorderColor);
        Assert.Equal(expectedBorderSize, deserialized.BorderSize);
        Assert.Equal(expectedIf, deserialized.If);
        Assert.NotNull(deserialized.Locales);
        Assert.Equal(expectedLocales.Count, deserialized.Locales.Count);
        foreach (var item in expectedLocales)
        {
            Assert.True(deserialized.Locales.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Locales[item.Key]);
        }
        Assert.Equal(expectedLoop, deserialized.Loop);
        Assert.Equal(expectedPadding, deserialized.Padding);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new ElementalListItemNode
        {
            Elements =
            [
                new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            ],
            Type = ElementalListItemNodeType.ListItem,
            ID = "id",
            BackgroundColor = "background_color",
            BorderColor = "border_color",
            BorderSize = "border_size",
            If = "if",
            Locales = new Dictionary<string, LocalesItem>()
            {
                {
                    "foo",
                    new()
                    {
                        Content = "content",
                        Elements =
                        [
                            new Dictionary<string, JsonElement>()
                            {
                                { "foo", JsonSerializer.SerializeToElement("bar") },
                            },
                        ],
                        Href = "href",
                        Raw = new Dictionary<string, JsonElement>()
                        {
                            { "foo", JsonSerializer.SerializeToElement("bar") },
                        },
                        Src = "src",
                        Title = "title",
                    }
                },
            },
            Loop = "loop",
            Padding = "padding",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new ElementalListItemNode
        {
            Elements =
            [
                new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            ],
            Type = ElementalListItemNodeType.ListItem,
        };

        Assert.Null(model.ID);
        Assert.False(model.RawData.ContainsKey("id"));
        Assert.Null(model.BackgroundColor);
        Assert.False(model.RawData.ContainsKey("background_color"));
        Assert.Null(model.BorderColor);
        Assert.False(model.RawData.ContainsKey("border_color"));
        Assert.Null(model.BorderSize);
        Assert.False(model.RawData.ContainsKey("border_size"));
        Assert.Null(model.If);
        Assert.False(model.RawData.ContainsKey("if"));
        Assert.Null(model.Locales);
        Assert.False(model.RawData.ContainsKey("locales"));
        Assert.Null(model.Loop);
        Assert.False(model.RawData.ContainsKey("loop"));
        Assert.Null(model.Padding);
        Assert.False(model.RawData.ContainsKey("padding"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new ElementalListItemNode
        {
            Elements =
            [
                new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            ],
            Type = ElementalListItemNodeType.ListItem,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new ElementalListItemNode
        {
            Elements =
            [
                new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            ],
            Type = ElementalListItemNodeType.ListItem,

            ID = null,
            BackgroundColor = null,
            BorderColor = null,
            BorderSize = null,
            If = null,
            Locales = null,
            Loop = null,
            Padding = null,
        };

        Assert.Null(model.ID);
        Assert.True(model.RawData.ContainsKey("id"));
        Assert.Null(model.BackgroundColor);
        Assert.True(model.RawData.ContainsKey("background_color"));
        Assert.Null(model.BorderColor);
        Assert.True(model.RawData.ContainsKey("border_color"));
        Assert.Null(model.BorderSize);
        Assert.True(model.RawData.ContainsKey("border_size"));
        Assert.Null(model.If);
        Assert.True(model.RawData.ContainsKey("if"));
        Assert.Null(model.Locales);
        Assert.True(model.RawData.ContainsKey("locales"));
        Assert.Null(model.Loop);
        Assert.True(model.RawData.ContainsKey("loop"));
        Assert.Null(model.Padding);
        Assert.True(model.RawData.ContainsKey("padding"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new ElementalListItemNode
        {
            Elements =
            [
                new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            ],
            Type = ElementalListItemNodeType.ListItem,

            ID = null,
            BackgroundColor = null,
            BorderColor = null,
            BorderSize = null,
            If = null,
            Locales = null,
            Loop = null,
            Padding = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new ElementalListItemNode
        {
            Elements =
            [
                new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            ],
            Type = ElementalListItemNodeType.ListItem,
            ID = "id",
            BackgroundColor = "background_color",
            BorderColor = "border_color",
            BorderSize = "border_size",
            If = "if",
            Locales = new Dictionary<string, LocalesItem>()
            {
                {
                    "foo",
                    new()
                    {
                        Content = "content",
                        Elements =
                        [
                            new Dictionary<string, JsonElement>()
                            {
                                { "foo", JsonSerializer.SerializeToElement("bar") },
                            },
                        ],
                        Href = "href",
                        Raw = new Dictionary<string, JsonElement>()
                        {
                            { "foo", JsonSerializer.SerializeToElement("bar") },
                        },
                        Src = "src",
                        Title = "title",
                    }
                },
            },
            Loop = "loop",
            Padding = "padding",
        };

        ElementalListItemNode copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ElementalListItemNodeTypeTest : TestBase
{
    [Theory]
    [InlineData(ElementalListItemNodeType.ListItem)]
    public void Validation_Works(ElementalListItemNodeType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ElementalListItemNodeType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, ElementalListItemNodeType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<CourierInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(ElementalListItemNodeType.ListItem)]
    public void SerializationRoundtrip_Works(ElementalListItemNodeType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ElementalListItemNodeType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ElementalListItemNodeType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, ElementalListItemNodeType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ElementalListItemNodeType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
