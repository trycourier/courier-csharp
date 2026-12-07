using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using TryCourier.Core;
using TryCourier.Exceptions;
using System = System;

namespace TryCourier.Models;

/// <summary>
/// One item of a list.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<ElementalListItemNode, ElementalListItemNodeFromRaw>))]
public sealed record class ElementalListItemNode : JsonModel
{
    /// <summary>
    /// The item's content: inline runs (`string`, `link` or `img`, as in a text element's
    /// `elements`), and optionally a nested `list`.
    /// </summary>
    public required IReadOnlyList<IReadOnlyDictionary<string, JsonElement>> Elements
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<FrozenDictionary<string, JsonElement>>
            >("elements");
        }
        init
        {
            this._rawData.Set<ImmutableArray<FrozenDictionary<string, JsonElement>>>(
                "elements",
                ImmutableArray.ToImmutableArray(
                    Enumerable.Select(value, (item) => FrozenDictionary.ToFrozenDictionary(item))
                )
            );
        }
    }

    public required ApiEnum<string, ElementalListItemNodeType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, ElementalListItemNodeType>>(
                "type"
            );
        }
        init { this._rawData.Set("type", value); }
    }

    public string? ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    public string? BackgroundColor
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("background_color");
        }
        init { this._rawData.Set("background_color", value); }
    }

    public string? BorderColor
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("border_color");
        }
        init { this._rawData.Set("border_color", value); }
    }

    public string? BorderSize
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("border_size");
        }
        init { this._rawData.Set("border_size", value); }
    }

    /// <summary>
    /// A condition that decides whether the item renders.
    /// </summary>
    public string? If
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("if");
        }
        init { this._rawData.Set("if", value); }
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
    /// A data path to repeat the item for each entry of.
    /// </summary>
    public string? Loop
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("loop");
        }
        init { this._rawData.Set("loop", value); }
    }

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
        _ = this.Elements;
        this.Type.Validate();
        _ = this.ID;
        _ = this.BackgroundColor;
        _ = this.BorderColor;
        _ = this.BorderSize;
        _ = this.If;
        if (this.Locales != null)
        {
            foreach (var item in this.Locales.Values)
            {
                item.Validate();
            }
        }
        _ = this.Loop;
        _ = this.Padding;
    }

    public ElementalListItemNode() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ElementalListItemNode(ElementalListItemNode elementalListItemNode)
        : base(elementalListItemNode) { }
#pragma warning restore CS8618

    public ElementalListItemNode(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ElementalListItemNode(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ElementalListItemNodeFromRaw.FromRawUnchecked"/>
    public static ElementalListItemNode FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ElementalListItemNodeFromRaw : IFromRawJson<ElementalListItemNode>
{
    /// <inheritdoc/>
    public ElementalListItemNode FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ElementalListItemNode.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(ElementalListItemNodeTypeConverter))]
public enum ElementalListItemNodeType
{
    ListItem,
}

sealed class ElementalListItemNodeTypeConverter : JsonConverter<ElementalListItemNodeType>
{
    public override ElementalListItemNodeType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "list-item" => ElementalListItemNodeType.ListItem,
            _ => (ElementalListItemNodeType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ElementalListItemNodeType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ElementalListItemNodeType.ListItem => "list-item",
                _ => throw new CourierInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
