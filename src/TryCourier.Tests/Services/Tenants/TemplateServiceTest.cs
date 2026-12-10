using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using TryCourier.Models;

namespace TryCourier.Tests.Services.Tenants;

public class TemplateServiceTest : TestBase
{
    [Fact(Skip = "Mock server tests are disabled")]
    public async Task Retrieve_Works()
    {
        var baseTemplateTenantAssociation = await this.client.Tenants.Templates.Retrieve(
            "template_id",
            new() { TenantID = "tenant_id" },
            TestContext.Current.CancellationToken
        );
        baseTemplateTenantAssociation.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task List_Works()
    {
        var templates = await this.client.Tenants.Templates.List(
            "tenant_id",
            new(),
            TestContext.Current.CancellationToken
        );
        templates.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task Delete_Works()
    {
        await this.client.Tenants.Templates.Delete(
            "template_id",
            new() { TenantID = "tenant_id" },
            TestContext.Current.CancellationToken
        );
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task Publish_Works()
    {
        var postTenantTemplatePublishResponse = await this.client.Tenants.Templates.Publish(
            "template_id",
            new() { TenantID = "tenant_id" },
            TestContext.Current.CancellationToken
        );
        postTenantTemplatePublishResponse.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task Replace_Works()
    {
        var putTenantTemplateResponse = await this.client.Tenants.Templates.Replace(
            "template_id",
            new()
            {
                TenantID = "tenant_id",
                Template = new()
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
                                        Content = "Hello {{name}}",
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
                        Scope = Scope.Default,
                    },
                    Channels = new Dictionary<string, Channel>()
                    {
                        {
                            "foo",
                            new()
                            {
                                BrandID = "brand_id",
                                If = "if",
                                Metadata = new()
                                {
                                    Utm = new()
                                    {
                                        Campaign = "campaign",
                                        Content = "content",
                                        Medium = "medium",
                                        Source = "source",
                                        Term = "term",
                                    },
                                },
                                Override = new Dictionary<string, JsonElement>()
                                {
                                    { "foo", JsonSerializer.SerializeToElement("bar") },
                                },
                                Providers = ["string"],
                                RoutingMethod = RoutingMethod.All,
                                Timeouts = new() { Channel = 0, Provider = 0 },
                            }
                        },
                    },
                    Providers = new Dictionary<string, MessageProvidersType>()
                    {
                        {
                            "foo",
                            new()
                            {
                                If = "if",
                                Metadata = new()
                                {
                                    Utm = new()
                                    {
                                        Campaign = "campaign",
                                        Content = "content",
                                        Medium = "medium",
                                        Source = "source",
                                        Term = "term",
                                    },
                                },
                                Override = new Dictionary<string, JsonElement>()
                                {
                                    { "foo", JsonSerializer.SerializeToElement("bar") },
                                },
                                Timeouts = 0,
                            }
                        },
                    },
                    Routing = new() { Channels = ["email"], Method = Method.Single },
                },
            },
            TestContext.Current.CancellationToken
        );
        putTenantTemplateResponse.Validate();
    }
}
