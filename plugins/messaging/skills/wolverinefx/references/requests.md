# Keep request decisions in the request

## MVC, Razor Pages and identity

For a proposed change to sign-in, settle [package compatibility](packages.md#compatibility-traps) and the request boundary first. If either rules it out, keep the current pipeline and leave transport design for a separate task. Give a concrete check for the flow you keep. For example, post an untrusted return URL and verify rejection or a safe local fallback.

Wolverine can sit behind the existing surface. No endpoint conversion is needed. Bind and validate the model in the framework already responsible. Preserve antiforgery, authentication, authorization, challenge, lockout and return URL checks. Derive the actor and tenant from trusted server context. Do not accept posted identity or permissions without a resource check.

For existing identity integrations, keep request-dependent services in the PageModel if only a pure decision needs dispatch. When a handler really needs a third-party service, inspect how it is registered. Opaque factories can fail on first execution with `InvalidServiceLocationException`. Check [targeted DI resolution](dispatch.md) and prove that the authenticated request, scope and cancellation still reach the service. Exercise the actual POST. Check exception paths too, including generated record string representations that can expose IDs.

For a PageModel, inject the scoped bus through the existing DI convention. An illustrative POST body after binding and authorization might be

```csharp
if (!ModelState.IsValid) return Page();
var outcome = await bus.InvokeAsync<SaveResult>(
    new SavePreference(authorizedUserId, Input.Language),
    HttpContext.RequestAborted);
if (!outcome.Saved)
{
    ModelState.AddModelError(string.Empty, "Preference could not be saved.");
    return Page();
}
return RedirectToPage("./Index");
```

Use the application's error and redirect contracts. Repopulate display data before redisplay where necessary. Keep cookies, consent, redirect validation, protocol state and response writing under their original owners. Preserve the distinction between validated client return contexts and ordinary local redirects. Do not queue login, credentials, reset tokens, raw URLs or `HttpContext`. A later notification needs the minimum non-sensitive identifiers, its own scope and a verified commit boundary. Do not make account creation depend on email delivery if the current contract preserves the account on failure.

Test anonymous and unauthorized access, wrong tenant, missing token, invalid form, rejected return target, cancellation, valid POST and refresh. Assert rendered errors, redirect destination, cookie or grant effects and absence of sensitive logs. When Razor Pages are only planned, keep the service small and state how a future PageModel would call it.

## Wolverine HTTP on 7.4.3

Use `WolverineFx.Http` and `using Wolverine.Http;` with the host registration. Add `builder.Services.AddWolverineHttp();` before build and `app.MapWolverineEndpoints();` before running. Preserve authentication and authorization middleware. Inspect the endpoint metadata and route table for collisions and policy coverage. A minimal endpoint is

```csharp
public record Quantity(int Value);
public static class StockEndpoint
{
    [WolverineGet("/stock/{count}")]
    public static Quantity Get(int count) => new(count);
}
```

Check binding source, nullability and media type. An `int` return sets the **status code**, a string normally writes text, a DTO normally writes JSON, and `IResult` controls its own response. For tuples check which element is the response and what else cascades. A named response changes a scalar wire shape. If the contract requires a numeric JSON body, return an explicit JSON result and verify the body. Test status, headers, serialization, invalid input and problem details. Check route-specific rules before shared [failure policies](failures.md).

For forms, antiforgery, generated clients, validation-only requests, patching, streaming, file uploads, caching or API versioning, consult the matching [HTTP page](https://wolverinefx.net/guide/http/) and test the actual content type, limits, authorization and interrupted connections. Keep response caching tenant-safe.

## gRPC

Distinguish exposing RPC handlers with [Wolverine gRPC](https://wolverinefx.net/guide/grpc/) from using [gRPC transport](https://wolverinefx.net/guide/messaging/transports/grpc). Match service contracts, status mapping, deadlines, cancellation, metadata and streaming direction. Test both sides. Do not infer durable inbox or outbox support for a gRPC transport endpoint from a global policy.

[Evidence](sources.md#request-surfaces)
