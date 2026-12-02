using System.Collections.Generic;
using System.Text.Json;
using TryCourier.Core;
using TryCourier.Exceptions;
using TryCourier.Models;
using TryCourier.Models.Bulk;

namespace TryCourier.Tests.Models.Bulk;

public class BulkRetrieveJobResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BulkRetrieveJobResponse
        {
            Job = new()
            {
                Definition = new()
                {
                    Event = "event",
                    Brand = "brand",
                    Content = new ElementalContentSugar() { Body = "body", Title = "title" },
                    Data = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                    Locale = new Dictionary<string, IReadOnlyDictionary<string, JsonElement>>()
                    {
                        {
                            "foo",
                            new Dictionary<string, JsonElement>()
                            {
                                { "foo", JsonSerializer.SerializeToElement("bar") },
                            }
                        },
                    },
                    Message = new()
                    {
                        BrandID = "brand_id",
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
                        Content = new ElementalContentSugar() { Body = "body", Title = "title" },
                        Data = new Dictionary<string, JsonElement>()
                        {
                            { "foo", JsonSerializer.SerializeToElement("bar") },
                        },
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
                        Routing = new() { Channels = ["string"], Method = Method.All },
                        Template = "template",
                    },
                    Override = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                    Template = "template",
                },
                Enqueued = 0,
                Failures = 0,
                Received = 0,
                Status = JobStatus.Created,
            },
        };

        Job expectedJob = new()
        {
            Definition = new()
            {
                Event = "event",
                Brand = "brand",
                Content = new ElementalContentSugar() { Body = "body", Title = "title" },
                Data = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                Locale = new Dictionary<string, IReadOnlyDictionary<string, JsonElement>>()
                {
                    {
                        "foo",
                        new Dictionary<string, JsonElement>()
                        {
                            { "foo", JsonSerializer.SerializeToElement("bar") },
                        }
                    },
                },
                Message = new()
                {
                    BrandID = "brand_id",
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
                    Content = new ElementalContentSugar() { Body = "body", Title = "title" },
                    Data = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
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
                    Routing = new() { Channels = ["string"], Method = Method.All },
                    Template = "template",
                },
                Override = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                Template = "template",
            },
            Enqueued = 0,
            Failures = 0,
            Received = 0,
            Status = JobStatus.Created,
        };

        Assert.Equal(expectedJob, model.Job);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BulkRetrieveJobResponse
        {
            Job = new()
            {
                Definition = new()
                {
                    Event = "event",
                    Brand = "brand",
                    Content = new ElementalContentSugar() { Body = "body", Title = "title" },
                    Data = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                    Locale = new Dictionary<string, IReadOnlyDictionary<string, JsonElement>>()
                    {
                        {
                            "foo",
                            new Dictionary<string, JsonElement>()
                            {
                                { "foo", JsonSerializer.SerializeToElement("bar") },
                            }
                        },
                    },
                    Message = new()
                    {
                        BrandID = "brand_id",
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
                        Content = new ElementalContentSugar() { Body = "body", Title = "title" },
                        Data = new Dictionary<string, JsonElement>()
                        {
                            { "foo", JsonSerializer.SerializeToElement("bar") },
                        },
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
                        Routing = new() { Channels = ["string"], Method = Method.All },
                        Template = "template",
                    },
                    Override = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                    Template = "template",
                },
                Enqueued = 0,
                Failures = 0,
                Received = 0,
                Status = JobStatus.Created,
            },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BulkRetrieveJobResponse>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BulkRetrieveJobResponse
        {
            Job = new()
            {
                Definition = new()
                {
                    Event = "event",
                    Brand = "brand",
                    Content = new ElementalContentSugar() { Body = "body", Title = "title" },
                    Data = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                    Locale = new Dictionary<string, IReadOnlyDictionary<string, JsonElement>>()
                    {
                        {
                            "foo",
                            new Dictionary<string, JsonElement>()
                            {
                                { "foo", JsonSerializer.SerializeToElement("bar") },
                            }
                        },
                    },
                    Message = new()
                    {
                        BrandID = "brand_id",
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
                        Content = new ElementalContentSugar() { Body = "body", Title = "title" },
                        Data = new Dictionary<string, JsonElement>()
                        {
                            { "foo", JsonSerializer.SerializeToElement("bar") },
                        },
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
                        Routing = new() { Channels = ["string"], Method = Method.All },
                        Template = "template",
                    },
                    Override = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                    Template = "template",
                },
                Enqueued = 0,
                Failures = 0,
                Received = 0,
                Status = JobStatus.Created,
            },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BulkRetrieveJobResponse>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        Job expectedJob = new()
        {
            Definition = new()
            {
                Event = "event",
                Brand = "brand",
                Content = new ElementalContentSugar() { Body = "body", Title = "title" },
                Data = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                Locale = new Dictionary<string, IReadOnlyDictionary<string, JsonElement>>()
                {
                    {
                        "foo",
                        new Dictionary<string, JsonElement>()
                        {
                            { "foo", JsonSerializer.SerializeToElement("bar") },
                        }
                    },
                },
                Message = new()
                {
                    BrandID = "brand_id",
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
                    Content = new ElementalContentSugar() { Body = "body", Title = "title" },
                    Data = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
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
                    Routing = new() { Channels = ["string"], Method = Method.All },
                    Template = "template",
                },
                Override = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                Template = "template",
            },
            Enqueued = 0,
            Failures = 0,
            Received = 0,
            Status = JobStatus.Created,
        };

        Assert.Equal(expectedJob, deserialized.Job);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BulkRetrieveJobResponse
        {
            Job = new()
            {
                Definition = new()
                {
                    Event = "event",
                    Brand = "brand",
                    Content = new ElementalContentSugar() { Body = "body", Title = "title" },
                    Data = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                    Locale = new Dictionary<string, IReadOnlyDictionary<string, JsonElement>>()
                    {
                        {
                            "foo",
                            new Dictionary<string, JsonElement>()
                            {
                                { "foo", JsonSerializer.SerializeToElement("bar") },
                            }
                        },
                    },
                    Message = new()
                    {
                        BrandID = "brand_id",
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
                        Content = new ElementalContentSugar() { Body = "body", Title = "title" },
                        Data = new Dictionary<string, JsonElement>()
                        {
                            { "foo", JsonSerializer.SerializeToElement("bar") },
                        },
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
                        Routing = new() { Channels = ["string"], Method = Method.All },
                        Template = "template",
                    },
                    Override = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                    Template = "template",
                },
                Enqueued = 0,
                Failures = 0,
                Received = 0,
                Status = JobStatus.Created,
            },
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BulkRetrieveJobResponse
        {
            Job = new()
            {
                Definition = new()
                {
                    Event = "event",
                    Brand = "brand",
                    Content = new ElementalContentSugar() { Body = "body", Title = "title" },
                    Data = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                    Locale = new Dictionary<string, IReadOnlyDictionary<string, JsonElement>>()
                    {
                        {
                            "foo",
                            new Dictionary<string, JsonElement>()
                            {
                                { "foo", JsonSerializer.SerializeToElement("bar") },
                            }
                        },
                    },
                    Message = new()
                    {
                        BrandID = "brand_id",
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
                        Content = new ElementalContentSugar() { Body = "body", Title = "title" },
                        Data = new Dictionary<string, JsonElement>()
                        {
                            { "foo", JsonSerializer.SerializeToElement("bar") },
                        },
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
                        Routing = new() { Channels = ["string"], Method = Method.All },
                        Template = "template",
                    },
                    Override = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                    Template = "template",
                },
                Enqueued = 0,
                Failures = 0,
                Received = 0,
                Status = JobStatus.Created,
            },
        };

        BulkRetrieveJobResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class JobTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Job
        {
            Definition = new()
            {
                Event = "event",
                Brand = "brand",
                Content = new ElementalContentSugar() { Body = "body", Title = "title" },
                Data = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                Locale = new Dictionary<string, IReadOnlyDictionary<string, JsonElement>>()
                {
                    {
                        "foo",
                        new Dictionary<string, JsonElement>()
                        {
                            { "foo", JsonSerializer.SerializeToElement("bar") },
                        }
                    },
                },
                Message = new()
                {
                    BrandID = "brand_id",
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
                    Content = new ElementalContentSugar() { Body = "body", Title = "title" },
                    Data = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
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
                    Routing = new() { Channels = ["string"], Method = Method.All },
                    Template = "template",
                },
                Override = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                Template = "template",
            },
            Enqueued = 0,
            Failures = 0,
            Received = 0,
            Status = JobStatus.Created,
        };

        InboundBulkMessage expectedDefinition = new()
        {
            Event = "event",
            Brand = "brand",
            Content = new ElementalContentSugar() { Body = "body", Title = "title" },
            Data = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Locale = new Dictionary<string, IReadOnlyDictionary<string, JsonElement>>()
            {
                {
                    "foo",
                    new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    }
                },
            },
            Message = new()
            {
                BrandID = "brand_id",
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
                Content = new ElementalContentSugar() { Body = "body", Title = "title" },
                Data = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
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
                Routing = new() { Channels = ["string"], Method = Method.All },
                Template = "template",
            },
            Override = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Template = "template",
        };
        long expectedEnqueued = 0;
        long expectedFailures = 0;
        long expectedReceived = 0;
        ApiEnum<string, JobStatus> expectedStatus = JobStatus.Created;

        Assert.Equal(expectedDefinition, model.Definition);
        Assert.Equal(expectedEnqueued, model.Enqueued);
        Assert.Equal(expectedFailures, model.Failures);
        Assert.Equal(expectedReceived, model.Received);
        Assert.Equal(expectedStatus, model.Status);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Job
        {
            Definition = new()
            {
                Event = "event",
                Brand = "brand",
                Content = new ElementalContentSugar() { Body = "body", Title = "title" },
                Data = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                Locale = new Dictionary<string, IReadOnlyDictionary<string, JsonElement>>()
                {
                    {
                        "foo",
                        new Dictionary<string, JsonElement>()
                        {
                            { "foo", JsonSerializer.SerializeToElement("bar") },
                        }
                    },
                },
                Message = new()
                {
                    BrandID = "brand_id",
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
                    Content = new ElementalContentSugar() { Body = "body", Title = "title" },
                    Data = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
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
                    Routing = new() { Channels = ["string"], Method = Method.All },
                    Template = "template",
                },
                Override = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                Template = "template",
            },
            Enqueued = 0,
            Failures = 0,
            Received = 0,
            Status = JobStatus.Created,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Job>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Job
        {
            Definition = new()
            {
                Event = "event",
                Brand = "brand",
                Content = new ElementalContentSugar() { Body = "body", Title = "title" },
                Data = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                Locale = new Dictionary<string, IReadOnlyDictionary<string, JsonElement>>()
                {
                    {
                        "foo",
                        new Dictionary<string, JsonElement>()
                        {
                            { "foo", JsonSerializer.SerializeToElement("bar") },
                        }
                    },
                },
                Message = new()
                {
                    BrandID = "brand_id",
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
                    Content = new ElementalContentSugar() { Body = "body", Title = "title" },
                    Data = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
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
                    Routing = new() { Channels = ["string"], Method = Method.All },
                    Template = "template",
                },
                Override = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                Template = "template",
            },
            Enqueued = 0,
            Failures = 0,
            Received = 0,
            Status = JobStatus.Created,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Job>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        InboundBulkMessage expectedDefinition = new()
        {
            Event = "event",
            Brand = "brand",
            Content = new ElementalContentSugar() { Body = "body", Title = "title" },
            Data = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Locale = new Dictionary<string, IReadOnlyDictionary<string, JsonElement>>()
            {
                {
                    "foo",
                    new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    }
                },
            },
            Message = new()
            {
                BrandID = "brand_id",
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
                Content = new ElementalContentSugar() { Body = "body", Title = "title" },
                Data = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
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
                Routing = new() { Channels = ["string"], Method = Method.All },
                Template = "template",
            },
            Override = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Template = "template",
        };
        long expectedEnqueued = 0;
        long expectedFailures = 0;
        long expectedReceived = 0;
        ApiEnum<string, JobStatus> expectedStatus = JobStatus.Created;

        Assert.Equal(expectedDefinition, deserialized.Definition);
        Assert.Equal(expectedEnqueued, deserialized.Enqueued);
        Assert.Equal(expectedFailures, deserialized.Failures);
        Assert.Equal(expectedReceived, deserialized.Received);
        Assert.Equal(expectedStatus, deserialized.Status);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Job
        {
            Definition = new()
            {
                Event = "event",
                Brand = "brand",
                Content = new ElementalContentSugar() { Body = "body", Title = "title" },
                Data = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                Locale = new Dictionary<string, IReadOnlyDictionary<string, JsonElement>>()
                {
                    {
                        "foo",
                        new Dictionary<string, JsonElement>()
                        {
                            { "foo", JsonSerializer.SerializeToElement("bar") },
                        }
                    },
                },
                Message = new()
                {
                    BrandID = "brand_id",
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
                    Content = new ElementalContentSugar() { Body = "body", Title = "title" },
                    Data = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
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
                    Routing = new() { Channels = ["string"], Method = Method.All },
                    Template = "template",
                },
                Override = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                Template = "template",
            },
            Enqueued = 0,
            Failures = 0,
            Received = 0,
            Status = JobStatus.Created,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Job
        {
            Definition = new()
            {
                Event = "event",
                Brand = "brand",
                Content = new ElementalContentSugar() { Body = "body", Title = "title" },
                Data = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                Locale = new Dictionary<string, IReadOnlyDictionary<string, JsonElement>>()
                {
                    {
                        "foo",
                        new Dictionary<string, JsonElement>()
                        {
                            { "foo", JsonSerializer.SerializeToElement("bar") },
                        }
                    },
                },
                Message = new()
                {
                    BrandID = "brand_id",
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
                    Content = new ElementalContentSugar() { Body = "body", Title = "title" },
                    Data = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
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
                    Routing = new() { Channels = ["string"], Method = Method.All },
                    Template = "template",
                },
                Override = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                Template = "template",
            },
            Enqueued = 0,
            Failures = 0,
            Received = 0,
            Status = JobStatus.Created,
        };

        Job copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class JobStatusTest : TestBase
{
    [Theory]
    [InlineData(JobStatus.Created)]
    [InlineData(JobStatus.Processing)]
    [InlineData(JobStatus.Completed)]
    [InlineData(JobStatus.Error)]
    public void Validation_Works(JobStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, JobStatus> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, JobStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<CourierInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(JobStatus.Created)]
    [InlineData(JobStatus.Processing)]
    [InlineData(JobStatus.Completed)]
    [InlineData(JobStatus.Error)]
    public void SerializationRoundtrip_Works(JobStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, JobStatus> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, JobStatus>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, JobStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, JobStatus>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
