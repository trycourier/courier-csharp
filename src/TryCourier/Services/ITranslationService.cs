using System;
using System.Threading;
using System.Threading.Tasks;
using TryCourier.Core;
using TryCourier.Models.Translations;

namespace TryCourier.Services;

/// <summary>
/// Store and retrieve the translation strings Courier uses to render localized template content.
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public interface ITranslationService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    ITranslationServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    ITranslationService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns the translation strings stored for one domain and locale, for use in
    /// localized notification content.
    /// </summary>
    Task<string> Retrieve(
        TranslationRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(TranslationRetrieveParams, CancellationToken)"/>
    Task<string> Retrieve(
        string locale,
        TranslationRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Uploads the translation strings for one domain and locale. Courier uses them to
    /// render localized content for recipients in that locale.
    ///
    /// <para>This replaces the whole `.po` file for the locale: any string left out of
    /// the body is removed. To add or change one string, retrieve the current file
    /// first and send it back with your change.</para>
    /// </summary>
    Task Update(TranslationUpdateParams parameters, CancellationToken cancellationToken = default);

    /// <inheritdoc cref="Update(TranslationUpdateParams, CancellationToken)"/>
    Task Update(
        string locale,
        TranslationUpdateParams parameters,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="ITranslationService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface ITranslationServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    ITranslationServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns a raw HTTP response for <c>get /translations/{domain}/{locale}</c>, but is otherwise the
    /// same as <see cref="ITranslationService.Retrieve(TranslationRetrieveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<string>> Retrieve(
        TranslationRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(TranslationRetrieveParams, CancellationToken)"/>
    Task<HttpResponse<string>> Retrieve(
        string locale,
        TranslationRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>put /translations/{domain}/{locale}</c>, but is otherwise the
    /// same as <see cref="ITranslationService.Update(TranslationUpdateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse> Update(
        TranslationUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(TranslationUpdateParams, CancellationToken)"/>
    Task<HttpResponse> Update(
        string locale,
        TranslationUpdateParams parameters,
        CancellationToken cancellationToken = default
    );
}
