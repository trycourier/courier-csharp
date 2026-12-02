using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using TryCourier.Core;
using Notifications = TryCourier.Models.Notifications;

namespace TryCourier.Models.Journeys.Templates;

/// <summary>
/// Set locale-specific content overrides for a journey-scoped notification template.
/// Each element override must reference an existing element by ID.
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class TemplatePutLocaleParams : ParamsBase
{
    readonly JsonDictionary _rawBodyData = new();
    public IReadOnlyDictionary<string, JsonElement> RawBodyData
    {
        get { return this._rawBodyData.Freeze(); }
    }

    public required string TemplateID { get; init; }

    public required string NotificationID { get; init; }

    public string? LocaleID { get; init; }

    /// <summary>
    /// Elements with locale-specific content overrides.
    /// </summary>
    public required IReadOnlyList<Element> Elements
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullStruct<ImmutableArray<Element>>("elements");
        }
        init
        {
            this._rawBodyData.Set<ImmutableArray<Element>>(
                "elements",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Template state. Defaults to `DRAFT`.
    /// </summary>
    public ApiEnum<string, Notifications::NotificationTemplateState>? State
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<
                ApiEnum<string, Notifications::NotificationTemplateState>
            >("state");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("state", value);
        }
    }

    public TemplatePutLocaleParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplatePutLocaleParams(TemplatePutLocaleParams templatePutLocaleParams)
        : base(templatePutLocaleParams)
    {
        this.TemplateID = templatePutLocaleParams.TemplateID;
        this.NotificationID = templatePutLocaleParams.NotificationID;
        this.LocaleID = templatePutLocaleParams.LocaleID;

        this._rawBodyData = new(templatePutLocaleParams._rawBodyData);
    }
#pragma warning restore CS8618

    public TemplatePutLocaleParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplatePutLocaleParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        FrozenDictionary<string, JsonElement> rawBodyData,
        string templateID,
        string notificationID,
        string localeID
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
        this.TemplateID = templateID;
        this.NotificationID = notificationID;
        this.LocaleID = localeID;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static TemplatePutLocaleParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData,
        string templateID,
        string notificationID,
        string localeID
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            FrozenDictionary.ToFrozenDictionary(rawBodyData),
            templateID,
            notificationID,
            localeID
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
                    ["TemplateID"] = JsonSerializer.SerializeToElement(this.TemplateID),
                    ["NotificationID"] = JsonSerializer.SerializeToElement(this.NotificationID),
                    ["LocaleID"] = JsonSerializer.SerializeToElement(this.LocaleID),
                    ["HeaderData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawHeaderData.Freeze())
                    ),
                    ["QueryData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawQueryData.Freeze())
                    ),
                    ["BodyData"] = FriendlyJsonPrinter.PrintValue(this._rawBodyData.Freeze()),
                }
            ),
            ModelBase.ToStringSerializerOptions
        );

    public virtual bool Equals(TemplatePutLocaleParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return this.TemplateID.Equals(other.TemplateID)
            && this.NotificationID.Equals(other.NotificationID)
            && (this.LocaleID?.Equals(other.LocaleID) ?? other.LocaleID == null)
            && this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData)
            && this._rawBodyData.Equals(other._rawBodyData);
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/')
                + string.Format(
                    "/journeys/{0}/templates/{1}/locales/{2}",
                    this.TemplateID,
                    this.NotificationID,
                    this.LocaleID
                )
        )
        {
            Query = this.QueryString(options),
        }.Uri;
    }

    internal override HttpContent? BodyContent()
    {
        return new StringContent(
            JsonSerializer.Serialize(this.RawBodyData, ModelBase.SerializerOptions),
            Encoding.UTF8,
            "application/json"
        );
    }

    internal override void AddHeadersToRequest(HttpRequestMessage request, ClientOptions options)
    {
        ParamsBase.AddDefaultHeaders(request, options);
        foreach (var item in this.RawHeaderData)
        {
            ParamsBase.AddHeaderElementToRequest(request, item.Key, item.Value);
        }
    }

    public override int GetHashCode()
    {
        return 0;
    }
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
[JsonConverter(typeof(JsonModelConverter<Element, ElementFromRaw>))]
public sealed record class Element : JsonModel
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

    public Element() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Element(Element element)
        : base(element) { }
#pragma warning restore CS8618

    public Element(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Element(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ElementFromRaw.FromRawUnchecked"/>
    public static Element FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public Element(string id)
        : this()
    {
        this.ID = id;
    }
}

class ElementFromRaw : IFromRawJson<Element>
{
    /// <inheritdoc/>
    public Element FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Element.FromRawUnchecked(rawData);
}
