using System;
using System.Threading;
using System.Threading.Tasks;
using TryCourier.Core;
using TryCourier.Models.Lists.Subscriptions;

namespace TryCourier.Services.Lists;

/// <summary>
/// Manage static groups of users that you subscribe explicitly, and send to them
/// by list id or list pattern.
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public interface ISubscriptionService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    ISubscriptionServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    ISubscriptionService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns the users subscribed to a list with paging, each with the preferences
    /// recorded for that subscription.
    /// </summary>
    Task<SubscriptionListResponse> List(
        SubscriptionListParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="List(SubscriptionListParams, CancellationToken)"/>
    Task<SubscriptionListResponse> List(
        string listID,
        SubscriptionListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Subscribes additional users to the list, without modifying existing
    /// subscriptions. A user who is already subscribed keeps their stored subscription
    /// preferences, and any preferences you send for them are merged into the stored
    /// ones: each notification you include is updated, and the others stay as they are.
    /// If the list does not exist, it will be automatically created. Returns 409 if the
    /// list is archived, or if a subscription keeps changing while it is being updated.
    /// </summary>
    Task Add(SubscriptionAddParams parameters, CancellationToken cancellationToken = default);

    /// <inheritdoc cref="Add(SubscriptionAddParams, CancellationToken)"/>
    Task Add(
        string listID,
        SubscriptionAddParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Subscribes the users to the list, overwriting existing subscriptions. If the
    /// list does not exist, it will be automatically created.
    /// </summary>
    Task Subscribe(
        SubscriptionSubscribeParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Subscribe(SubscriptionSubscribeParams, CancellationToken)"/>
    Task Subscribe(
        string listID,
        SubscriptionSubscribeParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Subscribes one user to a list, creating the list if it does not yet exist.
    /// Optional preferences apply to this subscription only.
    /// </summary>
    Task SubscribeUser(
        SubscriptionSubscribeUserParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="SubscribeUser(SubscriptionSubscribeUserParams, CancellationToken)"/>
    Task SubscribeUser(
        string userID,
        SubscriptionSubscribeUserParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Removes one user's subscription to a list, addressed by list id and user id. The
    /// user's profile and other subscriptions are separate resources.
    /// </summary>
    Task UnsubscribeUser(
        SubscriptionUnsubscribeUserParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="UnsubscribeUser(SubscriptionUnsubscribeUserParams, CancellationToken)"/>
    Task UnsubscribeUser(
        string userID,
        SubscriptionUnsubscribeUserParams parameters,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="ISubscriptionService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface ISubscriptionServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    ISubscriptionServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns a raw HTTP response for <c>get /lists/{list_id}/subscriptions</c>, but is otherwise the
    /// same as <see cref="ISubscriptionService.List(SubscriptionListParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<SubscriptionListResponse>> List(
        SubscriptionListParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="List(SubscriptionListParams, CancellationToken)"/>
    Task<HttpResponse<SubscriptionListResponse>> List(
        string listID,
        SubscriptionListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /lists/{list_id}/subscriptions</c>, but is otherwise the
    /// same as <see cref="ISubscriptionService.Add(SubscriptionAddParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse> Add(
        SubscriptionAddParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Add(SubscriptionAddParams, CancellationToken)"/>
    Task<HttpResponse> Add(
        string listID,
        SubscriptionAddParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>put /lists/{list_id}/subscriptions</c>, but is otherwise the
    /// same as <see cref="ISubscriptionService.Subscribe(SubscriptionSubscribeParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse> Subscribe(
        SubscriptionSubscribeParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Subscribe(SubscriptionSubscribeParams, CancellationToken)"/>
    Task<HttpResponse> Subscribe(
        string listID,
        SubscriptionSubscribeParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>put /lists/{list_id}/subscriptions/{user_id}</c>, but is otherwise the
    /// same as <see cref="ISubscriptionService.SubscribeUser(SubscriptionSubscribeUserParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse> SubscribeUser(
        SubscriptionSubscribeUserParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="SubscribeUser(SubscriptionSubscribeUserParams, CancellationToken)"/>
    Task<HttpResponse> SubscribeUser(
        string userID,
        SubscriptionSubscribeUserParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>delete /lists/{list_id}/subscriptions/{user_id}</c>, but is otherwise the
    /// same as <see cref="ISubscriptionService.UnsubscribeUser(SubscriptionUnsubscribeUserParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse> UnsubscribeUser(
        SubscriptionUnsubscribeUserParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="UnsubscribeUser(SubscriptionUnsubscribeUserParams, CancellationToken)"/>
    Task<HttpResponse> UnsubscribeUser(
        string userID,
        SubscriptionUnsubscribeUserParams parameters,
        CancellationToken cancellationToken = default
    );
}
