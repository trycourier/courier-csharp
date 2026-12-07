using System.Collections.Generic;
using System.Text.Json;
using TryCourier.Core;
using TryCourier.Exceptions;
using TryCourier.Models;

namespace TryCourier.Tests.Models;

public class ElementalChannelNodeWithTypeTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new ElementalChannelNodeWithType
        {
            Channels = ["string"],
            If = "if",
            Loop = "loop",
            Ref = "ref",
            Channel = "email",
            Elements =
            [
                new UnionMember0()
                {
                    Channels = ["string"],
                    If = "if",
                    Loop = "loop",
                    Ref = "ref",
                    Align = Align.Left,
                    Bold = "bold",
                    Color = "color",
                    Content = "content",
                    Elements =
                    [
                        new()
                        {
                            Type = ElementalTextContentType.String,
                            AltText = "alt_text",
                            Bold = true,
                            Color = "color",
                            Content = "content",
                            DisableTracking = true,
                            FontSize = "font_size",
                            Highlight = "highlight",
                            Href = "href",
                            Italic = true,
                            Src = "src",
                            Strikethrough = true,
                            Underline = true,
                            Width = "width",
                        },
                    ],
                    FontSize = "font_size",
                    Format = Format.Markdown,
                    Italic = "italic",
                    LineHeight = "line_height",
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
                    Strikethrough = "strikethrough",
                    TextStyle = TextStyle.Text,
                    Underline = "underline",
                    Type = UnionMember0IntersectionMember1Type.Text,
                },
            ],
            FontFamily = "font_family",
            FontSize = "font_size",
            LineHeight = "line_height",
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
            Padding = "padding",
            Raw = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Type = ElementalChannelNodeWithTypeIntersectionMember1Type.Channel,
        };

        List<string> expectedChannels = ["string"];
        string expectedIf = "if";
        string expectedLoop = "loop";
        string expectedRef = "ref";
        string expectedChannel = "email";
        List<ElementalNodeNonChannel> expectedElements =
        [
            new UnionMember0()
            {
                Channels = ["string"],
                If = "if",
                Loop = "loop",
                Ref = "ref",
                Align = Align.Left,
                Bold = "bold",
                Color = "color",
                Content = "content",
                Elements =
                [
                    new()
                    {
                        Type = ElementalTextContentType.String,
                        AltText = "alt_text",
                        Bold = true,
                        Color = "color",
                        Content = "content",
                        DisableTracking = true,
                        FontSize = "font_size",
                        Highlight = "highlight",
                        Href = "href",
                        Italic = true,
                        Src = "src",
                        Strikethrough = true,
                        Underline = true,
                        Width = "width",
                    },
                ],
                FontSize = "font_size",
                Format = Format.Markdown,
                Italic = "italic",
                LineHeight = "line_height",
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
                Strikethrough = "strikethrough",
                TextStyle = TextStyle.Text,
                Underline = "underline",
                Type = UnionMember0IntersectionMember1Type.Text,
            },
        ];
        string expectedFontFamily = "font_family";
        string expectedFontSize = "font_size";
        string expectedLineHeight = "line_height";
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
        string expectedPadding = "padding";
        Dictionary<string, JsonElement> expectedRaw = new()
        {
            { "foo", JsonSerializer.SerializeToElement("bar") },
        };
        ApiEnum<string, ElementalChannelNodeWithTypeIntersectionMember1Type> expectedType =
            ElementalChannelNodeWithTypeIntersectionMember1Type.Channel;

        Assert.NotNull(model.Channels);
        Assert.Equal(expectedChannels.Count, model.Channels.Count);
        for (int i = 0; i < expectedChannels.Count; i++)
        {
            Assert.Equal(expectedChannels[i], model.Channels[i]);
        }
        Assert.Equal(expectedIf, model.If);
        Assert.Equal(expectedLoop, model.Loop);
        Assert.Equal(expectedRef, model.Ref);
        Assert.Equal(expectedChannel, model.Channel);
        Assert.NotNull(model.Elements);
        Assert.Equal(expectedElements.Count, model.Elements.Count);
        for (int i = 0; i < expectedElements.Count; i++)
        {
            Assert.Equal(expectedElements[i], model.Elements[i]);
        }
        Assert.Equal(expectedFontFamily, model.FontFamily);
        Assert.Equal(expectedFontSize, model.FontSize);
        Assert.Equal(expectedLineHeight, model.LineHeight);
        Assert.NotNull(model.Locales);
        Assert.Equal(expectedLocales.Count, model.Locales.Count);
        foreach (var item in expectedLocales)
        {
            Assert.True(model.Locales.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Locales[item.Key]);
        }
        Assert.Equal(expectedPadding, model.Padding);
        Assert.NotNull(model.Raw);
        Assert.Equal(expectedRaw.Count, model.Raw.Count);
        foreach (var item in expectedRaw)
        {
            Assert.True(model.Raw.TryGetValue(item.Key, out var value));

            Assert.True(JsonElement.DeepEquals(value, model.Raw[item.Key]));
        }
        Assert.Equal(expectedType, model.Type);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new ElementalChannelNodeWithType
        {
            Channels = ["string"],
            If = "if",
            Loop = "loop",
            Ref = "ref",
            Channel = "email",
            Elements =
            [
                new UnionMember0()
                {
                    Channels = ["string"],
                    If = "if",
                    Loop = "loop",
                    Ref = "ref",
                    Align = Align.Left,
                    Bold = "bold",
                    Color = "color",
                    Content = "content",
                    Elements =
                    [
                        new()
                        {
                            Type = ElementalTextContentType.String,
                            AltText = "alt_text",
                            Bold = true,
                            Color = "color",
                            Content = "content",
                            DisableTracking = true,
                            FontSize = "font_size",
                            Highlight = "highlight",
                            Href = "href",
                            Italic = true,
                            Src = "src",
                            Strikethrough = true,
                            Underline = true,
                            Width = "width",
                        },
                    ],
                    FontSize = "font_size",
                    Format = Format.Markdown,
                    Italic = "italic",
                    LineHeight = "line_height",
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
                    Strikethrough = "strikethrough",
                    TextStyle = TextStyle.Text,
                    Underline = "underline",
                    Type = UnionMember0IntersectionMember1Type.Text,
                },
            ],
            FontFamily = "font_family",
            FontSize = "font_size",
            LineHeight = "line_height",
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
            Padding = "padding",
            Raw = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Type = ElementalChannelNodeWithTypeIntersectionMember1Type.Channel,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ElementalChannelNodeWithType>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new ElementalChannelNodeWithType
        {
            Channels = ["string"],
            If = "if",
            Loop = "loop",
            Ref = "ref",
            Channel = "email",
            Elements =
            [
                new UnionMember0()
                {
                    Channels = ["string"],
                    If = "if",
                    Loop = "loop",
                    Ref = "ref",
                    Align = Align.Left,
                    Bold = "bold",
                    Color = "color",
                    Content = "content",
                    Elements =
                    [
                        new()
                        {
                            Type = ElementalTextContentType.String,
                            AltText = "alt_text",
                            Bold = true,
                            Color = "color",
                            Content = "content",
                            DisableTracking = true,
                            FontSize = "font_size",
                            Highlight = "highlight",
                            Href = "href",
                            Italic = true,
                            Src = "src",
                            Strikethrough = true,
                            Underline = true,
                            Width = "width",
                        },
                    ],
                    FontSize = "font_size",
                    Format = Format.Markdown,
                    Italic = "italic",
                    LineHeight = "line_height",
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
                    Strikethrough = "strikethrough",
                    TextStyle = TextStyle.Text,
                    Underline = "underline",
                    Type = UnionMember0IntersectionMember1Type.Text,
                },
            ],
            FontFamily = "font_family",
            FontSize = "font_size",
            LineHeight = "line_height",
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
            Padding = "padding",
            Raw = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Type = ElementalChannelNodeWithTypeIntersectionMember1Type.Channel,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ElementalChannelNodeWithType>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<string> expectedChannels = ["string"];
        string expectedIf = "if";
        string expectedLoop = "loop";
        string expectedRef = "ref";
        string expectedChannel = "email";
        List<ElementalNodeNonChannel> expectedElements =
        [
            new UnionMember0()
            {
                Channels = ["string"],
                If = "if",
                Loop = "loop",
                Ref = "ref",
                Align = Align.Left,
                Bold = "bold",
                Color = "color",
                Content = "content",
                Elements =
                [
                    new()
                    {
                        Type = ElementalTextContentType.String,
                        AltText = "alt_text",
                        Bold = true,
                        Color = "color",
                        Content = "content",
                        DisableTracking = true,
                        FontSize = "font_size",
                        Highlight = "highlight",
                        Href = "href",
                        Italic = true,
                        Src = "src",
                        Strikethrough = true,
                        Underline = true,
                        Width = "width",
                    },
                ],
                FontSize = "font_size",
                Format = Format.Markdown,
                Italic = "italic",
                LineHeight = "line_height",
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
                Strikethrough = "strikethrough",
                TextStyle = TextStyle.Text,
                Underline = "underline",
                Type = UnionMember0IntersectionMember1Type.Text,
            },
        ];
        string expectedFontFamily = "font_family";
        string expectedFontSize = "font_size";
        string expectedLineHeight = "line_height";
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
        string expectedPadding = "padding";
        Dictionary<string, JsonElement> expectedRaw = new()
        {
            { "foo", JsonSerializer.SerializeToElement("bar") },
        };
        ApiEnum<string, ElementalChannelNodeWithTypeIntersectionMember1Type> expectedType =
            ElementalChannelNodeWithTypeIntersectionMember1Type.Channel;

        Assert.NotNull(deserialized.Channels);
        Assert.Equal(expectedChannels.Count, deserialized.Channels.Count);
        for (int i = 0; i < expectedChannels.Count; i++)
        {
            Assert.Equal(expectedChannels[i], deserialized.Channels[i]);
        }
        Assert.Equal(expectedIf, deserialized.If);
        Assert.Equal(expectedLoop, deserialized.Loop);
        Assert.Equal(expectedRef, deserialized.Ref);
        Assert.Equal(expectedChannel, deserialized.Channel);
        Assert.NotNull(deserialized.Elements);
        Assert.Equal(expectedElements.Count, deserialized.Elements.Count);
        for (int i = 0; i < expectedElements.Count; i++)
        {
            Assert.Equal(expectedElements[i], deserialized.Elements[i]);
        }
        Assert.Equal(expectedFontFamily, deserialized.FontFamily);
        Assert.Equal(expectedFontSize, deserialized.FontSize);
        Assert.Equal(expectedLineHeight, deserialized.LineHeight);
        Assert.NotNull(deserialized.Locales);
        Assert.Equal(expectedLocales.Count, deserialized.Locales.Count);
        foreach (var item in expectedLocales)
        {
            Assert.True(deserialized.Locales.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Locales[item.Key]);
        }
        Assert.Equal(expectedPadding, deserialized.Padding);
        Assert.NotNull(deserialized.Raw);
        Assert.Equal(expectedRaw.Count, deserialized.Raw.Count);
        foreach (var item in expectedRaw)
        {
            Assert.True(deserialized.Raw.TryGetValue(item.Key, out var value));

            Assert.True(JsonElement.DeepEquals(value, deserialized.Raw[item.Key]));
        }
        Assert.Equal(expectedType, deserialized.Type);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new ElementalChannelNodeWithType
        {
            Channels = ["string"],
            If = "if",
            Loop = "loop",
            Ref = "ref",
            Channel = "email",
            Elements =
            [
                new UnionMember0()
                {
                    Channels = ["string"],
                    If = "if",
                    Loop = "loop",
                    Ref = "ref",
                    Align = Align.Left,
                    Bold = "bold",
                    Color = "color",
                    Content = "content",
                    Elements =
                    [
                        new()
                        {
                            Type = ElementalTextContentType.String,
                            AltText = "alt_text",
                            Bold = true,
                            Color = "color",
                            Content = "content",
                            DisableTracking = true,
                            FontSize = "font_size",
                            Highlight = "highlight",
                            Href = "href",
                            Italic = true,
                            Src = "src",
                            Strikethrough = true,
                            Underline = true,
                            Width = "width",
                        },
                    ],
                    FontSize = "font_size",
                    Format = Format.Markdown,
                    Italic = "italic",
                    LineHeight = "line_height",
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
                    Strikethrough = "strikethrough",
                    TextStyle = TextStyle.Text,
                    Underline = "underline",
                    Type = UnionMember0IntersectionMember1Type.Text,
                },
            ],
            FontFamily = "font_family",
            FontSize = "font_size",
            LineHeight = "line_height",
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
            Padding = "padding",
            Raw = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Type = ElementalChannelNodeWithTypeIntersectionMember1Type.Channel,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new ElementalChannelNodeWithType
        {
            Channels = ["string"],
            If = "if",
            Loop = "loop",
            Ref = "ref",
            Elements =
            [
                new UnionMember0()
                {
                    Channels = ["string"],
                    If = "if",
                    Loop = "loop",
                    Ref = "ref",
                    Align = Align.Left,
                    Bold = "bold",
                    Color = "color",
                    Content = "content",
                    Elements =
                    [
                        new()
                        {
                            Type = ElementalTextContentType.String,
                            AltText = "alt_text",
                            Bold = true,
                            Color = "color",
                            Content = "content",
                            DisableTracking = true,
                            FontSize = "font_size",
                            Highlight = "highlight",
                            Href = "href",
                            Italic = true,
                            Src = "src",
                            Strikethrough = true,
                            Underline = true,
                            Width = "width",
                        },
                    ],
                    FontSize = "font_size",
                    Format = Format.Markdown,
                    Italic = "italic",
                    LineHeight = "line_height",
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
                    Strikethrough = "strikethrough",
                    TextStyle = TextStyle.Text,
                    Underline = "underline",
                    Type = UnionMember0IntersectionMember1Type.Text,
                },
            ],
            FontFamily = "font_family",
            FontSize = "font_size",
            LineHeight = "line_height",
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
            Padding = "padding",
            Raw = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
        };

        Assert.Null(model.Channel);
        Assert.False(model.RawData.ContainsKey("channel"));
        Assert.Null(model.Type);
        Assert.False(model.RawData.ContainsKey("type"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new ElementalChannelNodeWithType
        {
            Channels = ["string"],
            If = "if",
            Loop = "loop",
            Ref = "ref",
            Elements =
            [
                new UnionMember0()
                {
                    Channels = ["string"],
                    If = "if",
                    Loop = "loop",
                    Ref = "ref",
                    Align = Align.Left,
                    Bold = "bold",
                    Color = "color",
                    Content = "content",
                    Elements =
                    [
                        new()
                        {
                            Type = ElementalTextContentType.String,
                            AltText = "alt_text",
                            Bold = true,
                            Color = "color",
                            Content = "content",
                            DisableTracking = true,
                            FontSize = "font_size",
                            Highlight = "highlight",
                            Href = "href",
                            Italic = true,
                            Src = "src",
                            Strikethrough = true,
                            Underline = true,
                            Width = "width",
                        },
                    ],
                    FontSize = "font_size",
                    Format = Format.Markdown,
                    Italic = "italic",
                    LineHeight = "line_height",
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
                    Strikethrough = "strikethrough",
                    TextStyle = TextStyle.Text,
                    Underline = "underline",
                    Type = UnionMember0IntersectionMember1Type.Text,
                },
            ],
            FontFamily = "font_family",
            FontSize = "font_size",
            LineHeight = "line_height",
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
            Padding = "padding",
            Raw = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new ElementalChannelNodeWithType
        {
            Channels = ["string"],
            If = "if",
            Loop = "loop",
            Ref = "ref",
            Elements =
            [
                new UnionMember0()
                {
                    Channels = ["string"],
                    If = "if",
                    Loop = "loop",
                    Ref = "ref",
                    Align = Align.Left,
                    Bold = "bold",
                    Color = "color",
                    Content = "content",
                    Elements =
                    [
                        new()
                        {
                            Type = ElementalTextContentType.String,
                            AltText = "alt_text",
                            Bold = true,
                            Color = "color",
                            Content = "content",
                            DisableTracking = true,
                            FontSize = "font_size",
                            Highlight = "highlight",
                            Href = "href",
                            Italic = true,
                            Src = "src",
                            Strikethrough = true,
                            Underline = true,
                            Width = "width",
                        },
                    ],
                    FontSize = "font_size",
                    Format = Format.Markdown,
                    Italic = "italic",
                    LineHeight = "line_height",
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
                    Strikethrough = "strikethrough",
                    TextStyle = TextStyle.Text,
                    Underline = "underline",
                    Type = UnionMember0IntersectionMember1Type.Text,
                },
            ],
            FontFamily = "font_family",
            FontSize = "font_size",
            LineHeight = "line_height",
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
            Padding = "padding",
            Raw = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },

            // Null should be interpreted as omitted for these properties
            Channel = null,
            Type = null,
        };

        Assert.Null(model.Channel);
        Assert.False(model.RawData.ContainsKey("channel"));
        Assert.Null(model.Type);
        Assert.False(model.RawData.ContainsKey("type"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new ElementalChannelNodeWithType
        {
            Channels = ["string"],
            If = "if",
            Loop = "loop",
            Ref = "ref",
            Elements =
            [
                new UnionMember0()
                {
                    Channels = ["string"],
                    If = "if",
                    Loop = "loop",
                    Ref = "ref",
                    Align = Align.Left,
                    Bold = "bold",
                    Color = "color",
                    Content = "content",
                    Elements =
                    [
                        new()
                        {
                            Type = ElementalTextContentType.String,
                            AltText = "alt_text",
                            Bold = true,
                            Color = "color",
                            Content = "content",
                            DisableTracking = true,
                            FontSize = "font_size",
                            Highlight = "highlight",
                            Href = "href",
                            Italic = true,
                            Src = "src",
                            Strikethrough = true,
                            Underline = true,
                            Width = "width",
                        },
                    ],
                    FontSize = "font_size",
                    Format = Format.Markdown,
                    Italic = "italic",
                    LineHeight = "line_height",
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
                    Strikethrough = "strikethrough",
                    TextStyle = TextStyle.Text,
                    Underline = "underline",
                    Type = UnionMember0IntersectionMember1Type.Text,
                },
            ],
            FontFamily = "font_family",
            FontSize = "font_size",
            LineHeight = "line_height",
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
            Padding = "padding",
            Raw = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },

            // Null should be interpreted as omitted for these properties
            Channel = null,
            Type = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new ElementalChannelNodeWithType
        {
            Channel = "email",
            Type = ElementalChannelNodeWithTypeIntersectionMember1Type.Channel,
        };

        Assert.Null(model.Channels);
        Assert.False(model.RawData.ContainsKey("channels"));
        Assert.Null(model.If);
        Assert.False(model.RawData.ContainsKey("if"));
        Assert.Null(model.Loop);
        Assert.False(model.RawData.ContainsKey("loop"));
        Assert.Null(model.Ref);
        Assert.False(model.RawData.ContainsKey("ref"));
        Assert.Null(model.Elements);
        Assert.False(model.RawData.ContainsKey("elements"));
        Assert.Null(model.FontFamily);
        Assert.False(model.RawData.ContainsKey("font_family"));
        Assert.Null(model.FontSize);
        Assert.False(model.RawData.ContainsKey("font_size"));
        Assert.Null(model.LineHeight);
        Assert.False(model.RawData.ContainsKey("line_height"));
        Assert.Null(model.Locales);
        Assert.False(model.RawData.ContainsKey("locales"));
        Assert.Null(model.Padding);
        Assert.False(model.RawData.ContainsKey("padding"));
        Assert.Null(model.Raw);
        Assert.False(model.RawData.ContainsKey("raw"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new ElementalChannelNodeWithType
        {
            Channel = "email",
            Type = ElementalChannelNodeWithTypeIntersectionMember1Type.Channel,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new ElementalChannelNodeWithType
        {
            Channel = "email",
            Type = ElementalChannelNodeWithTypeIntersectionMember1Type.Channel,

            Channels = null,
            If = null,
            Loop = null,
            Ref = null,
            Elements = null,
            FontFamily = null,
            FontSize = null,
            LineHeight = null,
            Locales = null,
            Padding = null,
            Raw = null,
        };

        Assert.Null(model.Channels);
        Assert.True(model.RawData.ContainsKey("channels"));
        Assert.Null(model.If);
        Assert.True(model.RawData.ContainsKey("if"));
        Assert.Null(model.Loop);
        Assert.True(model.RawData.ContainsKey("loop"));
        Assert.Null(model.Ref);
        Assert.True(model.RawData.ContainsKey("ref"));
        Assert.Null(model.Elements);
        Assert.True(model.RawData.ContainsKey("elements"));
        Assert.Null(model.FontFamily);
        Assert.True(model.RawData.ContainsKey("font_family"));
        Assert.Null(model.FontSize);
        Assert.True(model.RawData.ContainsKey("font_size"));
        Assert.Null(model.LineHeight);
        Assert.True(model.RawData.ContainsKey("line_height"));
        Assert.Null(model.Locales);
        Assert.True(model.RawData.ContainsKey("locales"));
        Assert.Null(model.Padding);
        Assert.True(model.RawData.ContainsKey("padding"));
        Assert.Null(model.Raw);
        Assert.True(model.RawData.ContainsKey("raw"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new ElementalChannelNodeWithType
        {
            Channel = "email",
            Type = ElementalChannelNodeWithTypeIntersectionMember1Type.Channel,

            Channels = null,
            If = null,
            Loop = null,
            Ref = null,
            Elements = null,
            FontFamily = null,
            FontSize = null,
            LineHeight = null,
            Locales = null,
            Padding = null,
            Raw = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new ElementalChannelNodeWithType
        {
            Channels = ["string"],
            If = "if",
            Loop = "loop",
            Ref = "ref",
            Channel = "email",
            Elements =
            [
                new UnionMember0()
                {
                    Channels = ["string"],
                    If = "if",
                    Loop = "loop",
                    Ref = "ref",
                    Align = Align.Left,
                    Bold = "bold",
                    Color = "color",
                    Content = "content",
                    Elements =
                    [
                        new()
                        {
                            Type = ElementalTextContentType.String,
                            AltText = "alt_text",
                            Bold = true,
                            Color = "color",
                            Content = "content",
                            DisableTracking = true,
                            FontSize = "font_size",
                            Highlight = "highlight",
                            Href = "href",
                            Italic = true,
                            Src = "src",
                            Strikethrough = true,
                            Underline = true,
                            Width = "width",
                        },
                    ],
                    FontSize = "font_size",
                    Format = Format.Markdown,
                    Italic = "italic",
                    LineHeight = "line_height",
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
                    Strikethrough = "strikethrough",
                    TextStyle = TextStyle.Text,
                    Underline = "underline",
                    Type = UnionMember0IntersectionMember1Type.Text,
                },
            ],
            FontFamily = "font_family",
            FontSize = "font_size",
            LineHeight = "line_height",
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
            Padding = "padding",
            Raw = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Type = ElementalChannelNodeWithTypeIntersectionMember1Type.Channel,
        };

        ElementalChannelNodeWithType copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ElementalChannelNodeWithTypeIntersectionMember1Test : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new ElementalChannelNodeWithTypeIntersectionMember1
        {
            Type = ElementalChannelNodeWithTypeIntersectionMember1Type.Channel,
        };

        ApiEnum<string, ElementalChannelNodeWithTypeIntersectionMember1Type> expectedType =
            ElementalChannelNodeWithTypeIntersectionMember1Type.Channel;

        Assert.Equal(expectedType, model.Type);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new ElementalChannelNodeWithTypeIntersectionMember1
        {
            Type = ElementalChannelNodeWithTypeIntersectionMember1Type.Channel,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<ElementalChannelNodeWithTypeIntersectionMember1>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new ElementalChannelNodeWithTypeIntersectionMember1
        {
            Type = ElementalChannelNodeWithTypeIntersectionMember1Type.Channel,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<ElementalChannelNodeWithTypeIntersectionMember1>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        ApiEnum<string, ElementalChannelNodeWithTypeIntersectionMember1Type> expectedType =
            ElementalChannelNodeWithTypeIntersectionMember1Type.Channel;

        Assert.Equal(expectedType, deserialized.Type);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new ElementalChannelNodeWithTypeIntersectionMember1
        {
            Type = ElementalChannelNodeWithTypeIntersectionMember1Type.Channel,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new ElementalChannelNodeWithTypeIntersectionMember1 { };

        Assert.Null(model.Type);
        Assert.False(model.RawData.ContainsKey("type"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new ElementalChannelNodeWithTypeIntersectionMember1 { };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new ElementalChannelNodeWithTypeIntersectionMember1
        {
            // Null should be interpreted as omitted for these properties
            Type = null,
        };

        Assert.Null(model.Type);
        Assert.False(model.RawData.ContainsKey("type"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new ElementalChannelNodeWithTypeIntersectionMember1
        {
            // Null should be interpreted as omitted for these properties
            Type = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new ElementalChannelNodeWithTypeIntersectionMember1
        {
            Type = ElementalChannelNodeWithTypeIntersectionMember1Type.Channel,
        };

        ElementalChannelNodeWithTypeIntersectionMember1 copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ElementalChannelNodeWithTypeIntersectionMember1TypeTest : TestBase
{
    [Theory]
    [InlineData(ElementalChannelNodeWithTypeIntersectionMember1Type.Channel)]
    public void Validation_Works(ElementalChannelNodeWithTypeIntersectionMember1Type rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ElementalChannelNodeWithTypeIntersectionMember1Type> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, ElementalChannelNodeWithTypeIntersectionMember1Type>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<CourierInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(ElementalChannelNodeWithTypeIntersectionMember1Type.Channel)]
    public void SerializationRoundtrip_Works(
        ElementalChannelNodeWithTypeIntersectionMember1Type rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ElementalChannelNodeWithTypeIntersectionMember1Type> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, ElementalChannelNodeWithTypeIntersectionMember1Type>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, ElementalChannelNodeWithTypeIntersectionMember1Type>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, ElementalChannelNodeWithTypeIntersectionMember1Type>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
