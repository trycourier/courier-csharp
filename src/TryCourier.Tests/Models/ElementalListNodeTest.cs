using System.Collections.Generic;
using System.Text.Json;
using TryCourier.Core;
using TryCourier.Exceptions;
using TryCourier.Models;

namespace TryCourier.Tests.Models;

public class ElementalListNodeTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new ElementalListNode
        {
            Channels = ["string"],
            If = "if",
            Loop = "loop",
            Ref = "ref",
            Elements =
            [
                new()
                {
                    Elements =
                    [
                        new Dictionary<string, JsonElement>()
                        {
                            { "foo", JsonSerializer.SerializeToElement("bar") },
                        },
                    ],
                    Type = ElementalListItemNodeType.ListItem,
                    ID = "id",
                    BackgroundColor = "background_color",
                    BorderColor = "border_color",
                    BorderSize = "border_size",
                    If = "if",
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
                    Loop = "loop",
                    Padding = "padding",
                },
            ],
            ListType = ListType.Ordered,
            FontSize = "font_size",
            ImgHref = "imgHref",
            ImgSrc = "imgSrc",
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

        List<string> expectedChannels = ["string"];
        string expectedIf = "if";
        string expectedLoop = "loop";
        string expectedRef = "ref";
        List<ElementalListItemNode> expectedElements =
        [
            new()
            {
                Elements =
                [
                    new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                ],
                Type = ElementalListItemNodeType.ListItem,
                ID = "id",
                BackgroundColor = "background_color",
                BorderColor = "border_color",
                BorderSize = "border_size",
                If = "if",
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
                Loop = "loop",
                Padding = "padding",
            },
        ];
        ApiEnum<string, ListType> expectedListType = ListType.Ordered;
        string expectedFontSize = "font_size";
        string expectedImgHref = "imgHref";
        string expectedImgSrc = "imgSrc";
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

        Assert.NotNull(model.Channels);
        Assert.Equal(expectedChannels.Count, model.Channels.Count);
        for (int i = 0; i < expectedChannels.Count; i++)
        {
            Assert.Equal(expectedChannels[i], model.Channels[i]);
        }
        Assert.Equal(expectedIf, model.If);
        Assert.Equal(expectedLoop, model.Loop);
        Assert.Equal(expectedRef, model.Ref);
        Assert.Equal(expectedElements.Count, model.Elements.Count);
        for (int i = 0; i < expectedElements.Count; i++)
        {
            Assert.Equal(expectedElements[i], model.Elements[i]);
        }
        Assert.Equal(expectedListType, model.ListType);
        Assert.Equal(expectedFontSize, model.FontSize);
        Assert.Equal(expectedImgHref, model.ImgHref);
        Assert.Equal(expectedImgSrc, model.ImgSrc);
        Assert.Equal(expectedLineHeight, model.LineHeight);
        Assert.NotNull(model.Locales);
        Assert.Equal(expectedLocales.Count, model.Locales.Count);
        foreach (var item in expectedLocales)
        {
            Assert.True(model.Locales.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Locales[item.Key]);
        }
        Assert.Equal(expectedPadding, model.Padding);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new ElementalListNode
        {
            Channels = ["string"],
            If = "if",
            Loop = "loop",
            Ref = "ref",
            Elements =
            [
                new()
                {
                    Elements =
                    [
                        new Dictionary<string, JsonElement>()
                        {
                            { "foo", JsonSerializer.SerializeToElement("bar") },
                        },
                    ],
                    Type = ElementalListItemNodeType.ListItem,
                    ID = "id",
                    BackgroundColor = "background_color",
                    BorderColor = "border_color",
                    BorderSize = "border_size",
                    If = "if",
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
                    Loop = "loop",
                    Padding = "padding",
                },
            ],
            ListType = ListType.Ordered,
            FontSize = "font_size",
            ImgHref = "imgHref",
            ImgSrc = "imgSrc",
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

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ElementalListNode>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new ElementalListNode
        {
            Channels = ["string"],
            If = "if",
            Loop = "loop",
            Ref = "ref",
            Elements =
            [
                new()
                {
                    Elements =
                    [
                        new Dictionary<string, JsonElement>()
                        {
                            { "foo", JsonSerializer.SerializeToElement("bar") },
                        },
                    ],
                    Type = ElementalListItemNodeType.ListItem,
                    ID = "id",
                    BackgroundColor = "background_color",
                    BorderColor = "border_color",
                    BorderSize = "border_size",
                    If = "if",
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
                    Loop = "loop",
                    Padding = "padding",
                },
            ],
            ListType = ListType.Ordered,
            FontSize = "font_size",
            ImgHref = "imgHref",
            ImgSrc = "imgSrc",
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

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ElementalListNode>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<string> expectedChannels = ["string"];
        string expectedIf = "if";
        string expectedLoop = "loop";
        string expectedRef = "ref";
        List<ElementalListItemNode> expectedElements =
        [
            new()
            {
                Elements =
                [
                    new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                ],
                Type = ElementalListItemNodeType.ListItem,
                ID = "id",
                BackgroundColor = "background_color",
                BorderColor = "border_color",
                BorderSize = "border_size",
                If = "if",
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
                Loop = "loop",
                Padding = "padding",
            },
        ];
        ApiEnum<string, ListType> expectedListType = ListType.Ordered;
        string expectedFontSize = "font_size";
        string expectedImgHref = "imgHref";
        string expectedImgSrc = "imgSrc";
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

        Assert.NotNull(deserialized.Channels);
        Assert.Equal(expectedChannels.Count, deserialized.Channels.Count);
        for (int i = 0; i < expectedChannels.Count; i++)
        {
            Assert.Equal(expectedChannels[i], deserialized.Channels[i]);
        }
        Assert.Equal(expectedIf, deserialized.If);
        Assert.Equal(expectedLoop, deserialized.Loop);
        Assert.Equal(expectedRef, deserialized.Ref);
        Assert.Equal(expectedElements.Count, deserialized.Elements.Count);
        for (int i = 0; i < expectedElements.Count; i++)
        {
            Assert.Equal(expectedElements[i], deserialized.Elements[i]);
        }
        Assert.Equal(expectedListType, deserialized.ListType);
        Assert.Equal(expectedFontSize, deserialized.FontSize);
        Assert.Equal(expectedImgHref, deserialized.ImgHref);
        Assert.Equal(expectedImgSrc, deserialized.ImgSrc);
        Assert.Equal(expectedLineHeight, deserialized.LineHeight);
        Assert.NotNull(deserialized.Locales);
        Assert.Equal(expectedLocales.Count, deserialized.Locales.Count);
        foreach (var item in expectedLocales)
        {
            Assert.True(deserialized.Locales.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Locales[item.Key]);
        }
        Assert.Equal(expectedPadding, deserialized.Padding);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new ElementalListNode
        {
            Channels = ["string"],
            If = "if",
            Loop = "loop",
            Ref = "ref",
            Elements =
            [
                new()
                {
                    Elements =
                    [
                        new Dictionary<string, JsonElement>()
                        {
                            { "foo", JsonSerializer.SerializeToElement("bar") },
                        },
                    ],
                    Type = ElementalListItemNodeType.ListItem,
                    ID = "id",
                    BackgroundColor = "background_color",
                    BorderColor = "border_color",
                    BorderSize = "border_size",
                    If = "if",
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
                    Loop = "loop",
                    Padding = "padding",
                },
            ],
            ListType = ListType.Ordered,
            FontSize = "font_size",
            ImgHref = "imgHref",
            ImgSrc = "imgSrc",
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
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new ElementalListNode
        {
            Elements =
            [
                new()
                {
                    Elements =
                    [
                        new Dictionary<string, JsonElement>()
                        {
                            { "foo", JsonSerializer.SerializeToElement("bar") },
                        },
                    ],
                    Type = ElementalListItemNodeType.ListItem,
                    ID = "id",
                    BackgroundColor = "background_color",
                    BorderColor = "border_color",
                    BorderSize = "border_size",
                    If = "if",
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
                    Loop = "loop",
                    Padding = "padding",
                },
            ],
            ListType = ListType.Ordered,
        };

        Assert.Null(model.Channels);
        Assert.False(model.RawData.ContainsKey("channels"));
        Assert.Null(model.If);
        Assert.False(model.RawData.ContainsKey("if"));
        Assert.Null(model.Loop);
        Assert.False(model.RawData.ContainsKey("loop"));
        Assert.Null(model.Ref);
        Assert.False(model.RawData.ContainsKey("ref"));
        Assert.Null(model.FontSize);
        Assert.False(model.RawData.ContainsKey("font_size"));
        Assert.Null(model.ImgHref);
        Assert.False(model.RawData.ContainsKey("imgHref"));
        Assert.Null(model.ImgSrc);
        Assert.False(model.RawData.ContainsKey("imgSrc"));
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
        var model = new ElementalListNode
        {
            Elements =
            [
                new()
                {
                    Elements =
                    [
                        new Dictionary<string, JsonElement>()
                        {
                            { "foo", JsonSerializer.SerializeToElement("bar") },
                        },
                    ],
                    Type = ElementalListItemNodeType.ListItem,
                    ID = "id",
                    BackgroundColor = "background_color",
                    BorderColor = "border_color",
                    BorderSize = "border_size",
                    If = "if",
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
                    Loop = "loop",
                    Padding = "padding",
                },
            ],
            ListType = ListType.Ordered,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new ElementalListNode
        {
            Elements =
            [
                new()
                {
                    Elements =
                    [
                        new Dictionary<string, JsonElement>()
                        {
                            { "foo", JsonSerializer.SerializeToElement("bar") },
                        },
                    ],
                    Type = ElementalListItemNodeType.ListItem,
                    ID = "id",
                    BackgroundColor = "background_color",
                    BorderColor = "border_color",
                    BorderSize = "border_size",
                    If = "if",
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
                    Loop = "loop",
                    Padding = "padding",
                },
            ],
            ListType = ListType.Ordered,

            Channels = null,
            If = null,
            Loop = null,
            Ref = null,
            FontSize = null,
            ImgHref = null,
            ImgSrc = null,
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
        Assert.Null(model.FontSize);
        Assert.True(model.RawData.ContainsKey("font_size"));
        Assert.Null(model.ImgHref);
        Assert.True(model.RawData.ContainsKey("imgHref"));
        Assert.Null(model.ImgSrc);
        Assert.True(model.RawData.ContainsKey("imgSrc"));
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
        var model = new ElementalListNode
        {
            Elements =
            [
                new()
                {
                    Elements =
                    [
                        new Dictionary<string, JsonElement>()
                        {
                            { "foo", JsonSerializer.SerializeToElement("bar") },
                        },
                    ],
                    Type = ElementalListItemNodeType.ListItem,
                    ID = "id",
                    BackgroundColor = "background_color",
                    BorderColor = "border_color",
                    BorderSize = "border_size",
                    If = "if",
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
                    Loop = "loop",
                    Padding = "padding",
                },
            ],
            ListType = ListType.Ordered,

            Channels = null,
            If = null,
            Loop = null,
            Ref = null,
            FontSize = null,
            ImgHref = null,
            ImgSrc = null,
            LineHeight = null,
            Locales = null,
            Padding = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new ElementalListNode
        {
            Channels = ["string"],
            If = "if",
            Loop = "loop",
            Ref = "ref",
            Elements =
            [
                new()
                {
                    Elements =
                    [
                        new Dictionary<string, JsonElement>()
                        {
                            { "foo", JsonSerializer.SerializeToElement("bar") },
                        },
                    ],
                    Type = ElementalListItemNodeType.ListItem,
                    ID = "id",
                    BackgroundColor = "background_color",
                    BorderColor = "border_color",
                    BorderSize = "border_size",
                    If = "if",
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
                    Loop = "loop",
                    Padding = "padding",
                },
            ],
            ListType = ListType.Ordered,
            FontSize = "font_size",
            ImgHref = "imgHref",
            ImgSrc = "imgSrc",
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

        ElementalListNode copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ElementalListNodeIntersectionMember1Test : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new ElementalListNodeIntersectionMember1
        {
            Elements =
            [
                new()
                {
                    Elements =
                    [
                        new Dictionary<string, JsonElement>()
                        {
                            { "foo", JsonSerializer.SerializeToElement("bar") },
                        },
                    ],
                    Type = ElementalListItemNodeType.ListItem,
                    ID = "id",
                    BackgroundColor = "background_color",
                    BorderColor = "border_color",
                    BorderSize = "border_size",
                    If = "if",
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
                    Loop = "loop",
                    Padding = "padding",
                },
            ],
            ListType = ListType.Ordered,
            FontSize = "font_size",
            ImgHref = "imgHref",
            ImgSrc = "imgSrc",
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

        List<ElementalListItemNode> expectedElements =
        [
            new()
            {
                Elements =
                [
                    new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                ],
                Type = ElementalListItemNodeType.ListItem,
                ID = "id",
                BackgroundColor = "background_color",
                BorderColor = "border_color",
                BorderSize = "border_size",
                If = "if",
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
                Loop = "loop",
                Padding = "padding",
            },
        ];
        ApiEnum<string, ListType> expectedListType = ListType.Ordered;
        string expectedFontSize = "font_size";
        string expectedImgHref = "imgHref";
        string expectedImgSrc = "imgSrc";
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

        Assert.Equal(expectedElements.Count, model.Elements.Count);
        for (int i = 0; i < expectedElements.Count; i++)
        {
            Assert.Equal(expectedElements[i], model.Elements[i]);
        }
        Assert.Equal(expectedListType, model.ListType);
        Assert.Equal(expectedFontSize, model.FontSize);
        Assert.Equal(expectedImgHref, model.ImgHref);
        Assert.Equal(expectedImgSrc, model.ImgSrc);
        Assert.Equal(expectedLineHeight, model.LineHeight);
        Assert.NotNull(model.Locales);
        Assert.Equal(expectedLocales.Count, model.Locales.Count);
        foreach (var item in expectedLocales)
        {
            Assert.True(model.Locales.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Locales[item.Key]);
        }
        Assert.Equal(expectedPadding, model.Padding);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new ElementalListNodeIntersectionMember1
        {
            Elements =
            [
                new()
                {
                    Elements =
                    [
                        new Dictionary<string, JsonElement>()
                        {
                            { "foo", JsonSerializer.SerializeToElement("bar") },
                        },
                    ],
                    Type = ElementalListItemNodeType.ListItem,
                    ID = "id",
                    BackgroundColor = "background_color",
                    BorderColor = "border_color",
                    BorderSize = "border_size",
                    If = "if",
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
                    Loop = "loop",
                    Padding = "padding",
                },
            ],
            ListType = ListType.Ordered,
            FontSize = "font_size",
            ImgHref = "imgHref",
            ImgSrc = "imgSrc",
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

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ElementalListNodeIntersectionMember1>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new ElementalListNodeIntersectionMember1
        {
            Elements =
            [
                new()
                {
                    Elements =
                    [
                        new Dictionary<string, JsonElement>()
                        {
                            { "foo", JsonSerializer.SerializeToElement("bar") },
                        },
                    ],
                    Type = ElementalListItemNodeType.ListItem,
                    ID = "id",
                    BackgroundColor = "background_color",
                    BorderColor = "border_color",
                    BorderSize = "border_size",
                    If = "if",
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
                    Loop = "loop",
                    Padding = "padding",
                },
            ],
            ListType = ListType.Ordered,
            FontSize = "font_size",
            ImgHref = "imgHref",
            ImgSrc = "imgSrc",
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

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ElementalListNodeIntersectionMember1>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<ElementalListItemNode> expectedElements =
        [
            new()
            {
                Elements =
                [
                    new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                ],
                Type = ElementalListItemNodeType.ListItem,
                ID = "id",
                BackgroundColor = "background_color",
                BorderColor = "border_color",
                BorderSize = "border_size",
                If = "if",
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
                Loop = "loop",
                Padding = "padding",
            },
        ];
        ApiEnum<string, ListType> expectedListType = ListType.Ordered;
        string expectedFontSize = "font_size";
        string expectedImgHref = "imgHref";
        string expectedImgSrc = "imgSrc";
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

        Assert.Equal(expectedElements.Count, deserialized.Elements.Count);
        for (int i = 0; i < expectedElements.Count; i++)
        {
            Assert.Equal(expectedElements[i], deserialized.Elements[i]);
        }
        Assert.Equal(expectedListType, deserialized.ListType);
        Assert.Equal(expectedFontSize, deserialized.FontSize);
        Assert.Equal(expectedImgHref, deserialized.ImgHref);
        Assert.Equal(expectedImgSrc, deserialized.ImgSrc);
        Assert.Equal(expectedLineHeight, deserialized.LineHeight);
        Assert.NotNull(deserialized.Locales);
        Assert.Equal(expectedLocales.Count, deserialized.Locales.Count);
        foreach (var item in expectedLocales)
        {
            Assert.True(deserialized.Locales.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Locales[item.Key]);
        }
        Assert.Equal(expectedPadding, deserialized.Padding);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new ElementalListNodeIntersectionMember1
        {
            Elements =
            [
                new()
                {
                    Elements =
                    [
                        new Dictionary<string, JsonElement>()
                        {
                            { "foo", JsonSerializer.SerializeToElement("bar") },
                        },
                    ],
                    Type = ElementalListItemNodeType.ListItem,
                    ID = "id",
                    BackgroundColor = "background_color",
                    BorderColor = "border_color",
                    BorderSize = "border_size",
                    If = "if",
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
                    Loop = "loop",
                    Padding = "padding",
                },
            ],
            ListType = ListType.Ordered,
            FontSize = "font_size",
            ImgHref = "imgHref",
            ImgSrc = "imgSrc",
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
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new ElementalListNodeIntersectionMember1
        {
            Elements =
            [
                new()
                {
                    Elements =
                    [
                        new Dictionary<string, JsonElement>()
                        {
                            { "foo", JsonSerializer.SerializeToElement("bar") },
                        },
                    ],
                    Type = ElementalListItemNodeType.ListItem,
                    ID = "id",
                    BackgroundColor = "background_color",
                    BorderColor = "border_color",
                    BorderSize = "border_size",
                    If = "if",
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
                    Loop = "loop",
                    Padding = "padding",
                },
            ],
            ListType = ListType.Ordered,
        };

        Assert.Null(model.FontSize);
        Assert.False(model.RawData.ContainsKey("font_size"));
        Assert.Null(model.ImgHref);
        Assert.False(model.RawData.ContainsKey("imgHref"));
        Assert.Null(model.ImgSrc);
        Assert.False(model.RawData.ContainsKey("imgSrc"));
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
        var model = new ElementalListNodeIntersectionMember1
        {
            Elements =
            [
                new()
                {
                    Elements =
                    [
                        new Dictionary<string, JsonElement>()
                        {
                            { "foo", JsonSerializer.SerializeToElement("bar") },
                        },
                    ],
                    Type = ElementalListItemNodeType.ListItem,
                    ID = "id",
                    BackgroundColor = "background_color",
                    BorderColor = "border_color",
                    BorderSize = "border_size",
                    If = "if",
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
                    Loop = "loop",
                    Padding = "padding",
                },
            ],
            ListType = ListType.Ordered,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new ElementalListNodeIntersectionMember1
        {
            Elements =
            [
                new()
                {
                    Elements =
                    [
                        new Dictionary<string, JsonElement>()
                        {
                            { "foo", JsonSerializer.SerializeToElement("bar") },
                        },
                    ],
                    Type = ElementalListItemNodeType.ListItem,
                    ID = "id",
                    BackgroundColor = "background_color",
                    BorderColor = "border_color",
                    BorderSize = "border_size",
                    If = "if",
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
                    Loop = "loop",
                    Padding = "padding",
                },
            ],
            ListType = ListType.Ordered,

            FontSize = null,
            ImgHref = null,
            ImgSrc = null,
            LineHeight = null,
            Locales = null,
            Padding = null,
        };

        Assert.Null(model.FontSize);
        Assert.True(model.RawData.ContainsKey("font_size"));
        Assert.Null(model.ImgHref);
        Assert.True(model.RawData.ContainsKey("imgHref"));
        Assert.Null(model.ImgSrc);
        Assert.True(model.RawData.ContainsKey("imgSrc"));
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
        var model = new ElementalListNodeIntersectionMember1
        {
            Elements =
            [
                new()
                {
                    Elements =
                    [
                        new Dictionary<string, JsonElement>()
                        {
                            { "foo", JsonSerializer.SerializeToElement("bar") },
                        },
                    ],
                    Type = ElementalListItemNodeType.ListItem,
                    ID = "id",
                    BackgroundColor = "background_color",
                    BorderColor = "border_color",
                    BorderSize = "border_size",
                    If = "if",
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
                    Loop = "loop",
                    Padding = "padding",
                },
            ],
            ListType = ListType.Ordered,

            FontSize = null,
            ImgHref = null,
            ImgSrc = null,
            LineHeight = null,
            Locales = null,
            Padding = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new ElementalListNodeIntersectionMember1
        {
            Elements =
            [
                new()
                {
                    Elements =
                    [
                        new Dictionary<string, JsonElement>()
                        {
                            { "foo", JsonSerializer.SerializeToElement("bar") },
                        },
                    ],
                    Type = ElementalListItemNodeType.ListItem,
                    ID = "id",
                    BackgroundColor = "background_color",
                    BorderColor = "border_color",
                    BorderSize = "border_size",
                    If = "if",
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
                    Loop = "loop",
                    Padding = "padding",
                },
            ],
            ListType = ListType.Ordered,
            FontSize = "font_size",
            ImgHref = "imgHref",
            ImgSrc = "imgSrc",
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

        ElementalListNodeIntersectionMember1 copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ListTypeTest : TestBase
{
    [Theory]
    [InlineData(ListType.Ordered)]
    [InlineData(ListType.Unordered)]
    public void Validation_Works(ListType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ListType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, ListType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<CourierInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(ListType.Ordered)]
    [InlineData(ListType.Unordered)]
    public void SerializationRoundtrip_Works(ListType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ListType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ListType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, ListType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ListType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
