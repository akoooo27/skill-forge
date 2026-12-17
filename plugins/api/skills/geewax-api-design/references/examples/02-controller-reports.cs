// Example 02: a long-running operation contract in a controller-based API.
// Generating a report takes minutes, so the start call returns an Operation
// (ch10). The operations collection is top-level, not nested (ch10, p. 160).
// Contract only: actions are stubs. Compiled on .NET SDK 11.0.101 (see README.md).
//
// Book rules shown (printed pages):
//   Operation { id, done, result | error, metadata, expireTime } ..... ch10, pp. 159, 171
//   GetOperation fails only when the operation itself can't be read ... ch10, p. 164
//   machine-readable error code ...................................... ch10, p. 165
//   progress in metadata, in real terms .............................. ch10, p. 165
//   :wait as its own method (GET), :cancel (POST) .................... ch10, pp. 163, 167
//   custom method on a collection, colon form ........................ ch9, p. 148

using Microsoft.AspNetCore.Mvc;

namespace GeewaxExamples.Controllers;

public sealed record OperationError(
    string Code,                 // e.g. "REPORT_SOURCE_UNAVAILABLE": for machines
    string Message,              // for humans; clients must not parse it
    IReadOnlyDictionary<string, string>? Details);

public sealed record GenerateReportMetadata(
    int RowsProcessed,           // progress in real terms, not a percentage (p. 165)
    int? RowsEstimated,
    DateTimeOffset StartTime);

public sealed record Report(string Id, string Title, Uri DownloadUri);

public sealed record Operation<TResult, TMetadata>(
    string Id,                   // "operations/{operationId}"
    bool Done,                   // "done", not "complete": done does not mean success (p. 159)
    TResult? Result,             // set when Done and successful
    OperationError? Error,       // set when Done and failed
    TMetadata? Metadata,
    DateTimeOffset? ExpireTime); // same retention for every operation type (p. 171)

public sealed record GenerateReportRequest(
    string Title,
    DateOnly From,
    DateOnly To,
    string? RequestId);          // starting the job is not idempotent (ch26)

[ApiController]
[Route("v1/workspaces/{workspaceId}/reports")]
public sealed class ReportsController : ControllerBase
{
    // POST /v1/workspaces/{workspaceId}/reports:generate
    // Collection-level custom method: full literal route with "~/" (stacks/dotnet.md section 2).
    [HttpPost("~/v1/workspaces/{workspaceId}/reports:generate")]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    public ActionResult<Operation<Report, GenerateReportMetadata>> Generate(
        string workspaceId, GenerateReportRequest request) =>
        throw new NotImplementedException("contract stub");

    // Optional hardening (see 01-minimal-api-books.cs); attribute routes need doubled brackets.
    [HttpGet("{reportId:regex(^[[A-Za-z0-9-]]+$)}")]
    public ActionResult<Report> Get(string workspaceId, string reportId) =>
        throw new NotImplementedException("contract stub");
}

[ApiController]
[Route("v1/operations")]
public sealed class OperationsController : ControllerBase
{
    [HttpGet("{operationId:regex(^[[A-Za-z0-9-]]+$)}")]
    public ActionResult<Operation<Report, GenerateReportMetadata>> GetOperation(string operationId) =>
        throw new NotImplementedException("contract stub"); // a failed job is 200 with Error set, not a 500 (p. 164)

    [HttpGet("{operationId}:wait")]
    public ActionResult<Operation<Report, GenerateReportMetadata>> WaitOperation(string operationId) =>
        throw new NotImplementedException("contract stub");

    [HttpPost("{operationId}:cancel")]
    public ActionResult<Operation<Report, GenerateReportMetadata>> CancelOperation(string operationId) =>
        throw new NotImplementedException("contract stub"); // returns after cancellation completes (p. 167)
}
