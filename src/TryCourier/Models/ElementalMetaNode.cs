using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using TryCourier.Core;

namespace TryCourier.Models;

/// <summary>
/// The meta element contains information describing the notification that may  be
/// used by a particular channel or provider. One important field is the title  field
/// which will be used as the title for channels that support it. Unlike other elements,
/// meta does not support `if`. For a conditional subject, use Handlebars in `title`,
/// for example `{{#if data.isUrgent}}Urgent{{else}}Update{{/if}}`.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<ElementalMetaNode, ElementalMetaNodeFromRaw>))]
public sealed record class ElementalMetaNode : JsonModel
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
    /// The title to be displayed by supported channels. For example, the email subject.
    /// Supports Handlebars. How a variable resolves depends on the content's `scope`.
    /// Under `strict`, which every notification template uses, write `{{data.name}}`,
    /// `{{profile.email}}`, `{{tenant.name}}`, or `{{$.item.name}}` inside a `loop`,
    /// because a bare `{{name}}` renders as an empty string. Under `default`, which
    /// inline `message.content` and tenant templates use when `scope` is left out,
    /// `{{name}}` reads the send's `data` and `{{data.name}}` renders as an empty
    /// string. Block helpers such as `{{#if ...}}` and partials work under both,
    /// which is how to make the title conditional.
    /// </summary>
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
        _ = this.Channels;
        _ = this.Loop;
        _ = this.Ref;
        _ = this.Title;
    }

    public ElementalMetaNode() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ElementalMetaNode(ElementalMetaNode elementalMetaNode)
        : base(elementalMetaNode) { }
#pragma warning restore CS8618

    public ElementalMetaNode(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ElementalMetaNode(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ElementalMetaNodeFromRaw.FromRawUnchecked"/>
    public static ElementalMetaNode FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ElementalMetaNodeFromRaw : IFromRawJson<ElementalMetaNode>
{
    /// <inheritdoc/>
    public ElementalMetaNode FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        ElementalMetaNode.FromRawUnchecked(rawData);
}
