using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using TryCourier.Core;

namespace TryCourier.Models;

/// <summary>
/// The audience's filter: a group of rules (`operator` and `filters`), or a single
/// condition (`operator`, `path` and `value`).
/// </summary>
[JsonConverter(typeof(JsonModelConverter<AudienceFilterConfig, AudienceFilterConfigFromRaw>))]
public sealed record class AudienceFilterConfig : JsonModel
{
    /// <summary>
    /// Array of filter rules (single conditions or nested groups). Used for a group.
    /// </summary>
    public IReadOnlyList<FilterConfig>? Filters
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<FilterConfig>>("filters");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<FilterConfig>?>(
                "filters",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// For a group, the logical operator (AND/OR) combining the rules in `filters`.
    /// Required when `filters` contains more than one rule. If omitted, the top-level
    /// `operator` field on the request is used instead. For a single condition,
    /// a comparison operator such as `EQ` or `GT`.
    /// </summary>
    public string? Operator
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("operator");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("operator", value);
        }
    }

    /// <summary>
    /// The attribute path from the user profile to filter on. Used for a single condition.
    /// </summary>
    public string? Path
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("path");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("path", value);
        }
    }

    /// <summary>
    /// The value to compare against: a string, number or boolean. Send numbers and
    /// booleans as JSON numbers and booleans, because `EQ` compares types too, so
    /// `"true"` doesn't match `true`. Required for single filter conditions, not
    /// used for nested filter groups.
    /// </summary>
    public FilterValue? Value
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<FilterValue>("value");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("value", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Filters ?? [])
        {
            item.Validate();
        }
        _ = this.Operator;
        _ = this.Path;
        this.Value?.Validate();
    }

    public AudienceFilterConfig() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public AudienceFilterConfig(AudienceFilterConfig audienceFilterConfig)
        : base(audienceFilterConfig) { }
#pragma warning restore CS8618

    public AudienceFilterConfig(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    AudienceFilterConfig(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="AudienceFilterConfigFromRaw.FromRawUnchecked"/>
    public static AudienceFilterConfig FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class AudienceFilterConfigFromRaw : IFromRawJson<AudienceFilterConfig>
{
    /// <inheritdoc/>
    public AudienceFilterConfig FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => AudienceFilterConfig.FromRawUnchecked(rawData);
}
