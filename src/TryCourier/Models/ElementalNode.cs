using System.Collections.Generic;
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
[JsonConverter(typeof(ElementalNodeConverter))]
public record class ElementalNode : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json
    {
        get
        {
            return this._element ??= JsonSerializer.SerializeToElement(
                this.Value,
                ModelBase.SerializerOptions
            );
        }
    }

    public string? If
    {
        get
        {
            return Match<string?>(
                textNodeWithType: (x) => x.If,
                metaNodeWithType: (_) => null,
                channelNodeWithType: (x) => x.If,
                imageNodeWithType: (x) => x.If,
                actionNodeWithType: (x) => x.If,
                dividerNodeWithType: (x) => x.If,
                quoteNodeWithType: (x) => x.If,
                listNodeWithType: (x) => x.If,
                htmlNodeWithType: (x) => x.If
            );
        }
    }

    public string? Loop
    {
        get
        {
            return Match<string?>(
                textNodeWithType: (x) => x.Loop,
                metaNodeWithType: (x) => x.Loop,
                channelNodeWithType: (x) => x.Loop,
                imageNodeWithType: (x) => x.Loop,
                actionNodeWithType: (x) => x.Loop,
                dividerNodeWithType: (x) => x.Loop,
                quoteNodeWithType: (x) => x.Loop,
                listNodeWithType: (x) => x.Loop,
                htmlNodeWithType: (x) => x.Loop
            );
        }
    }

    public string? Ref
    {
        get
        {
            return Match<string?>(
                textNodeWithType: (x) => x.Ref,
                metaNodeWithType: (x) => x.Ref,
                channelNodeWithType: (x) => x.Ref,
                imageNodeWithType: (x) => x.Ref,
                actionNodeWithType: (x) => x.Ref,
                dividerNodeWithType: (x) => x.Ref,
                quoteNodeWithType: (x) => x.Ref,
                listNodeWithType: (x) => x.Ref,
                htmlNodeWithType: (x) => x.Ref
            );
        }
    }

    public string? BackgroundColor
    {
        get
        {
            return Match<string?>(
                textNodeWithType: (x) => x.BackgroundColor,
                metaNodeWithType: (_) => null,
                channelNodeWithType: (_) => null,
                imageNodeWithType: (_) => null,
                actionNodeWithType: (x) => x.BackgroundColor,
                dividerNodeWithType: (_) => null,
                quoteNodeWithType: (_) => null,
                listNodeWithType: (_) => null,
                htmlNodeWithType: (_) => null
            );
        }
    }

    public string? BorderColor
    {
        get
        {
            return Match<string?>(
                textNodeWithType: (x) => x.BorderColor,
                metaNodeWithType: (_) => null,
                channelNodeWithType: (_) => null,
                imageNodeWithType: (x) => x.BorderColor,
                actionNodeWithType: (_) => null,
                dividerNodeWithType: (_) => null,
                quoteNodeWithType: (x) => x.BorderColor,
                listNodeWithType: (_) => null,
                htmlNodeWithType: (_) => null
            );
        }
    }

    public string? BorderSize
    {
        get
        {
            return Match<string?>(
                textNodeWithType: (x) => x.BorderSize,
                metaNodeWithType: (_) => null,
                channelNodeWithType: (_) => null,
                imageNodeWithType: (x) => x.BorderSize,
                actionNodeWithType: (x) => x.BorderSize,
                dividerNodeWithType: (_) => null,
                quoteNodeWithType: (_) => null,
                listNodeWithType: (_) => null,
                htmlNodeWithType: (_) => null
            );
        }
    }

    public string? Content
    {
        get
        {
            return Match<string?>(
                textNodeWithType: (x) => x.Content,
                metaNodeWithType: (_) => null,
                channelNodeWithType: (_) => null,
                imageNodeWithType: (_) => null,
                actionNodeWithType: (x) => x.Content,
                dividerNodeWithType: (_) => null,
                quoteNodeWithType: (x) => x.Content,
                listNodeWithType: (_) => null,
                htmlNodeWithType: (x) => x.Content
            );
        }
    }

    public string? FontSize
    {
        get
        {
            return Match<string?>(
                textNodeWithType: (x) => x.FontSize,
                metaNodeWithType: (_) => null,
                channelNodeWithType: (x) => x.FontSize,
                imageNodeWithType: (_) => null,
                actionNodeWithType: (x) => x.FontSize,
                dividerNodeWithType: (_) => null,
                quoteNodeWithType: (x) => x.FontSize,
                listNodeWithType: (x) => x.FontSize,
                htmlNodeWithType: (_) => null
            );
        }
    }

    public string? LineHeight
    {
        get
        {
            return Match<string?>(
                textNodeWithType: (x) => x.LineHeight,
                metaNodeWithType: (_) => null,
                channelNodeWithType: (x) => x.LineHeight,
                imageNodeWithType: (_) => null,
                actionNodeWithType: (_) => null,
                dividerNodeWithType: (_) => null,
                quoteNodeWithType: (x) => x.LineHeight,
                listNodeWithType: (x) => x.LineHeight,
                htmlNodeWithType: (_) => null
            );
        }
    }

    public IReadOnlyDictionary<string, LocalesItem>? Locales
    {
        get
        {
            return Match<IReadOnlyDictionary<string, LocalesItem>?>(
                textNodeWithType: (x) => x.Locales,
                metaNodeWithType: (_) => null,
                channelNodeWithType: (x) => x.Locales,
                imageNodeWithType: (_) => null,
                actionNodeWithType: (x) => x.Locales,
                dividerNodeWithType: (_) => null,
                quoteNodeWithType: (x) => x.Locales,
                listNodeWithType: (x) => x.Locales,
                htmlNodeWithType: (x) => x.Locales
            );
        }
    }

    public string? Padding
    {
        get
        {
            return Match<string?>(
                textNodeWithType: (x) => x.Padding,
                metaNodeWithType: (_) => null,
                channelNodeWithType: (x) => x.Padding,
                imageNodeWithType: (x) => x.Padding,
                actionNodeWithType: (x) => x.Padding,
                dividerNodeWithType: (_) => null,
                quoteNodeWithType: (_) => null,
                listNodeWithType: (x) => x.Padding,
                htmlNodeWithType: (_) => null
            );
        }
    }

    public ApiEnum<string, TextStyle>? TextStyle
    {
        get
        {
            return Match<ApiEnum<string, TextStyle>?>(
                textNodeWithType: (x) => x.TextStyle,
                metaNodeWithType: (_) => null,
                channelNodeWithType: (_) => null,
                imageNodeWithType: (_) => null,
                actionNodeWithType: (_) => null,
                dividerNodeWithType: (_) => null,
                quoteNodeWithType: (x) => x.TextStyle,
                listNodeWithType: (_) => null,
                htmlNodeWithType: (_) => null
            );
        }
    }

    public string? Href
    {
        get
        {
            return Match<string?>(
                textNodeWithType: (_) => null,
                metaNodeWithType: (_) => null,
                channelNodeWithType: (_) => null,
                imageNodeWithType: (x) => x.Href,
                actionNodeWithType: (x) => x.Href,
                dividerNodeWithType: (_) => null,
                quoteNodeWithType: (_) => null,
                listNodeWithType: (_) => null,
                htmlNodeWithType: (_) => null
            );
        }
    }

    public ElementalNode(ElementalTextNodeWithType value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ElementalNode(ElementalMetaNodeWithType value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ElementalNode(ElementalChannelNodeWithType value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ElementalNode(ElementalImageNodeWithType value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ElementalNode(ElementalActionNodeWithType value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ElementalNode(ElementalDividerNodeWithType value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ElementalNode(ElementalQuoteNodeWithType value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ElementalNode(ElementalListNodeWithType value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ElementalNode(ElementalHtmlNodeWithType value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ElementalNode(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ElementalTextNodeWithType"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickTextNodeWithType(out var value)) {
    ///     // `value` is of type `ElementalTextNodeWithType`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickTextNodeWithType([NotNullWhen(true)] out ElementalTextNodeWithType? value)
    {
        value = this.Value as ElementalTextNodeWithType;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ElementalMetaNodeWithType"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickMetaNodeWithType(out var value)) {
    ///     // `value` is of type `ElementalMetaNodeWithType`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickMetaNodeWithType([NotNullWhen(true)] out ElementalMetaNodeWithType? value)
    {
        value = this.Value as ElementalMetaNodeWithType;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ElementalChannelNodeWithType"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickChannelNodeWithType(out var value)) {
    ///     // `value` is of type `ElementalChannelNodeWithType`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickChannelNodeWithType(
        [NotNullWhen(true)] out ElementalChannelNodeWithType? value
    )
    {
        value = this.Value as ElementalChannelNodeWithType;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ElementalImageNodeWithType"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickImageNodeWithType(out var value)) {
    ///     // `value` is of type `ElementalImageNodeWithType`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickImageNodeWithType([NotNullWhen(true)] out ElementalImageNodeWithType? value)
    {
        value = this.Value as ElementalImageNodeWithType;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ElementalActionNodeWithType"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickActionNodeWithType(out var value)) {
    ///     // `value` is of type `ElementalActionNodeWithType`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickActionNodeWithType(
        [NotNullWhen(true)] out ElementalActionNodeWithType? value
    )
    {
        value = this.Value as ElementalActionNodeWithType;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ElementalDividerNodeWithType"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDividerNodeWithType(out var value)) {
    ///     // `value` is of type `ElementalDividerNodeWithType`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDividerNodeWithType(
        [NotNullWhen(true)] out ElementalDividerNodeWithType? value
    )
    {
        value = this.Value as ElementalDividerNodeWithType;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ElementalQuoteNodeWithType"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickQuoteNodeWithType(out var value)) {
    ///     // `value` is of type `ElementalQuoteNodeWithType`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickQuoteNodeWithType([NotNullWhen(true)] out ElementalQuoteNodeWithType? value)
    {
        value = this.Value as ElementalQuoteNodeWithType;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ElementalListNodeWithType"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickListNodeWithType(out var value)) {
    ///     // `value` is of type `ElementalListNodeWithType`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickListNodeWithType([NotNullWhen(true)] out ElementalListNodeWithType? value)
    {
        value = this.Value as ElementalListNodeWithType;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ElementalHtmlNodeWithType"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickHtmlNodeWithType(out var value)) {
    ///     // `value` is of type `ElementalHtmlNodeWithType`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickHtmlNodeWithType([NotNullWhen(true)] out ElementalHtmlNodeWithType? value)
    {
        value = this.Value as ElementalHtmlNodeWithType;
        return value != null;
    }

    /// <summary>
    /// Calls the function parameter corresponding to the variant the instance was constructed with.
    ///
    /// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Match"/>
    /// if you need your function parameters to return something.</para>
    ///
    /// <exception cref="CourierInvalidDataException">
    /// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
    /// that doesn't match any variant's expected shape).
    /// </exception>
    ///
    /// <example>
    /// <code>
    /// instance.Switch(
    ///     (ElementalTextNodeWithType value) =&gt; {...},
    ///     (ElementalMetaNodeWithType value) =&gt; {...},
    ///     (ElementalChannelNodeWithType value) =&gt; {...},
    ///     (ElementalImageNodeWithType value) =&gt; {...},
    ///     (ElementalActionNodeWithType value) =&gt; {...},
    ///     (ElementalDividerNodeWithType value) =&gt; {...},
    ///     (ElementalQuoteNodeWithType value) =&gt; {...},
    ///     (ElementalListNodeWithType value) =&gt; {...},
    ///     (ElementalHtmlNodeWithType value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<ElementalTextNodeWithType> textNodeWithType,
        System::Action<ElementalMetaNodeWithType> metaNodeWithType,
        System::Action<ElementalChannelNodeWithType> channelNodeWithType,
        System::Action<ElementalImageNodeWithType> imageNodeWithType,
        System::Action<ElementalActionNodeWithType> actionNodeWithType,
        System::Action<ElementalDividerNodeWithType> dividerNodeWithType,
        System::Action<ElementalQuoteNodeWithType> quoteNodeWithType,
        System::Action<ElementalListNodeWithType> listNodeWithType,
        System::Action<ElementalHtmlNodeWithType> htmlNodeWithType
    )
    {
        switch (this.Value)
        {
            case ElementalTextNodeWithType value:
                textNodeWithType(value);
                break;
            case ElementalMetaNodeWithType value:
                metaNodeWithType(value);
                break;
            case ElementalChannelNodeWithType value:
                channelNodeWithType(value);
                break;
            case ElementalImageNodeWithType value:
                imageNodeWithType(value);
                break;
            case ElementalActionNodeWithType value:
                actionNodeWithType(value);
                break;
            case ElementalDividerNodeWithType value:
                dividerNodeWithType(value);
                break;
            case ElementalQuoteNodeWithType value:
                quoteNodeWithType(value);
                break;
            case ElementalListNodeWithType value:
                listNodeWithType(value);
                break;
            case ElementalHtmlNodeWithType value:
                htmlNodeWithType(value);
                break;
            default:
                throw new CourierInvalidDataException(
                    "Data did not match any variant of ElementalNode"
                );
        }
    }

    /// <summary>
    /// Calls the function parameter corresponding to the variant the instance was constructed with and
    /// returns its result.
    ///
    /// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Switch"/>
    /// if you don't need your function parameters to return a value.</para>
    ///
    /// <exception cref="CourierInvalidDataException">
    /// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
    /// that doesn't match any variant's expected shape).
    /// </exception>
    ///
    /// <example>
    /// <code>
    /// var result = instance.Match(
    ///     (ElementalTextNodeWithType value) =&gt; {...},
    ///     (ElementalMetaNodeWithType value) =&gt; {...},
    ///     (ElementalChannelNodeWithType value) =&gt; {...},
    ///     (ElementalImageNodeWithType value) =&gt; {...},
    ///     (ElementalActionNodeWithType value) =&gt; {...},
    ///     (ElementalDividerNodeWithType value) =&gt; {...},
    ///     (ElementalQuoteNodeWithType value) =&gt; {...},
    ///     (ElementalListNodeWithType value) =&gt; {...},
    ///     (ElementalHtmlNodeWithType value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<ElementalTextNodeWithType, T> textNodeWithType,
        System::Func<ElementalMetaNodeWithType, T> metaNodeWithType,
        System::Func<ElementalChannelNodeWithType, T> channelNodeWithType,
        System::Func<ElementalImageNodeWithType, T> imageNodeWithType,
        System::Func<ElementalActionNodeWithType, T> actionNodeWithType,
        System::Func<ElementalDividerNodeWithType, T> dividerNodeWithType,
        System::Func<ElementalQuoteNodeWithType, T> quoteNodeWithType,
        System::Func<ElementalListNodeWithType, T> listNodeWithType,
        System::Func<ElementalHtmlNodeWithType, T> htmlNodeWithType
    )
    {
        return this.Value switch
        {
            ElementalTextNodeWithType value => textNodeWithType(value),
            ElementalMetaNodeWithType value => metaNodeWithType(value),
            ElementalChannelNodeWithType value => channelNodeWithType(value),
            ElementalImageNodeWithType value => imageNodeWithType(value),
            ElementalActionNodeWithType value => actionNodeWithType(value),
            ElementalDividerNodeWithType value => dividerNodeWithType(value),
            ElementalQuoteNodeWithType value => quoteNodeWithType(value),
            ElementalListNodeWithType value => listNodeWithType(value),
            ElementalHtmlNodeWithType value => htmlNodeWithType(value),
            _ => throw new CourierInvalidDataException(
                "Data did not match any variant of ElementalNode"
            ),
        };
    }

    public static implicit operator ElementalNode(ElementalTextNodeWithType value) => new(value);

    public static implicit operator ElementalNode(ElementalMetaNodeWithType value) => new(value);

    public static implicit operator ElementalNode(ElementalChannelNodeWithType value) => new(value);

    public static implicit operator ElementalNode(ElementalImageNodeWithType value) => new(value);

    public static implicit operator ElementalNode(ElementalActionNodeWithType value) => new(value);

    public static implicit operator ElementalNode(ElementalDividerNodeWithType value) => new(value);

    public static implicit operator ElementalNode(ElementalQuoteNodeWithType value) => new(value);

    public static implicit operator ElementalNode(ElementalListNodeWithType value) => new(value);

    public static implicit operator ElementalNode(ElementalHtmlNodeWithType value) => new(value);

    /// <summary>
    /// Validates that the instance was constructed with a known variant and that this variant is valid
    /// (based on its own <c>Validate</c> method).
    ///
    /// <para>This is useful for instances constructed from raw JSON data (e.g. deserialized from an API response).</para>
    ///
    /// <exception cref="CourierInvalidDataException">
    /// Thrown when the instance does not pass validation.
    /// </exception>
    /// </summary>
    public override void Validate()
    {
        if (this.Value == null)
        {
            throw new CourierInvalidDataException(
                "Data did not match any variant of ElementalNode"
            );
        }
        this.Switch(
            (textNodeWithType) => textNodeWithType.Validate(),
            (metaNodeWithType) => metaNodeWithType.Validate(),
            (channelNodeWithType) => channelNodeWithType.Validate(),
            (imageNodeWithType) => imageNodeWithType.Validate(),
            (actionNodeWithType) => actionNodeWithType.Validate(),
            (dividerNodeWithType) => dividerNodeWithType.Validate(),
            (quoteNodeWithType) => quoteNodeWithType.Validate(),
            (listNodeWithType) => listNodeWithType.Validate(),
            (htmlNodeWithType) => htmlNodeWithType.Validate()
        );
    }

    public virtual bool Equals(ElementalNode? other) =>
        other != null
        && this.VariantIndex() == other.VariantIndex()
        && JsonElement.DeepEquals(this.Json, other.Json);

    public override int GetHashCode()
    {
        return 0;
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(this.Json),
            ModelBase.ToStringSerializerOptions
        );

    int VariantIndex()
    {
        return this.Value switch
        {
            ElementalTextNodeWithType _ => 0,
            ElementalMetaNodeWithType _ => 1,
            ElementalChannelNodeWithType _ => 2,
            ElementalImageNodeWithType _ => 3,
            ElementalActionNodeWithType _ => 4,
            ElementalDividerNodeWithType _ => 5,
            ElementalQuoteNodeWithType _ => 6,
            ElementalListNodeWithType _ => 7,
            ElementalHtmlNodeWithType _ => 8,
            _ => -1,
        };
    }
}

sealed class ElementalNodeConverter : JsonConverter<ElementalNode>
{
    public override ElementalNode? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        ElementalNode? bestMatch = null;
        int bestScore = -1;
        try
        {
            var deserialized = JsonSerializer.Deserialize<ElementalListNodeWithType>(
                element,
                options
            );
            if (deserialized != null)
            {
                deserialized.Validate();
                var score =
                    element.ValueKind == global::System.Text.Json.JsonValueKind.Object
                        ? global::System.Linq.Enumerable.Count(
                            element.EnumerateObject(),
                            property =>
                                property.Name == "channels"
                                || property.Name == "if"
                                || property.Name == "loop"
                                || property.Name == "ref"
                                || property.Name == "elements"
                                || property.Name == "list_type"
                                || property.Name == "font_size"
                                || property.Name == "imgHref"
                                || property.Name == "imgSrc"
                                || property.Name == "line_height"
                                || property.Name == "locales"
                                || property.Name == "padding"
                                || property.Name == "type"
                        )
                        : 0;
                if (score > bestScore)
                {
                    bestMatch = new(deserialized, element);
                    bestScore = score;
                }
            }
        }
        catch (System::Exception e) when (e is JsonException || e is CourierInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<ElementalActionNodeWithType>(
                element,
                options
            );
            if (deserialized != null)
            {
                deserialized.Validate();
                var score =
                    element.ValueKind == global::System.Text.Json.JsonValueKind.Object
                        ? global::System.Linq.Enumerable.Count(
                            element.EnumerateObject(),
                            property =>
                                property.Name == "channels"
                                || property.Name == "if"
                                || property.Name == "loop"
                                || property.Name == "ref"
                                || property.Name == "content"
                                || property.Name == "href"
                                || property.Name == "action_id"
                                || property.Name == "align"
                                || property.Name == "background_color"
                                || property.Name == "border_radius"
                                || property.Name == "border_size"
                                || property.Name == "disable_tracking"
                                || property.Name == "font_size"
                                || property.Name == "locales"
                                || property.Name == "padding"
                                || property.Name == "style"
                                || property.Name == "type"
                        )
                        : 0;
                if (score > bestScore)
                {
                    bestMatch = new(deserialized, element);
                    bestScore = score;
                }
            }
        }
        catch (System::Exception e) when (e is JsonException || e is CourierInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<ElementalImageNodeWithType>(
                element,
                options
            );
            if (deserialized != null)
            {
                deserialized.Validate();
                var score =
                    element.ValueKind == global::System.Text.Json.JsonValueKind.Object
                        ? global::System.Linq.Enumerable.Count(
                            element.EnumerateObject(),
                            property =>
                                property.Name == "channels"
                                || property.Name == "if"
                                || property.Name == "loop"
                                || property.Name == "ref"
                                || property.Name == "src"
                                || property.Name == "align"
                                || property.Name == "alt_text"
                                || property.Name == "border_color"
                                || property.Name == "border_size"
                                || property.Name == "href"
                                || property.Name == "padding"
                                || property.Name == "width"
                                || property.Name == "type"
                        )
                        : 0;
                if (score > bestScore)
                {
                    bestMatch = new(deserialized, element);
                    bestScore = score;
                }
            }
        }
        catch (System::Exception e) when (e is JsonException || e is CourierInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<ElementalQuoteNodeWithType>(
                element,
                options
            );
            if (deserialized != null)
            {
                deserialized.Validate();
                var score =
                    element.ValueKind == global::System.Text.Json.JsonValueKind.Object
                        ? global::System.Linq.Enumerable.Count(
                            element.EnumerateObject(),
                            property =>
                                property.Name == "channels"
                                || property.Name == "if"
                                || property.Name == "loop"
                                || property.Name == "ref"
                                || property.Name == "content"
                                || property.Name == "align"
                                || property.Name == "border_color"
                                || property.Name == "font_size"
                                || property.Name == "line_height"
                                || property.Name == "locales"
                                || property.Name == "text_style"
                                || property.Name == "type"
                        )
                        : 0;
                if (score > bestScore)
                {
                    bestMatch = new(deserialized, element);
                    bestScore = score;
                }
            }
        }
        catch (System::Exception e) when (e is JsonException || e is CourierInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<ElementalHtmlNodeWithType>(
                element,
                options
            );
            if (deserialized != null)
            {
                deserialized.Validate();
                var score =
                    element.ValueKind == global::System.Text.Json.JsonValueKind.Object
                        ? global::System.Linq.Enumerable.Count(
                            element.EnumerateObject(),
                            property =>
                                property.Name == "channels"
                                || property.Name == "if"
                                || property.Name == "loop"
                                || property.Name == "ref"
                                || property.Name == "content"
                                || property.Name == "locales"
                                || property.Name == "type"
                        )
                        : 0;
                if (score > bestScore)
                {
                    bestMatch = new(deserialized, element);
                    bestScore = score;
                }
            }
        }
        catch (System::Exception e) when (e is JsonException || e is CourierInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<ElementalTextNodeWithType>(
                element,
                options
            );
            if (deserialized != null)
            {
                deserialized.Validate();
                var score =
                    element.ValueKind == global::System.Text.Json.JsonValueKind.Object
                        ? global::System.Linq.Enumerable.Count(
                            element.EnumerateObject(),
                            property =>
                                property.Name == "channels"
                                || property.Name == "if"
                                || property.Name == "loop"
                                || property.Name == "ref"
                                || property.Name == "align"
                                || property.Name == "background_color"
                                || property.Name == "border_color"
                                || property.Name == "border_size"
                                || property.Name == "content"
                                || property.Name == "elements"
                                || property.Name == "font_size"
                                || property.Name == "format"
                                || property.Name == "line_height"
                                || property.Name == "locales"
                                || property.Name == "padding"
                                || property.Name == "text_style"
                                || property.Name == "type"
                        )
                        : 0;
                if (score > bestScore)
                {
                    bestMatch = new(deserialized, element);
                    bestScore = score;
                }
            }
        }
        catch (System::Exception e) when (e is JsonException || e is CourierInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<ElementalMetaNodeWithType>(
                element,
                options
            );
            if (deserialized != null)
            {
                deserialized.Validate();
                var score =
                    element.ValueKind == global::System.Text.Json.JsonValueKind.Object
                        ? global::System.Linq.Enumerable.Count(
                            element.EnumerateObject(),
                            property =>
                                property.Name == "channels"
                                || property.Name == "loop"
                                || property.Name == "ref"
                                || property.Name == "title"
                                || property.Name == "type"
                        )
                        : 0;
                if (score > bestScore)
                {
                    bestMatch = new(deserialized, element);
                    bestScore = score;
                }
            }
        }
        catch (System::Exception e) when (e is JsonException || e is CourierInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<ElementalChannelNodeWithType>(
                element,
                options
            );
            if (deserialized != null)
            {
                deserialized.Validate();
                var score =
                    element.ValueKind == global::System.Text.Json.JsonValueKind.Object
                        ? global::System.Linq.Enumerable.Count(
                            element.EnumerateObject(),
                            property =>
                                property.Name == "channels"
                                || property.Name == "if"
                                || property.Name == "loop"
                                || property.Name == "ref"
                                || property.Name == "channel"
                                || property.Name == "elements"
                                || property.Name == "font_family"
                                || property.Name == "font_size"
                                || property.Name == "line_height"
                                || property.Name == "locales"
                                || property.Name == "padding"
                                || property.Name == "raw"
                                || property.Name == "type"
                        )
                        : 0;
                if (score > bestScore)
                {
                    bestMatch = new(deserialized, element);
                    bestScore = score;
                }
            }
        }
        catch (System::Exception e) when (e is JsonException || e is CourierInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<ElementalDividerNodeWithType>(
                element,
                options
            );
            if (deserialized != null)
            {
                deserialized.Validate();
                var score =
                    element.ValueKind == global::System.Text.Json.JsonValueKind.Object
                        ? global::System.Linq.Enumerable.Count(
                            element.EnumerateObject(),
                            property =>
                                property.Name == "channels"
                                || property.Name == "if"
                                || property.Name == "loop"
                                || property.Name == "ref"
                                || property.Name == "color"
                                || property.Name == "type"
                        )
                        : 0;
                if (score > bestScore)
                {
                    bestMatch = new(deserialized, element);
                    bestScore = score;
                }
            }
        }
        catch (System::Exception e) when (e is JsonException || e is CourierInvalidDataException)
        {
            // ignore
        }

        if (bestMatch != null)
        {
            return bestMatch;
        }
        return new(element);
    }

    public override void Write(
        Utf8JsonWriter writer,
        ElementalNode value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value.Json, options);
    }
}
