using System;
using System.Collections.Generic;
using System.Text.Json;
using TryCourier.Core;
using TryCourier.Models.Notifications;
using Models = TryCourier.Models;

namespace TryCourier.Tests.Models.Notifications;

public class NotificationPutContentParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new NotificationPutContentParams
        {
            ID = "id",
            Content = new()
            {
                Elements =
                [
                    new Models::ElementalChannelNodeWithType()
                    {
                        Channels = ["string"],
                        If = "if",
                        Loop = "loop",
                        Ref = "ref",
                        Channel = "email",
                        Elements =
                        [
                            new Models::UnionMember1()
                            {
                                Channels = ["string"],
                                Loop = "loop",
                                Ref = "ref",
                                Title = "Welcome!",
                                Type = Models::UnionMember1IntersectionMember1Type.Meta,
                            },
                            new Models::UnionMember0()
                            {
                                Channels = ["string"],
                                If = "if",
                                Loop = "loop",
                                Ref = "ref",
                                Align = Models::Align.Left,
                                BackgroundColor = "background_color",
                                BorderColor = "border_color",
                                BorderSize = "border_size",
                                Content = "Hello {{data.name}}.",
                                Elements =
                                [
                                    new()
                                    {
                                        Type = Models::ElementalTextContentType.String,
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
                                Format = Models::Format.Markdown,
                                LineHeight = "line_height",
                                Locales = new Dictionary<string, Models::LocalesItem>()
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
                                TextStyle = Models::TextStyle.Text,
                                Type = Models::UnionMember0IntersectionMember1Type.Text,
                            },
                        ],
                        FontFamily = "font_family",
                        FontSize = "font_size",
                        LineHeight = "line_height",
                        Locales = new Dictionary<string, Models::LocalesItem>()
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
                        Type = Models::ElementalChannelNodeWithTypeIntersectionMember1Type.Channel,
                    },
                ],
                Version = "2022-01-01",
            },
            State = NotificationTemplateState.Draft,
        };

        string expectedID = "id";
        Content expectedContent = new()
        {
            Elements =
            [
                new Models::ElementalChannelNodeWithType()
                {
                    Channels = ["string"],
                    If = "if",
                    Loop = "loop",
                    Ref = "ref",
                    Channel = "email",
                    Elements =
                    [
                        new Models::UnionMember1()
                        {
                            Channels = ["string"],
                            Loop = "loop",
                            Ref = "ref",
                            Title = "Welcome!",
                            Type = Models::UnionMember1IntersectionMember1Type.Meta,
                        },
                        new Models::UnionMember0()
                        {
                            Channels = ["string"],
                            If = "if",
                            Loop = "loop",
                            Ref = "ref",
                            Align = Models::Align.Left,
                            BackgroundColor = "background_color",
                            BorderColor = "border_color",
                            BorderSize = "border_size",
                            Content = "Hello {{data.name}}.",
                            Elements =
                            [
                                new()
                                {
                                    Type = Models::ElementalTextContentType.String,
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
                            Format = Models::Format.Markdown,
                            LineHeight = "line_height",
                            Locales = new Dictionary<string, Models::LocalesItem>()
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
                            TextStyle = Models::TextStyle.Text,
                            Type = Models::UnionMember0IntersectionMember1Type.Text,
                        },
                    ],
                    FontFamily = "font_family",
                    FontSize = "font_size",
                    LineHeight = "line_height",
                    Locales = new Dictionary<string, Models::LocalesItem>()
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
                    Type = Models::ElementalChannelNodeWithTypeIntersectionMember1Type.Channel,
                },
            ],
            Version = "2022-01-01",
        };
        ApiEnum<string, NotificationTemplateState> expectedState = NotificationTemplateState.Draft;

        Assert.Equal(expectedID, parameters.ID);
        Assert.Equal(expectedContent, parameters.Content);
        Assert.Equal(expectedState, parameters.State);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new NotificationPutContentParams
        {
            ID = "id",
            Content = new()
            {
                Elements =
                [
                    new Models::ElementalChannelNodeWithType()
                    {
                        Channels = ["string"],
                        If = "if",
                        Loop = "loop",
                        Ref = "ref",
                        Channel = "email",
                        Elements =
                        [
                            new Models::UnionMember1()
                            {
                                Channels = ["string"],
                                Loop = "loop",
                                Ref = "ref",
                                Title = "Welcome!",
                                Type = Models::UnionMember1IntersectionMember1Type.Meta,
                            },
                            new Models::UnionMember0()
                            {
                                Channels = ["string"],
                                If = "if",
                                Loop = "loop",
                                Ref = "ref",
                                Align = Models::Align.Left,
                                BackgroundColor = "background_color",
                                BorderColor = "border_color",
                                BorderSize = "border_size",
                                Content = "Hello {{data.name}}.",
                                Elements =
                                [
                                    new()
                                    {
                                        Type = Models::ElementalTextContentType.String,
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
                                Format = Models::Format.Markdown,
                                LineHeight = "line_height",
                                Locales = new Dictionary<string, Models::LocalesItem>()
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
                                TextStyle = Models::TextStyle.Text,
                                Type = Models::UnionMember0IntersectionMember1Type.Text,
                            },
                        ],
                        FontFamily = "font_family",
                        FontSize = "font_size",
                        LineHeight = "line_height",
                        Locales = new Dictionary<string, Models::LocalesItem>()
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
                        Type = Models::ElementalChannelNodeWithTypeIntersectionMember1Type.Channel,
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
        var parameters = new NotificationPutContentParams
        {
            ID = "id",
            Content = new()
            {
                Elements =
                [
                    new Models::ElementalChannelNodeWithType()
                    {
                        Channels = ["string"],
                        If = "if",
                        Loop = "loop",
                        Ref = "ref",
                        Channel = "email",
                        Elements =
                        [
                            new Models::UnionMember1()
                            {
                                Channels = ["string"],
                                Loop = "loop",
                                Ref = "ref",
                                Title = "Welcome!",
                                Type = Models::UnionMember1IntersectionMember1Type.Meta,
                            },
                            new Models::UnionMember0()
                            {
                                Channels = ["string"],
                                If = "if",
                                Loop = "loop",
                                Ref = "ref",
                                Align = Models::Align.Left,
                                BackgroundColor = "background_color",
                                BorderColor = "border_color",
                                BorderSize = "border_size",
                                Content = "Hello {{data.name}}.",
                                Elements =
                                [
                                    new()
                                    {
                                        Type = Models::ElementalTextContentType.String,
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
                                Format = Models::Format.Markdown,
                                LineHeight = "line_height",
                                Locales = new Dictionary<string, Models::LocalesItem>()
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
                                TextStyle = Models::TextStyle.Text,
                                Type = Models::UnionMember0IntersectionMember1Type.Text,
                            },
                        ],
                        FontFamily = "font_family",
                        FontSize = "font_size",
                        LineHeight = "line_height",
                        Locales = new Dictionary<string, Models::LocalesItem>()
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
                        Type = Models::ElementalChannelNodeWithTypeIntersectionMember1Type.Channel,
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
        NotificationPutContentParams parameters = new()
        {
            ID = "id",
            Content = new()
            {
                Elements =
                [
                    new Models::ElementalChannelNodeWithType()
                    {
                        Channels = ["string"],
                        If = "if",
                        Loop = "loop",
                        Ref = "ref",
                        Channel = "email",
                        Elements =
                        [
                            new Models::UnionMember1()
                            {
                                Channels = ["string"],
                                Loop = "loop",
                                Ref = "ref",
                                Title = "Welcome!",
                                Type = Models::UnionMember1IntersectionMember1Type.Meta,
                            },
                            new Models::UnionMember0()
                            {
                                Channels = ["string"],
                                If = "if",
                                Loop = "loop",
                                Ref = "ref",
                                Align = Models::Align.Left,
                                BackgroundColor = "background_color",
                                BorderColor = "border_color",
                                BorderSize = "border_size",
                                Content = "Hello {{data.name}}.",
                                Elements =
                                [
                                    new()
                                    {
                                        Type = Models::ElementalTextContentType.String,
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
                                Format = Models::Format.Markdown,
                                LineHeight = "line_height",
                                Locales = new Dictionary<string, Models::LocalesItem>()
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
                                TextStyle = Models::TextStyle.Text,
                                Type = Models::UnionMember0IntersectionMember1Type.Text,
                            },
                        ],
                        FontFamily = "font_family",
                        FontSize = "font_size",
                        LineHeight = "line_height",
                        Locales = new Dictionary<string, Models::LocalesItem>()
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
                        Type = Models::ElementalChannelNodeWithTypeIntersectionMember1Type.Channel,
                    },
                ],
                Version = "2022-01-01",
            },
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(new Uri("https://api.courier.com/notifications/id/content"), url)
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new NotificationPutContentParams
        {
            ID = "id",
            Content = new()
            {
                Elements =
                [
                    new Models::ElementalChannelNodeWithType()
                    {
                        Channels = ["string"],
                        If = "if",
                        Loop = "loop",
                        Ref = "ref",
                        Channel = "email",
                        Elements =
                        [
                            new Models::UnionMember1()
                            {
                                Channels = ["string"],
                                Loop = "loop",
                                Ref = "ref",
                                Title = "Welcome!",
                                Type = Models::UnionMember1IntersectionMember1Type.Meta,
                            },
                            new Models::UnionMember0()
                            {
                                Channels = ["string"],
                                If = "if",
                                Loop = "loop",
                                Ref = "ref",
                                Align = Models::Align.Left,
                                BackgroundColor = "background_color",
                                BorderColor = "border_color",
                                BorderSize = "border_size",
                                Content = "Hello {{data.name}}.",
                                Elements =
                                [
                                    new()
                                    {
                                        Type = Models::ElementalTextContentType.String,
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
                                Format = Models::Format.Markdown,
                                LineHeight = "line_height",
                                Locales = new Dictionary<string, Models::LocalesItem>()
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
                                TextStyle = Models::TextStyle.Text,
                                Type = Models::UnionMember0IntersectionMember1Type.Text,
                            },
                        ],
                        FontFamily = "font_family",
                        FontSize = "font_size",
                        LineHeight = "line_height",
                        Locales = new Dictionary<string, Models::LocalesItem>()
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
                        Type = Models::ElementalChannelNodeWithTypeIntersectionMember1Type.Channel,
                    },
                ],
                Version = "2022-01-01",
            },
            State = NotificationTemplateState.Draft,
        };

        NotificationPutContentParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class ContentTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Content
        {
            Elements =
            [
                new Models::ElementalTextNodeWithType()
                {
                    Channels = ["string"],
                    If = "if",
                    Loop = "loop",
                    Ref = "ref",
                    Align = Models::Align.Left,
                    BackgroundColor = "background_color",
                    BorderColor = "border_color",
                    BorderSize = "border_size",
                    Content = "content",
                    Elements =
                    [
                        new()
                        {
                            Type = Models::ElementalTextContentType.String,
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
                    Format = Models::Format.Markdown,
                    LineHeight = "line_height",
                    Locales = new Dictionary<string, Models::LocalesItem>()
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
                    TextStyle = Models::TextStyle.Text,
                    Type = Models::ElementalTextNodeWithTypeIntersectionMember1Type.Text,
                },
            ],
            Version = "version",
        };

        List<Models::ElementalNode> expectedElements =
        [
            new Models::ElementalTextNodeWithType()
            {
                Channels = ["string"],
                If = "if",
                Loop = "loop",
                Ref = "ref",
                Align = Models::Align.Left,
                BackgroundColor = "background_color",
                BorderColor = "border_color",
                BorderSize = "border_size",
                Content = "content",
                Elements =
                [
                    new()
                    {
                        Type = Models::ElementalTextContentType.String,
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
                Format = Models::Format.Markdown,
                LineHeight = "line_height",
                Locales = new Dictionary<string, Models::LocalesItem>()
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
                TextStyle = Models::TextStyle.Text,
                Type = Models::ElementalTextNodeWithTypeIntersectionMember1Type.Text,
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
        var model = new Content
        {
            Elements =
            [
                new Models::ElementalTextNodeWithType()
                {
                    Channels = ["string"],
                    If = "if",
                    Loop = "loop",
                    Ref = "ref",
                    Align = Models::Align.Left,
                    BackgroundColor = "background_color",
                    BorderColor = "border_color",
                    BorderSize = "border_size",
                    Content = "content",
                    Elements =
                    [
                        new()
                        {
                            Type = Models::ElementalTextContentType.String,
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
                    Format = Models::Format.Markdown,
                    LineHeight = "line_height",
                    Locales = new Dictionary<string, Models::LocalesItem>()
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
                    TextStyle = Models::TextStyle.Text,
                    Type = Models::ElementalTextNodeWithTypeIntersectionMember1Type.Text,
                },
            ],
            Version = "version",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Content>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Content
        {
            Elements =
            [
                new Models::ElementalTextNodeWithType()
                {
                    Channels = ["string"],
                    If = "if",
                    Loop = "loop",
                    Ref = "ref",
                    Align = Models::Align.Left,
                    BackgroundColor = "background_color",
                    BorderColor = "border_color",
                    BorderSize = "border_size",
                    Content = "content",
                    Elements =
                    [
                        new()
                        {
                            Type = Models::ElementalTextContentType.String,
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
                    Format = Models::Format.Markdown,
                    LineHeight = "line_height",
                    Locales = new Dictionary<string, Models::LocalesItem>()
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
                    TextStyle = Models::TextStyle.Text,
                    Type = Models::ElementalTextNodeWithTypeIntersectionMember1Type.Text,
                },
            ],
            Version = "version",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Content>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<Models::ElementalNode> expectedElements =
        [
            new Models::ElementalTextNodeWithType()
            {
                Channels = ["string"],
                If = "if",
                Loop = "loop",
                Ref = "ref",
                Align = Models::Align.Left,
                BackgroundColor = "background_color",
                BorderColor = "border_color",
                BorderSize = "border_size",
                Content = "content",
                Elements =
                [
                    new()
                    {
                        Type = Models::ElementalTextContentType.String,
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
                Format = Models::Format.Markdown,
                LineHeight = "line_height",
                Locales = new Dictionary<string, Models::LocalesItem>()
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
                TextStyle = Models::TextStyle.Text,
                Type = Models::ElementalTextNodeWithTypeIntersectionMember1Type.Text,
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
        var model = new Content
        {
            Elements =
            [
                new Models::ElementalTextNodeWithType()
                {
                    Channels = ["string"],
                    If = "if",
                    Loop = "loop",
                    Ref = "ref",
                    Align = Models::Align.Left,
                    BackgroundColor = "background_color",
                    BorderColor = "border_color",
                    BorderSize = "border_size",
                    Content = "content",
                    Elements =
                    [
                        new()
                        {
                            Type = Models::ElementalTextContentType.String,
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
                    Format = Models::Format.Markdown,
                    LineHeight = "line_height",
                    Locales = new Dictionary<string, Models::LocalesItem>()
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
                    TextStyle = Models::TextStyle.Text,
                    Type = Models::ElementalTextNodeWithTypeIntersectionMember1Type.Text,
                },
            ],
            Version = "version",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Content
        {
            Elements =
            [
                new Models::ElementalTextNodeWithType()
                {
                    Channels = ["string"],
                    If = "if",
                    Loop = "loop",
                    Ref = "ref",
                    Align = Models::Align.Left,
                    BackgroundColor = "background_color",
                    BorderColor = "border_color",
                    BorderSize = "border_size",
                    Content = "content",
                    Elements =
                    [
                        new()
                        {
                            Type = Models::ElementalTextContentType.String,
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
                    Format = Models::Format.Markdown,
                    LineHeight = "line_height",
                    Locales = new Dictionary<string, Models::LocalesItem>()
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
                    TextStyle = Models::TextStyle.Text,
                    Type = Models::ElementalTextNodeWithTypeIntersectionMember1Type.Text,
                },
            ],
            Version = "version",
        };

        Content copied = new(model);

        Assert.Equal(model, copied);
    }
}
