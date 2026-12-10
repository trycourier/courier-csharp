using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using TryCourier.Models;
using Broadcasts = TryCourier.Models.Broadcasts;

namespace TryCourier.Tests.Services;

public class BroadcastServiceTest : TestBase
{
    [Fact(Skip = "Mock server tests are disabled")]
    public async Task Create_Works()
    {
        var broadcast = await this.client.Broadcasts.Create(
            new() { Channel = Broadcasts::Channel.Email, Name = "Spring Sale Announcement" },
            TestContext.Current.CancellationToken
        );
        broadcast.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task Retrieve_Works()
    {
        var broadcast = await this.client.Broadcasts.Retrieve(
            "broadcastId",
            new(),
            TestContext.Current.CancellationToken
        );
        broadcast.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task Update_Works()
    {
        var broadcast = await this.client.Broadcasts.Update(
            "broadcastId",
            new() { Name = "Spring Sale Announcement (v2)" },
            TestContext.Current.CancellationToken
        );
        broadcast.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task List_Works()
    {
        var broadcastListResponse = await this.client.Broadcasts.List(
            new(),
            TestContext.Current.CancellationToken
        );
        broadcastListResponse.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task Archive_Works()
    {
        var broadcast = await this.client.Broadcasts.Archive(
            "broadcastId",
            new(),
            TestContext.Current.CancellationToken
        );
        broadcast.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task Cancel_Works()
    {
        var broadcast = await this.client.Broadcasts.Cancel(
            "broadcastId",
            new(),
            TestContext.Current.CancellationToken
        );
        broadcast.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task Duplicate_Works()
    {
        var broadcast = await this.client.Broadcasts.Duplicate(
            "broadcastId",
            new(),
            TestContext.Current.CancellationToken
        );
        broadcast.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task PutContent_Works()
    {
        var notificationContentMutationResponse = await this.client.Broadcasts.PutContent(
            "broadcastId",
            new()
            {
                Content = new()
                {
                    Elements =
                    [
                        new ElementalMetaNodeWithType()
                        {
                            Channels = ["string"],
                            Loop = "loop",
                            Ref = "ref",
                            Title = "Spring Sale is here",
                            Type = ElementalMetaNodeWithTypeIntersectionMember1Type.Meta,
                        },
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
                            Content = "Hello! Check out our spring sale.",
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
                    Version = "2022-01-01",
                },
            },
            TestContext.Current.CancellationToken
        );
        notificationContentMutationResponse.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task RetrieveContent_Works()
    {
        var notificationContentGetResponse = await this.client.Broadcasts.RetrieveContent(
            "broadcastId",
            new(),
            TestContext.Current.CancellationToken
        );
        notificationContentGetResponse.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task Schedule_Works()
    {
        var broadcast = await this.client.Broadcasts.Schedule(
            "broadcastId",
            new()
            {
                RecipientID = "active-business-users",
                RecipientType = Broadcasts::RecipientType.Audience,
                ScheduledTo = "2026-08-01T15:00:00",
            },
            TestContext.Current.CancellationToken
        );
        broadcast.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task Send_Works()
    {
        var broadcast = await this.client.Broadcasts.Send(
            "broadcastId",
            new()
            {
                RecipientID = "cool-customers",
                RecipientType = Broadcasts::BroadcastSendParamsRecipientType.List,
            },
            TestContext.Current.CancellationToken
        );
        broadcast.Validate();
    }
}
