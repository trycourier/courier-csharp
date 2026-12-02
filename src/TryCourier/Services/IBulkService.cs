using System;
using System.Threading;
using System.Threading.Tasks;
using TryCourier.Core;
using TryCourier.Models.Bulk;

namespace TryCourier.Services;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface IBulkService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IBulkServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IBulkService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Ingest user data into a Bulk Job.
    ///
    /// <para>**Important**: For email-based bulk jobs, each user must include
    /// `profile.email`  for provider routing to work correctly. The `to.email` field is not
    /// sufficient  for email provider routing. </para>
    /// </summary>
    Task AddUsers(BulkAddUsersParams parameters, CancellationToken cancellationToken = default);

    /// <inheritdoc cref="AddUsers(BulkAddUsersParams, CancellationToken)"/>
    Task AddUsers(
        string jobID,
        BulkAddUsersParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Creates a bulk job that sends one message to many users. `{"message": {"event":
    /// "..."}}` sends the template an event maps to, to each user's `recipient`. To
    /// send a send-style message to each user's `to` instead, add `message.message`
    /// with a `template` or `content`: the job then ignores `message.event`, which is
    /// still required. Add users with `POST /bulk/{job_id}`, then start the job with
    /// `POST /bulk/{job_id}/run`.
    /// </summary>
    Task<BulkCreateJobResponse> CreateJob(
        BulkCreateJobParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns the users ingested into a bulk job with paging, each carrying the status
    /// Courier recorded for it and the id of the message it produced.
    /// </summary>
    Task<BulkListUsersResponse> ListUsers(
        BulkListUsersParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="ListUsers(BulkListUsersParams, CancellationToken)"/>
    Task<BulkListUsersResponse> ListUsers(
        string jobID,
        BulkListUsersParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a bulk job's message definition, its status — CREATED, PROCESSING,
    /// COMPLETED, or ERROR — and running counts of users received, messages enqueued,
    /// and failures. Poll it to follow a job through to completion.
    /// </summary>
    Task<BulkRetrieveJobResponse> RetrieveJob(
        BulkRetrieveJobParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="RetrieveJob(BulkRetrieveJobParams, CancellationToken)"/>
    Task<BulkRetrieveJobResponse> RetrieveJob(
        string jobID,
        BulkRetrieveJobParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Starts processing a bulk job, sending to every user ingested into it. Returns
    /// 202 Accepted at once. The job runs asynchronously, so poll the job to watch its
    /// status and counts.
    /// </summary>
    Task RunJob(BulkRunJobParams parameters, CancellationToken cancellationToken = default);

    /// <inheritdoc cref="RunJob(BulkRunJobParams, CancellationToken)"/>
    Task RunJob(
        string jobID,
        BulkRunJobParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IBulkService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IBulkServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IBulkServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns a raw HTTP response for <c>post /bulk/{job_id}</c>, but is otherwise the
    /// same as <see cref="IBulkService.AddUsers(BulkAddUsersParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse> AddUsers(
        BulkAddUsersParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="AddUsers(BulkAddUsersParams, CancellationToken)"/>
    Task<HttpResponse> AddUsers(
        string jobID,
        BulkAddUsersParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /bulk</c>, but is otherwise the
    /// same as <see cref="IBulkService.CreateJob(BulkCreateJobParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BulkCreateJobResponse>> CreateJob(
        BulkCreateJobParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /bulk/{job_id}/users</c>, but is otherwise the
    /// same as <see cref="IBulkService.ListUsers(BulkListUsersParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BulkListUsersResponse>> ListUsers(
        BulkListUsersParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="ListUsers(BulkListUsersParams, CancellationToken)"/>
    Task<HttpResponse<BulkListUsersResponse>> ListUsers(
        string jobID,
        BulkListUsersParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /bulk/{job_id}</c>, but is otherwise the
    /// same as <see cref="IBulkService.RetrieveJob(BulkRetrieveJobParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BulkRetrieveJobResponse>> RetrieveJob(
        BulkRetrieveJobParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="RetrieveJob(BulkRetrieveJobParams, CancellationToken)"/>
    Task<HttpResponse<BulkRetrieveJobResponse>> RetrieveJob(
        string jobID,
        BulkRetrieveJobParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /bulk/{job_id}/run</c>, but is otherwise the
    /// same as <see cref="IBulkService.RunJob(BulkRunJobParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse> RunJob(
        BulkRunJobParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="RunJob(BulkRunJobParams, CancellationToken)"/>
    Task<HttpResponse> RunJob(
        string jobID,
        BulkRunJobParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
