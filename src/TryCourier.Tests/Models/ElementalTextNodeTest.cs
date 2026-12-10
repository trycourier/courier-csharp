using System.Collections.Generic;
using System.Text.Json;
using TryCourier.Core;
using TryCourier.Exceptions;
using TryCourier.Models;

namespace TryCourier.Tests.Models;

public class ElementalTextNodeTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new ElementalTextNode
        {
            Channels = ["string"],
            If = "if",
            Loop = "loop",
            Ref = "ref",
            Align = Align.Left,
            BackgroundColor = "background_color",
            BorderColor = "border_color",
            BorderSize = "border_size",
            Content = "content",
            Elements =
            [
                new()
                {
                    Type = ElementalTextContentType.String,
                    AltText = "alt_text",
                    BackgroundColor = "background_color",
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
            TextStyle = TextStyle.Text,
        };

        List<string> expectedChannels = ["string"];
        string expectedIf = "if";
        string expectedLoop = "loop";
        string expectedRef = "ref";
        ApiEnum<string, Align> expectedAlign = Align.Left;
        string expectedBackgroundColor = "background_color";
        string expectedBorderColor = "border_color";
        string expectedBorderSize = "border_size";
        string expectedContent = "content";
        List<ElementalTextContent> expectedElements =
        [
            new()
            {
                Type = ElementalTextContentType.String,
                AltText = "alt_text",
                BackgroundColor = "background_color",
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
        ];
        string expectedFontSize = "font_size";
        ApiEnum<string, Format> expectedFormat = Format.Markdown;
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
        ApiEnum<string, TextStyle> expectedTextStyle = TextStyle.Text;

        Assert.NotNull(model.Channels);
        Assert.Equal(expectedChannels.Count, model.Channels.Count);
        for (int i = 0; i < expectedChannels.Count; i++)
        {
            Assert.Equal(expectedChannels[i], model.Channels[i]);
        }
        Assert.Equal(expectedIf, model.If);
        Assert.Equal(expectedLoop, model.Loop);
        Assert.Equal(expectedRef, model.Ref);
        Assert.Equal(expectedAlign, model.Align);
        Assert.Equal(expectedBackgroundColor, model.BackgroundColor);
        Assert.Equal(expectedBorderColor, model.BorderColor);
        Assert.Equal(expectedBorderSize, model.BorderSize);
        Assert.Equal(expectedContent, model.Content);
        Assert.NotNull(model.Elements);
        Assert.Equal(expectedElements.Count, model.Elements.Count);
        for (int i = 0; i < expectedElements.Count; i++)
        {
            Assert.Equal(expectedElements[i], model.Elements[i]);
        }
        Assert.Equal(expectedFontSize, model.FontSize);
        Assert.Equal(expectedFormat, model.Format);
        Assert.Equal(expectedLineHeight, model.LineHeight);
        Assert.NotNull(model.Locales);
        Assert.Equal(expectedLocales.Count, model.Locales.Count);
        foreach (var item in expectedLocales)
        {
            Assert.True(model.Locales.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Locales[item.Key]);
        }
        Assert.Equal(expectedPadding, model.Padding);
        Assert.Equal(expectedTextStyle, model.TextStyle);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new ElementalTextNode
        {
            Channels = ["string"],
            If = "if",
            Loop = "loop",
            Ref = "ref",
            Align = Align.Left,
            BackgroundColor = "background_color",
            BorderColor = "border_color",
            BorderSize = "border_size",
            Content = "content",
            Elements =
            [
                new()
                {
                    Type = ElementalTextContentType.String,
                    AltText = "alt_text",
                    BackgroundColor = "background_color",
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
            TextStyle = TextStyle.Text,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ElementalTextNode>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new ElementalTextNode
        {
            Channels = ["string"],
            If = "if",
            Loop = "loop",
            Ref = "ref",
            Align = Align.Left,
            BackgroundColor = "background_color",
            BorderColor = "border_color",
            BorderSize = "border_size",
            Content = "content",
            Elements =
            [
                new()
                {
                    Type = ElementalTextContentType.String,
                    AltText = "alt_text",
                    BackgroundColor = "background_color",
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
            TextStyle = TextStyle.Text,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ElementalTextNode>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<string> expectedChannels = ["string"];
        string expectedIf = "if";
        string expectedLoop = "loop";
        string expectedRef = "ref";
        ApiEnum<string, Align> expectedAlign = Align.Left;
        string expectedBackgroundColor = "background_color";
        string expectedBorderColor = "border_color";
        string expectedBorderSize = "border_size";
        string expectedContent = "content";
        List<ElementalTextContent> expectedElements =
        [
            new()
            {
                Type = ElementalTextContentType.String,
                AltText = "alt_text",
                BackgroundColor = "background_color",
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
        ];
        string expectedFontSize = "font_size";
        ApiEnum<string, Format> expectedFormat = Format.Markdown;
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
        ApiEnum<string, TextStyle> expectedTextStyle = TextStyle.Text;

        Assert.NotNull(deserialized.Channels);
        Assert.Equal(expectedChannels.Count, deserialized.Channels.Count);
        for (int i = 0; i < expectedChannels.Count; i++)
        {
            Assert.Equal(expectedChannels[i], deserialized.Channels[i]);
        }
        Assert.Equal(expectedIf, deserialized.If);
        Assert.Equal(expectedLoop, deserialized.Loop);
        Assert.Equal(expectedRef, deserialized.Ref);
        Assert.Equal(expectedAlign, deserialized.Align);
        Assert.Equal(expectedBackgroundColor, deserialized.BackgroundColor);
        Assert.Equal(expectedBorderColor, deserialized.BorderColor);
        Assert.Equal(expectedBorderSize, deserialized.BorderSize);
        Assert.Equal(expectedContent, deserialized.Content);
        Assert.NotNull(deserialized.Elements);
        Assert.Equal(expectedElements.Count, deserialized.Elements.Count);
        for (int i = 0; i < expectedElements.Count; i++)
        {
            Assert.Equal(expectedElements[i], deserialized.Elements[i]);
        }
        Assert.Equal(expectedFontSize, deserialized.FontSize);
        Assert.Equal(expectedFormat, deserialized.Format);
        Assert.Equal(expectedLineHeight, deserialized.LineHeight);
        Assert.NotNull(deserialized.Locales);
        Assert.Equal(expectedLocales.Count, deserialized.Locales.Count);
        foreach (var item in expectedLocales)
        {
            Assert.True(deserialized.Locales.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Locales[item.Key]);
        }
        Assert.Equal(expectedPadding, deserialized.Padding);
        Assert.Equal(expectedTextStyle, deserialized.TextStyle);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new ElementalTextNode
        {
            Channels = ["string"],
            If = "if",
            Loop = "loop",
            Ref = "ref",
            Align = Align.Left,
            BackgroundColor = "background_color",
            BorderColor = "border_color",
            BorderSize = "border_size",
            Content = "content",
            Elements =
            [
                new()
                {
                    Type = ElementalTextContentType.String,
                    AltText = "alt_text",
                    BackgroundColor = "background_color",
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
            TextStyle = TextStyle.Text,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new ElementalTextNode
        {
            Channels = ["string"],
            If = "if",
            Loop = "loop",
            Ref = "ref",
            BackgroundColor = "background_color",
            BorderColor = "border_color",
            BorderSize = "border_size",
            Elements =
            [
                new()
                {
                    Type = ElementalTextContentType.String,
                    AltText = "alt_text",
                    BackgroundColor = "background_color",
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
        };

        Assert.Null(model.Align);
        Assert.False(model.RawData.ContainsKey("align"));
        Assert.Null(model.Content);
        Assert.False(model.RawData.ContainsKey("content"));
        Assert.Null(model.TextStyle);
        Assert.False(model.RawData.ContainsKey("text_style"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new ElementalTextNode
        {
            Channels = ["string"],
            If = "if",
            Loop = "loop",
            Ref = "ref",
            BackgroundColor = "background_color",
            BorderColor = "border_color",
            BorderSize = "border_size",
            Elements =
            [
                new()
                {
                    Type = ElementalTextContentType.String,
                    AltText = "alt_text",
                    BackgroundColor = "background_color",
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
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new ElementalTextNode
        {
            Channels = ["string"],
            If = "if",
            Loop = "loop",
            Ref = "ref",
            BackgroundColor = "background_color",
            BorderColor = "border_color",
            BorderSize = "border_size",
            Elements =
            [
                new()
                {
                    Type = ElementalTextContentType.String,
                    AltText = "alt_text",
                    BackgroundColor = "background_color",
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

            // Null should be interpreted as omitted for these properties
            Align = null,
            Content = null,
            TextStyle = null,
        };

        Assert.Null(model.Align);
        Assert.False(model.RawData.ContainsKey("align"));
        Assert.Null(model.Content);
        Assert.False(model.RawData.ContainsKey("content"));
        Assert.Null(model.TextStyle);
        Assert.False(model.RawData.ContainsKey("text_style"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new ElementalTextNode
        {
            Channels = ["string"],
            If = "if",
            Loop = "loop",
            Ref = "ref",
            BackgroundColor = "background_color",
            BorderColor = "border_color",
            BorderSize = "border_size",
            Elements =
            [
                new()
                {
                    Type = ElementalTextContentType.String,
                    AltText = "alt_text",
                    BackgroundColor = "background_color",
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

            // Null should be interpreted as omitted for these properties
            Align = null,
            Content = null,
            TextStyle = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new ElementalTextNode
        {
            Align = Align.Left,
            Content = "content",
            TextStyle = TextStyle.Text,
        };

        Assert.Null(model.Channels);
        Assert.False(model.RawData.ContainsKey("channels"));
        Assert.Null(model.If);
        Assert.False(model.RawData.ContainsKey("if"));
        Assert.Null(model.Loop);
        Assert.False(model.RawData.ContainsKey("loop"));
        Assert.Null(model.Ref);
        Assert.False(model.RawData.ContainsKey("ref"));
        Assert.Null(model.BackgroundColor);
        Assert.False(model.RawData.ContainsKey("background_color"));
        Assert.Null(model.BorderColor);
        Assert.False(model.RawData.ContainsKey("border_color"));
        Assert.Null(model.BorderSize);
        Assert.False(model.RawData.ContainsKey("border_size"));
        Assert.Null(model.Elements);
        Assert.False(model.RawData.ContainsKey("elements"));
        Assert.Null(model.FontSize);
        Assert.False(model.RawData.ContainsKey("font_size"));
        Assert.Null(model.Format);
        Assert.False(model.RawData.ContainsKey("format"));
        Assert.Null(model.LineHeight);
        Assert.False(model.RawData.ContainsKey("line_height"));
        Assert.Null(model.Locales);
        Assert.False(model.RawData.ContainsKey("locales"));
        Assert.Null(model.Padding);
        Assert.False(model.RawData.ContainsKey("padding"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new ElementalTextNode
        {
            Align = Align.Left,
            Content = "content",
            TextStyle = TextStyle.Text,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new ElementalTextNode
        {
            Align = Align.Left,
            Content = "content",
            TextStyle = TextStyle.Text,

            Channels = null,
            If = null,
            Loop = null,
            Ref = null,
            BackgroundColor = null,
            BorderColor = null,
            BorderSize = null,
            Elements = null,
            FontSize = null,
            Format = null,
            LineHeight = null,
            Locales = null,
            Padding = null,
        };

        Assert.Null(model.Channels);
        Assert.True(model.RawData.ContainsKey("channels"));
        Assert.Null(model.If);
        Assert.True(model.RawData.ContainsKey("if"));
        Assert.Null(model.Loop);
        Assert.True(model.RawData.ContainsKey("loop"));
        Assert.Null(model.Ref);
        Assert.True(model.RawData.ContainsKey("ref"));
        Assert.Null(model.BackgroundColor);
        Assert.True(model.RawData.ContainsKey("background_color"));
        Assert.Null(model.BorderColor);
        Assert.True(model.RawData.ContainsKey("border_color"));
        Assert.Null(model.BorderSize);
        Assert.True(model.RawData.ContainsKey("border_size"));
        Assert.Null(model.Elements);
        Assert.True(model.RawData.ContainsKey("elements"));
        Assert.Null(model.FontSize);
        Assert.True(model.RawData.ContainsKey("font_size"));
        Assert.Null(model.Format);
        Assert.True(model.RawData.ContainsKey("format"));
        Assert.Null(model.LineHeight);
        Assert.True(model.RawData.ContainsKey("line_height"));
        Assert.Null(model.Locales);
        Assert.True(model.RawData.ContainsKey("locales"));
        Assert.Null(model.Padding);
        Assert.True(model.RawData.ContainsKey("padding"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new ElementalTextNode
        {
            Align = Align.Left,
            Content = "content",
            TextStyle = TextStyle.Text,

            Channels = null,
            If = null,
            Loop = null,
            Ref = null,
            BackgroundColor = null,
            BorderColor = null,
            BorderSize = null,
            Elements = null,
            FontSize = null,
            Format = null,
            LineHeight = null,
            Locales = null,
            Padding = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new ElementalTextNode
        {
            Channels = ["string"],
            If = "if",
            Loop = "loop",
            Ref = "ref",
            Align = Align.Left,
            BackgroundColor = "background_color",
            BorderColor = "border_color",
            BorderSize = "border_size",
            Content = "content",
            Elements =
            [
                new()
                {
                    Type = ElementalTextContentType.String,
                    AltText = "alt_text",
                    BackgroundColor = "background_color",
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
            TextStyle = TextStyle.Text,
        };

        ElementalTextNode copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ElementalTextNodeIntersectionMember1Test : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new ElementalTextNodeIntersectionMember1
        {
            Align = Align.Left,
            BackgroundColor = "background_color",
            BorderColor = "border_color",
            BorderSize = "border_size",
            Content = "content",
            Elements =
            [
                new()
                {
                    Type = ElementalTextContentType.String,
                    AltText = "alt_text",
                    BackgroundColor = "background_color",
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
            TextStyle = TextStyle.Text,
        };

        ApiEnum<string, Align> expectedAlign = Align.Left;
        string expectedBackgroundColor = "background_color";
        string expectedBorderColor = "border_color";
        string expectedBorderSize = "border_size";
        string expectedContent = "content";
        List<ElementalTextContent> expectedElements =
        [
            new()
            {
                Type = ElementalTextContentType.String,
                AltText = "alt_text",
                BackgroundColor = "background_color",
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
        ];
        string expectedFontSize = "font_size";
        ApiEnum<string, Format> expectedFormat = Format.Markdown;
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
        ApiEnum<string, TextStyle> expectedTextStyle = TextStyle.Text;

        Assert.Equal(expectedAlign, model.Align);
        Assert.Equal(expectedBackgroundColor, model.BackgroundColor);
        Assert.Equal(expectedBorderColor, model.BorderColor);
        Assert.Equal(expectedBorderSize, model.BorderSize);
        Assert.Equal(expectedContent, model.Content);
        Assert.NotNull(model.Elements);
        Assert.Equal(expectedElements.Count, model.Elements.Count);
        for (int i = 0; i < expectedElements.Count; i++)
        {
            Assert.Equal(expectedElements[i], model.Elements[i]);
        }
        Assert.Equal(expectedFontSize, model.FontSize);
        Assert.Equal(expectedFormat, model.Format);
        Assert.Equal(expectedLineHeight, model.LineHeight);
        Assert.NotNull(model.Locales);
        Assert.Equal(expectedLocales.Count, model.Locales.Count);
        foreach (var item in expectedLocales)
        {
            Assert.True(model.Locales.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Locales[item.Key]);
        }
        Assert.Equal(expectedPadding, model.Padding);
        Assert.Equal(expectedTextStyle, model.TextStyle);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new ElementalTextNodeIntersectionMember1
        {
            Align = Align.Left,
            BackgroundColor = "background_color",
            BorderColor = "border_color",
            BorderSize = "border_size",
            Content = "content",
            Elements =
            [
                new()
                {
                    Type = ElementalTextContentType.String,
                    AltText = "alt_text",
                    BackgroundColor = "background_color",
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
            TextStyle = TextStyle.Text,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ElementalTextNodeIntersectionMember1>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new ElementalTextNodeIntersectionMember1
        {
            Align = Align.Left,
            BackgroundColor = "background_color",
            BorderColor = "border_color",
            BorderSize = "border_size",
            Content = "content",
            Elements =
            [
                new()
                {
                    Type = ElementalTextContentType.String,
                    AltText = "alt_text",
                    BackgroundColor = "background_color",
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
            TextStyle = TextStyle.Text,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ElementalTextNodeIntersectionMember1>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        ApiEnum<string, Align> expectedAlign = Align.Left;
        string expectedBackgroundColor = "background_color";
        string expectedBorderColor = "border_color";
        string expectedBorderSize = "border_size";
        string expectedContent = "content";
        List<ElementalTextContent> expectedElements =
        [
            new()
            {
                Type = ElementalTextContentType.String,
                AltText = "alt_text",
                BackgroundColor = "background_color",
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
        ];
        string expectedFontSize = "font_size";
        ApiEnum<string, Format> expectedFormat = Format.Markdown;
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
        ApiEnum<string, TextStyle> expectedTextStyle = TextStyle.Text;

        Assert.Equal(expectedAlign, deserialized.Align);
        Assert.Equal(expectedBackgroundColor, deserialized.BackgroundColor);
        Assert.Equal(expectedBorderColor, deserialized.BorderColor);
        Assert.Equal(expectedBorderSize, deserialized.BorderSize);
        Assert.Equal(expectedContent, deserialized.Content);
        Assert.NotNull(deserialized.Elements);
        Assert.Equal(expectedElements.Count, deserialized.Elements.Count);
        for (int i = 0; i < expectedElements.Count; i++)
        {
            Assert.Equal(expectedElements[i], deserialized.Elements[i]);
        }
        Assert.Equal(expectedFontSize, deserialized.FontSize);
        Assert.Equal(expectedFormat, deserialized.Format);
        Assert.Equal(expectedLineHeight, deserialized.LineHeight);
        Assert.NotNull(deserialized.Locales);
        Assert.Equal(expectedLocales.Count, deserialized.Locales.Count);
        foreach (var item in expectedLocales)
        {
            Assert.True(deserialized.Locales.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Locales[item.Key]);
        }
        Assert.Equal(expectedPadding, deserialized.Padding);
        Assert.Equal(expectedTextStyle, deserialized.TextStyle);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new ElementalTextNodeIntersectionMember1
        {
            Align = Align.Left,
            BackgroundColor = "background_color",
            BorderColor = "border_color",
            BorderSize = "border_size",
            Content = "content",
            Elements =
            [
                new()
                {
                    Type = ElementalTextContentType.String,
                    AltText = "alt_text",
                    BackgroundColor = "background_color",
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
            TextStyle = TextStyle.Text,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new ElementalTextNodeIntersectionMember1
        {
            BackgroundColor = "background_color",
            BorderColor = "border_color",
            BorderSize = "border_size",
            Elements =
            [
                new()
                {
                    Type = ElementalTextContentType.String,
                    AltText = "alt_text",
                    BackgroundColor = "background_color",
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
            TextStyle = TextStyle.Text,
        };

        Assert.Null(model.Align);
        Assert.False(model.RawData.ContainsKey("align"));
        Assert.Null(model.Content);
        Assert.False(model.RawData.ContainsKey("content"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new ElementalTextNodeIntersectionMember1
        {
            BackgroundColor = "background_color",
            BorderColor = "border_color",
            BorderSize = "border_size",
            Elements =
            [
                new()
                {
                    Type = ElementalTextContentType.String,
                    AltText = "alt_text",
                    BackgroundColor = "background_color",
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
            TextStyle = TextStyle.Text,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new ElementalTextNodeIntersectionMember1
        {
            BackgroundColor = "background_color",
            BorderColor = "border_color",
            BorderSize = "border_size",
            Elements =
            [
                new()
                {
                    Type = ElementalTextContentType.String,
                    AltText = "alt_text",
                    BackgroundColor = "background_color",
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
            TextStyle = TextStyle.Text,

            // Null should be interpreted as omitted for these properties
            Align = null,
            Content = null,
        };

        Assert.Null(model.Align);
        Assert.False(model.RawData.ContainsKey("align"));
        Assert.Null(model.Content);
        Assert.False(model.RawData.ContainsKey("content"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new ElementalTextNodeIntersectionMember1
        {
            BackgroundColor = "background_color",
            BorderColor = "border_color",
            BorderSize = "border_size",
            Elements =
            [
                new()
                {
                    Type = ElementalTextContentType.String,
                    AltText = "alt_text",
                    BackgroundColor = "background_color",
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
            TextStyle = TextStyle.Text,

            // Null should be interpreted as omitted for these properties
            Align = null,
            Content = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new ElementalTextNodeIntersectionMember1
        {
            Align = Align.Left,
            Content = "content",
        };

        Assert.Null(model.BackgroundColor);
        Assert.False(model.RawData.ContainsKey("background_color"));
        Assert.Null(model.BorderColor);
        Assert.False(model.RawData.ContainsKey("border_color"));
        Assert.Null(model.BorderSize);
        Assert.False(model.RawData.ContainsKey("border_size"));
        Assert.Null(model.Elements);
        Assert.False(model.RawData.ContainsKey("elements"));
        Assert.Null(model.FontSize);
        Assert.False(model.RawData.ContainsKey("font_size"));
        Assert.Null(model.Format);
        Assert.False(model.RawData.ContainsKey("format"));
        Assert.Null(model.LineHeight);
        Assert.False(model.RawData.ContainsKey("line_height"));
        Assert.Null(model.Locales);
        Assert.False(model.RawData.ContainsKey("locales"));
        Assert.Null(model.Padding);
        Assert.False(model.RawData.ContainsKey("padding"));
        Assert.Null(model.TextStyle);
        Assert.False(model.RawData.ContainsKey("text_style"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new ElementalTextNodeIntersectionMember1
        {
            Align = Align.Left,
            Content = "content",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new ElementalTextNodeIntersectionMember1
        {
            Align = Align.Left,
            Content = "content",

            BackgroundColor = null,
            BorderColor = null,
            BorderSize = null,
            Elements = null,
            FontSize = null,
            Format = null,
            LineHeight = null,
            Locales = null,
            Padding = null,
            TextStyle = null,
        };

        Assert.Null(model.BackgroundColor);
        Assert.True(model.RawData.ContainsKey("background_color"));
        Assert.Null(model.BorderColor);
        Assert.True(model.RawData.ContainsKey("border_color"));
        Assert.Null(model.BorderSize);
        Assert.True(model.RawData.ContainsKey("border_size"));
        Assert.Null(model.Elements);
        Assert.True(model.RawData.ContainsKey("elements"));
        Assert.Null(model.FontSize);
        Assert.True(model.RawData.ContainsKey("font_size"));
        Assert.Null(model.Format);
        Assert.True(model.RawData.ContainsKey("format"));
        Assert.Null(model.LineHeight);
        Assert.True(model.RawData.ContainsKey("line_height"));
        Assert.Null(model.Locales);
        Assert.True(model.RawData.ContainsKey("locales"));
        Assert.Null(model.Padding);
        Assert.True(model.RawData.ContainsKey("padding"));
        Assert.Null(model.TextStyle);
        Assert.True(model.RawData.ContainsKey("text_style"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new ElementalTextNodeIntersectionMember1
        {
            Align = Align.Left,
            Content = "content",

            BackgroundColor = null,
            BorderColor = null,
            BorderSize = null,
            Elements = null,
            FontSize = null,
            Format = null,
            LineHeight = null,
            Locales = null,
            Padding = null,
            TextStyle = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new ElementalTextNodeIntersectionMember1
        {
            Align = Align.Left,
            BackgroundColor = "background_color",
            BorderColor = "border_color",
            BorderSize = "border_size",
            Content = "content",
            Elements =
            [
                new()
                {
                    Type = ElementalTextContentType.String,
                    AltText = "alt_text",
                    BackgroundColor = "background_color",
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
            TextStyle = TextStyle.Text,
        };

        ElementalTextNodeIntersectionMember1 copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class AlignTest : TestBase
{
    [Theory]
    [InlineData(Align.Left)]
    [InlineData(Align.Center)]
    [InlineData(Align.Right)]
    [InlineData(Align.Full)]
    public void Validation_Works(Align rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Align> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Align>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<CourierInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Align.Left)]
    [InlineData(Align.Center)]
    [InlineData(Align.Right)]
    [InlineData(Align.Full)]
    public void SerializationRoundtrip_Works(Align rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Align> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Align>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Align>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Align>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class FormatTest : TestBase
{
    [Theory]
    [InlineData(Format.Markdown)]
    public void Validation_Works(Format rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Format> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Format>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<CourierInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Format.Markdown)]
    public void SerializationRoundtrip_Works(Format rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Format> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Format>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Format>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Format>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
