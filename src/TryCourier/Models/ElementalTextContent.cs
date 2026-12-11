using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using TryCourier.Core;
using TryCourier.Exceptions;
using System = System;

namespace TryCourier.Models;

/// <summary>
/// One inline run of a text element: a `string` with `content`, a `link` with `content`
/// and `href`, or an `img` with `src`. Style fields apply to the run.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<ElementalTextContent, ElementalTextContentFromRaw>))]
public sealed record class ElementalTextContent : JsonModel
{
    public required ApiEnum<string, ElementalTextContentType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, ElementalTextContentType>>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// Alternate text for an `img`.
    /// </summary>
    public string? AltText
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("alt_text");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("alt_text", value);
        }
    }

    /// <summary>
    /// CSS background color behind the run's text, such as `#FFF59D`. Use a hex,
    /// `rgb()`, `hsl()`, or named color. Applies to email.
    /// </summary>
    public string? BackgroundColor
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("background_color");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("background_color", value);
        }
    }

    public bool? Bold
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("bold");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("bold", value);
        }
    }

    /// <summary>
    /// CSS color of the run's text.
    /// </summary>
    public string? Color
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("color");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("color", value);
        }
    }

    /// <summary>
    /// The run's text. Required for `string` and `link`. Supports Handlebars. How
    /// a variable resolves depends on the content's `scope`. Under `strict`, which
    /// every notification template uses, write `{{data.name}}`, `{{profile.email}}`,
    /// `{{tenant.name}}`, or `{{$.item.name}}` inside a `loop`, because a bare `{{name}}`
    /// renders as an empty string. Under `default`, which inline `message.content`
    /// and tenant templates use when `scope` is left out, `{{name}}` reads the send's
    /// `data` and `{{data.name}}` renders as an empty string. Block helpers such
    /// as `{{#if ...}}` and partials work under both.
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
    /// Turns off click tracking for a `link` or `img`.
    /// </summary>
    public bool? DisableTracking
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("disable_tracking");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("disable_tracking", value);
        }
    }

    /// <summary>
    /// CSS font size of the run's text, such as `16px`.
    /// </summary>
    public string? FontSize
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("font_size");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("font_size", value);
        }
    }

    /// <summary>
    /// CSS background color behind the run's text.
    /// </summary>
    public string? Highlight
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("highlight");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("highlight", value);
        }
    }

    /// <summary>
    /// The URL a `link` (required) or an `img` opens. Supports Handlebars, resolved
    /// the same way as `content`.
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

    public bool? Italic
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("italic");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("italic", value);
        }
    }

    /// <summary>
    /// The image URL. Required for `img`.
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

    public bool? Strikethrough
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("strikethrough");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("strikethrough", value);
        }
    }

    public bool? Underline
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("underline");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("underline", value);
        }
    }

    /// <summary>
    /// CSS width for an `img`, such as `50px`.
    /// </summary>
    public string? Width
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("width");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("width", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Type.Validate();
        _ = this.AltText;
        _ = this.BackgroundColor;
        _ = this.Bold;
        _ = this.Color;
        _ = this.Content;
        _ = this.DisableTracking;
        _ = this.FontSize;
        _ = this.Highlight;
        _ = this.Href;
        _ = this.Italic;
        _ = this.Src;
        _ = this.Strikethrough;
        _ = this.Underline;
        _ = this.Width;
    }

    public ElementalTextContent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ElementalTextContent(ElementalTextContent elementalTextContent)
        : base(elementalTextContent) { }
#pragma warning restore CS8618

    public ElementalTextContent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ElementalTextContent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ElementalTextContentFromRaw.FromRawUnchecked"/>
    public static ElementalTextContent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public ElementalTextContent(ApiEnum<string, ElementalTextContentType> type)
        : this()
    {
        this.Type = type;
    }
}

class ElementalTextContentFromRaw : IFromRawJson<ElementalTextContent>
{
    /// <inheritdoc/>
    public ElementalTextContent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ElementalTextContent.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(ElementalTextContentTypeConverter))]
public enum ElementalTextContentType
{
    String,
    Link,
    Img,
}

sealed class ElementalTextContentTypeConverter : JsonConverter<ElementalTextContentType>
{
    public override ElementalTextContentType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "string" => ElementalTextContentType.String,
            "link" => ElementalTextContentType.Link,
            "img" => ElementalTextContentType.Img,
            _ => (ElementalTextContentType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ElementalTextContentType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ElementalTextContentType.String => "string",
                ElementalTextContentType.Link => "link",
                ElementalTextContentType.Img => "img",
                _ => throw new CourierInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
