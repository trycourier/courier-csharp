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
/// The channel element allows a notification to be customized based on which channel
/// it is sent through.  For example, you may want to display a detailed message when
/// the notification is sent through email,  and a more concise message in a push
/// notification. Channel elements are only valid as top-level  elements; you cannot
/// nest channel elements. If there is a channel element specified at the top-level
///  of the document, all sibling elements must be channel elements. Note: As an alternative,
/// most elements support a `channel` property. Which allows you to selectively  display
/// an individual element on a per channel basis. See the  [control flow docs](https://www.courier.com/docs/platform/content/elemental/control-flow/)
/// for more details.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<ElementalChannelNodeWithType, ElementalChannelNodeWithTypeFromRaw>)
)]
public sealed record class ElementalChannelNodeWithType : JsonModel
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
    /// The channel the contents of this element should be applied to. Can be `email`,
    /// `push`, `direct_message`, `sms` or a provider such as slack
    /// </summary>
    public string? Channel
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("channel");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("channel", value);
        }
    }

    /// <summary>
    /// An array of elements to apply to the channel. If `raw` has not been specified,
    /// `elements` is `required`. Channel elements cannot nest, so these are any
    /// node except another channel block.
    /// </summary>
    public IReadOnlyList<ElementalNodeNonChannel>? Elements
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<ElementalNodeNonChannel>>(
                "elements"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<ElementalNodeNonChannel>?>(
                "elements",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Email only. The CSS `font-family` stack for the rendered email, such as `Roboto,
    /// Arial, sans-serif`. Google Fonts are loaded automatically. Defaults to `Helvetica,
    /// Arial, sans-serif`.
    /// </summary>
    public string? FontFamily
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("font_family");
        }
        init { this._rawData.Set("font_family", value); }
    }

    /// <summary>
    /// Email only. Document-level base font size (CSS px, e.g. `16px`) for body
    /// content — text, quote, list and action button labels. Heading styles (`h1`/`h2`/`h3`)
    /// and `subtext` keep their preset sizes.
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
    /// Email only. Document-level line height (CSS px or unitless multiplier, e.g.
    /// `24px` or `1.5`) applied to all body content unless overridden per block.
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
    /// Email only. Document-level body padding applied once around the email body,
    /// as a CSS px shorthand (1–4 values), e.g. `48px 64px`.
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
    /// Raw data to apply to the channel. If `elements` has not been specified, `raw`
    /// is required.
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

    public required ApiEnum<string, ElementalChannelNodeWithTypeIntersectionMember1Type> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, ElementalChannelNodeWithTypeIntersectionMember1Type>
            >("type");
        }
        init { this._rawData.Set("type", value); }
    }

    public static implicit operator ElementalChannelNode(
        ElementalChannelNodeWithType elementalChannelNodeWithType
    ) =>
        new()
        {
            Channels = elementalChannelNodeWithType.Channels,
            If = elementalChannelNodeWithType.If,
            Loop = elementalChannelNodeWithType.Loop,
            Ref = elementalChannelNodeWithType.Ref,
            Channel = elementalChannelNodeWithType.Channel,
            Elements = elementalChannelNodeWithType.Elements,
            FontFamily = elementalChannelNodeWithType.FontFamily,
            FontSize = elementalChannelNodeWithType.FontSize,
            LineHeight = elementalChannelNodeWithType.LineHeight,
            Locales = elementalChannelNodeWithType.Locales,
            Padding = elementalChannelNodeWithType.Padding,
            Raw = elementalChannelNodeWithType.Raw,
        };

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Channels;
        _ = this.If;
        _ = this.Loop;
        _ = this.Ref;
        _ = this.Channel;
        foreach (var item in this.Elements ?? [])
        {
            item.Validate();
        }
        _ = this.FontFamily;
        _ = this.FontSize;
        _ = this.LineHeight;
        if (this.Locales != null)
        {
            foreach (var item in this.Locales.Values)
            {
                item.Validate();
            }
        }
        _ = this.Padding;
        _ = this.Raw;
        this.Type.Validate();
    }

    public ElementalChannelNodeWithType() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ElementalChannelNodeWithType(ElementalChannelNodeWithType elementalChannelNodeWithType)
        : base(elementalChannelNodeWithType) { }
#pragma warning restore CS8618

    public ElementalChannelNodeWithType(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ElementalChannelNodeWithType(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ElementalChannelNodeWithTypeFromRaw.FromRawUnchecked"/>
    public static ElementalChannelNodeWithType FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public ElementalChannelNodeWithType(
        ApiEnum<string, ElementalChannelNodeWithTypeIntersectionMember1Type> type
    )
        : this()
    {
        this.Type = type;
    }
}

class ElementalChannelNodeWithTypeFromRaw : IFromRawJson<ElementalChannelNodeWithType>
{
    /// <inheritdoc/>
    public ElementalChannelNodeWithType FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ElementalChannelNodeWithType.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        ElementalChannelNodeWithTypeIntersectionMember1,
        ElementalChannelNodeWithTypeIntersectionMember1FromRaw
    >)
)]
public sealed record class ElementalChannelNodeWithTypeIntersectionMember1 : JsonModel
{
    public required ApiEnum<string, ElementalChannelNodeWithTypeIntersectionMember1Type> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, ElementalChannelNodeWithTypeIntersectionMember1Type>
            >("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Type.Validate();
    }

    public ElementalChannelNodeWithTypeIntersectionMember1() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ElementalChannelNodeWithTypeIntersectionMember1(
        ElementalChannelNodeWithTypeIntersectionMember1 elementalChannelNodeWithTypeIntersectionMember1
    )
        : base(elementalChannelNodeWithTypeIntersectionMember1) { }
#pragma warning restore CS8618

    public ElementalChannelNodeWithTypeIntersectionMember1(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ElementalChannelNodeWithTypeIntersectionMember1(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ElementalChannelNodeWithTypeIntersectionMember1FromRaw.FromRawUnchecked"/>
    public static ElementalChannelNodeWithTypeIntersectionMember1 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public ElementalChannelNodeWithTypeIntersectionMember1(
        ApiEnum<string, ElementalChannelNodeWithTypeIntersectionMember1Type> type
    )
        : this()
    {
        this.Type = type;
    }
}

class ElementalChannelNodeWithTypeIntersectionMember1FromRaw
    : IFromRawJson<ElementalChannelNodeWithTypeIntersectionMember1>
{
    /// <inheritdoc/>
    public ElementalChannelNodeWithTypeIntersectionMember1 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ElementalChannelNodeWithTypeIntersectionMember1.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(ElementalChannelNodeWithTypeIntersectionMember1TypeConverter))]
public enum ElementalChannelNodeWithTypeIntersectionMember1Type
{
    Channel,
}

sealed class ElementalChannelNodeWithTypeIntersectionMember1TypeConverter
    : JsonConverter<ElementalChannelNodeWithTypeIntersectionMember1Type>
{
    public override ElementalChannelNodeWithTypeIntersectionMember1Type Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "channel" => ElementalChannelNodeWithTypeIntersectionMember1Type.Channel,
            _ => (ElementalChannelNodeWithTypeIntersectionMember1Type)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ElementalChannelNodeWithTypeIntersectionMember1Type value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ElementalChannelNodeWithTypeIntersectionMember1Type.Channel => "channel",
                _ => throw new CourierInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
