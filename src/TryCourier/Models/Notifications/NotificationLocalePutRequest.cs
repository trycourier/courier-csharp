using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using TryCourier.Core;

namespace TryCourier.Models.Notifications;

/// <summary>
/// Request body for setting locale-specific content overrides. Each element override
/// must include the target element ID.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<NotificationLocalePutRequest, NotificationLocalePutRequestFromRaw>)
)]
public sealed record class NotificationLocalePutRequest : JsonModel
{
    /// <summary>
    /// Elements with locale-specific content overrides.
    /// </summary>
    public required IReadOnlyList<NotificationLocalePutRequestElement> Elements
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<NotificationLocalePutRequestElement>
            >("elements");
        }
        init
        {
            this._rawData.Set<ImmutableArray<NotificationLocalePutRequestElement>>(
                "elements",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Template state. Defaults to `DRAFT`.
    /// </summary>
    public ApiEnum<string, NotificationTemplateState>? State
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, NotificationTemplateState>>(
                "state"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("state", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Elements)
        {
            item.Validate();
        }
        this.State?.Validate();
    }

    public NotificationLocalePutRequest() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public NotificationLocalePutRequest(NotificationLocalePutRequest notificationLocalePutRequest)
        : base(notificationLocalePutRequest) { }
#pragma warning restore CS8618

    public NotificationLocalePutRequest(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    NotificationLocalePutRequest(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="NotificationLocalePutRequestFromRaw.FromRawUnchecked"/>
    public static NotificationLocalePutRequest FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public NotificationLocalePutRequest(IReadOnlyList<NotificationLocalePutRequestElement> elements)
        : this()
    {
        this.Elements = elements;
    }
}

class NotificationLocalePutRequestFromRaw : IFromRawJson<NotificationLocalePutRequest>
{
    /// <inheritdoc/>
    public NotificationLocalePutRequest FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => NotificationLocalePutRequest.FromRawUnchecked(rawData);
}

/// <summary>
/// One element's translated fields. Send the element's `id` and only the fields
/// its type localizes, never `type` or other structural fields, which the default
/// content already sets. A text element localizes `content` and `elements`. An action
/// localizes `content` and `href`. An image localizes `href` and `src`. A meta element
/// localizes `title`. A channel localizes `elements` and `raw`. Quote and html elements
/// localize `content`. Columns, column and list elements localize `elements`. A list
/// item localizes `content` and `elements`. Group, divider, jsonnet, partial and
/// comment elements can't be localized.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        NotificationLocalePutRequestElement,
        NotificationLocalePutRequestElementFromRaw
    >)
)]
public sealed record class NotificationLocalePutRequestElement : JsonModel
{
    /// <summary>
    /// Target element ID.
    /// </summary>
    public required string ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    /// <summary>
    /// Localized text.
    /// </summary>
    public string? Content
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("content");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("content", value);
        }
    }

    /// <summary>
    /// Localized child elements.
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
            if (value == null)
            {
                return;
            }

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

    /// <summary>
    /// Localized link.
    /// </summary>
    public string? Href
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("href");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("href", value);
        }
    }

    /// <summary>
    /// Localized raw channel content.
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
            if (value == null)
            {
                return;
            }

            this._rawData.Set<FrozenDictionary<string, JsonElement>?>(
                "raw",
                value == null ? null : FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    /// <summary>
    /// Localized image source.
    /// </summary>
    public string? Src
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("src");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("src", value);
        }
    }

    /// <summary>
    /// Localized title, for a meta element.
    /// </summary>
    public string? Title
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("title");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("title", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.Content;
        _ = this.Elements;
        _ = this.Href;
        _ = this.Raw;
        _ = this.Src;
        _ = this.Title;
    }

    public NotificationLocalePutRequestElement() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public NotificationLocalePutRequestElement(
        NotificationLocalePutRequestElement notificationLocalePutRequestElement
    )
        : base(notificationLocalePutRequestElement) { }
#pragma warning restore CS8618

    public NotificationLocalePutRequestElement(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    NotificationLocalePutRequestElement(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="NotificationLocalePutRequestElementFromRaw.FromRawUnchecked"/>
    public static NotificationLocalePutRequestElement FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public NotificationLocalePutRequestElement(string id)
        : this()
    {
        this.ID = id;
    }
}

class NotificationLocalePutRequestElementFromRaw : IFromRawJson<NotificationLocalePutRequestElement>
{
    /// <inheritdoc/>
    public NotificationLocalePutRequestElement FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => NotificationLocalePutRequestElement.FromRawUnchecked(rawData);
}
