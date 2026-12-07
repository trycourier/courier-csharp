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
/// Renders an ordered (numbered) or unordered (bulleted) list. Each child is a `list-item`.
/// Lists nest up to 5 levels deep.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<ElementalListNodeWithType, ElementalListNodeWithTypeFromRaw>)
)]
public sealed record class ElementalListNodeWithType : JsonModel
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
    /// The list's items.
    /// </summary>
    public required IReadOnlyList<ElementalListItemNode> Elements
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<ElementalListItemNode>>(
                "elements"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<ElementalListItemNode>>(
                "elements",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Whether the list is numbered (`ordered`) or bulleted (`unordered`).
    /// </summary>
    public required ApiEnum<string, ListType> ListType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, ListType>>("list_type");
        }
        init { this._rawData.Set("list_type", value); }
    }

    /// <summary>
    /// CSS px font size for the whole list, e.g. `16px`. Email only.
    /// </summary>
    public string? FontSize
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("font_size");
        }
        init { this._rawData.Set("font_size", value); }
    }

    /// <summary>
    /// A link URL for the bullet image.
    /// </summary>
    public string? ImgHref
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("imgHref");
        }
        init { this._rawData.Set("imgHref", value); }
    }

    /// <summary>
    /// The URL of an image to use as the bullet.
    /// </summary>
    public string? ImgSrc
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("imgSrc");
        }
        init { this._rawData.Set("imgSrc", value); }
    }

    /// <summary>
    /// CSS line height for the whole list, as a px value or a unitless multiplier,
    /// e.g. `24px` or `1.5`. Email only.
    /// </summary>
    public string? LineHeight
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("line_height");
        }
        init { this._rawData.Set("line_height", value); }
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

    /// <summary>
    /// CSS padding for the list.
    /// </summary>
    public string? Padding
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("padding");
        }
        init { this._rawData.Set("padding", value); }
    }

    public required ApiEnum<string, ElementalListNodeWithTypeIntersectionMember1Type> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, ElementalListNodeWithTypeIntersectionMember1Type>
            >("type");
        }
        init { this._rawData.Set("type", value); }
    }

    public static implicit operator ElementalListNode(
        ElementalListNodeWithType elementalListNodeWithType
    ) =>
        new()
        {
            Channels = elementalListNodeWithType.Channels,
            If = elementalListNodeWithType.If,
            Loop = elementalListNodeWithType.Loop,
            Ref = elementalListNodeWithType.Ref,
            Elements = elementalListNodeWithType.Elements,
            ListType = elementalListNodeWithType.ListType,
            FontSize = elementalListNodeWithType.FontSize,
            ImgHref = elementalListNodeWithType.ImgHref,
            ImgSrc = elementalListNodeWithType.ImgSrc,
            LineHeight = elementalListNodeWithType.LineHeight,
            Locales = elementalListNodeWithType.Locales,
            Padding = elementalListNodeWithType.Padding,
        };

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Channels;
        _ = this.If;
        _ = this.Loop;
        _ = this.Ref;
        foreach (var item in this.Elements)
        {
            item.Validate();
        }
        this.ListType.Validate();
        _ = this.FontSize;
        _ = this.ImgHref;
        _ = this.ImgSrc;
        _ = this.LineHeight;
        if (this.Locales != null)
        {
            foreach (var item in this.Locales.Values)
            {
                item.Validate();
            }
        }
        _ = this.Padding;
        this.Type.Validate();
    }

    public ElementalListNodeWithType() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ElementalListNodeWithType(ElementalListNodeWithType elementalListNodeWithType)
        : base(elementalListNodeWithType) { }
#pragma warning restore CS8618

    public ElementalListNodeWithType(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ElementalListNodeWithType(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ElementalListNodeWithTypeFromRaw.FromRawUnchecked"/>
    public static ElementalListNodeWithType FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ElementalListNodeWithTypeFromRaw : IFromRawJson<ElementalListNodeWithType>
{
    /// <inheritdoc/>
    public ElementalListNodeWithType FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ElementalListNodeWithType.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        ElementalListNodeWithTypeIntersectionMember1,
        ElementalListNodeWithTypeIntersectionMember1FromRaw
    >)
)]
public sealed record class ElementalListNodeWithTypeIntersectionMember1 : JsonModel
{
    public required ApiEnum<string, ElementalListNodeWithTypeIntersectionMember1Type> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, ElementalListNodeWithTypeIntersectionMember1Type>
            >("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Type.Validate();
    }

    public ElementalListNodeWithTypeIntersectionMember1() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ElementalListNodeWithTypeIntersectionMember1(
        ElementalListNodeWithTypeIntersectionMember1 elementalListNodeWithTypeIntersectionMember1
    )
        : base(elementalListNodeWithTypeIntersectionMember1) { }
#pragma warning restore CS8618

    public ElementalListNodeWithTypeIntersectionMember1(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ElementalListNodeWithTypeIntersectionMember1(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ElementalListNodeWithTypeIntersectionMember1FromRaw.FromRawUnchecked"/>
    public static ElementalListNodeWithTypeIntersectionMember1 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public ElementalListNodeWithTypeIntersectionMember1(
        ApiEnum<string, ElementalListNodeWithTypeIntersectionMember1Type> type
    )
        : this()
    {
        this.Type = type;
    }
}

class ElementalListNodeWithTypeIntersectionMember1FromRaw
    : IFromRawJson<ElementalListNodeWithTypeIntersectionMember1>
{
    /// <inheritdoc/>
    public ElementalListNodeWithTypeIntersectionMember1 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ElementalListNodeWithTypeIntersectionMember1.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(ElementalListNodeWithTypeIntersectionMember1TypeConverter))]
public enum ElementalListNodeWithTypeIntersectionMember1Type
{
    List,
}

sealed class ElementalListNodeWithTypeIntersectionMember1TypeConverter
    : JsonConverter<ElementalListNodeWithTypeIntersectionMember1Type>
{
    public override ElementalListNodeWithTypeIntersectionMember1Type Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "list" => ElementalListNodeWithTypeIntersectionMember1Type.List,
            _ => (ElementalListNodeWithTypeIntersectionMember1Type)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ElementalListNodeWithTypeIntersectionMember1Type value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ElementalListNodeWithTypeIntersectionMember1Type.List => "list",
                _ => throw new CourierInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
