using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using TryCourier.Core;

namespace TryCourier.Models;

/// <summary>
/// One element's content for one locale. Set the fields of the element being localized:
/// `content` for text, quote and html, `title` for meta, `href` and `src` for action
/// and image, and `elements` or `raw` for channel, list and list-item. Handlebars
/// in these overrides resolves the same way as in the underlying field, following
/// the content's `scope`.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<LocalesItem, LocalesItemFromRaw>))]
public sealed record class LocalesItem : JsonModel
{
    public string? Content
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("content");
        }
        init { this._rawData.Set("content", value); }
    }

    /// <summary>
    /// The elements to render for this locale instead of the element's own.
    /// </summary>
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? Elements
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<FrozenDictionary<string, JsonElement>>
            >("elements");
        }
        init
        {
            this._rawData.Set<ImmutableArray<FrozenDictionary<string, JsonElement>>?>(
                "elements",
                value == null
                    ? null
                    : ImmutableArray.ToImmutableArray(
                        Enumerable.Select(
                            value,
                            (item) => FrozenDictionary.ToFrozenDictionary(item)
                        )
                    )
            );
        }
    }

    public string? Href
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("href");
        }
        init { this._rawData.Set("href", value); }
    }

    /// <summary>
    /// Raw provider content for this locale instead of the channel's own.
    /// </summary>
    public IReadOnlyDictionary<string, JsonElement>? Raw
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<FrozenDictionary<string, JsonElement>>("raw");
        }
        init
        {
            this._rawData.Set<FrozenDictionary<string, JsonElement>?>(
                "raw",
                value == null ? null : FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    public string? Src
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("src");
        }
        init { this._rawData.Set("src", value); }
    }

    public string? Title
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("title");
        }
        init { this._rawData.Set("title", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Content;
        _ = this.Elements;
        _ = this.Href;
        _ = this.Raw;
        _ = this.Src;
        _ = this.Title;
    }

    public LocalesItem() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public LocalesItem(LocalesItem localesItem)
        : base(localesItem) { }
#pragma warning restore CS8618

    public LocalesItem(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    LocalesItem(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="LocalesItemFromRaw.FromRawUnchecked"/>
    public static LocalesItem FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class LocalesItemFromRaw : IFromRawJson<LocalesItem>
{
    /// <inheritdoc/>
    public LocalesItem FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        LocalesItem.FromRawUnchecked(rawData);
}
