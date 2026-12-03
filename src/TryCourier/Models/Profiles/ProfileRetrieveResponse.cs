using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using TryCourier.Core;

namespace TryCourier.Models.Profiles;

[JsonConverter(typeof(JsonModelConverter<ProfileRetrieveResponse, ProfileRetrieveResponseFromRaw>))]
public sealed record class ProfileRetrieveResponse : JsonModel
{
    public required IReadOnlyDictionary<string, JsonElement> Profile
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<FrozenDictionary<string, JsonElement>>("profile");
        }
        init
        {
            this._rawData.Set<FrozenDictionary<string, JsonElement>>(
                "profile",
                FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    /// <summary>
    /// The legacy per-notification and per-category preferences: an object with `notifications`
    /// (keyed by notification template ID) and `categories` (keyed by category ID),
    /// or `{}` when none are set. Sends still apply them, and replacing the profile
    /// leaves them unchanged. Subscription topic preferences are at `GET /users/{user_id}/preferences`.
    /// </summary>
    public RecipientPreferences? Preferences
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<RecipientPreferences>("preferences");
        }
        init { this._rawData.Set("preferences", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Profile;
        this.Preferences?.Validate();
    }

    public ProfileRetrieveResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ProfileRetrieveResponse(ProfileRetrieveResponse profileRetrieveResponse)
        : base(profileRetrieveResponse) { }
#pragma warning restore CS8618

    public ProfileRetrieveResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ProfileRetrieveResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ProfileRetrieveResponseFromRaw.FromRawUnchecked"/>
    public static ProfileRetrieveResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ProfileRetrieveResponseFromRaw : IFromRawJson<ProfileRetrieveResponse>
{
    /// <inheritdoc/>
    public ProfileRetrieveResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ProfileRetrieveResponse.FromRawUnchecked(rawData);
}
