using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using TryCourier.Core;

namespace TryCourier.Models;

[JsonConverter(typeof(JsonModelConverter<MessageContext, MessageContextFromRaw>))]
public sealed record class MessageContext : JsonModel
{
    /// <summary>
    /// Tenant id used to load brand/default preferences/context. Also selects the
    /// tenant whose template a `tenant/&lt;template_id&gt;` send renders.
    /// </summary>
    public string? TenantID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("tenant_id");
        }
        init { this._rawData.Set("tenant_id", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.TenantID;
    }

    public MessageContext() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public MessageContext(MessageContext messageContext)
        : base(messageContext) { }
#pragma warning restore CS8618

    public MessageContext(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    MessageContext(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="MessageContextFromRaw.FromRawUnchecked"/>
    public static MessageContext FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class MessageContextFromRaw : IFromRawJson<MessageContext>
{
    /// <inheritdoc/>
    public MessageContext FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        MessageContext.FromRawUnchecked(rawData);
}
