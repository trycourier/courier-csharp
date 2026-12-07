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
[JsonConverter(typeof(JsonModelConverter<ElementalListNode, ElementalListNodeFromRaw>))]
public sealed record class ElementalListNode : JsonModel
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

    public static implicit operator ElementalBaseNode(ElementalListNode elementalListNode) =>
        new()
        {
            Channels = elementalListNode.Channels,
            If = elementalListNode.If,
            Loop = elementalListNode.Loop,
            Ref = elementalListNode.Ref,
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
    }

    public ElementalListNode() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ElementalListNode(ElementalListNode elementalListNode)
        : base(elementalListNode) { }
#pragma warning restore CS8618

    public ElementalListNode(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ElementalListNode(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ElementalListNodeFromRaw.FromRawUnchecked"/>
    public static ElementalListNode FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ElementalListNodeFromRaw : IFromRawJson<ElementalListNode>
{
    /// <inheritdoc/>
    public ElementalListNode FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        ElementalListNode.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        ElementalListNodeIntersectionMember1,
        ElementalListNodeIntersectionMember1FromRaw
    >)
)]
public sealed record class ElementalListNodeIntersectionMember1 : JsonModel
{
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

    /// <inheritdoc/>
    public override void Validate()
    {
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
    }

    public ElementalListNodeIntersectionMember1() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ElementalListNodeIntersectionMember1(
        ElementalListNodeIntersectionMember1 elementalListNodeIntersectionMember1
    )
        : base(elementalListNodeIntersectionMember1) { }
#pragma warning restore CS8618

    public ElementalListNodeIntersectionMember1(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ElementalListNodeIntersectionMember1(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ElementalListNodeIntersectionMember1FromRaw.FromRawUnchecked"/>
    public static ElementalListNodeIntersectionMember1 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ElementalListNodeIntersectionMember1FromRaw
    : IFromRawJson<ElementalListNodeIntersectionMember1>
{
    /// <inheritdoc/>
    public ElementalListNodeIntersectionMember1 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ElementalListNodeIntersectionMember1.FromRawUnchecked(rawData);
}

/// <summary>
/// Whether the list is numbered (`ordered`) or bulleted (`unordered`).
/// </summary>
[JsonConverter(typeof(ListTypeConverter))]
public enum ListType
{
    Ordered,
    Unordered,
}

sealed class ListTypeConverter : JsonConverter<ListType>
{
    public override ListType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "ordered" => ListType.Ordered,
            "unordered" => ListType.Unordered,
            _ => (ListType)(-1),
        };
    }

    public override void Write(Utf8JsonWriter writer, ListType value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ListType.Ordered => "ordered",
                ListType.Unordered => "unordered",
                _ => throw new CourierInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
