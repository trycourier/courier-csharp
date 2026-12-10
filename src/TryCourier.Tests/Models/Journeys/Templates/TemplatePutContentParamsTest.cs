using System;
using System.Collections.Generic;
using System.Text.Json;
using TryCourier.Core;
using TryCourier.Models;
using TryCourier.Models.Journeys.Templates;
using Notifications = TryCourier.Models.Notifications;

namespace TryCourier.Tests.Models.Journeys.Templates;

public class TemplatePutContentParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new TemplatePutContentParams
        {
            TemplateID = "x",
            NotificationID = "x",
            Content = new()
            {
                Elements =
                [
                    new ElementalChannelNodeWithType()
                    {
                        Channels = ["string"],
                        If = "if",
                        Loop = "loop",
                        Ref = "ref",
                        Channel = "email",
                        Elements =
                        [
                            new UnionMember1()
                            {
                                Channels = ["string"],
                                Loop = "loop",
                                Ref = "ref",
                                Title = "Welcome!",
                                Type = UnionMember1IntersectionMember1Type.Meta,
                            },
                            new UnionMember0()
                            {
                                Channels = ["string"],
                                If = "if",
                                Loop = "loop",
                                Ref = "ref",
                                Align = Align.Left,
                                BackgroundColor = "background_color",
                                BorderColor = "border_color",
                                BorderSize = "border_size",
                                Content = "Hello {{data.name}}.",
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
                                                    {
                                                        "foo",
                                                        JsonSerializer.SerializeToElement("bar")
                                                    },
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
                    },
                ],
                Version = "2022-01-01",
            },
            State = Notifications::NotificationTemplateState.Draft,
        };

        string expectedTemplateID = "x";
        string expectedNotificationID = "x";
        TemplatePutContentParamsContent expectedContent = new()
        {
            Elements =
            [
                new ElementalChannelNodeWithType()
                {
                    Channels = ["string"],
                    If = "if",
                    Loop = "loop",
                    Ref = "ref",
                    Channel = "email",
                    Elements =
                    [
                        new UnionMember1()
                        {
                            Channels = ["string"],
                            Loop = "loop",
                            Ref = "ref",
                            Title = "Welcome!",
                            Type = UnionMember1IntersectionMember1Type.Meta,
                        },
                        new UnionMember0()
                        {
                            Channels = ["string"],
                            If = "if",
                            Loop = "loop",
                            Ref = "ref",
                            Align = Align.Left,
                            BackgroundColor = "background_color",
                            BorderColor = "border_color",
                            BorderSize = "border_size",
                            Content = "Hello {{data.name}}.",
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
                },
            ],
            Version = "2022-01-01",
        };
        ApiEnum<string, Notifications::NotificationTemplateState> expectedState =
            Notifications::NotificationTemplateState.Draft;

        Assert.Equal(expectedTemplateID, parameters.TemplateID);
        Assert.Equal(expectedNotificationID, parameters.NotificationID);
        Assert.Equal(expectedContent, parameters.Content);
        Assert.Equal(expectedState, parameters.State);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new TemplatePutContentParams
        {
            TemplateID = "x",
            NotificationID = "x",
            Content = new()
            {
                Elements =
                [
                    new ElementalChannelNodeWithType()
                    {
                        Channels = ["string"],
                        If = "if",
                        Loop = "loop",
                        Ref = "ref",
                        Channel = "email",
                        Elements =
                        [
                            new UnionMember1()
                            {
                                Channels = ["string"],
                                Loop = "loop",
                                Ref = "ref",
                                Title = "Welcome!",
                                Type = UnionMember1IntersectionMember1Type.Meta,
                            },
                            new UnionMember0()
                            {
                                Channels = ["string"],
                                If = "if",
                                Loop = "loop",
                                Ref = "ref",
                                Align = Align.Left,
                                BackgroundColor = "background_color",
                                BorderColor = "border_color",
                                BorderSize = "border_size",
                                Content = "Hello {{data.name}}.",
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
                                                    {
                                                        "foo",
                                                        JsonSerializer.SerializeToElement("bar")
                                                    },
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
                    },
                ],
                Version = "2022-01-01",
            },
        };

        Assert.Null(parameters.State);
        Assert.False(parameters.RawBodyData.ContainsKey("state"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new TemplatePutContentParams
        {
            TemplateID = "x",
            NotificationID = "x",
            Content = new()
            {
                Elements =
                [
                    new ElementalChannelNodeWithType()
                    {
                        Channels = ["string"],
                        If = "if",
                        Loop = "loop",
                        Ref = "ref",
                        Channel = "email",
                        Elements =
                        [
                            new UnionMember1()
                            {
                                Channels = ["string"],
                                Loop = "loop",
                                Ref = "ref",
                                Title = "Welcome!",
                                Type = UnionMember1IntersectionMember1Type.Meta,
                            },
                            new UnionMember0()
                            {
                                Channels = ["string"],
                                If = "if",
                                Loop = "loop",
                                Ref = "ref",
                                Align = Align.Left,
                                BackgroundColor = "background_color",
                                BorderColor = "border_color",
                                BorderSize = "border_size",
                                Content = "Hello {{data.name}}.",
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
                                                    {
                                                        "foo",
                                                        JsonSerializer.SerializeToElement("bar")
                                                    },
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
                    },
                ],
                Version = "2022-01-01",
            },

            // Null should be interpreted as omitted for these properties
            State = null,
        };

        Assert.Null(parameters.State);
        Assert.False(parameters.RawBodyData.ContainsKey("state"));
    }

    [Fact]
    public void Url_Works()
    {
        TemplatePutContentParams parameters = new()
        {
            TemplateID = "x",
            NotificationID = "x",
            Content = new()
            {
                Elements =
                [
                    new ElementalChannelNodeWithType()
                    {
                        Channels = ["string"],
                        If = "if",
                        Loop = "loop",
                        Ref = "ref",
                        Channel = "email",
                        Elements =
                        [
                            new UnionMember1()
                            {
                                Channels = ["string"],
                                Loop = "loop",
                                Ref = "ref",
                                Title = "Welcome!",
                                Type = UnionMember1IntersectionMember1Type.Meta,
                            },
                            new UnionMember0()
                            {
                                Channels = ["string"],
                                If = "if",
                                Loop = "loop",
                                Ref = "ref",
                                Align = Align.Left,
                                BackgroundColor = "background_color",
                                BorderColor = "border_color",
                                BorderSize = "border_size",
                                Content = "Hello {{data.name}}.",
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
                                                    {
                                                        "foo",
                                                        JsonSerializer.SerializeToElement("bar")
                                                    },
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
                    },
                ],
                Version = "2022-01-01",
            },
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://api.courier.com/journeys/x/templates/x/content"),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new TemplatePutContentParams
        {
            TemplateID = "x",
            NotificationID = "x",
            Content = new()
            {
                Elements =
                [
                    new ElementalChannelNodeWithType()
                    {
                        Channels = ["string"],
                        If = "if",
                        Loop = "loop",
                        Ref = "ref",
                        Channel = "email",
                        Elements =
                        [
                            new UnionMember1()
                            {
                                Channels = ["string"],
                                Loop = "loop",
                                Ref = "ref",
                                Title = "Welcome!",
                                Type = UnionMember1IntersectionMember1Type.Meta,
                            },
                            new UnionMember0()
                            {
                                Channels = ["string"],
                                If = "if",
                                Loop = "loop",
                                Ref = "ref",
                                Align = Align.Left,
                                BackgroundColor = "background_color",
                                BorderColor = "border_color",
                                BorderSize = "border_size",
                                Content = "Hello {{data.name}}.",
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
                                                    {
                                                        "foo",
                                                        JsonSerializer.SerializeToElement("bar")
                                                    },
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
                    },
                ],
                Version = "2022-01-01",
            },
            State = Notifications::NotificationTemplateState.Draft,
        };

        TemplatePutContentParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class TemplatePutContentParamsContentTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new TemplatePutContentParamsContent
        {
            Elements =
            [
                new ElementalTextNodeWithType()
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
                    Type = ElementalTextNodeWithTypeIntersectionMember1Type.Text,
                },
            ],
            Version = "version",
        };

        List<ElementalNode> expectedElements =
        [
            new ElementalTextNodeWithType()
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
                Type = ElementalTextNodeWithTypeIntersectionMember1Type.Text,
            },
        ];
        string expectedVersion = "version";

        Assert.Equal(expectedElements.Count, model.Elements.Count);
        for (int i = 0; i < expectedElements.Count; i++)
        {
            Assert.Equal(expectedElements[i], model.Elements[i]);
        }
        Assert.Equal(expectedVersion, model.Version);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new TemplatePutContentParamsContent
        {
            Elements =
            [
                new ElementalTextNodeWithType()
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
                    Type = ElementalTextNodeWithTypeIntersectionMember1Type.Text,
                },
            ],
            Version = "version",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplatePutContentParamsContent>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new TemplatePutContentParamsContent
        {
            Elements =
            [
                new ElementalTextNodeWithType()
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
                    Type = ElementalTextNodeWithTypeIntersectionMember1Type.Text,
                },
            ],
            Version = "version",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplatePutContentParamsContent>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<ElementalNode> expectedElements =
        [
            new ElementalTextNodeWithType()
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
                Type = ElementalTextNodeWithTypeIntersectionMember1Type.Text,
            },
        ];
        string expectedVersion = "version";

        Assert.Equal(expectedElements.Count, deserialized.Elements.Count);
        for (int i = 0; i < expectedElements.Count; i++)
        {
            Assert.Equal(expectedElements[i], deserialized.Elements[i]);
        }
        Assert.Equal(expectedVersion, deserialized.Version);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new TemplatePutContentParamsContent
        {
            Elements =
            [
                new ElementalTextNodeWithType()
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
                    Type = ElementalTextNodeWithTypeIntersectionMember1Type.Text,
                },
            ],
            Version = "version",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new TemplatePutContentParamsContent
        {
            Elements =
            [
                new ElementalTextNodeWithType()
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
                    Type = ElementalTextNodeWithTypeIntersectionMember1Type.Text,
                },
            ],
            Version = "version",
        };

        TemplatePutContentParamsContent copied = new(model);

        Assert.Equal(model, copied);
    }
}
