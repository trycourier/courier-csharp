using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using TryCourier.Core;

namespace TryCourier.Models.Tenants;

[JsonConverter(
    typeof(JsonModelConverter<BaseTemplateTenantAssociation, BaseTemplateTenantAssociationFromRaw>)
)]
public sealed record class BaseTemplateTenantAssociation : JsonModel
{
    /// <summary>
    /// The template's id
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
    /// The timestamp at which the template was created
    /// </summary>
    public required string CreatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("created_at");
        }
        init { this._rawData.Set("created_at", value); }
    }

    /// <summary>
    /// The timestamp at which the template was published. Null when the template
    /// has never been published.
    /// </summary>
    public required string? PublishedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("published_at");
        }
        init { this._rawData.Set("published_at", value); }
    }

    /// <summary>
    /// The timestamp at which the template was last updated
    /// </summary>
    public required string UpdatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("updated_at");
        }
        init { this._rawData.Set("updated_at", value); }
    }

    /// <summary>
    /// The template's version. Listing or reading the tenant's templates returns
    /// "v0", the published version. A template that has never been published returns
    /// its draft version instead. Creating, replacing or publishing returns the
    /// version as "v" followed by an ISO 8601 timestamp (e.g., "v2026-11-20T15:04:05.123Z").
    /// </summary>
    public required string Version
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("version");
        }
        init { this._rawData.Set("version", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.CreatedAt;
        _ = this.PublishedAt;
        _ = this.UpdatedAt;
        _ = this.Version;
    }

    public BaseTemplateTenantAssociation() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BaseTemplateTenantAssociation(
        BaseTemplateTenantAssociation baseTemplateTenantAssociation
    )
        : base(baseTemplateTenantAssociation) { }
#pragma warning restore CS8618

    public BaseTemplateTenantAssociation(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BaseTemplateTenantAssociation(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BaseTemplateTenantAssociationFromRaw.FromRawUnchecked"/>
    public static BaseTemplateTenantAssociation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BaseTemplateTenantAssociationFromRaw : IFromRawJson<BaseTemplateTenantAssociation>
{
    /// <inheritdoc/>
    public BaseTemplateTenantAssociation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BaseTemplateTenantAssociation.FromRawUnchecked(rawData);
}
