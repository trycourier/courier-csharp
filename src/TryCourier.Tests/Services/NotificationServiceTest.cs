using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using TryCourier.Models;

namespace TryCourier.Tests.Services;

public class NotificationServiceTest : TestBase
{
    [Fact(Skip = "Mock server tests are disabled")]
    public async Task Create_Works()
    {
        var notificationTemplateResponse = await this.client.Notifications.Create(
            new()
            {
                Notification = new()
                {
                    Brand = new("bnd_01kx4mrd0pfzw8wt7pn7p2fzag"),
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
                        Version = "2022-01-01",
                    },
                    Name = "Welcome Email",
                    Routing = new("rs_01kx4h2jdafq8bk9amzvy6hbv0"),
                    Subscription = new("pt_01kx4h2jdafq8bk9a26x0kvd1t"),
                    Tags = ["onboarding", "welcome"],
                    Email = new()
                    {
                        Bcc = ["string"],
                        Cc = ["string"],
                        From = "from",
                        ReplyTo = "reply_to",
                    },
                    Alias = "welcome",
                },
            },
            TestContext.Current.CancellationToken
        );
        notificationTemplateResponse.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task Retrieve_Works()
    {
        var notificationTemplateResponse = await this.client.Notifications.Retrieve(
            "id",
            new(),
            TestContext.Current.CancellationToken
        );
        notificationTemplateResponse.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task List_Works()
    {
        var notifications = await this.client.Notifications.List(
            new(),
            TestContext.Current.CancellationToken
        );
        notifications.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task Archive_Works()
    {
        await this.client.Notifications.Archive("id", new(), TestContext.Current.CancellationToken);
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task GetMetrics_Works()
    {
        var notificationMetricsResponse = await this.client.Notifications.GetMetrics(
            "x",
            new(),
            TestContext.Current.CancellationToken
        );
        notificationMetricsResponse.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task ListVersions_Works()
    {
        var notificationTemplateVersionListResponse = await this.client.Notifications.ListVersions(
            "id",
            new(),
            TestContext.Current.CancellationToken
        );
        notificationTemplateVersionListResponse.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task Publish_Works()
    {
        await this.client.Notifications.Publish("id", new(), TestContext.Current.CancellationToken);
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task PutContent_Works()
    {
        var notificationContentMutationResponse = await this.client.Notifications.PutContent(
            "id",
            new()
            {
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
    public async Task PutElement_Works()
    {
        var notificationContentMutationResponse = await this.client.Notifications.PutElement(
            "elementId",
            new() { ID = "id", Type = "text" },
            TestContext.Current.CancellationToken
        );
        notificationContentMutationResponse.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task PutLocale_Works()
    {
        var notificationContentMutationResponse = await this.client.Notifications.PutLocale(
            "localeId",
            new()
            {
                ID = "id",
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
        var notificationTemplateResponse = await this.client.Notifications.Replace(
            "id",
            new()
            {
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
                                    new UnionMember1()
                                    {
                                        Channels = ["string"],
                                        Loop = "loop",
                                        Ref = "ref",
                                        Title = "Updated",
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
                                        Content = "Updated content.",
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
                        Version = "2022-01-01",
                    },
                    Name = "Updated Name",
                    Routing = new("strategy_id"),
                    Subscription = new("topic_id"),
                    Tags = ["updated"],
                    Email = new()
                    {
                        Bcc = ["string"],
                        Cc = ["string"],
                        From = "from",
                        ReplyTo = "reply_to",
                    },
                    Alias = "alias",
                },
            },
            TestContext.Current.CancellationToken
        );
        notificationTemplateResponse.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task RetrieveContent_Works()
    {
        var response = await this.client.Notifications.RetrieveContent(
            "id",
            new(),
            TestContext.Current.CancellationToken
        );
        response.Validate();
    }
}
