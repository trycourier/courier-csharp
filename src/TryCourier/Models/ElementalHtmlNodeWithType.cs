using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using TryCourier.Core;
using TryCourier.Exceptions;
using System = System;

namespace TryCourier.Models;

/// <summary>
/// Raw HTML string inside an Elemental document. When rendering a message, this
/// node is turned into output only for the email channel; for other channels it
/// produces no blocks.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<ElementalHtmlNodeWithType, ElementalHtmlNodeWithTypeFromRaw>)
)]
public sealed record class ElementalHtmlNodeWithType : JsonModel
{
    public IReadOnlyList<string>? Channels
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<string>>("channels");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>?>(
                "channels",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public string? If
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("if");
        }
        init { this._rawData.Set("if", value); }
    }

    public string? Loop
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("loop");
        }
        init { this._rawData.Set("loop", value); }
    }

    public string? Ref
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("ref");
        }
        init { this._rawData.Set("ref", value); }
    }

    /// <summary>
    /// Raw HTML string to render inside the notification. Supports Handlebars. How
    /// a variable resolves depends on the content's `scope`. Under `strict`, which
    /// every notification template uses, write `{{data.name}}`, `{{profile.email}}`,
    /// `{{tenant.name}}`, or `{{$.item.name}}` inside a `loop`, because a bare `{{name}}`
    /// renders as an empty string. Under `default`, which inline `message.content`
    /// and tenant templates use when `scope` is left out, `{{name}}` reads the send's
    /// `data` and `{{data.name}}` renders as an empty string. Block helpers such
    /// as `{{#if ...}}` and partials work under both.
    /// </summary>
    public required string Content
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("content");
        }
        init { this._rawData.Set("content", value); }
    }

    /// <summary>
    /// Region specific content. See [locales docs](https://www.courier.com/docs/platform/content/elemental/locales/)
    /// for more details.
    /// </summary>
    public IReadOnlyDictionary<string, LocalesItem>? Locales
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<FrozenDictionary<string, LocalesItem>>("locales");
        }
        init
        {
            this._rawData.Set<FrozenDictionary<string, LocalesItem>?>(
                "locales",
                value == null ? null : FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    public required ApiEnum<string, ElementalHtmlNodeWithTypeIntersectionMember1Type> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, ElementalHtmlNodeWithTypeIntersectionMember1Type>
            >("type");
        }
        init { this._rawData.Set("type", value); }
    }

    public static implicit operator ElementalHtmlNode(
        ElementalHtmlNodeWithType elementalHtmlNodeWithType
    ) =>
        new()
        {
            Channels = elementalHtmlNodeWithType.Channels,
            If = elementalHtmlNodeWithType.If,
            Loop = elementalHtmlNodeWithType.Loop,
            Ref = elementalHtmlNodeWithType.Ref,
            Content = elementalHtmlNodeWithType.Content,
            Locales = elementalHtmlNodeWithType.Locales,
        };

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Channels;
        _ = this.If;
        _ = this.Loop;
        _ = this.Ref;
        _ = this.Content;
        if (this.Locales != null)
        {
            foreach (var item in this.Locales.Values)
            {
                item.Validate();
            }
        }
        this.Type.Validate();
    }

    public ElementalHtmlNodeWithType() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ElementalHtmlNodeWithType(ElementalHtmlNodeWithType elementalHtmlNodeWithType)
        : base(elementalHtmlNodeWithType) { }
#pragma warning restore CS8618

    public ElementalHtmlNodeWithType(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ElementalHtmlNodeWithType(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ElementalHtmlNodeWithTypeFromRaw.FromRawUnchecked"/>
    public static ElementalHtmlNodeWithType FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ElementalHtmlNodeWithTypeFromRaw : IFromRawJson<ElementalHtmlNodeWithType>
{
    /// <inheritdoc/>
    public ElementalHtmlNodeWithType FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ElementalHtmlNodeWithType.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        ElementalHtmlNodeWithTypeIntersectionMember1,
        ElementalHtmlNodeWithTypeIntersectionMember1FromRaw
    >)
)]
public sealed record class ElementalHtmlNodeWithTypeIntersectionMember1 : JsonModel
{
    public required ApiEnum<string, ElementalHtmlNodeWithTypeIntersectionMember1Type> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, ElementalHtmlNodeWithTypeIntersectionMember1Type>
            >("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Type.Validate();
    }

    public ElementalHtmlNodeWithTypeIntersectionMember1() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ElementalHtmlNodeWithTypeIntersectionMember1(
        ElementalHtmlNodeWithTypeIntersectionMember1 elementalHtmlNodeWithTypeIntersectionMember1
    )
        : base(elementalHtmlNodeWithTypeIntersectionMember1) { }
#pragma warning restore CS8618

    public ElementalHtmlNodeWithTypeIntersectionMember1(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ElementalHtmlNodeWithTypeIntersectionMember1(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ElementalHtmlNodeWithTypeIntersectionMember1FromRaw.FromRawUnchecked"/>
    public static ElementalHtmlNodeWithTypeIntersectionMember1 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public ElementalHtmlNodeWithTypeIntersectionMember1(
        ApiEnum<string, ElementalHtmlNodeWithTypeIntersectionMember1Type> type
    )
        : this()
    {
        this.Type = type;
    }
}

class ElementalHtmlNodeWithTypeIntersectionMember1FromRaw
    : IFromRawJson<ElementalHtmlNodeWithTypeIntersectionMember1>
{
    /// <inheritdoc/>
    public ElementalHtmlNodeWithTypeIntersectionMember1 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ElementalHtmlNodeWithTypeIntersectionMember1.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(ElementalHtmlNodeWithTypeIntersectionMember1TypeConverter))]
public enum ElementalHtmlNodeWithTypeIntersectionMember1Type
{
    Html,
}

sealed class ElementalHtmlNodeWithTypeIntersectionMember1TypeConverter
    : JsonConverter<ElementalHtmlNodeWithTypeIntersectionMember1Type>
{
    public override ElementalHtmlNodeWithTypeIntersectionMember1Type Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "html" => ElementalHtmlNodeWithTypeIntersectionMember1Type.Html,
            _ => (ElementalHtmlNodeWithTypeIntersectionMember1Type)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ElementalHtmlNodeWithTypeIntersectionMember1Type value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ElementalHtmlNodeWithTypeIntersectionMember1Type.Html => "html",
                _ => throw new CourierInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
