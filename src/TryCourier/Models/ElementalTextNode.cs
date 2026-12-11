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
/// Represents a body of text to be rendered inside of the notification.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<ElementalTextNode, ElementalTextNodeFromRaw>))]
public sealed record class ElementalTextNode : JsonModel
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
    /// Text alignment.
    /// </summary>
    public ApiEnum<string, Align>? Align
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, Align>>("align");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("align", value);
        }
    }

    /// <summary>
    /// A background color for the text block. Any valid CSS color value.
    /// </summary>
    public string? BackgroundColor
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("background_color");
        }
        init { this._rawData.Set("background_color", value); }
    }

    /// <summary>
    /// A border color for the text block. Any valid CSS color value.
    /// </summary>
    public string? BorderColor
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("border_color");
        }
        init { this._rawData.Set("border_color", value); }
    }

    /// <summary>
    /// The border width for the text block, e.g. `1px`.
    /// </summary>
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
    /// The text content displayed in the notification. Either this field must be
    /// specified, or the elements field. Supports Handlebars. How a variable resolves
    /// depends on the content's `scope`. Under `strict`, which every notification
    /// template uses, write `{{data.name}}`, `{{profile.email}}`, `{{tenant.name}}`,
    /// or `{{$.item.name}}` inside a `loop`, because a bare `{{name}}` renders as
    /// an empty string. Under `default`, which inline `message.content` and tenant
    /// templates use when `scope` is left out, `{{name}}` reads the send's `data`
    /// and `{{data.name}}` renders as an empty string. Block helpers such as `{{#if
    /// ...}}` and partials work under both.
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
    /// The text as inline runs (string, link and img), each with its own styling.
    /// Set this, `content`, or both. When both are set, Courier uses `elements`
    /// and ignores `content`.
    /// </summary>
    public IReadOnlyList<ElementalTextContent>? Elements
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<ElementalTextContent>>(
                "elements"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<ElementalTextContent>?>(
                "elements",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// CSS px font size for this text block, e.g. `16px`. Overrides the size of
    /// the `text_style` preset. Email only.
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

    public ApiEnum<string, Format>? Format
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, Format>>("format");
        }
        init { this._rawData.Set("format", value); }
    }

    /// <summary>
    /// CSS line height for this text block, as a px value or a unitless multiplier,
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
    /// CSS padding for the text block, e.g. `8px 16px`.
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

    public ApiEnum<string, TextStyle>? TextStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, TextStyle>>("text_style");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("text_style", value);
        }
    }

    public static implicit operator ElementalBaseNode(ElementalTextNode elementalTextNode) =>
        new()
        {
            Channels = elementalTextNode.Channels,
            If = elementalTextNode.If,
            Loop = elementalTextNode.Loop,
            Ref = elementalTextNode.Ref,
        };

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Channels;
        _ = this.If;
        _ = this.Loop;
        _ = this.Ref;
        this.Align?.Validate();
        _ = this.BackgroundColor;
        _ = this.BorderColor;
        _ = this.BorderSize;
        _ = this.Content;
        foreach (var item in this.Elements ?? [])
        {
            item.Validate();
        }
        _ = this.FontSize;
        this.Format?.Validate();
        _ = this.LineHeight;
        if (this.Locales != null)
        {
            foreach (var item in this.Locales.Values)
            {
                item.Validate();
            }
        }
        _ = this.Padding;
        this.TextStyle?.Validate();
    }

    public ElementalTextNode() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ElementalTextNode(ElementalTextNode elementalTextNode)
        : base(elementalTextNode) { }
#pragma warning restore CS8618

    public ElementalTextNode(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ElementalTextNode(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ElementalTextNodeFromRaw.FromRawUnchecked"/>
    public static ElementalTextNode FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ElementalTextNodeFromRaw : IFromRawJson<ElementalTextNode>
{
    /// <inheritdoc/>
    public ElementalTextNode FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        ElementalTextNode.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        ElementalTextNodeIntersectionMember1,
        ElementalTextNodeIntersectionMember1FromRaw
    >)
)]
public sealed record class ElementalTextNodeIntersectionMember1 : JsonModel
{
    /// <summary>
    /// Text alignment.
    /// </summary>
    public ApiEnum<string, Align>? Align
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, Align>>("align");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("align", value);
        }
    }

    /// <summary>
    /// A background color for the text block. Any valid CSS color value.
    /// </summary>
    public string? BackgroundColor
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("background_color");
        }
        init { this._rawData.Set("background_color", value); }
    }

    /// <summary>
    /// A border color for the text block. Any valid CSS color value.
    /// </summary>
    public string? BorderColor
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("border_color");
        }
        init { this._rawData.Set("border_color", value); }
    }

    /// <summary>
    /// The border width for the text block, e.g. `1px`.
    /// </summary>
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
    /// The text content displayed in the notification. Either this field must be
    /// specified, or the elements field. Supports Handlebars. How a variable resolves
    /// depends on the content's `scope`. Under `strict`, which every notification
    /// template uses, write `{{data.name}}`, `{{profile.email}}`, `{{tenant.name}}`,
    /// or `{{$.item.name}}` inside a `loop`, because a bare `{{name}}` renders as
    /// an empty string. Under `default`, which inline `message.content` and tenant
    /// templates use when `scope` is left out, `{{name}}` reads the send's `data`
    /// and `{{data.name}}` renders as an empty string. Block helpers such as `{{#if
    /// ...}}` and partials work under both.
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
    /// The text as inline runs (string, link and img), each with its own styling.
    /// Set this, `content`, or both. When both are set, Courier uses `elements`
    /// and ignores `content`.
    /// </summary>
    public IReadOnlyList<ElementalTextContent>? Elements
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<ElementalTextContent>>(
                "elements"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<ElementalTextContent>?>(
                "elements",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// CSS px font size for this text block, e.g. `16px`. Overrides the size of
    /// the `text_style` preset. Email only.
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

    public ApiEnum<string, Format>? Format
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, Format>>("format");
        }
        init { this._rawData.Set("format", value); }
    }

    /// <summary>
    /// CSS line height for this text block, as a px value or a unitless multiplier,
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
    /// CSS padding for the text block, e.g. `8px 16px`.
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

    /// <summary>
    /// Allows the text to be rendered as a heading level.
    /// </summary>
    public ApiEnum<string, TextStyle>? TextStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, TextStyle>>("text_style");
        }
        init { this._rawData.Set("text_style", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Align?.Validate();
        _ = this.BackgroundColor;
        _ = this.BorderColor;
        _ = this.BorderSize;
        _ = this.Content;
        foreach (var item in this.Elements ?? [])
        {
            item.Validate();
        }
        _ = this.FontSize;
        this.Format?.Validate();
        _ = this.LineHeight;
        if (this.Locales != null)
        {
            foreach (var item in this.Locales.Values)
            {
                item.Validate();
            }
        }
        _ = this.Padding;
        this.TextStyle?.Validate();
    }

    public ElementalTextNodeIntersectionMember1() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ElementalTextNodeIntersectionMember1(
        ElementalTextNodeIntersectionMember1 elementalTextNodeIntersectionMember1
    )
        : base(elementalTextNodeIntersectionMember1) { }
#pragma warning restore CS8618

    public ElementalTextNodeIntersectionMember1(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ElementalTextNodeIntersectionMember1(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ElementalTextNodeIntersectionMember1FromRaw.FromRawUnchecked"/>
    public static ElementalTextNodeIntersectionMember1 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ElementalTextNodeIntersectionMember1FromRaw
    : IFromRawJson<ElementalTextNodeIntersectionMember1>
{
    /// <inheritdoc/>
    public ElementalTextNodeIntersectionMember1 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ElementalTextNodeIntersectionMember1.FromRawUnchecked(rawData);
}

/// <summary>
/// Text alignment.
/// </summary>
[JsonConverter(typeof(AlignConverter))]
public enum Align
{
    Left,
    Center,
    Right,
    Full,
}

sealed class AlignConverter : JsonConverter<Align>
{
    public override Align Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "left" => Align.Left,
            "center" => Align.Center,
            "right" => Align.Right,
            "full" => Align.Full,
            _ => (Align)(-1),
        };
    }

    public override void Write(Utf8JsonWriter writer, Align value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                Align.Left => "left",
                Align.Center => "center",
                Align.Right => "right",
                Align.Full => "full",
                _ => throw new CourierInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(typeof(FormatConverter))]
public enum Format
{
    Markdown,
}

sealed class FormatConverter : JsonConverter<Format>
{
    public override Format Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "markdown" => Format.Markdown,
            _ => (Format)(-1),
        };
    }

    public override void Write(Utf8JsonWriter writer, Format value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                Format.Markdown => "markdown",
                _ => throw new CourierInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
