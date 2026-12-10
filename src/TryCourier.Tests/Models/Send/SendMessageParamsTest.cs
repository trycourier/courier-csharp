using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using TryCourier.Core;
using TryCourier.Exceptions;
using TryCourier.Models.Send;
using Models = TryCourier.Models;

namespace TryCourier.Tests.Models.Send;

public class SendMessageParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new SendMessageParams
        {
            Message = new()
            {
                BrandID = "brand_id",
                Channels = new Dictionary<string, Models::Channel>()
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
                            RoutingMethod = Models::RoutingMethod.All,
                            Timeouts = new() { Channel = 0, Provider = 0 },
                        }
                    },
                },
                Content = new Models::ElementalContentSugar() { Body = "body", Title = "title" },
                Context = new() { TenantID = "tenant_id" },
                Data = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                Delay = new()
                {
                    Duration = 0,
                    Timezone = "timezone",
                    Until = "until",
                },
                Expiry = new() { ExpiresIn = "string", ExpiresAt = "expires_at" },
                Metadata = new()
                {
                    Event = "event",
                    Tags = ["string"],
                    TraceID = "trace_id",
                    Utm = new()
                    {
                        Campaign = "campaign",
                        Content = "content",
                        Medium = "medium",
                        Source = "source",
                        Term = "term",
                    },
                },
                Preferences = new("subscription_topic_id"),
                Providers = new Dictionary<string, Models::MessageProvidersType>()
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
                Routing = new() { Channels = ["string"], Method = Method.All },
                Template = "template_id",
                Timeout = new()
                {
                    Channel = new Dictionary<string, long>() { { "foo", 0 } },
                    Criteria = Criteria.NoEscalation,
                    Escalation = 0,
                    Message = 0,
                    Provider = new Dictionary<string, long>() { { "foo", 0 } },
                },
                To = new Models::UserRecipient()
                {
                    AccountID = "account_id",
                    Context = new() { TenantID = "tenant_id" },
                    Data = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                    Email = "email",
                    ListID = "list_id",
                    Locale = "locale",
                    PhoneNumber = "phone_number",
                    Preferences = new()
                    {
                        Notifications = new Dictionary<string, Models::Preference>()
                        {
                            {
                                "foo",
                                new()
                                {
                                    Status = Models::PreferenceStatus.OptedIn,
                                    ChannelPreferences =
                                    [
                                        new(Models::ChannelClassification.DirectMessage),
                                    ],
                                    Rules = [new() { Until = "until", Start = "start" }],
                                    Source = Models::Source.Subscription,
                                }
                            },
                        },
                        Categories = new Dictionary<string, Models::Preference>()
                        {
                            {
                                "foo",
                                new()
                                {
                                    Status = Models::PreferenceStatus.OptedIn,
                                    ChannelPreferences =
                                    [
                                        new(Models::ChannelClassification.DirectMessage),
                                    ],
                                    Rules = [new() { Until = "until", Start = "start" }],
                                    Source = Models::Source.Subscription,
                                }
                            },
                        },
                        TemplateID = "templateId",
                    },
                    TenantID = "tenant_id",
                    UserID = "user_id",
                },
            },
            IdempotencyKey = "order-ORD-456-user-123",
            XIdempotencyExpiration = "604800",
        };

        Message expectedMessage = new()
        {
            BrandID = "brand_id",
            Channels = new Dictionary<string, Models::Channel>()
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
                        RoutingMethod = Models::RoutingMethod.All,
                        Timeouts = new() { Channel = 0, Provider = 0 },
                    }
                },
            },
            Content = new Models::ElementalContentSugar() { Body = "body", Title = "title" },
            Context = new() { TenantID = "tenant_id" },
            Data = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Delay = new()
            {
                Duration = 0,
                Timezone = "timezone",
                Until = "until",
            },
            Expiry = new() { ExpiresIn = "string", ExpiresAt = "expires_at" },
            Metadata = new()
            {
                Event = "event",
                Tags = ["string"],
                TraceID = "trace_id",
                Utm = new()
                {
                    Campaign = "campaign",
                    Content = "content",
                    Medium = "medium",
                    Source = "source",
                    Term = "term",
                },
            },
            Preferences = new("subscription_topic_id"),
            Providers = new Dictionary<string, Models::MessageProvidersType>()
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
            Routing = new() { Channels = ["string"], Method = Method.All },
            Template = "template_id",
            Timeout = new()
            {
                Channel = new Dictionary<string, long>() { { "foo", 0 } },
                Criteria = Criteria.NoEscalation,
                Escalation = 0,
                Message = 0,
                Provider = new Dictionary<string, long>() { { "foo", 0 } },
            },
            To = new Models::UserRecipient()
            {
                AccountID = "account_id",
                Context = new() { TenantID = "tenant_id" },
                Data = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                Email = "email",
                ListID = "list_id",
                Locale = "locale",
                PhoneNumber = "phone_number",
                Preferences = new()
                {
                    Notifications = new Dictionary<string, Models::Preference>()
                    {
                        {
                            "foo",
                            new()
                            {
                                Status = Models::PreferenceStatus.OptedIn,
                                ChannelPreferences =
                                [
                                    new(Models::ChannelClassification.DirectMessage),
                                ],
                                Rules = [new() { Until = "until", Start = "start" }],
                                Source = Models::Source.Subscription,
                            }
                        },
                    },
                    Categories = new Dictionary<string, Models::Preference>()
                    {
                        {
                            "foo",
                            new()
                            {
                                Status = Models::PreferenceStatus.OptedIn,
                                ChannelPreferences =
                                [
                                    new(Models::ChannelClassification.DirectMessage),
                                ],
                                Rules = [new() { Until = "until", Start = "start" }],
                                Source = Models::Source.Subscription,
                            }
                        },
                    },
                    TemplateID = "templateId",
                },
                TenantID = "tenant_id",
                UserID = "user_id",
            },
        };
        string expectedIdempotencyKey = "order-ORD-456-user-123";
        string expectedXIdempotencyExpiration = "604800";

        Assert.Equal(expectedMessage, parameters.Message);
        Assert.Equal(expectedIdempotencyKey, parameters.IdempotencyKey);
        Assert.Equal(expectedXIdempotencyExpiration, parameters.XIdempotencyExpiration);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new SendMessageParams
        {
            Message = new()
            {
                BrandID = "brand_id",
                Channels = new Dictionary<string, Models::Channel>()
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
                            RoutingMethod = Models::RoutingMethod.All,
                            Timeouts = new() { Channel = 0, Provider = 0 },
                        }
                    },
                },
                Content = new Models::ElementalContentSugar() { Body = "body", Title = "title" },
                Context = new() { TenantID = "tenant_id" },
                Data = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                Delay = new()
                {
                    Duration = 0,
                    Timezone = "timezone",
                    Until = "until",
                },
                Expiry = new() { ExpiresIn = "string", ExpiresAt = "expires_at" },
                Metadata = new()
                {
                    Event = "event",
                    Tags = ["string"],
                    TraceID = "trace_id",
                    Utm = new()
                    {
                        Campaign = "campaign",
                        Content = "content",
                        Medium = "medium",
                        Source = "source",
                        Term = "term",
                    },
                },
                Preferences = new("subscription_topic_id"),
                Providers = new Dictionary<string, Models::MessageProvidersType>()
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
                Routing = new() { Channels = ["string"], Method = Method.All },
                Template = "template_id",
                Timeout = new()
                {
                    Channel = new Dictionary<string, long>() { { "foo", 0 } },
                    Criteria = Criteria.NoEscalation,
                    Escalation = 0,
                    Message = 0,
                    Provider = new Dictionary<string, long>() { { "foo", 0 } },
                },
                To = new Models::UserRecipient()
                {
                    AccountID = "account_id",
                    Context = new() { TenantID = "tenant_id" },
                    Data = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                    Email = "email",
                    ListID = "list_id",
                    Locale = "locale",
                    PhoneNumber = "phone_number",
                    Preferences = new()
                    {
                        Notifications = new Dictionary<string, Models::Preference>()
                        {
                            {
                                "foo",
                                new()
                                {
                                    Status = Models::PreferenceStatus.OptedIn,
                                    ChannelPreferences =
                                    [
                                        new(Models::ChannelClassification.DirectMessage),
                                    ],
                                    Rules = [new() { Until = "until", Start = "start" }],
                                    Source = Models::Source.Subscription,
                                }
                            },
                        },
                        Categories = new Dictionary<string, Models::Preference>()
                        {
                            {
                                "foo",
                                new()
                                {
                                    Status = Models::PreferenceStatus.OptedIn,
                                    ChannelPreferences =
                                    [
                                        new(Models::ChannelClassification.DirectMessage),
                                    ],
                                    Rules = [new() { Until = "until", Start = "start" }],
                                    Source = Models::Source.Subscription,
                                }
                            },
                        },
                        TemplateID = "templateId",
                    },
                    TenantID = "tenant_id",
                    UserID = "user_id",
                },
            },
        };

        Assert.Null(parameters.IdempotencyKey);
        Assert.False(parameters.RawHeaderData.ContainsKey("Idempotency-Key"));
        Assert.Null(parameters.XIdempotencyExpiration);
        Assert.False(parameters.RawHeaderData.ContainsKey("x-idempotency-expiration"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new SendMessageParams
        {
            Message = new()
            {
                BrandID = "brand_id",
                Channels = new Dictionary<string, Models::Channel>()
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
                            RoutingMethod = Models::RoutingMethod.All,
                            Timeouts = new() { Channel = 0, Provider = 0 },
                        }
                    },
                },
                Content = new Models::ElementalContentSugar() { Body = "body", Title = "title" },
                Context = new() { TenantID = "tenant_id" },
                Data = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                Delay = new()
                {
                    Duration = 0,
                    Timezone = "timezone",
                    Until = "until",
                },
                Expiry = new() { ExpiresIn = "string", ExpiresAt = "expires_at" },
                Metadata = new()
                {
                    Event = "event",
                    Tags = ["string"],
                    TraceID = "trace_id",
                    Utm = new()
                    {
                        Campaign = "campaign",
                        Content = "content",
                        Medium = "medium",
                        Source = "source",
                        Term = "term",
                    },
                },
                Preferences = new("subscription_topic_id"),
                Providers = new Dictionary<string, Models::MessageProvidersType>()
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
                Routing = new() { Channels = ["string"], Method = Method.All },
                Template = "template_id",
                Timeout = new()
                {
                    Channel = new Dictionary<string, long>() { { "foo", 0 } },
                    Criteria = Criteria.NoEscalation,
                    Escalation = 0,
                    Message = 0,
                    Provider = new Dictionary<string, long>() { { "foo", 0 } },
                },
                To = new Models::UserRecipient()
                {
                    AccountID = "account_id",
                    Context = new() { TenantID = "tenant_id" },
                    Data = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                    Email = "email",
                    ListID = "list_id",
                    Locale = "locale",
                    PhoneNumber = "phone_number",
                    Preferences = new()
                    {
                        Notifications = new Dictionary<string, Models::Preference>()
                        {
                            {
                                "foo",
                                new()
                                {
                                    Status = Models::PreferenceStatus.OptedIn,
                                    ChannelPreferences =
                                    [
                                        new(Models::ChannelClassification.DirectMessage),
                                    ],
                                    Rules = [new() { Until = "until", Start = "start" }],
                                    Source = Models::Source.Subscription,
                                }
                            },
                        },
                        Categories = new Dictionary<string, Models::Preference>()
                        {
                            {
                                "foo",
                                new()
                                {
                                    Status = Models::PreferenceStatus.OptedIn,
                                    ChannelPreferences =
                                    [
                                        new(Models::ChannelClassification.DirectMessage),
                                    ],
                                    Rules = [new() { Until = "until", Start = "start" }],
                                    Source = Models::Source.Subscription,
                                }
                            },
                        },
                        TemplateID = "templateId",
                    },
                    TenantID = "tenant_id",
                    UserID = "user_id",
                },
            },

            // Null should be interpreted as omitted for these properties
            IdempotencyKey = null,
            XIdempotencyExpiration = null,
        };

        Assert.Null(parameters.IdempotencyKey);
        Assert.False(parameters.RawHeaderData.ContainsKey("Idempotency-Key"));
        Assert.Null(parameters.XIdempotencyExpiration);
        Assert.False(parameters.RawHeaderData.ContainsKey("x-idempotency-expiration"));
    }

    [Fact]
    public void Url_Works()
    {
        SendMessageParams parameters = new()
        {
            Message = new()
            {
                BrandID = "brand_id",
                Channels = new Dictionary<string, Models::Channel>()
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
                            RoutingMethod = Models::RoutingMethod.All,
                            Timeouts = new() { Channel = 0, Provider = 0 },
                        }
                    },
                },
                Content = new Models::ElementalContentSugar() { Body = "body", Title = "title" },
                Context = new() { TenantID = "tenant_id" },
                Data = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                Delay = new()
                {
                    Duration = 0,
                    Timezone = "timezone",
                    Until = "until",
                },
                Expiry = new() { ExpiresIn = "string", ExpiresAt = "expires_at" },
                Metadata = new()
                {
                    Event = "event",
                    Tags = ["string"],
                    TraceID = "trace_id",
                    Utm = new()
                    {
                        Campaign = "campaign",
                        Content = "content",
                        Medium = "medium",
                        Source = "source",
                        Term = "term",
                    },
                },
                Preferences = new("subscription_topic_id"),
                Providers = new Dictionary<string, Models::MessageProvidersType>()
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
                Routing = new() { Channels = ["string"], Method = Method.All },
                Template = "template_id",
                Timeout = new()
                {
                    Channel = new Dictionary<string, long>() { { "foo", 0 } },
                    Criteria = Criteria.NoEscalation,
                    Escalation = 0,
                    Message = 0,
                    Provider = new Dictionary<string, long>() { { "foo", 0 } },
                },
                To = new Models::UserRecipient()
                {
                    AccountID = "account_id",
                    Context = new() { TenantID = "tenant_id" },
                    Data = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                    Email = "email",
                    ListID = "list_id",
                    Locale = "locale",
                    PhoneNumber = "phone_number",
                    Preferences = new()
                    {
                        Notifications = new Dictionary<string, Models::Preference>()
                        {
                            {
                                "foo",
                                new()
                                {
                                    Status = Models::PreferenceStatus.OptedIn,
                                    ChannelPreferences =
                                    [
                                        new(Models::ChannelClassification.DirectMessage),
                                    ],
                                    Rules = [new() { Until = "until", Start = "start" }],
                                    Source = Models::Source.Subscription,
                                }
                            },
                        },
                        Categories = new Dictionary<string, Models::Preference>()
                        {
                            {
                                "foo",
                                new()
                                {
                                    Status = Models::PreferenceStatus.OptedIn,
                                    ChannelPreferences =
                                    [
                                        new(Models::ChannelClassification.DirectMessage),
                                    ],
                                    Rules = [new() { Until = "until", Start = "start" }],
                                    Source = Models::Source.Subscription,
                                }
                            },
                        },
                        TemplateID = "templateId",
                    },
                    TenantID = "tenant_id",
                    UserID = "user_id",
                },
            },
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(TestBase.UrisEqual(new Uri("https://api.courier.com/send"), url));
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        SendMessageParams parameters = new()
        {
            Message = new()
            {
                BrandID = "brand_id",
                Channels = new Dictionary<string, Models::Channel>()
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
                            RoutingMethod = Models::RoutingMethod.All,
                            Timeouts = new() { Channel = 0, Provider = 0 },
                        }
                    },
                },
                Content = new Models::ElementalContentSugar() { Body = "body", Title = "title" },
                Context = new() { TenantID = "tenant_id" },
                Data = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                Delay = new()
                {
                    Duration = 0,
                    Timezone = "timezone",
                    Until = "until",
                },
                Expiry = new() { ExpiresIn = "string", ExpiresAt = "expires_at" },
                Metadata = new()
                {
                    Event = "event",
                    Tags = ["string"],
                    TraceID = "trace_id",
                    Utm = new()
                    {
                        Campaign = "campaign",
                        Content = "content",
                        Medium = "medium",
                        Source = "source",
                        Term = "term",
                    },
                },
                Preferences = new("subscription_topic_id"),
                Providers = new Dictionary<string, Models::MessageProvidersType>()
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
                Routing = new() { Channels = ["string"], Method = Method.All },
                Template = "template_id",
                Timeout = new()
                {
                    Channel = new Dictionary<string, long>() { { "foo", 0 } },
                    Criteria = Criteria.NoEscalation,
                    Escalation = 0,
                    Message = 0,
                    Provider = new Dictionary<string, long>() { { "foo", 0 } },
                },
                To = new Models::UserRecipient()
                {
                    AccountID = "account_id",
                    Context = new() { TenantID = "tenant_id" },
                    Data = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                    Email = "email",
                    ListID = "list_id",
                    Locale = "locale",
                    PhoneNumber = "phone_number",
                    Preferences = new()
                    {
                        Notifications = new Dictionary<string, Models::Preference>()
                        {
                            {
                                "foo",
                                new()
                                {
                                    Status = Models::PreferenceStatus.OptedIn,
                                    ChannelPreferences =
                                    [
                                        new(Models::ChannelClassification.DirectMessage),
                                    ],
                                    Rules = [new() { Until = "until", Start = "start" }],
                                    Source = Models::Source.Subscription,
                                }
                            },
                        },
                        Categories = new Dictionary<string, Models::Preference>()
                        {
                            {
                                "foo",
                                new()
                                {
                                    Status = Models::PreferenceStatus.OptedIn,
                                    ChannelPreferences =
                                    [
                                        new(Models::ChannelClassification.DirectMessage),
                                    ],
                                    Rules = [new() { Until = "until", Start = "start" }],
                                    Source = Models::Source.Subscription,
                                }
                            },
                        },
                        TemplateID = "templateId",
                    },
                    TenantID = "tenant_id",
                    UserID = "user_id",
                },
            },
            IdempotencyKey = "order-ORD-456-user-123",
            XIdempotencyExpiration = "604800",
        };

        parameters.AddHeadersToRequest(requestMessage, new() { ApiKey = "My API Key" });

        Assert.Equal(
            ["order-ORD-456-user-123"],
            requestMessage.Headers.GetValues("Idempotency-Key")
        );
        Assert.Equal(["604800"], requestMessage.Headers.GetValues("x-idempotency-expiration"));
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new SendMessageParams
        {
            Message = new()
            {
                BrandID = "brand_id",
                Channels = new Dictionary<string, Models::Channel>()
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
                            RoutingMethod = Models::RoutingMethod.All,
                            Timeouts = new() { Channel = 0, Provider = 0 },
                        }
                    },
                },
                Content = new Models::ElementalContentSugar() { Body = "body", Title = "title" },
                Context = new() { TenantID = "tenant_id" },
                Data = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                Delay = new()
                {
                    Duration = 0,
                    Timezone = "timezone",
                    Until = "until",
                },
                Expiry = new() { ExpiresIn = "string", ExpiresAt = "expires_at" },
                Metadata = new()
                {
                    Event = "event",
                    Tags = ["string"],
                    TraceID = "trace_id",
                    Utm = new()
                    {
                        Campaign = "campaign",
                        Content = "content",
                        Medium = "medium",
                        Source = "source",
                        Term = "term",
                    },
                },
                Preferences = new("subscription_topic_id"),
                Providers = new Dictionary<string, Models::MessageProvidersType>()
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
                Routing = new() { Channels = ["string"], Method = Method.All },
                Template = "template_id",
                Timeout = new()
                {
                    Channel = new Dictionary<string, long>() { { "foo", 0 } },
                    Criteria = Criteria.NoEscalation,
                    Escalation = 0,
                    Message = 0,
                    Provider = new Dictionary<string, long>() { { "foo", 0 } },
                },
                To = new Models::UserRecipient()
                {
                    AccountID = "account_id",
                    Context = new() { TenantID = "tenant_id" },
                    Data = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                    Email = "email",
                    ListID = "list_id",
                    Locale = "locale",
                    PhoneNumber = "phone_number",
                    Preferences = new()
                    {
                        Notifications = new Dictionary<string, Models::Preference>()
                        {
                            {
                                "foo",
                                new()
                                {
                                    Status = Models::PreferenceStatus.OptedIn,
                                    ChannelPreferences =
                                    [
                                        new(Models::ChannelClassification.DirectMessage),
                                    ],
                                    Rules = [new() { Until = "until", Start = "start" }],
                                    Source = Models::Source.Subscription,
                                }
                            },
                        },
                        Categories = new Dictionary<string, Models::Preference>()
                        {
                            {
                                "foo",
                                new()
                                {
                                    Status = Models::PreferenceStatus.OptedIn,
                                    ChannelPreferences =
                                    [
                                        new(Models::ChannelClassification.DirectMessage),
                                    ],
                                    Rules = [new() { Until = "until", Start = "start" }],
                                    Source = Models::Source.Subscription,
                                }
                            },
                        },
                        TemplateID = "templateId",
                    },
                    TenantID = "tenant_id",
                    UserID = "user_id",
                },
            },
            IdempotencyKey = "order-ORD-456-user-123",
            XIdempotencyExpiration = "604800",
        };

        SendMessageParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class MessageTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Message
        {
            BrandID = "brand_id",
            Channels = new Dictionary<string, Models::Channel>()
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
                        RoutingMethod = Models::RoutingMethod.All,
                        Timeouts = new() { Channel = 0, Provider = 0 },
                    }
                },
            },
            Content = new Models::ElementalContentSugar() { Body = "body", Title = "title" },
            Context = new() { TenantID = "tenant_id" },
            Data = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Delay = new()
            {
                Duration = 0,
                Timezone = "timezone",
                Until = "until",
            },
            Expiry = new() { ExpiresIn = "string", ExpiresAt = "expires_at" },
            Metadata = new()
            {
                Event = "event",
                Tags = ["string"],
                TraceID = "trace_id",
                Utm = new()
                {
                    Campaign = "campaign",
                    Content = "content",
                    Medium = "medium",
                    Source = "source",
                    Term = "term",
                },
            },
            Preferences = new("subscription_topic_id"),
            Providers = new Dictionary<string, Models::MessageProvidersType>()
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
            Routing = new() { Channels = ["string"], Method = Method.All },
            Template = "template",
            Timeout = new()
            {
                Channel = new Dictionary<string, long>() { { "foo", 0 } },
                Criteria = Criteria.NoEscalation,
                Escalation = 0,
                Message = 0,
                Provider = new Dictionary<string, long>() { { "foo", 0 } },
            },
            To = new Models::UserRecipient()
            {
                AccountID = "account_id",
                Context = new() { TenantID = "tenant_id" },
                Data = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                Email = "email",
                ListID = "list_id",
                Locale = "locale",
                PhoneNumber = "phone_number",
                Preferences = new()
                {
                    Notifications = new Dictionary<string, Models::Preference>()
                    {
                        {
                            "foo",
                            new()
                            {
                                Status = Models::PreferenceStatus.OptedIn,
                                ChannelPreferences =
                                [
                                    new(Models::ChannelClassification.DirectMessage),
                                ],
                                Rules = [new() { Until = "until", Start = "start" }],
                                Source = Models::Source.Subscription,
                            }
                        },
                    },
                    Categories = new Dictionary<string, Models::Preference>()
                    {
                        {
                            "foo",
                            new()
                            {
                                Status = Models::PreferenceStatus.OptedIn,
                                ChannelPreferences =
                                [
                                    new(Models::ChannelClassification.DirectMessage),
                                ],
                                Rules = [new() { Until = "until", Start = "start" }],
                                Source = Models::Source.Subscription,
                            }
                        },
                    },
                    TemplateID = "templateId",
                },
                TenantID = "tenant_id",
                UserID = "user_id",
            },
        };

        string expectedBrandID = "brand_id";
        Dictionary<string, Models::Channel> expectedChannels = new()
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
                    RoutingMethod = Models::RoutingMethod.All,
                    Timeouts = new() { Channel = 0, Provider = 0 },
                }
            },
        };
        Content expectedContent = new Models::ElementalContentSugar()
        {
            Body = "body",
            Title = "title",
        };
        Models::MessageContext expectedContext = new() { TenantID = "tenant_id" };
        Dictionary<string, JsonElement> expectedData = new()
        {
            { "foo", JsonSerializer.SerializeToElement("bar") },
        };
        Delay expectedDelay = new()
        {
            Duration = 0,
            Timezone = "timezone",
            Until = "until",
        };
        Expiry expectedExpiry = new() { ExpiresIn = "string", ExpiresAt = "expires_at" };
        Metadata expectedMetadata = new()
        {
            Event = "event",
            Tags = ["string"],
            TraceID = "trace_id",
            Utm = new()
            {
                Campaign = "campaign",
                Content = "content",
                Medium = "medium",
                Source = "source",
                Term = "term",
            },
        };
        Preferences expectedPreferences = new("subscription_topic_id");
        Dictionary<string, Models::MessageProvidersType> expectedProviders = new()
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
        };
        Routing expectedRouting = new() { Channels = ["string"], Method = Method.All };
        string expectedTemplate = "template";
        Timeout expectedTimeout = new()
        {
            Channel = new Dictionary<string, long>() { { "foo", 0 } },
            Criteria = Criteria.NoEscalation,
            Escalation = 0,
            Message = 0,
            Provider = new Dictionary<string, long>() { { "foo", 0 } },
        };
        To expectedTo = new Models::UserRecipient()
        {
            AccountID = "account_id",
            Context = new() { TenantID = "tenant_id" },
            Data = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Email = "email",
            ListID = "list_id",
            Locale = "locale",
            PhoneNumber = "phone_number",
            Preferences = new()
            {
                Notifications = new Dictionary<string, Models::Preference>()
                {
                    {
                        "foo",
                        new()
                        {
                            Status = Models::PreferenceStatus.OptedIn,
                            ChannelPreferences = [new(Models::ChannelClassification.DirectMessage)],
                            Rules = [new() { Until = "until", Start = "start" }],
                            Source = Models::Source.Subscription,
                        }
                    },
                },
                Categories = new Dictionary<string, Models::Preference>()
                {
                    {
                        "foo",
                        new()
                        {
                            Status = Models::PreferenceStatus.OptedIn,
                            ChannelPreferences = [new(Models::ChannelClassification.DirectMessage)],
                            Rules = [new() { Until = "until", Start = "start" }],
                            Source = Models::Source.Subscription,
                        }
                    },
                },
                TemplateID = "templateId",
            },
            TenantID = "tenant_id",
            UserID = "user_id",
        };

        Assert.Equal(expectedBrandID, model.BrandID);
        Assert.NotNull(model.Channels);
        Assert.Equal(expectedChannels.Count, model.Channels.Count);
        foreach (var item in expectedChannels)
        {
            Assert.True(model.Channels.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Channels[item.Key]);
        }
        Assert.Equal(expectedContent, model.Content);
        Assert.Equal(expectedContext, model.Context);
        Assert.NotNull(model.Data);
        Assert.Equal(expectedData.Count, model.Data.Count);
        foreach (var item in expectedData)
        {
            Assert.True(model.Data.TryGetValue(item.Key, out var value));

            Assert.True(JsonElement.DeepEquals(value, model.Data[item.Key]));
        }
        Assert.Equal(expectedDelay, model.Delay);
        Assert.Equal(expectedExpiry, model.Expiry);
        Assert.Equal(expectedMetadata, model.Metadata);
        Assert.Equal(expectedPreferences, model.Preferences);
        Assert.NotNull(model.Providers);
        Assert.Equal(expectedProviders.Count, model.Providers.Count);
        foreach (var item in expectedProviders)
        {
            Assert.True(model.Providers.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Providers[item.Key]);
        }
        Assert.Equal(expectedRouting, model.Routing);
        Assert.Equal(expectedTemplate, model.Template);
        Assert.Equal(expectedTimeout, model.Timeout);
        Assert.Equal(expectedTo, model.To);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Message
        {
            BrandID = "brand_id",
            Channels = new Dictionary<string, Models::Channel>()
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
                        RoutingMethod = Models::RoutingMethod.All,
                        Timeouts = new() { Channel = 0, Provider = 0 },
                    }
                },
            },
            Content = new Models::ElementalContentSugar() { Body = "body", Title = "title" },
            Context = new() { TenantID = "tenant_id" },
            Data = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Delay = new()
            {
                Duration = 0,
                Timezone = "timezone",
                Until = "until",
            },
            Expiry = new() { ExpiresIn = "string", ExpiresAt = "expires_at" },
            Metadata = new()
            {
                Event = "event",
                Tags = ["string"],
                TraceID = "trace_id",
                Utm = new()
                {
                    Campaign = "campaign",
                    Content = "content",
                    Medium = "medium",
                    Source = "source",
                    Term = "term",
                },
            },
            Preferences = new("subscription_topic_id"),
            Providers = new Dictionary<string, Models::MessageProvidersType>()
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
            Routing = new() { Channels = ["string"], Method = Method.All },
            Template = "template",
            Timeout = new()
            {
                Channel = new Dictionary<string, long>() { { "foo", 0 } },
                Criteria = Criteria.NoEscalation,
                Escalation = 0,
                Message = 0,
                Provider = new Dictionary<string, long>() { { "foo", 0 } },
            },
            To = new Models::UserRecipient()
            {
                AccountID = "account_id",
                Context = new() { TenantID = "tenant_id" },
                Data = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                Email = "email",
                ListID = "list_id",
                Locale = "locale",
                PhoneNumber = "phone_number",
                Preferences = new()
                {
                    Notifications = new Dictionary<string, Models::Preference>()
                    {
                        {
                            "foo",
                            new()
                            {
                                Status = Models::PreferenceStatus.OptedIn,
                                ChannelPreferences =
                                [
                                    new(Models::ChannelClassification.DirectMessage),
                                ],
                                Rules = [new() { Until = "until", Start = "start" }],
                                Source = Models::Source.Subscription,
                            }
                        },
                    },
                    Categories = new Dictionary<string, Models::Preference>()
                    {
                        {
                            "foo",
                            new()
                            {
                                Status = Models::PreferenceStatus.OptedIn,
                                ChannelPreferences =
                                [
                                    new(Models::ChannelClassification.DirectMessage),
                                ],
                                Rules = [new() { Until = "until", Start = "start" }],
                                Source = Models::Source.Subscription,
                            }
                        },
                    },
                    TemplateID = "templateId",
                },
                TenantID = "tenant_id",
                UserID = "user_id",
            },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Message>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Message
        {
            BrandID = "brand_id",
            Channels = new Dictionary<string, Models::Channel>()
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
                        RoutingMethod = Models::RoutingMethod.All,
                        Timeouts = new() { Channel = 0, Provider = 0 },
                    }
                },
            },
            Content = new Models::ElementalContentSugar() { Body = "body", Title = "title" },
            Context = new() { TenantID = "tenant_id" },
            Data = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Delay = new()
            {
                Duration = 0,
                Timezone = "timezone",
                Until = "until",
            },
            Expiry = new() { ExpiresIn = "string", ExpiresAt = "expires_at" },
            Metadata = new()
            {
                Event = "event",
                Tags = ["string"],
                TraceID = "trace_id",
                Utm = new()
                {
                    Campaign = "campaign",
                    Content = "content",
                    Medium = "medium",
                    Source = "source",
                    Term = "term",
                },
            },
            Preferences = new("subscription_topic_id"),
            Providers = new Dictionary<string, Models::MessageProvidersType>()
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
            Routing = new() { Channels = ["string"], Method = Method.All },
            Template = "template",
            Timeout = new()
            {
                Channel = new Dictionary<string, long>() { { "foo", 0 } },
                Criteria = Criteria.NoEscalation,
                Escalation = 0,
                Message = 0,
                Provider = new Dictionary<string, long>() { { "foo", 0 } },
            },
            To = new Models::UserRecipient()
            {
                AccountID = "account_id",
                Context = new() { TenantID = "tenant_id" },
                Data = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                Email = "email",
                ListID = "list_id",
                Locale = "locale",
                PhoneNumber = "phone_number",
                Preferences = new()
                {
                    Notifications = new Dictionary<string, Models::Preference>()
                    {
                        {
                            "foo",
                            new()
                            {
                                Status = Models::PreferenceStatus.OptedIn,
                                ChannelPreferences =
                                [
                                    new(Models::ChannelClassification.DirectMessage),
                                ],
                                Rules = [new() { Until = "until", Start = "start" }],
                                Source = Models::Source.Subscription,
                            }
                        },
                    },
                    Categories = new Dictionary<string, Models::Preference>()
                    {
                        {
                            "foo",
                            new()
                            {
                                Status = Models::PreferenceStatus.OptedIn,
                                ChannelPreferences =
                                [
                                    new(Models::ChannelClassification.DirectMessage),
                                ],
                                Rules = [new() { Until = "until", Start = "start" }],
                                Source = Models::Source.Subscription,
                            }
                        },
                    },
                    TemplateID = "templateId",
                },
                TenantID = "tenant_id",
                UserID = "user_id",
            },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Message>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedBrandID = "brand_id";
        Dictionary<string, Models::Channel> expectedChannels = new()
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
                    RoutingMethod = Models::RoutingMethod.All,
                    Timeouts = new() { Channel = 0, Provider = 0 },
                }
            },
        };
        Content expectedContent = new Models::ElementalContentSugar()
        {
            Body = "body",
            Title = "title",
        };
        Models::MessageContext expectedContext = new() { TenantID = "tenant_id" };
        Dictionary<string, JsonElement> expectedData = new()
        {
            { "foo", JsonSerializer.SerializeToElement("bar") },
        };
        Delay expectedDelay = new()
        {
            Duration = 0,
            Timezone = "timezone",
            Until = "until",
        };
        Expiry expectedExpiry = new() { ExpiresIn = "string", ExpiresAt = "expires_at" };
        Metadata expectedMetadata = new()
        {
            Event = "event",
            Tags = ["string"],
            TraceID = "trace_id",
            Utm = new()
            {
                Campaign = "campaign",
                Content = "content",
                Medium = "medium",
                Source = "source",
                Term = "term",
            },
        };
        Preferences expectedPreferences = new("subscription_topic_id");
        Dictionary<string, Models::MessageProvidersType> expectedProviders = new()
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
        };
        Routing expectedRouting = new() { Channels = ["string"], Method = Method.All };
        string expectedTemplate = "template";
        Timeout expectedTimeout = new()
        {
            Channel = new Dictionary<string, long>() { { "foo", 0 } },
            Criteria = Criteria.NoEscalation,
            Escalation = 0,
            Message = 0,
            Provider = new Dictionary<string, long>() { { "foo", 0 } },
        };
        To expectedTo = new Models::UserRecipient()
        {
            AccountID = "account_id",
            Context = new() { TenantID = "tenant_id" },
            Data = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Email = "email",
            ListID = "list_id",
            Locale = "locale",
            PhoneNumber = "phone_number",
            Preferences = new()
            {
                Notifications = new Dictionary<string, Models::Preference>()
                {
                    {
                        "foo",
                        new()
                        {
                            Status = Models::PreferenceStatus.OptedIn,
                            ChannelPreferences = [new(Models::ChannelClassification.DirectMessage)],
                            Rules = [new() { Until = "until", Start = "start" }],
                            Source = Models::Source.Subscription,
                        }
                    },
                },
                Categories = new Dictionary<string, Models::Preference>()
                {
                    {
                        "foo",
                        new()
                        {
                            Status = Models::PreferenceStatus.OptedIn,
                            ChannelPreferences = [new(Models::ChannelClassification.DirectMessage)],
                            Rules = [new() { Until = "until", Start = "start" }],
                            Source = Models::Source.Subscription,
                        }
                    },
                },
                TemplateID = "templateId",
            },
            TenantID = "tenant_id",
            UserID = "user_id",
        };

        Assert.Equal(expectedBrandID, deserialized.BrandID);
        Assert.NotNull(deserialized.Channels);
        Assert.Equal(expectedChannels.Count, deserialized.Channels.Count);
        foreach (var item in expectedChannels)
        {
            Assert.True(deserialized.Channels.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Channels[item.Key]);
        }
        Assert.Equal(expectedContent, deserialized.Content);
        Assert.Equal(expectedContext, deserialized.Context);
        Assert.NotNull(deserialized.Data);
        Assert.Equal(expectedData.Count, deserialized.Data.Count);
        foreach (var item in expectedData)
        {
            Assert.True(deserialized.Data.TryGetValue(item.Key, out var value));

            Assert.True(JsonElement.DeepEquals(value, deserialized.Data[item.Key]));
        }
        Assert.Equal(expectedDelay, deserialized.Delay);
        Assert.Equal(expectedExpiry, deserialized.Expiry);
        Assert.Equal(expectedMetadata, deserialized.Metadata);
        Assert.Equal(expectedPreferences, deserialized.Preferences);
        Assert.NotNull(deserialized.Providers);
        Assert.Equal(expectedProviders.Count, deserialized.Providers.Count);
        foreach (var item in expectedProviders)
        {
            Assert.True(deserialized.Providers.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Providers[item.Key]);
        }
        Assert.Equal(expectedRouting, deserialized.Routing);
        Assert.Equal(expectedTemplate, deserialized.Template);
        Assert.Equal(expectedTimeout, deserialized.Timeout);
        Assert.Equal(expectedTo, deserialized.To);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Message
        {
            BrandID = "brand_id",
            Channels = new Dictionary<string, Models::Channel>()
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
                        RoutingMethod = Models::RoutingMethod.All,
                        Timeouts = new() { Channel = 0, Provider = 0 },
                    }
                },
            },
            Content = new Models::ElementalContentSugar() { Body = "body", Title = "title" },
            Context = new() { TenantID = "tenant_id" },
            Data = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Delay = new()
            {
                Duration = 0,
                Timezone = "timezone",
                Until = "until",
            },
            Expiry = new() { ExpiresIn = "string", ExpiresAt = "expires_at" },
            Metadata = new()
            {
                Event = "event",
                Tags = ["string"],
                TraceID = "trace_id",
                Utm = new()
                {
                    Campaign = "campaign",
                    Content = "content",
                    Medium = "medium",
                    Source = "source",
                    Term = "term",
                },
            },
            Preferences = new("subscription_topic_id"),
            Providers = new Dictionary<string, Models::MessageProvidersType>()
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
            Routing = new() { Channels = ["string"], Method = Method.All },
            Template = "template",
            Timeout = new()
            {
                Channel = new Dictionary<string, long>() { { "foo", 0 } },
                Criteria = Criteria.NoEscalation,
                Escalation = 0,
                Message = 0,
                Provider = new Dictionary<string, long>() { { "foo", 0 } },
            },
            To = new Models::UserRecipient()
            {
                AccountID = "account_id",
                Context = new() { TenantID = "tenant_id" },
                Data = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                Email = "email",
                ListID = "list_id",
                Locale = "locale",
                PhoneNumber = "phone_number",
                Preferences = new()
                {
                    Notifications = new Dictionary<string, Models::Preference>()
                    {
                        {
                            "foo",
                            new()
                            {
                                Status = Models::PreferenceStatus.OptedIn,
                                ChannelPreferences =
                                [
                                    new(Models::ChannelClassification.DirectMessage),
                                ],
                                Rules = [new() { Until = "until", Start = "start" }],
                                Source = Models::Source.Subscription,
                            }
                        },
                    },
                    Categories = new Dictionary<string, Models::Preference>()
                    {
                        {
                            "foo",
                            new()
                            {
                                Status = Models::PreferenceStatus.OptedIn,
                                ChannelPreferences =
                                [
                                    new(Models::ChannelClassification.DirectMessage),
                                ],
                                Rules = [new() { Until = "until", Start = "start" }],
                                Source = Models::Source.Subscription,
                            }
                        },
                    },
                    TemplateID = "templateId",
                },
                TenantID = "tenant_id",
                UserID = "user_id",
            },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Message
        {
            BrandID = "brand_id",
            Channels = new Dictionary<string, Models::Channel>()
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
                        RoutingMethod = Models::RoutingMethod.All,
                        Timeouts = new() { Channel = 0, Provider = 0 },
                    }
                },
            },
            Context = new() { TenantID = "tenant_id" },
            Data = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Delay = new()
            {
                Duration = 0,
                Timezone = "timezone",
                Until = "until",
            },
            Expiry = new() { ExpiresIn = "string", ExpiresAt = "expires_at" },
            Metadata = new()
            {
                Event = "event",
                Tags = ["string"],
                TraceID = "trace_id",
                Utm = new()
                {
                    Campaign = "campaign",
                    Content = "content",
                    Medium = "medium",
                    Source = "source",
                    Term = "term",
                },
            },
            Preferences = new("subscription_topic_id"),
            Providers = new Dictionary<string, Models::MessageProvidersType>()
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
            Routing = new() { Channels = ["string"], Method = Method.All },
            Template = "template",
            Timeout = new()
            {
                Channel = new Dictionary<string, long>() { { "foo", 0 } },
                Criteria = Criteria.NoEscalation,
                Escalation = 0,
                Message = 0,
                Provider = new Dictionary<string, long>() { { "foo", 0 } },
            },
            To = new Models::UserRecipient()
            {
                AccountID = "account_id",
                Context = new() { TenantID = "tenant_id" },
                Data = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                Email = "email",
                ListID = "list_id",
                Locale = "locale",
                PhoneNumber = "phone_number",
                Preferences = new()
                {
                    Notifications = new Dictionary<string, Models::Preference>()
                    {
                        {
                            "foo",
                            new()
                            {
                                Status = Models::PreferenceStatus.OptedIn,
                                ChannelPreferences =
                                [
                                    new(Models::ChannelClassification.DirectMessage),
                                ],
                                Rules = [new() { Until = "until", Start = "start" }],
                                Source = Models::Source.Subscription,
                            }
                        },
                    },
                    Categories = new Dictionary<string, Models::Preference>()
                    {
                        {
                            "foo",
                            new()
                            {
                                Status = Models::PreferenceStatus.OptedIn,
                                ChannelPreferences =
                                [
                                    new(Models::ChannelClassification.DirectMessage),
                                ],
                                Rules = [new() { Until = "until", Start = "start" }],
                                Source = Models::Source.Subscription,
                            }
                        },
                    },
                    TemplateID = "templateId",
                },
                TenantID = "tenant_id",
                UserID = "user_id",
            },
        };

        Assert.Null(model.Content);
        Assert.False(model.RawData.ContainsKey("content"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Message
        {
            BrandID = "brand_id",
            Channels = new Dictionary<string, Models::Channel>()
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
                        RoutingMethod = Models::RoutingMethod.All,
                        Timeouts = new() { Channel = 0, Provider = 0 },
                    }
                },
            },
            Context = new() { TenantID = "tenant_id" },
            Data = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Delay = new()
            {
                Duration = 0,
                Timezone = "timezone",
                Until = "until",
            },
            Expiry = new() { ExpiresIn = "string", ExpiresAt = "expires_at" },
            Metadata = new()
            {
                Event = "event",
                Tags = ["string"],
                TraceID = "trace_id",
                Utm = new()
                {
                    Campaign = "campaign",
                    Content = "content",
                    Medium = "medium",
                    Source = "source",
                    Term = "term",
                },
            },
            Preferences = new("subscription_topic_id"),
            Providers = new Dictionary<string, Models::MessageProvidersType>()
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
            Routing = new() { Channels = ["string"], Method = Method.All },
            Template = "template",
            Timeout = new()
            {
                Channel = new Dictionary<string, long>() { { "foo", 0 } },
                Criteria = Criteria.NoEscalation,
                Escalation = 0,
                Message = 0,
                Provider = new Dictionary<string, long>() { { "foo", 0 } },
            },
            To = new Models::UserRecipient()
            {
                AccountID = "account_id",
                Context = new() { TenantID = "tenant_id" },
                Data = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                Email = "email",
                ListID = "list_id",
                Locale = "locale",
                PhoneNumber = "phone_number",
                Preferences = new()
                {
                    Notifications = new Dictionary<string, Models::Preference>()
                    {
                        {
                            "foo",
                            new()
                            {
                                Status = Models::PreferenceStatus.OptedIn,
                                ChannelPreferences =
                                [
                                    new(Models::ChannelClassification.DirectMessage),
                                ],
                                Rules = [new() { Until = "until", Start = "start" }],
                                Source = Models::Source.Subscription,
                            }
                        },
                    },
                    Categories = new Dictionary<string, Models::Preference>()
                    {
                        {
                            "foo",
                            new()
                            {
                                Status = Models::PreferenceStatus.OptedIn,
                                ChannelPreferences =
                                [
                                    new(Models::ChannelClassification.DirectMessage),
                                ],
                                Rules = [new() { Until = "until", Start = "start" }],
                                Source = Models::Source.Subscription,
                            }
                        },
                    },
                    TemplateID = "templateId",
                },
                TenantID = "tenant_id",
                UserID = "user_id",
            },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Message
        {
            BrandID = "brand_id",
            Channels = new Dictionary<string, Models::Channel>()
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
                        RoutingMethod = Models::RoutingMethod.All,
                        Timeouts = new() { Channel = 0, Provider = 0 },
                    }
                },
            },
            Context = new() { TenantID = "tenant_id" },
            Data = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Delay = new()
            {
                Duration = 0,
                Timezone = "timezone",
                Until = "until",
            },
            Expiry = new() { ExpiresIn = "string", ExpiresAt = "expires_at" },
            Metadata = new()
            {
                Event = "event",
                Tags = ["string"],
                TraceID = "trace_id",
                Utm = new()
                {
                    Campaign = "campaign",
                    Content = "content",
                    Medium = "medium",
                    Source = "source",
                    Term = "term",
                },
            },
            Preferences = new("subscription_topic_id"),
            Providers = new Dictionary<string, Models::MessageProvidersType>()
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
            Routing = new() { Channels = ["string"], Method = Method.All },
            Template = "template",
            Timeout = new()
            {
                Channel = new Dictionary<string, long>() { { "foo", 0 } },
                Criteria = Criteria.NoEscalation,
                Escalation = 0,
                Message = 0,
                Provider = new Dictionary<string, long>() { { "foo", 0 } },
            },
            To = new Models::UserRecipient()
            {
                AccountID = "account_id",
                Context = new() { TenantID = "tenant_id" },
                Data = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                Email = "email",
                ListID = "list_id",
                Locale = "locale",
                PhoneNumber = "phone_number",
                Preferences = new()
                {
                    Notifications = new Dictionary<string, Models::Preference>()
                    {
                        {
                            "foo",
                            new()
                            {
                                Status = Models::PreferenceStatus.OptedIn,
                                ChannelPreferences =
                                [
                                    new(Models::ChannelClassification.DirectMessage),
                                ],
                                Rules = [new() { Until = "until", Start = "start" }],
                                Source = Models::Source.Subscription,
                            }
                        },
                    },
                    Categories = new Dictionary<string, Models::Preference>()
                    {
                        {
                            "foo",
                            new()
                            {
                                Status = Models::PreferenceStatus.OptedIn,
                                ChannelPreferences =
                                [
                                    new(Models::ChannelClassification.DirectMessage),
                                ],
                                Rules = [new() { Until = "until", Start = "start" }],
                                Source = Models::Source.Subscription,
                            }
                        },
                    },
                    TemplateID = "templateId",
                },
                TenantID = "tenant_id",
                UserID = "user_id",
            },

            // Null should be interpreted as omitted for these properties
            Content = null,
        };

        Assert.Null(model.Content);
        Assert.False(model.RawData.ContainsKey("content"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Message
        {
            BrandID = "brand_id",
            Channels = new Dictionary<string, Models::Channel>()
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
                        RoutingMethod = Models::RoutingMethod.All,
                        Timeouts = new() { Channel = 0, Provider = 0 },
                    }
                },
            },
            Context = new() { TenantID = "tenant_id" },
            Data = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Delay = new()
            {
                Duration = 0,
                Timezone = "timezone",
                Until = "until",
            },
            Expiry = new() { ExpiresIn = "string", ExpiresAt = "expires_at" },
            Metadata = new()
            {
                Event = "event",
                Tags = ["string"],
                TraceID = "trace_id",
                Utm = new()
                {
                    Campaign = "campaign",
                    Content = "content",
                    Medium = "medium",
                    Source = "source",
                    Term = "term",
                },
            },
            Preferences = new("subscription_topic_id"),
            Providers = new Dictionary<string, Models::MessageProvidersType>()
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
            Routing = new() { Channels = ["string"], Method = Method.All },
            Template = "template",
            Timeout = new()
            {
                Channel = new Dictionary<string, long>() { { "foo", 0 } },
                Criteria = Criteria.NoEscalation,
                Escalation = 0,
                Message = 0,
                Provider = new Dictionary<string, long>() { { "foo", 0 } },
            },
            To = new Models::UserRecipient()
            {
                AccountID = "account_id",
                Context = new() { TenantID = "tenant_id" },
                Data = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                Email = "email",
                ListID = "list_id",
                Locale = "locale",
                PhoneNumber = "phone_number",
                Preferences = new()
                {
                    Notifications = new Dictionary<string, Models::Preference>()
                    {
                        {
                            "foo",
                            new()
                            {
                                Status = Models::PreferenceStatus.OptedIn,
                                ChannelPreferences =
                                [
                                    new(Models::ChannelClassification.DirectMessage),
                                ],
                                Rules = [new() { Until = "until", Start = "start" }],
                                Source = Models::Source.Subscription,
                            }
                        },
                    },
                    Categories = new Dictionary<string, Models::Preference>()
                    {
                        {
                            "foo",
                            new()
                            {
                                Status = Models::PreferenceStatus.OptedIn,
                                ChannelPreferences =
                                [
                                    new(Models::ChannelClassification.DirectMessage),
                                ],
                                Rules = [new() { Until = "until", Start = "start" }],
                                Source = Models::Source.Subscription,
                            }
                        },
                    },
                    TemplateID = "templateId",
                },
                TenantID = "tenant_id",
                UserID = "user_id",
            },

            // Null should be interpreted as omitted for these properties
            Content = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Message
        {
            Content = new Models::ElementalContentSugar() { Body = "body", Title = "title" },
        };

        Assert.Null(model.BrandID);
        Assert.False(model.RawData.ContainsKey("brand_id"));
        Assert.Null(model.Channels);
        Assert.False(model.RawData.ContainsKey("channels"));
        Assert.Null(model.Context);
        Assert.False(model.RawData.ContainsKey("context"));
        Assert.Null(model.Data);
        Assert.False(model.RawData.ContainsKey("data"));
        Assert.Null(model.Delay);
        Assert.False(model.RawData.ContainsKey("delay"));
        Assert.Null(model.Expiry);
        Assert.False(model.RawData.ContainsKey("expiry"));
        Assert.Null(model.Metadata);
        Assert.False(model.RawData.ContainsKey("metadata"));
        Assert.Null(model.Preferences);
        Assert.False(model.RawData.ContainsKey("preferences"));
        Assert.Null(model.Providers);
        Assert.False(model.RawData.ContainsKey("providers"));
        Assert.Null(model.Routing);
        Assert.False(model.RawData.ContainsKey("routing"));
        Assert.Null(model.Template);
        Assert.False(model.RawData.ContainsKey("template"));
        Assert.Null(model.Timeout);
        Assert.False(model.RawData.ContainsKey("timeout"));
        Assert.Null(model.To);
        Assert.False(model.RawData.ContainsKey("to"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Message
        {
            Content = new Models::ElementalContentSugar() { Body = "body", Title = "title" },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Message
        {
            Content = new Models::ElementalContentSugar() { Body = "body", Title = "title" },

            BrandID = null,
            Channels = null,
            Context = null,
            Data = null,
            Delay = null,
            Expiry = null,
            Metadata = null,
            Preferences = null,
            Providers = null,
            Routing = null,
            Template = null,
            Timeout = null,
            To = null,
        };

        Assert.Null(model.BrandID);
        Assert.True(model.RawData.ContainsKey("brand_id"));
        Assert.Null(model.Channels);
        Assert.True(model.RawData.ContainsKey("channels"));
        Assert.Null(model.Context);
        Assert.True(model.RawData.ContainsKey("context"));
        Assert.Null(model.Data);
        Assert.True(model.RawData.ContainsKey("data"));
        Assert.Null(model.Delay);
        Assert.True(model.RawData.ContainsKey("delay"));
        Assert.Null(model.Expiry);
        Assert.True(model.RawData.ContainsKey("expiry"));
        Assert.Null(model.Metadata);
        Assert.True(model.RawData.ContainsKey("metadata"));
        Assert.Null(model.Preferences);
        Assert.True(model.RawData.ContainsKey("preferences"));
        Assert.Null(model.Providers);
        Assert.True(model.RawData.ContainsKey("providers"));
        Assert.Null(model.Routing);
        Assert.True(model.RawData.ContainsKey("routing"));
        Assert.Null(model.Template);
        Assert.True(model.RawData.ContainsKey("template"));
        Assert.Null(model.Timeout);
        Assert.True(model.RawData.ContainsKey("timeout"));
        Assert.Null(model.To);
        Assert.True(model.RawData.ContainsKey("to"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Message
        {
            Content = new Models::ElementalContentSugar() { Body = "body", Title = "title" },

            BrandID = null,
            Channels = null,
            Context = null,
            Data = null,
            Delay = null,
            Expiry = null,
            Metadata = null,
            Preferences = null,
            Providers = null,
            Routing = null,
            Template = null,
            Timeout = null,
            To = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Message
        {
            BrandID = "brand_id",
            Channels = new Dictionary<string, Models::Channel>()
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
                        RoutingMethod = Models::RoutingMethod.All,
                        Timeouts = new() { Channel = 0, Provider = 0 },
                    }
                },
            },
            Content = new Models::ElementalContentSugar() { Body = "body", Title = "title" },
            Context = new() { TenantID = "tenant_id" },
            Data = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Delay = new()
            {
                Duration = 0,
                Timezone = "timezone",
                Until = "until",
            },
            Expiry = new() { ExpiresIn = "string", ExpiresAt = "expires_at" },
            Metadata = new()
            {
                Event = "event",
                Tags = ["string"],
                TraceID = "trace_id",
                Utm = new()
                {
                    Campaign = "campaign",
                    Content = "content",
                    Medium = "medium",
                    Source = "source",
                    Term = "term",
                },
            },
            Preferences = new("subscription_topic_id"),
            Providers = new Dictionary<string, Models::MessageProvidersType>()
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
            Routing = new() { Channels = ["string"], Method = Method.All },
            Template = "template",
            Timeout = new()
            {
                Channel = new Dictionary<string, long>() { { "foo", 0 } },
                Criteria = Criteria.NoEscalation,
                Escalation = 0,
                Message = 0,
                Provider = new Dictionary<string, long>() { { "foo", 0 } },
            },
            To = new Models::UserRecipient()
            {
                AccountID = "account_id",
                Context = new() { TenantID = "tenant_id" },
                Data = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                Email = "email",
                ListID = "list_id",
                Locale = "locale",
                PhoneNumber = "phone_number",
                Preferences = new()
                {
                    Notifications = new Dictionary<string, Models::Preference>()
                    {
                        {
                            "foo",
                            new()
                            {
                                Status = Models::PreferenceStatus.OptedIn,
                                ChannelPreferences =
                                [
                                    new(Models::ChannelClassification.DirectMessage),
                                ],
                                Rules = [new() { Until = "until", Start = "start" }],
                                Source = Models::Source.Subscription,
                            }
                        },
                    },
                    Categories = new Dictionary<string, Models::Preference>()
                    {
                        {
                            "foo",
                            new()
                            {
                                Status = Models::PreferenceStatus.OptedIn,
                                ChannelPreferences =
                                [
                                    new(Models::ChannelClassification.DirectMessage),
                                ],
                                Rules = [new() { Until = "until", Start = "start" }],
                                Source = Models::Source.Subscription,
                            }
                        },
                    },
                    TemplateID = "templateId",
                },
                TenantID = "tenant_id",
                UserID = "user_id",
            },
        };

        Message copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ContentTest : TestBase
{
    [Fact]
    public void ElementalContentSugarValidationWorks()
    {
        Content value = new Models::ElementalContentSugar() { Body = "body", Title = "title" };
        value.Validate();
    }

    [Fact]
    public void ElementalValidationWorks()
    {
        Content value = new Models::ElementalContent()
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
            Scope = Models::Scope.Default,
        };
        value.Validate();
    }

    [Fact]
    public void ElementalContentSugarSerializationRoundtripWorks()
    {
        Content value = new Models::ElementalContentSugar() { Body = "body", Title = "title" };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Content>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ElementalSerializationRoundtripWorks()
    {
        Content value = new Models::ElementalContent()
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
            Scope = Models::Scope.Default,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Content>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class DelayTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Delay
        {
            Duration = 0,
            Timezone = "timezone",
            Until = "until",
        };

        long expectedDuration = 0;
        string expectedTimezone = "timezone";
        string expectedUntil = "until";

        Assert.Equal(expectedDuration, model.Duration);
        Assert.Equal(expectedTimezone, model.Timezone);
        Assert.Equal(expectedUntil, model.Until);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Delay
        {
            Duration = 0,
            Timezone = "timezone",
            Until = "until",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Delay>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Delay
        {
            Duration = 0,
            Timezone = "timezone",
            Until = "until",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Delay>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        long expectedDuration = 0;
        string expectedTimezone = "timezone";
        string expectedUntil = "until";

        Assert.Equal(expectedDuration, deserialized.Duration);
        Assert.Equal(expectedTimezone, deserialized.Timezone);
        Assert.Equal(expectedUntil, deserialized.Until);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Delay
        {
            Duration = 0,
            Timezone = "timezone",
            Until = "until",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Delay { };

        Assert.Null(model.Duration);
        Assert.False(model.RawData.ContainsKey("duration"));
        Assert.Null(model.Timezone);
        Assert.False(model.RawData.ContainsKey("timezone"));
        Assert.Null(model.Until);
        Assert.False(model.RawData.ContainsKey("until"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Delay { };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Delay
        {
            Duration = null,
            Timezone = null,
            Until = null,
        };

        Assert.Null(model.Duration);
        Assert.True(model.RawData.ContainsKey("duration"));
        Assert.Null(model.Timezone);
        Assert.True(model.RawData.ContainsKey("timezone"));
        Assert.Null(model.Until);
        Assert.True(model.RawData.ContainsKey("until"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Delay
        {
            Duration = null,
            Timezone = null,
            Until = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Delay
        {
            Duration = 0,
            Timezone = "timezone",
            Until = "until",
        };

        Delay copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ExpiryTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Expiry { ExpiresIn = "string", ExpiresAt = "expires_at" };

        ExpiresIn expectedExpiresIn = "string";
        string expectedExpiresAt = "expires_at";

        Assert.Equal(expectedExpiresIn, model.ExpiresIn);
        Assert.Equal(expectedExpiresAt, model.ExpiresAt);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Expiry { ExpiresIn = "string", ExpiresAt = "expires_at" };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Expiry>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Expiry { ExpiresIn = "string", ExpiresAt = "expires_at" };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Expiry>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        ExpiresIn expectedExpiresIn = "string";
        string expectedExpiresAt = "expires_at";

        Assert.Equal(expectedExpiresIn, deserialized.ExpiresIn);
        Assert.Equal(expectedExpiresAt, deserialized.ExpiresAt);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Expiry { ExpiresIn = "string", ExpiresAt = "expires_at" };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Expiry { ExpiresIn = "string" };

        Assert.Null(model.ExpiresAt);
        Assert.False(model.RawData.ContainsKey("expires_at"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Expiry { ExpiresIn = "string" };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Expiry
        {
            ExpiresIn = "string",

            ExpiresAt = null,
        };

        Assert.Null(model.ExpiresAt);
        Assert.True(model.RawData.ContainsKey("expires_at"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Expiry
        {
            ExpiresIn = "string",

            ExpiresAt = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Expiry { ExpiresIn = "string", ExpiresAt = "expires_at" };

        Expiry copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ExpiresInTest : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        ExpiresIn value = "string";
        value.Validate();
    }

    [Fact]
    public void LongValidationWorks()
    {
        ExpiresIn value = 0;
        value.Validate();
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        ExpiresIn value = "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ExpiresIn>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void LongSerializationRoundtripWorks()
    {
        ExpiresIn value = 0;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ExpiresIn>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class MetadataTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Metadata
        {
            Event = "event",
            Tags = ["string"],
            TraceID = "trace_id",
            Utm = new()
            {
                Campaign = "campaign",
                Content = "content",
                Medium = "medium",
                Source = "source",
                Term = "term",
            },
        };

        string expectedEvent = "event";
        List<string> expectedTags = ["string"];
        string expectedTraceID = "trace_id";
        Models::Utm expectedUtm = new()
        {
            Campaign = "campaign",
            Content = "content",
            Medium = "medium",
            Source = "source",
            Term = "term",
        };

        Assert.Equal(expectedEvent, model.Event);
        Assert.NotNull(model.Tags);
        Assert.Equal(expectedTags.Count, model.Tags.Count);
        for (int i = 0; i < expectedTags.Count; i++)
        {
            Assert.Equal(expectedTags[i], model.Tags[i]);
        }
        Assert.Equal(expectedTraceID, model.TraceID);
        Assert.Equal(expectedUtm, model.Utm);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Metadata
        {
            Event = "event",
            Tags = ["string"],
            TraceID = "trace_id",
            Utm = new()
            {
                Campaign = "campaign",
                Content = "content",
                Medium = "medium",
                Source = "source",
                Term = "term",
            },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Metadata>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Metadata
        {
            Event = "event",
            Tags = ["string"],
            TraceID = "trace_id",
            Utm = new()
            {
                Campaign = "campaign",
                Content = "content",
                Medium = "medium",
                Source = "source",
                Term = "term",
            },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Metadata>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedEvent = "event";
        List<string> expectedTags = ["string"];
        string expectedTraceID = "trace_id";
        Models::Utm expectedUtm = new()
        {
            Campaign = "campaign",
            Content = "content",
            Medium = "medium",
            Source = "source",
            Term = "term",
        };

        Assert.Equal(expectedEvent, deserialized.Event);
        Assert.NotNull(deserialized.Tags);
        Assert.Equal(expectedTags.Count, deserialized.Tags.Count);
        for (int i = 0; i < expectedTags.Count; i++)
        {
            Assert.Equal(expectedTags[i], deserialized.Tags[i]);
        }
        Assert.Equal(expectedTraceID, deserialized.TraceID);
        Assert.Equal(expectedUtm, deserialized.Utm);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Metadata
        {
            Event = "event",
            Tags = ["string"],
            TraceID = "trace_id",
            Utm = new()
            {
                Campaign = "campaign",
                Content = "content",
                Medium = "medium",
                Source = "source",
                Term = "term",
            },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Metadata { };

        Assert.Null(model.Event);
        Assert.False(model.RawData.ContainsKey("event"));
        Assert.Null(model.Tags);
        Assert.False(model.RawData.ContainsKey("tags"));
        Assert.Null(model.TraceID);
        Assert.False(model.RawData.ContainsKey("trace_id"));
        Assert.Null(model.Utm);
        Assert.False(model.RawData.ContainsKey("utm"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Metadata { };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Metadata
        {
            Event = null,
            Tags = null,
            TraceID = null,
            Utm = null,
        };

        Assert.Null(model.Event);
        Assert.True(model.RawData.ContainsKey("event"));
        Assert.Null(model.Tags);
        Assert.True(model.RawData.ContainsKey("tags"));
        Assert.Null(model.TraceID);
        Assert.True(model.RawData.ContainsKey("trace_id"));
        Assert.Null(model.Utm);
        Assert.True(model.RawData.ContainsKey("utm"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Metadata
        {
            Event = null,
            Tags = null,
            TraceID = null,
            Utm = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Metadata
        {
            Event = "event",
            Tags = ["string"],
            TraceID = "trace_id",
            Utm = new()
            {
                Campaign = "campaign",
                Content = "content",
                Medium = "medium",
                Source = "source",
                Term = "term",
            },
        };

        Metadata copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PreferencesTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Preferences { SubscriptionTopicID = "subscription_topic_id" };

        string expectedSubscriptionTopicID = "subscription_topic_id";

        Assert.Equal(expectedSubscriptionTopicID, model.SubscriptionTopicID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Preferences { SubscriptionTopicID = "subscription_topic_id" };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Preferences>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Preferences { SubscriptionTopicID = "subscription_topic_id" };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Preferences>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedSubscriptionTopicID = "subscription_topic_id";

        Assert.Equal(expectedSubscriptionTopicID, deserialized.SubscriptionTopicID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Preferences { SubscriptionTopicID = "subscription_topic_id" };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Preferences { SubscriptionTopicID = "subscription_topic_id" };

        Preferences copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class RoutingTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Routing { Channels = ["string"], Method = Method.All };

        List<Models::MessageRoutingChannel> expectedChannels = ["string"];
        ApiEnum<string, Method> expectedMethod = Method.All;

        Assert.Equal(expectedChannels.Count, model.Channels.Count);
        for (int i = 0; i < expectedChannels.Count; i++)
        {
            Assert.Equal(expectedChannels[i], model.Channels[i]);
        }
        Assert.Equal(expectedMethod, model.Method);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Routing { Channels = ["string"], Method = Method.All };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Routing>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Routing { Channels = ["string"], Method = Method.All };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Routing>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<Models::MessageRoutingChannel> expectedChannels = ["string"];
        ApiEnum<string, Method> expectedMethod = Method.All;

        Assert.Equal(expectedChannels.Count, deserialized.Channels.Count);
        for (int i = 0; i < expectedChannels.Count; i++)
        {
            Assert.Equal(expectedChannels[i], deserialized.Channels[i]);
        }
        Assert.Equal(expectedMethod, deserialized.Method);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Routing { Channels = ["string"], Method = Method.All };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Routing { Channels = ["string"], Method = Method.All };

        Routing copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class MethodTest : TestBase
{
    [Theory]
    [InlineData(Method.All)]
    [InlineData(Method.Single)]
    public void Validation_Works(Method rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Method> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Method>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<CourierInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Method.All)]
    [InlineData(Method.Single)]
    public void SerializationRoundtrip_Works(Method rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Method> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Method>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Method>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Method>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class TimeoutTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Timeout
        {
            Channel = new Dictionary<string, long>() { { "foo", 0 } },
            Criteria = Criteria.NoEscalation,
            Escalation = 0,
            Message = 0,
            Provider = new Dictionary<string, long>() { { "foo", 0 } },
        };

        Dictionary<string, long> expectedChannel = new() { { "foo", 0 } };
        ApiEnum<string, Criteria> expectedCriteria = Criteria.NoEscalation;
        long expectedEscalation = 0;
        long expectedMessage = 0;
        Dictionary<string, long> expectedProvider = new() { { "foo", 0 } };

        Assert.NotNull(model.Channel);
        Assert.Equal(expectedChannel.Count, model.Channel.Count);
        foreach (var item in expectedChannel)
        {
            Assert.True(model.Channel.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Channel[item.Key]);
        }
        Assert.Equal(expectedCriteria, model.Criteria);
        Assert.Equal(expectedEscalation, model.Escalation);
        Assert.Equal(expectedMessage, model.Message);
        Assert.NotNull(model.Provider);
        Assert.Equal(expectedProvider.Count, model.Provider.Count);
        foreach (var item in expectedProvider)
        {
            Assert.True(model.Provider.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Provider[item.Key]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Timeout
        {
            Channel = new Dictionary<string, long>() { { "foo", 0 } },
            Criteria = Criteria.NoEscalation,
            Escalation = 0,
            Message = 0,
            Provider = new Dictionary<string, long>() { { "foo", 0 } },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Timeout>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Timeout
        {
            Channel = new Dictionary<string, long>() { { "foo", 0 } },
            Criteria = Criteria.NoEscalation,
            Escalation = 0,
            Message = 0,
            Provider = new Dictionary<string, long>() { { "foo", 0 } },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Timeout>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        Dictionary<string, long> expectedChannel = new() { { "foo", 0 } };
        ApiEnum<string, Criteria> expectedCriteria = Criteria.NoEscalation;
        long expectedEscalation = 0;
        long expectedMessage = 0;
        Dictionary<string, long> expectedProvider = new() { { "foo", 0 } };

        Assert.NotNull(deserialized.Channel);
        Assert.Equal(expectedChannel.Count, deserialized.Channel.Count);
        foreach (var item in expectedChannel)
        {
            Assert.True(deserialized.Channel.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Channel[item.Key]);
        }
        Assert.Equal(expectedCriteria, deserialized.Criteria);
        Assert.Equal(expectedEscalation, deserialized.Escalation);
        Assert.Equal(expectedMessage, deserialized.Message);
        Assert.NotNull(deserialized.Provider);
        Assert.Equal(expectedProvider.Count, deserialized.Provider.Count);
        foreach (var item in expectedProvider)
        {
            Assert.True(deserialized.Provider.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Provider[item.Key]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Timeout
        {
            Channel = new Dictionary<string, long>() { { "foo", 0 } },
            Criteria = Criteria.NoEscalation,
            Escalation = 0,
            Message = 0,
            Provider = new Dictionary<string, long>() { { "foo", 0 } },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Timeout { };

        Assert.Null(model.Channel);
        Assert.False(model.RawData.ContainsKey("channel"));
        Assert.Null(model.Criteria);
        Assert.False(model.RawData.ContainsKey("criteria"));
        Assert.Null(model.Escalation);
        Assert.False(model.RawData.ContainsKey("escalation"));
        Assert.Null(model.Message);
        Assert.False(model.RawData.ContainsKey("message"));
        Assert.Null(model.Provider);
        Assert.False(model.RawData.ContainsKey("provider"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Timeout { };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Timeout
        {
            Channel = null,
            Criteria = null,
            Escalation = null,
            Message = null,
            Provider = null,
        };

        Assert.Null(model.Channel);
        Assert.True(model.RawData.ContainsKey("channel"));
        Assert.Null(model.Criteria);
        Assert.True(model.RawData.ContainsKey("criteria"));
        Assert.Null(model.Escalation);
        Assert.True(model.RawData.ContainsKey("escalation"));
        Assert.Null(model.Message);
        Assert.True(model.RawData.ContainsKey("message"));
        Assert.Null(model.Provider);
        Assert.True(model.RawData.ContainsKey("provider"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Timeout
        {
            Channel = null,
            Criteria = null,
            Escalation = null,
            Message = null,
            Provider = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Timeout
        {
            Channel = new Dictionary<string, long>() { { "foo", 0 } },
            Criteria = Criteria.NoEscalation,
            Escalation = 0,
            Message = 0,
            Provider = new Dictionary<string, long>() { { "foo", 0 } },
        };

        Timeout copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CriteriaTest : TestBase
{
    [Theory]
    [InlineData(Criteria.NoEscalation)]
    [InlineData(Criteria.Delivered)]
    [InlineData(Criteria.Viewed)]
    [InlineData(Criteria.Engaged)]
    public void Validation_Works(Criteria rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Criteria> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Criteria>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<CourierInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Criteria.NoEscalation)]
    [InlineData(Criteria.Delivered)]
    [InlineData(Criteria.Viewed)]
    [InlineData(Criteria.Engaged)]
    public void SerializationRoundtrip_Works(Criteria rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Criteria> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Criteria>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Criteria>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Criteria>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class ToTest : TestBase
{
    [Fact]
    public void UserRecipientValidationWorks()
    {
        To value = new Models::UserRecipient()
        {
            AccountID = "account_id",
            Context = new() { TenantID = "tenant_id" },
            Data = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Email = "email",
            ListID = "list_id",
            Locale = "locale",
            PhoneNumber = "phone_number",
            Preferences = new()
            {
                Notifications = new Dictionary<string, Models::Preference>()
                {
                    {
                        "foo",
                        new()
                        {
                            Status = Models::PreferenceStatus.OptedIn,
                            ChannelPreferences = [new(Models::ChannelClassification.DirectMessage)],
                            Rules = [new() { Until = "until", Start = "start" }],
                            Source = Models::Source.Subscription,
                        }
                    },
                },
                Categories = new Dictionary<string, Models::Preference>()
                {
                    {
                        "foo",
                        new()
                        {
                            Status = Models::PreferenceStatus.OptedIn,
                            ChannelPreferences = [new(Models::ChannelClassification.DirectMessage)],
                            Rules = [new() { Until = "until", Start = "start" }],
                            Source = Models::Source.Subscription,
                        }
                    },
                },
                TemplateID = "templateId",
            },
            TenantID = "tenant_id",
            UserID = "user_id",
        };
        value.Validate();
    }

    [Fact]
    public void AudienceRecipientValidationWorks()
    {
        To value = new Models::AudienceRecipient()
        {
            AudienceID = "audience_id",
            Data = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Filters =
            [
                new()
                {
                    Operator = Models::Operator.MemberOf,
                    Path = Models::Path.AccountID,
                    Value = "value",
                },
            ],
        };
        value.Validate();
    }

    [Fact]
    public void ListRecipientValidationWorks()
    {
        To value = new Models::ListRecipient()
        {
            Data = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Filters =
            [
                new()
                {
                    Operator = Models::ListFilterOperator.MemberOf,
                    Path = Models::ListFilterPath.AccountID,
                    Value = "value",
                },
            ],
            ListID = "list_id",
        };
        value.Validate();
    }

    [Fact]
    public void ListPatternRecipientValidationWorks()
    {
        To value = new Models::ListPatternRecipient()
        {
            Data = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            ListPattern = "list_pattern",
        };
        value.Validate();
    }

    [Fact]
    public void SlackRecipientValidationWorks()
    {
        To value = new Models::SlackRecipient(
            new Models::Slack(
                new Models::SendToSlackChannel()
                {
                    AccessToken = "access_token",
                    Channel = "channel",
                }
            )
        );
        value.Validate();
    }

    [Fact]
    public void MsTeamsRecipientValidationWorks()
    {
        To value = new Models::MsTeamsRecipient(
            new Models::MsTeams(
                new Models::SendToMsTeamsUserID()
                {
                    UserID = "user_id",
                    ServiceUrl = "service_url",
                    TenantID = "tenant_id",
                }
            )
        );
        value.Validate();
    }

    [Fact]
    public void PagerdutyRecipientValidationWorks()
    {
        To value = new Models::PagerdutyRecipient(
            new Models::Pagerduty()
            {
                EventAction = "event_action",
                RoutingKey = "routing_key",
                Severity = "severity",
                Source = "source",
            }
        );
        value.Validate();
    }

    [Fact]
    public void WebhookRecipientValidationWorks()
    {
        To value = new Models::WebhookRecipient(
            new Models::WebhookProfile()
            {
                Url = "url",
                Authentication = new()
                {
                    Mode = Models::WebhookAuthMode.None,
                    Token = "token",
                    Password = "password",
                    Username = "username",
                },
                Headers = new Dictionary<string, string>() { { "foo", "string" } },
                Method = Models::WebhookMethod.Post,
                Profile = Models::WebhookProfileType.Limited,
            }
        );
        value.Validate();
    }

    [Fact]
    public void RecipientsValidationWorks()
    {
        To value = new(
            [
                new Recipient(
                    new Models::UserRecipient()
                    {
                        AccountID = "account_id",
                        Context = new() { TenantID = "tenant_id" },
                        Data = new Dictionary<string, JsonElement>()
                        {
                            { "foo", JsonSerializer.SerializeToElement("bar") },
                        },
                        Email = "email",
                        ListID = "list_id",
                        Locale = "locale",
                        PhoneNumber = "phone_number",
                        Preferences = new()
                        {
                            Notifications = new Dictionary<string, Models::Preference>()
                            {
                                {
                                    "foo",
                                    new()
                                    {
                                        Status = Models::PreferenceStatus.OptedIn,
                                        ChannelPreferences =
                                        [
                                            new(Models::ChannelClassification.DirectMessage),
                                        ],
                                        Rules = [new() { Until = "until", Start = "start" }],
                                        Source = Models::Source.Subscription,
                                    }
                                },
                            },
                            Categories = new Dictionary<string, Models::Preference>()
                            {
                                {
                                    "foo",
                                    new()
                                    {
                                        Status = Models::PreferenceStatus.OptedIn,
                                        ChannelPreferences =
                                        [
                                            new(Models::ChannelClassification.DirectMessage),
                                        ],
                                        Rules = [new() { Until = "until", Start = "start" }],
                                        Source = Models::Source.Subscription,
                                    }
                                },
                            },
                            TemplateID = "templateId",
                        },
                        TenantID = "tenant_id",
                        UserID = "user_id",
                    }
                ),
            ]
        );
        value.Validate();
    }

    [Fact]
    public void UserRecipientSerializationRoundtripWorks()
    {
        To value = new Models::UserRecipient()
        {
            AccountID = "account_id",
            Context = new() { TenantID = "tenant_id" },
            Data = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Email = "email",
            ListID = "list_id",
            Locale = "locale",
            PhoneNumber = "phone_number",
            Preferences = new()
            {
                Notifications = new Dictionary<string, Models::Preference>()
                {
                    {
                        "foo",
                        new()
                        {
                            Status = Models::PreferenceStatus.OptedIn,
                            ChannelPreferences = [new(Models::ChannelClassification.DirectMessage)],
                            Rules = [new() { Until = "until", Start = "start" }],
                            Source = Models::Source.Subscription,
                        }
                    },
                },
                Categories = new Dictionary<string, Models::Preference>()
                {
                    {
                        "foo",
                        new()
                        {
                            Status = Models::PreferenceStatus.OptedIn,
                            ChannelPreferences = [new(Models::ChannelClassification.DirectMessage)],
                            Rules = [new() { Until = "until", Start = "start" }],
                            Source = Models::Source.Subscription,
                        }
                    },
                },
                TemplateID = "templateId",
            },
            TenantID = "tenant_id",
            UserID = "user_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<To>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AudienceRecipientSerializationRoundtripWorks()
    {
        To value = new Models::AudienceRecipient()
        {
            AudienceID = "audience_id",
            Data = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Filters =
            [
                new()
                {
                    Operator = Models::Operator.MemberOf,
                    Path = Models::Path.AccountID,
                    Value = "value",
                },
            ],
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<To>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ListRecipientSerializationRoundtripWorks()
    {
        To value = new Models::ListRecipient()
        {
            Data = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Filters =
            [
                new()
                {
                    Operator = Models::ListFilterOperator.MemberOf,
                    Path = Models::ListFilterPath.AccountID,
                    Value = "value",
                },
            ],
            ListID = "list_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<To>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ListPatternRecipientSerializationRoundtripWorks()
    {
        To value = new Models::ListPatternRecipient()
        {
            Data = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            ListPattern = "list_pattern",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<To>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SlackRecipientSerializationRoundtripWorks()
    {
        To value = new Models::SlackRecipient(
            new Models::Slack(
                new Models::SendToSlackChannel()
                {
                    AccessToken = "access_token",
                    Channel = "channel",
                }
            )
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<To>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void MsTeamsRecipientSerializationRoundtripWorks()
    {
        To value = new Models::MsTeamsRecipient(
            new Models::MsTeams(
                new Models::SendToMsTeamsUserID()
                {
                    UserID = "user_id",
                    ServiceUrl = "service_url",
                    TenantID = "tenant_id",
                }
            )
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<To>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void PagerdutyRecipientSerializationRoundtripWorks()
    {
        To value = new Models::PagerdutyRecipient(
            new Models::Pagerduty()
            {
                EventAction = "event_action",
                RoutingKey = "routing_key",
                Severity = "severity",
                Source = "source",
            }
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<To>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void WebhookRecipientSerializationRoundtripWorks()
    {
        To value = new Models::WebhookRecipient(
            new Models::WebhookProfile()
            {
                Url = "url",
                Authentication = new()
                {
                    Mode = Models::WebhookAuthMode.None,
                    Token = "token",
                    Password = "password",
                    Username = "username",
                },
                Headers = new Dictionary<string, string>() { { "foo", "string" } },
                Method = Models::WebhookMethod.Post,
                Profile = Models::WebhookProfileType.Limited,
            }
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<To>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void RecipientsSerializationRoundtripWorks()
    {
        To value = new(
            [
                new Recipient(
                    new Models::UserRecipient()
                    {
                        AccountID = "account_id",
                        Context = new() { TenantID = "tenant_id" },
                        Data = new Dictionary<string, JsonElement>()
                        {
                            { "foo", JsonSerializer.SerializeToElement("bar") },
                        },
                        Email = "email",
                        ListID = "list_id",
                        Locale = "locale",
                        PhoneNumber = "phone_number",
                        Preferences = new()
                        {
                            Notifications = new Dictionary<string, Models::Preference>()
                            {
                                {
                                    "foo",
                                    new()
                                    {
                                        Status = Models::PreferenceStatus.OptedIn,
                                        ChannelPreferences =
                                        [
                                            new(Models::ChannelClassification.DirectMessage),
                                        ],
                                        Rules = [new() { Until = "until", Start = "start" }],
                                        Source = Models::Source.Subscription,
                                    }
                                },
                            },
                            Categories = new Dictionary<string, Models::Preference>()
                            {
                                {
                                    "foo",
                                    new()
                                    {
                                        Status = Models::PreferenceStatus.OptedIn,
                                        ChannelPreferences =
                                        [
                                            new(Models::ChannelClassification.DirectMessage),
                                        ],
                                        Rules = [new() { Until = "until", Start = "start" }],
                                        Source = Models::Source.Subscription,
                                    }
                                },
                            },
                            TemplateID = "templateId",
                        },
                        TenantID = "tenant_id",
                        UserID = "user_id",
                    }
                ),
            ]
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<To>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class RecipientTest : TestBase
{
    [Fact]
    public void UserValidationWorks()
    {
        Recipient value = new Models::UserRecipient()
        {
            AccountID = "account_id",
            Context = new() { TenantID = "tenant_id" },
            Data = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Email = "email",
            ListID = "list_id",
            Locale = "locale",
            PhoneNumber = "phone_number",
            Preferences = new()
            {
                Notifications = new Dictionary<string, Models::Preference>()
                {
                    {
                        "foo",
                        new()
                        {
                            Status = Models::PreferenceStatus.OptedIn,
                            ChannelPreferences = [new(Models::ChannelClassification.DirectMessage)],
                            Rules = [new() { Until = "until", Start = "start" }],
                            Source = Models::Source.Subscription,
                        }
                    },
                },
                Categories = new Dictionary<string, Models::Preference>()
                {
                    {
                        "foo",
                        new()
                        {
                            Status = Models::PreferenceStatus.OptedIn,
                            ChannelPreferences = [new(Models::ChannelClassification.DirectMessage)],
                            Rules = [new() { Until = "until", Start = "start" }],
                            Source = Models::Source.Subscription,
                        }
                    },
                },
                TemplateID = "templateId",
            },
            TenantID = "tenant_id",
            UserID = "user_id",
        };
        value.Validate();
    }

    [Fact]
    public void AudienceValidationWorks()
    {
        Recipient value = new Models::AudienceRecipient()
        {
            AudienceID = "audience_id",
            Data = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Filters =
            [
                new()
                {
                    Operator = Models::Operator.MemberOf,
                    Path = Models::Path.AccountID,
                    Value = "value",
                },
            ],
        };
        value.Validate();
    }

    [Fact]
    public void ListValidationWorks()
    {
        Recipient value = new Models::ListRecipient()
        {
            Data = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Filters =
            [
                new()
                {
                    Operator = Models::ListFilterOperator.MemberOf,
                    Path = Models::ListFilterPath.AccountID,
                    Value = "value",
                },
            ],
            ListID = "list_id",
        };
        value.Validate();
    }

    [Fact]
    public void ListPatternValidationWorks()
    {
        Recipient value = new Models::ListPatternRecipient()
        {
            Data = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            ListPattern = "list_pattern",
        };
        value.Validate();
    }

    [Fact]
    public void SlackValidationWorks()
    {
        Recipient value = new Models::SlackRecipient(
            new Models::Slack(
                new Models::SendToSlackChannel()
                {
                    AccessToken = "access_token",
                    Channel = "channel",
                }
            )
        );
        value.Validate();
    }

    [Fact]
    public void MsTeamsValidationWorks()
    {
        Recipient value = new Models::MsTeamsRecipient(
            new Models::MsTeams(
                new Models::SendToMsTeamsUserID()
                {
                    UserID = "user_id",
                    ServiceUrl = "service_url",
                    TenantID = "tenant_id",
                }
            )
        );
        value.Validate();
    }

    [Fact]
    public void PagerdutyValidationWorks()
    {
        Recipient value = new Models::PagerdutyRecipient(
            new Models::Pagerduty()
            {
                EventAction = "event_action",
                RoutingKey = "routing_key",
                Severity = "severity",
                Source = "source",
            }
        );
        value.Validate();
    }

    [Fact]
    public void WebhookValidationWorks()
    {
        Recipient value = new Models::WebhookRecipient(
            new Models::WebhookProfile()
            {
                Url = "url",
                Authentication = new()
                {
                    Mode = Models::WebhookAuthMode.None,
                    Token = "token",
                    Password = "password",
                    Username = "username",
                },
                Headers = new Dictionary<string, string>() { { "foo", "string" } },
                Method = Models::WebhookMethod.Post,
                Profile = Models::WebhookProfileType.Limited,
            }
        );
        value.Validate();
    }

    [Fact]
    public void UserSerializationRoundtripWorks()
    {
        Recipient value = new Models::UserRecipient()
        {
            AccountID = "account_id",
            Context = new() { TenantID = "tenant_id" },
            Data = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Email = "email",
            ListID = "list_id",
            Locale = "locale",
            PhoneNumber = "phone_number",
            Preferences = new()
            {
                Notifications = new Dictionary<string, Models::Preference>()
                {
                    {
                        "foo",
                        new()
                        {
                            Status = Models::PreferenceStatus.OptedIn,
                            ChannelPreferences = [new(Models::ChannelClassification.DirectMessage)],
                            Rules = [new() { Until = "until", Start = "start" }],
                            Source = Models::Source.Subscription,
                        }
                    },
                },
                Categories = new Dictionary<string, Models::Preference>()
                {
                    {
                        "foo",
                        new()
                        {
                            Status = Models::PreferenceStatus.OptedIn,
                            ChannelPreferences = [new(Models::ChannelClassification.DirectMessage)],
                            Rules = [new() { Until = "until", Start = "start" }],
                            Source = Models::Source.Subscription,
                        }
                    },
                },
                TemplateID = "templateId",
            },
            TenantID = "tenant_id",
            UserID = "user_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Recipient>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AudienceSerializationRoundtripWorks()
    {
        Recipient value = new Models::AudienceRecipient()
        {
            AudienceID = "audience_id",
            Data = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Filters =
            [
                new()
                {
                    Operator = Models::Operator.MemberOf,
                    Path = Models::Path.AccountID,
                    Value = "value",
                },
            ],
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Recipient>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ListSerializationRoundtripWorks()
    {
        Recipient value = new Models::ListRecipient()
        {
            Data = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Filters =
            [
                new()
                {
                    Operator = Models::ListFilterOperator.MemberOf,
                    Path = Models::ListFilterPath.AccountID,
                    Value = "value",
                },
            ],
            ListID = "list_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Recipient>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ListPatternSerializationRoundtripWorks()
    {
        Recipient value = new Models::ListPatternRecipient()
        {
            Data = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            ListPattern = "list_pattern",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Recipient>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SlackSerializationRoundtripWorks()
    {
        Recipient value = new Models::SlackRecipient(
            new Models::Slack(
                new Models::SendToSlackChannel()
                {
                    AccessToken = "access_token",
                    Channel = "channel",
                }
            )
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Recipient>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void MsTeamsSerializationRoundtripWorks()
    {
        Recipient value = new Models::MsTeamsRecipient(
            new Models::MsTeams(
                new Models::SendToMsTeamsUserID()
                {
                    UserID = "user_id",
                    ServiceUrl = "service_url",
                    TenantID = "tenant_id",
                }
            )
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Recipient>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void PagerdutySerializationRoundtripWorks()
    {
        Recipient value = new Models::PagerdutyRecipient(
            new Models::Pagerduty()
            {
                EventAction = "event_action",
                RoutingKey = "routing_key",
                Severity = "severity",
                Source = "source",
            }
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Recipient>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void WebhookSerializationRoundtripWorks()
    {
        Recipient value = new Models::WebhookRecipient(
            new Models::WebhookProfile()
            {
                Url = "url",
                Authentication = new()
                {
                    Mode = Models::WebhookAuthMode.None,
                    Token = "token",
                    Password = "password",
                    Username = "username",
                },
                Headers = new Dictionary<string, string>() { { "foo", "string" } },
                Method = Models::WebhookMethod.Post,
                Profile = Models::WebhookProfileType.Limited,
            }
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Recipient>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
