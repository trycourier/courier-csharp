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
/// The meta element contains information describing the notification that may  be
/// used by a particular channel or provider. One important field is the title  field
/// which will be used as the title for channels that support it. Unlike other elements,
/// meta does not support `if`. For a conditional subject, use Handlebars in `title`,
/// for example `{{#if data.isUrgent}}Urgent{{else}}Update{{/if}}`.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<ElementalMetaNodeWithType, ElementalMetaNodeWithTypeFromRaw>)
)]
public sealed record class ElementalMetaNodeWithType : JsonModel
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
    /// The title to be displayed by supported channels. For example, the email subject.
    /// Supports Handlebars. How a variable resolves depends on the content's `scope`.
    /// Under `strict`, which every notification template uses, write `{{data.name}}`,
    /// `{{profile.email}}`, `{{tenant.name}}`, or `{{$.item.name}}` inside a `loop`,
    /// because a bare `{{name}}` renders as an empty string. Under `default`, which
    /// inline `message.content` and tenant templates use when `scope` is left out,
    /// `{{name}}` reads the send's `data` and `{{data.name}}` renders as an empty
    /// string. Block helpers such as `{{#if ...}}` and partials work under both,
    /// which is how to make the title conditional.
    /// </summary>
    public string? Title
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("title");
        }
        init { this._rawData.Set("title", value); }
    }

    public required ApiEnum<string, ElementalMetaNodeWithTypeIntersectionMember1Type> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, ElementalMetaNodeWithTypeIntersectionMember1Type>
            >("type");
        }
        init { this._rawData.Set("type", value); }
    }

    public static implicit operator ElementalMetaNode(
        ElementalMetaNodeWithType elementalMetaNodeWithType
    ) =>
        new()
        {
            Channels = elementalMetaNodeWithType.Channels,
            Loop = elementalMetaNodeWithType.Loop,
            Ref = elementalMetaNodeWithType.Ref,
            Title = elementalMetaNodeWithType.Title,
        };

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Channels;
        _ = this.Loop;
        _ = this.Ref;
        _ = this.Title;
        this.Type.Validate();
    }

    public ElementalMetaNodeWithType() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ElementalMetaNodeWithType(ElementalMetaNodeWithType elementalMetaNodeWithType)
        : base(elementalMetaNodeWithType) { }
#pragma warning restore CS8618

    public ElementalMetaNodeWithType(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ElementalMetaNodeWithType(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ElementalMetaNodeWithTypeFromRaw.FromRawUnchecked"/>
    public static ElementalMetaNodeWithType FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public ElementalMetaNodeWithType(
        ApiEnum<string, ElementalMetaNodeWithTypeIntersectionMember1Type> type
    )
        : this()
    {
        this.Type = type;
    }
}

class ElementalMetaNodeWithTypeFromRaw : IFromRawJson<ElementalMetaNodeWithType>
{
    /// <inheritdoc/>
    public ElementalMetaNodeWithType FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ElementalMetaNodeWithType.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        ElementalMetaNodeWithTypeIntersectionMember1,
        ElementalMetaNodeWithTypeIntersectionMember1FromRaw
    >)
)]
public sealed record class ElementalMetaNodeWithTypeIntersectionMember1 : JsonModel
{
    public required ApiEnum<string, ElementalMetaNodeWithTypeIntersectionMember1Type> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, ElementalMetaNodeWithTypeIntersectionMember1Type>
            >("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Type.Validate();
    }

    public ElementalMetaNodeWithTypeIntersectionMember1() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ElementalMetaNodeWithTypeIntersectionMember1(
        ElementalMetaNodeWithTypeIntersectionMember1 elementalMetaNodeWithTypeIntersectionMember1
    )
        : base(elementalMetaNodeWithTypeIntersectionMember1) { }
#pragma warning restore CS8618

    public ElementalMetaNodeWithTypeIntersectionMember1(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ElementalMetaNodeWithTypeIntersectionMember1(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ElementalMetaNodeWithTypeIntersectionMember1FromRaw.FromRawUnchecked"/>
    public static ElementalMetaNodeWithTypeIntersectionMember1 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public ElementalMetaNodeWithTypeIntersectionMember1(
        ApiEnum<string, ElementalMetaNodeWithTypeIntersectionMember1Type> type
    )
        : this()
    {
        this.Type = type;
    }
}

class ElementalMetaNodeWithTypeIntersectionMember1FromRaw
    : IFromRawJson<ElementalMetaNodeWithTypeIntersectionMember1>
{
    /// <inheritdoc/>
    public ElementalMetaNodeWithTypeIntersectionMember1 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ElementalMetaNodeWithTypeIntersectionMember1.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(ElementalMetaNodeWithTypeIntersectionMember1TypeConverter))]
public enum ElementalMetaNodeWithTypeIntersectionMember1Type
{
    Meta,
}

sealed class ElementalMetaNodeWithTypeIntersectionMember1TypeConverter
    : JsonConverter<ElementalMetaNodeWithTypeIntersectionMember1Type>
{
    public override ElementalMetaNodeWithTypeIntersectionMember1Type Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "meta" => ElementalMetaNodeWithTypeIntersectionMember1Type.Meta,
            _ => (ElementalMetaNodeWithTypeIntersectionMember1Type)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ElementalMetaNodeWithTypeIntersectionMember1Type value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ElementalMetaNodeWithTypeIntersectionMember1Type.Meta => "meta",
                _ => throw new CourierInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
