// Example 01: a book-style contract for one resource, as a minimal-API route group.
// Contract only: handlers are stubs. Compiled on .NET SDK 11.0.101 with
// TreatWarningsAsErrors and nullable enabled (see README.md).
//
// Book rules shown (printed pages):
//   standard methods, delete returns empty and 404 when missing ... ch7, pp. 108-116
//   list paging maxPageSize/pageToken/nextPageToken .............. ch21, pp. 287-290
//   filter as a string ............................................ ch22, p. 304
//   PATCH + repeated fieldMask query parameter .................... ch8, pp. 128-129, 135
//   custom method with a colon, POST .............................. ch9, pp. 146-147
//   optional client-chosen requestId on a non-idempotent create ... ch26, pp. 373-375

using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace GeewaxExamples.MinimalApi;

public sealed record Book(
    string Id,            // "publishers/{publisherId}/books/{bookId}" (ch6, p. 94)
    string Title,
    string? Subtitle,
    int PageCount,
    bool Archived);       // output only; changed by :archive, not by update (ch7, p. 114)

public sealed record ListBooksRequest(
    string PublisherId,
    int? MaxPageSize,     // a maximum, not an exact size (ch21, p. 289)
    string? PageToken,    // opaque (ch21, p. 291)
    string? Filter);      // e.g. "pageCount > 300" (ch22, p. 304)

public sealed record ListBooksResponse(
    IReadOnlyList<Book> Results,
    string NextPageToken); // empty string = no more pages (ch21, p. 290)

public sealed record CreateBookRequest(
    string Title,
    string? Subtitle,
    int PageCount,
    string? RequestId);   // optional; same id + same body returns the first response (ch26)

// Body of PATCH. Field presence plus the fieldMask query parameter say what changes (ch8).
public sealed record BookPatch(string? Title, string? Subtitle, int? PageCount);

public static class BookEndpoints
{
    public static RouteGroupBuilder MapBookEndpoints(this IEndpointRouteBuilder app)
    {
        // Collection-level custom methods need the full literal path, not a group prefix
        // (see stacks/dotnet.md section 2). None are needed here.
        var books = app.MapGroup("/v1/publishers/{publisherId}/books");

        books.MapGet("/", ListBooks).WithName("ListBooks");
        books.MapPost("/", CreateBook).WithName("CreateBook");
        // Optional hardening on new routes: the regex keeps GET .../b1:archive (archive is POST-only) from
        // reaching GetBook with id "b1:archive". Same-verb colon routes win without it, so never add it to
        // shipped routes just because a custom method is added.
        books.MapGet("/{bookId:regex(^[A-Za-z0-9-]+$)}", GetBook).WithName("GetBook");
        books.MapPatch("/{bookId:regex(^[A-Za-z0-9-]+$)}", UpdateBook).WithName("UpdateBook");
        books.MapDelete("/{bookId:regex(^[A-Za-z0-9-]+$)}", DeleteBook).WithName("DeleteBook");
        books.MapPost("/{bookId}:archive", ArchiveBook).WithName("ArchiveBook");
        return books;
    }

    static Results<Ok<ListBooksResponse>, ValidationProblem> ListBooks(
        [AsParameters] ListBooksRequest request) =>
        throw new NotImplementedException("contract stub"); // reject negative MaxPageSize (ch21, p. 289)

    static Results<Created<Book>, ValidationProblem, Conflict> CreateBook(
        string publisherId, CreateBookRequest request) =>
        throw new NotImplementedException("contract stub"); // 409 when requestId is reused with a different body (ch26, p. 379)

    static Results<Ok<Book>, NotFound> GetBook(string publisherId, string bookId) =>
        throw new NotImplementedException("contract stub");

    static Results<Ok<Book>, NotFound, ValidationProblem> UpdateBook(
        string publisherId, string bookId, BookPatch patch,
        [FromQuery] string[]? fieldMask) => // ?fieldMask=title&fieldMask=subtitle (ch8, p. 129)
        throw new NotImplementedException("contract stub"); // unknown mask paths are not errors (ch8, p. 137)

    static Results<NoContent, NotFound> DeleteBook(string publisherId, string bookId) =>
        throw new NotImplementedException("contract stub"); // 404 if already gone: delete is not idempotent (ch7, p. 116)

    static Results<Ok<Book>, NotFound> ArchiveBook(string publisherId, string bookId) =>
        throw new NotImplementedException("contract stub");
}
