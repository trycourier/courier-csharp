using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using TryCourier.Models;
using TryCourier.Models.Journeys.Templates;

namespace TryCourier.Tests.Services.Journeys;

public class TemplateServiceTest : TestBase
{
    [Fact(Skip = "Mock server tests are disabled")]
    public async Task Create_Works()
    {
        var journeyTemplateGetResponse = await this.client.Journeys.Templates.Create(
            "x",
            new()
            {
                Channel = "email",
                Notification = new()
                {
                    Brand = new("id"),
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
                                        Content = "Welcome!",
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
                                                                JsonSerializer.SerializeToElement(
                                                                    "bar"
                                                                )
                                                            },
                                                        },
                                                    ],
                                                    Href = "href",
                                                    Raw = new Dictionary<string, JsonElement>()
                                                    {
                                                        {
                                                            "foo",
                                                            JsonSerializer.SerializeToElement("bar")
                                                        },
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
                                Raw = new Dictionary<string, JsonElement>()
                                {
                                    { "foo", JsonSerializer.SerializeToElement("bar") },
                                },
                                Type = ElementalChannelNodeWithTypeIntersectionMember1Type.Channel,
                            },
                        ],
                        Version = Version.V2022_01_01,
                    },
                    Name = "Welcome email",
                    Subscription = new("topic_id"),
                    Tags = ["string"],
                },
            },
            TestContext.Current.CancellationToken
        );
        journeyTemplateGetResponse.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task Retrieve_Works()
    {
        var journeyTemplateGetResponse = await this.client.Journeys.Templates.Retrieve(
            "x",
            new() { TemplateID = "x" },
            TestContext.Current.CancellationToken
        );
        journeyTemplateGetResponse.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task List_Works()
    {
        var journeyTemplateListResponse = await this.client.Journeys.Templates.List(
            "x",
            new(),
            TestContext.Current.CancellationToken
        );
        journeyTemplateListResponse.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task Archive_Works()
    {
        await this.client.Journeys.Templates.Archive(
            "x",
            new() { TemplateID = "x" },
            TestContext.Current.CancellationToken
        );
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task ListVersions_Works()
    {
        var notificationTemplateVersionListResponse =
            await this.client.Journeys.Templates.ListVersions(
                "x",
                new() { TemplateID = "x" },
                TestContext.Current.CancellationToken
            );
        notificationTemplateVersionListResponse.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task Publish_Works()
    {
        await this.client.Journeys.Templates.Publish(
            "x",
            new() { TemplateID = "x" },
            TestContext.Current.CancellationToken
        );
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task PutContent_Works()
    {
        var notificationContentMutationResponse = await this.client.Journeys.Templates.PutContent(
            "x",
            new()
            {
                TemplateID = "x",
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
                                                    {
                                                        "foo",
                                                        JsonSerializer.SerializeToElement("bar")
                                                    },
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
            },
            TestContext.Current.CancellationToken
        );
        notificationContentMutationResponse.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task PutLocale_Works()
    {
        var notificationContentMutationResponse = await this.client.Journeys.Templates.PutLocale(
            "x",
            new()
            {
                TemplateID = "x",
                NotificationID = "x",
                Elements =
                [
                    new()
                    {
                        ID = "elem_1",
                        Content = "Hola {{data.name}}.",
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
                    },
                    new()
                    {
                        ID = "elem_2",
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
                        Title = "Bienvenido!",
                    },
                ],
            },
            TestContext.Current.CancellationToken
        );
        notificationContentMutationResponse.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task Replace_Works()
    {
        var journeyTemplateGetResponse = await this.client.Journeys.Templates.Replace(
            "x",
            new()
            {
                TemplateID = "x",
                Notification = new()
                {
                    Brand = new("id"),
                    Content = new()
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
                                Type = ElementalTextNodeWithTypeIntersectionMember1Type.Text,
                            },
                        ],
                        Version = TemplateReplaceParamsNotificationContentVersion.V2022_01_01,
                    },
                    Name = "name",
                    Subscription = new("topic_id"),
                    Tags = ["string"],
                },
            },
            TestContext.Current.CancellationToken
        );
        journeyTemplateGetResponse.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task RetrieveContent_Works()
    {
        var notificationContentGetResponse = await this.client.Journeys.Templates.RetrieveContent(
            "x",
            new() { TemplateID = "x" },
            TestContext.Current.CancellationToken
        );
        notificationContentGetResponse.Validate();
    }
}
