using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using TryCourier.Core;
using TryCourier.Exceptions;
using System = System;

namespace TryCourier.Models.Bulk;

/// <summary>
/// The message every user in the job gets. By default the job sends the template
/// that `event` maps to, to each user's `recipient`. Set `message` instead to send
/// a send-style message (a `template` or `content`) to each user's `to`. `event`
/// is still required then, but ignored.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<InboundBulkMessage, InboundBulkMessageFromRaw>))]
public sealed record class InboundBulkMessage : JsonModel
{
    /// <summary>
    /// An event ID mapped to a template (for example `welcome-email`), or a template
    /// ID. Ignored when `message` is set.
    /// </summary>
    public required string Event
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("event");
        }
        init { this._rawData.Set("event", value); }
    }

    public string? Brand
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("brand");
        }
        init { this._rawData.Set("brand", value); }
    }

    /// <summary>
    /// Ignored. To send Elemental content, put it in `message.content` instead of
    /// setting `event`.
    /// </summary>
    [System::Obsolete("deprecated")]
    public Content? Content
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Content>("content");
        }
        init { this._rawData.Set("content", value); }
    }

    public IReadOnlyDictionary<string, JsonElement>? Data
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<FrozenDictionary<string, JsonElement>>("data");
        }
        init
        {
            this._rawData.Set<FrozenDictionary<string, JsonElement>?>(
                "data",
                value == null ? null : FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    public IReadOnlyDictionary<string, IReadOnlyDictionary<string, JsonElement>>? Locale
    {
        get
        {
            this._rawData.Freeze();
            var value = this._rawData.GetNullableClass<
                FrozenDictionary<string, FrozenDictionary<string, JsonElement>>
            >("locale");
            if (value == null)
            {
                return null;
            }

            return FrozenDictionary.ToFrozenDictionary(
                value,
                entry => entry.Key,
                (entry) => (IReadOnlyDictionary<string, JsonElement>)entry.Value
            );
        }
        init
        {
            this._rawData.Set<FrozenDictionary<string, FrozenDictionary<string, JsonElement>>?>(
                "locale",
                value == null
                    ? null
                    : FrozenDictionary.ToFrozenDictionary(
                        value,
                        entry => entry.Key,
                        (entry) => FrozenDictionary.ToFrozenDictionary(entry.Value)
                    )
            );
        }
    }

    /// <summary>
    /// A send-style message to send to each user's `to`. When set, the job sends
    /// this and ignores `event`.
    /// </summary>
    public Message? Message
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Message>("message");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("message", value);
        }
    }

    public IReadOnlyDictionary<string, JsonElement>? Override
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<FrozenDictionary<string, JsonElement>>(
                "override"
            );
        }
        init
        {
            this._rawData.Set<FrozenDictionary<string, JsonElement>?>(
                "override",
                value == null ? null : FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    /// <summary>
    /// Ignored. To send a template, put it in `message.template` instead of setting `event`.
    /// </summary>
    [System::Obsolete("deprecated")]
    public string? Template
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("template");
        }
        init { this._rawData.Set("template", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Event;
        _ = this.Brand;
        this.Content?.Validate();
        _ = this.Data;
        _ = this.Locale;
        this.Message?.Validate();
        _ = this.Override;
        _ = this.Template;
    }

    public InboundBulkMessage() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public InboundBulkMessage(InboundBulkMessage inboundBulkMessage)
        : base(inboundBulkMessage) { }
#pragma warning restore CS8618

    public InboundBulkMessage(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    InboundBulkMessage(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InboundBulkMessageFromRaw.FromRawUnchecked"/>
    public static InboundBulkMessage FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public InboundBulkMessage(string event_)
        : this()
    {
        this.Event = event_;
    }
}

class InboundBulkMessageFromRaw : IFromRawJson<InboundBulkMessage>
{
    /// <inheritdoc/>
    public InboundBulkMessage FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        InboundBulkMessage.FromRawUnchecked(rawData);
}

/// <summary>
/// Ignored. To send Elemental content, put it in `message.content` instead of setting `event`.
/// </summary>
[System::Obsolete("deprecated")]
[JsonConverter(typeof(ContentConverter))]
public record class Content : ModelBase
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

    public Content(ElementalContentSugar value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Content(ElementalContent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Content(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ElementalContentSugar"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickElementalContentSugar(out var value)) {
    ///     // `value` is of type `ElementalContentSugar`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickElementalContentSugar([NotNullWhen(true)] out ElementalContentSugar? value)
    {
        value = this.Value as ElementalContentSugar;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ElementalContent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickElemental(out var value)) {
    ///     // `value` is of type `ElementalContent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickElemental([NotNullWhen(true)] out ElementalContent? value)
    {
        value = this.Value as ElementalContent;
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
    ///     (ElementalContentSugar value) =&gt; {...},
    ///     (ElementalContent value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<ElementalContentSugar> elementalContentSugar,
        System::Action<ElementalContent> elemental
    )
    {
        switch (this.Value)
        {
            case ElementalContentSugar value:
                elementalContentSugar(value);
                break;
            case ElementalContent value:
                elemental(value);
                break;
            default:
                throw new CourierInvalidDataException("Data did not match any variant of Content");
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
    ///     (ElementalContentSugar value) =&gt; {...},
    ///     (ElementalContent value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<ElementalContentSugar, T> elementalContentSugar,
        System::Func<ElementalContent, T> elemental
    )
    {
        return this.Value switch
        {
            ElementalContentSugar value => elementalContentSugar(value),
            ElementalContent value => elemental(value),
            _ => throw new CourierInvalidDataException("Data did not match any variant of Content"),
        };
    }

    public static implicit operator Content(ElementalContentSugar value) => new(value);

    public static implicit operator Content(ElementalContent value) => new(value);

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
            throw new CourierInvalidDataException("Data did not match any variant of Content");
        }
        this.Switch(
            (elementalContentSugar) => elementalContentSugar.Validate(),
            (elemental) => elemental.Validate()
        );
    }

    public virtual bool Equals(Content? other) =>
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
            ElementalContentSugar _ => 0,
            ElementalContent _ => 1,
            _ => -1,
        };
    }
}

sealed class ContentConverter : JsonConverter<Content?>
{
    public override Content? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        Content? bestMatch = null;
        int bestScore = -1;
        try
        {
            var deserialized = JsonSerializer.Deserialize<ElementalContentSugar>(element, options);
            if (deserialized != null)
            {
                deserialized.Validate();
                var score =
                    element.ValueKind == global::System.Text.Json.JsonValueKind.Object
                        ? global::System.Linq.Enumerable.Count(
                            element.EnumerateObject(),
                            property => property.Name == "body" || property.Name == "title"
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
            var deserialized = JsonSerializer.Deserialize<ElementalContent>(element, options);
            if (deserialized != null)
            {
                deserialized.Validate();
                var score =
                    element.ValueKind == global::System.Text.Json.JsonValueKind.Object
                        ? global::System.Linq.Enumerable.Count(
                            element.EnumerateObject(),
                            property =>
                                property.Name == "elements"
                                || property.Name == "version"
                                || property.Name == "scope"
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

    public override void Write(Utf8JsonWriter writer, Content? value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(writer, value?.Json, options);
    }
}

/// <summary>
/// A send-style message to send to each user's `to`. When set, the job sends this
/// and ignores `event`.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<Message, MessageFromRaw>))]
public sealed record class Message : JsonModel
{
    public string? BrandID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("brand_id");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("brand_id", value);
        }
    }

    public IReadOnlyDictionary<string, Channel>? Channels
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<FrozenDictionary<string, Channel>>("channels");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<FrozenDictionary<string, Channel>?>(
                "channels",
                value == null ? null : FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    /// <summary>
    /// Elemental content to send instead of a template.
    /// </summary>
    public MessageContent? Content
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<MessageContent>("content");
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
    /// Data for every user, merged with each user's own `data`.
    /// </summary>
    public IReadOnlyDictionary<string, JsonElement>? Data
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<FrozenDictionary<string, JsonElement>>("data");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<FrozenDictionary<string, JsonElement>?>(
                "data",
                value == null ? null : FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    public Metadata? Metadata
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Metadata>("metadata");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("metadata", value);
        }
    }

    public IReadOnlyDictionary<string, MessageProvidersType>? Providers
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<FrozenDictionary<string, MessageProvidersType>>(
                "providers"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<FrozenDictionary<string, MessageProvidersType>?>(
                "providers",
                value == null ? null : FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    public MessageRouting? Routing
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<MessageRouting>("routing");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("routing", value);
        }
    }

    /// <summary>
    /// Template ID or alias to send.
    /// </summary>
    public string? Template
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("template");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("template", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.BrandID;
        if (this.Channels != null)
        {
            foreach (var item in this.Channels.Values)
            {
                item.Validate();
            }
        }
        this.Content?.Validate();
        _ = this.Data;
        this.Metadata?.Validate();
        if (this.Providers != null)
        {
            foreach (var item in this.Providers.Values)
            {
                item.Validate();
            }
        }
        this.Routing?.Validate();
        _ = this.Template;
    }

    public Message() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Message(Message message)
        : base(message) { }
#pragma warning restore CS8618

    public Message(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Message(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="MessageFromRaw.FromRawUnchecked"/>
    public static Message FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class MessageFromRaw : IFromRawJson<Message>
{
    /// <inheritdoc/>
    public Message FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Message.FromRawUnchecked(rawData);
}

/// <summary>
/// Elemental content to send instead of a template.
/// </summary>
[JsonConverter(typeof(MessageContentConverter))]
public record class MessageContent : ModelBase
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

    public MessageContent(ElementalContentSugar value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public MessageContent(ElementalContent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public MessageContent(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ElementalContentSugar"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickElementalContentSugar(out var value)) {
    ///     // `value` is of type `ElementalContentSugar`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickElementalContentSugar([NotNullWhen(true)] out ElementalContentSugar? value)
    {
        value = this.Value as ElementalContentSugar;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ElementalContent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickElemental(out var value)) {
    ///     // `value` is of type `ElementalContent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickElemental([NotNullWhen(true)] out ElementalContent? value)
    {
        value = this.Value as ElementalContent;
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
    ///     (ElementalContentSugar value) =&gt; {...},
    ///     (ElementalContent value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<ElementalContentSugar> elementalContentSugar,
        System::Action<ElementalContent> elemental
    )
    {
        switch (this.Value)
        {
            case ElementalContentSugar value:
                elementalContentSugar(value);
                break;
            case ElementalContent value:
                elemental(value);
                break;
            default:
                throw new CourierInvalidDataException(
                    "Data did not match any variant of MessageContent"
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
    ///     (ElementalContentSugar value) =&gt; {...},
    ///     (ElementalContent value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<ElementalContentSugar, T> elementalContentSugar,
        System::Func<ElementalContent, T> elemental
    )
    {
        return this.Value switch
        {
            ElementalContentSugar value => elementalContentSugar(value),
            ElementalContent value => elemental(value),
            _ => throw new CourierInvalidDataException(
                "Data did not match any variant of MessageContent"
            ),
        };
    }

    public static implicit operator MessageContent(ElementalContentSugar value) => new(value);

    public static implicit operator MessageContent(ElementalContent value) => new(value);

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
                "Data did not match any variant of MessageContent"
            );
        }
        this.Switch(
            (elementalContentSugar) => elementalContentSugar.Validate(),
            (elemental) => elemental.Validate()
        );
    }

    public virtual bool Equals(MessageContent? other) =>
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
            ElementalContentSugar _ => 0,
            ElementalContent _ => 1,
            _ => -1,
        };
    }
}

sealed class MessageContentConverter : JsonConverter<MessageContent>
{
    public override MessageContent? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        MessageContent? bestMatch = null;
        int bestScore = -1;
        try
        {
            var deserialized = JsonSerializer.Deserialize<ElementalContentSugar>(element, options);
            if (deserialized != null)
            {
                deserialized.Validate();
                var score =
                    element.ValueKind == global::System.Text.Json.JsonValueKind.Object
                        ? global::System.Linq.Enumerable.Count(
                            element.EnumerateObject(),
                            property => property.Name == "body" || property.Name == "title"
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
            var deserialized = JsonSerializer.Deserialize<ElementalContent>(element, options);
            if (deserialized != null)
            {
                deserialized.Validate();
                var score =
                    element.ValueKind == global::System.Text.Json.JsonValueKind.Object
                        ? global::System.Linq.Enumerable.Count(
                            element.EnumerateObject(),
                            property =>
                                property.Name == "elements"
                                || property.Name == "version"
                                || property.Name == "scope"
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
        MessageContent value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value.Json, options);
    }
}

[JsonConverter(typeof(JsonModelConverter<Metadata, MetadataFromRaw>))]
public sealed record class Metadata : JsonModel
{
    public string? Event
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("event");
        }
        init { this._rawData.Set("event", value); }
    }

    public IReadOnlyList<string>? Tags
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<string>>("tags");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>?>(
                "tags",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public string? TraceID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("trace_id");
        }
        init { this._rawData.Set("trace_id", value); }
    }

    public Utm? Utm
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Utm>("utm");
        }
        init { this._rawData.Set("utm", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Event;
        _ = this.Tags;
        _ = this.TraceID;
        this.Utm?.Validate();
    }

    public Metadata() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Metadata(Metadata metadata)
        : base(metadata) { }
#pragma warning restore CS8618

    public Metadata(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Metadata(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="MetadataFromRaw.FromRawUnchecked"/>
    public static Metadata FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class MetadataFromRaw : IFromRawJson<Metadata>
{
    /// <inheritdoc/>
    public Metadata FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Metadata.FromRawUnchecked(rawData);
}
