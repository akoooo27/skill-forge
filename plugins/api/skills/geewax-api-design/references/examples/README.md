# Compiled contract examples

Each file is a **contract only**: routes, verbs, request and response types, and comments that cite the book. Handlers are stubs (`throw new NotImplementedException("contract stub")`), because implementation is out of scope.

| # | File | Form | Shows |
|---|---|---|---|
| 01 | [01-minimal-api-books.cs](01-minimal-api-books.cs) | Minimal-API route group | Standard methods; `maxPageSize`/`pageToken`/`nextPageToken`; `filter` string; PATCH with a repeated `fieldMask` query; `:archive` custom method; optional `requestId` on create; id constraint that keeps GET from capturing `b1:archive` |
| 02 | [02-controller-reports.cs](02-controller-reports.cs) | Controllers | Long-running operation: `reports:generate` returns `Operation<Report, Metadata>`; top-level `/v1/operations` with get, `:wait`, `:cancel`; machine-readable error code; progress in metadata |
| 03 | [library.proto](library.proto) | gRPC + JSON transcoding | Resource-name ids `publishers/*/books/*`; list paging; `FieldMask` update; `:archive` with `body: "*"`; `request_id`; `reserved` field number and name |

Example 03 isn't named `03-library.proto` because protoc derives a C# class name from the file name, and a leading digit makes that name invalid.

## How they were checked

Built and run on 2026-12-17 in a scratch project outside the repo:
- .NET SDK 11.0.101, `net11.0`.
- `Nullable` and `TreatWarningsAsErrors` enabled.
- Grpc.AspNetCore 2.85.0 and Microsoft.AspNetCore.Grpc.JsonTranscoding 11.0.1.
- `<IncludeHttpRuleProtos>true</IncludeHttpRuleProtos>`.

The scratch `.csproj` linked these files in place:

```xml
<ItemGroup>
  <Compile Include="<path-to>/examples/*.cs" />
  <Protobuf Include="<path-to>/examples/*.proto" GrpcServices="Server" ProtoRoot="<path-to>/examples" />
</ItemGroup>
```

Every route was then called over HTTP. Results:
- Each route reached its stub: 500 from `NotImplementedException`, or 501 from the unimplemented gRPC base.
- `GET .../books/b1:archive` returned 404 and `POST .../books/b1/archive` returned 404 (the slash form isn't a route).
- `PUT .../books/b1` returned 405.

Examples 01 and 03 both use `/v1/publishers/...`, so they were hosted one at a time. Hosted together, the identical templates collide (`AmbiguousMatchException`). A real project uses one form per resource.

## Adapting an example

Keep the project's conventions (SKILL.md, non-negotiable 2):
- If the project pages with `page`/`pageSize`, use those names, and mention the book's token form as an option.
- If ids are `Guid`, keep `Guid`.
- If actions use the slash form, keep the slash form.
