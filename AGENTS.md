# Working on Polymarket.Net

For library development, use this file. For code that consumes the library, read the [Polymarket.Net skill](.claude/skills/polymarket-net/SKILL.md). [llms.txt](llms.txt) indexes the remaining documentation.

## Repository layout

- [Client interfaces](Polymarket.Net/Interfaces/Clients/): public endpoint signatures and XML documentation.
- [Clients](Polymarket.Net/Clients/): REST, WebSocket, and Shared API implementations, grouped by API and transport.
- [Models](Polymarket.Net/Objects/Models/), [options](Polymarket.Net/Objects/Options/), and [enums](Polymarket.Net/Enums/): wire models and configuration.
- [Unit tests](Polymarket.Net.UnitTests/): request/response fixtures, subscription validation, and example compilation.
- [AI-friendly examples](Examples/ai-friendly/): complete consumer programs.

## Build and validation

Run commands from the repository root. Use the SDK configured in the [build workflow](.github/workflows/dotnet.yml); targets and dependencies are defined in the [library project](Polymarket.Net/Polymarket.Net.csproj).

```sh
dotnet restore Polymarket.Net.sln
dotnet build Polymarket.Net.sln --no-restore
dotnet test Polymarket.Net.UnitTests/Polymarket.Net.UnitTests.csproj --no-build --filter "FullyQualifiedName!~IntegrationTests"
```

Debug builds select a subset of frameworks. To check every supported target:

```sh
dotnet build Polymarket.Net/Polymarket.Net.csproj -p:BuildAllFrameworks=true
```

Run focused tests for the change. For edits to consumer examples:

```sh
dotnet test Polymarket.Net.UnitTests/Polymarket.Net.UnitTests.csproj --filter FullyQualifiedName~AiExampleCompileTests
```

That test compiles the examples; it does not execute their exchange operations or validate Markdown snippets. The normal test command above excludes integration fixtures. The native REST integration fixture has `Run = false`. Inspect any integration fixture before enabling it; its tests can contact Prediction and Perps services. Inspect integration fixtures before running the unfiltered CI test command; they can contact the exchange. Do not enable authenticated exchange calls as part of routine validation.

## Implementation conventions

REST and WebSocket clients expose `PredictionApi`, `PerpsApi`. Route REST methods to the matching topic (`Account`, `ExchangeData`, `Trading`) where available. Check the socket interface for the supported topics (`Account`, `ExchangeData`, `Trading`). Keep prediction market, condition and outcome token identifiers distinct from perpetual symbols.

- Use CRLF line endings.
- Use `IEnumerable<T>` for collection inputs and arrays (`T[]`) for collection outputs and model properties. Preserve existing public signatures.
- Use the matching client interface and a neighboring endpoint implementation as the starting point. Preserve endpoint metadata, serialization, signing, rate limits, and cancellation behavior.
- Update public interfaces and XML documentation together with implementations. Add meaningful request/response or subscription coverage when behavior changes.
- Preserve serialization compatibility and source-generated JSON metadata when changing models.
- Keep changes compatible with every target in the library project. Gate framework-specific APIs where required.
- Use `SharedApi` for new shared capabilities. Verify capability support, trading modes and parameter rules against each native implementation.
- Register new wire types in [PolymarketSourceGenerationContext](Polymarket.Net/Converters/PolymarketSourceGenerationContext.cs).
- Extend [RestRequestTests](Polymarket.Net.UnitTests/RestRequestTests.cs) and the matching [endpoint fixtures](Polymarket.Net.UnitTests/Endpoints/) when REST behavior changes.
- Extend [SocketSubscriptionTests](Polymarket.Net.UnitTests/SocketSubscriptionTests.cs) and the matching [subscription fixtures](Polymarket.Net.UnitTests/Subscriptions/) for stream changes.

## Naming

Use these terms for new public C# names when they describe the same concept. Preserve Polymarket's exact field names and values in JSON mappings, requests, and XML documentation.

| Polymarket term | Library term |
| --- | --- |
| Perpetual instrument | Symbol |
| Currency | Asset |
| Amount or Size (when Size denotes a quantity) | Quantity |
| Chain | Network |
| Execution or Fill | Trade |
| Commission | Fee |

## Enums

- Use an enum for a bounded set of strings or integers that represent categories or states.
- Use `string` for open-ended network names in parameters and models. Preserve the exact spelling and casing because supported networks change frequently.
- Annotate the enum with `[JsonConverter(typeof(EnumConverter<ENUMTYPE>))]`, replacing `ENUMTYPE` with the enum's name.
- Map each member with `[Map("STRINGORINTVALUE")]`. Quote integer codes too, for example `[Map("1")]`.
- Write each member's XML summary as `["<c>JSONVALUE</c>"] VALUEDESCRIPTION`. Use the exact mapped value, including casing.

## Models

- Use `int` or `long` for whole numbers. Choose the type that covers the field's maximum range.
- Use `DateTime` for timestamps, including those encoded as integers.
- Use `decimal` for any numeric field that can have a fractional part, even when the API sends it as a JSON string.
- Use nullable annotations (`?`) for response properties that may be null, omitted, or empty. A count can usually be non-nullable because zero is a valid count. Use `decimal?` for `LastTradePrice` when no trade price is available, since zero would represent an actual price.
- Use `ArrayConverter<T>` when a JSON array represents a single C# object. Map each position with `[ArrayProperty(index)]`, as in [PolymarketKline.cs](Polymarket.Net/Objects/Models/PolymarketKline.cs).
- Write each property's XML summary as `["<c>JSONVALUE</c>"] VALUEDESCRIPTION`, using the JSON field name for `JSONVALUE`.

## Endpoints

Keep API-wide serialization defaults in [PolymarketPlatform](Polymarket.Net/PolymarketPlatform.cs). Build parameters with `new Parameters(PolymarketPlatform._parameterSerializationSettings)`. The defaults use decimals encoded as strings, Unix milliseconds as strings and insertion order. Use `PolymarketPlatform._gammaParameterSerializationSettings` for Gamma requests with RFC 3339 timestamps and `PolymarketPlatform._perpsParameterSerializationSettings` for perpetual requests requiring numeric Unix milliseconds.

Pass typed values directly to `parameters.Add`. Override serialization when adding a field only if its wire format differs from the applicable defaults.

Make optional API parameters nullable and default them to `null`. End every endpoint signature with `CancellationToken ct = default` and forward `ct` to the underlying call.

Keep parameters in this order, skipping groups that do not apply.

1. Product type
2. Symbol or prediction market identifier
3. ID filters
4. Other value filters
5. Timestamp filters
6. Limit, offset, and other pagination filters
7. Cancellation token

Use `/// <inheritdoc />` on the concrete method. Document the REST interface method with the following template. Include one `<param>` per parameter in signature order, using the C# parameter name in `name` and the exact API field name in `<c>`.

```csharp
/// <summary>
/// ENDPOINT DESCRIPTION
/// <para>
/// Docs:<br />
/// <a href="ENDPOINTDOCUMENTATIONURL" /><br />
/// Endpoint:<br />
/// ENDPOINTMETHOD ENDPOINTPATH<br />
/// </para>
/// </summary>
/// <param name="type">["<c>JSONFIELDNAME</c>"] PARAMETERDESCRIPTION</param>
/// <param name="ct">Cancellation token</param>
```

For WebSocket requests and subscriptions, document the native operation or stream pattern in the endpoint block. Document callback parameters, cancellation and the returned subscription for streams.

## AI documentation ownership

- [SKILL.md](.claude/skills/polymarket-net/SKILL.md) owns consumer conventions and routes to detailed skill references.
- [API surfaces](.claude/skills/polymarket-net/references/api-surfaces.md) owns endpoint routing; [usage](.claude/skills/polymarket-net/references/usage.md) owns snippets.
- Link to those files instead of repeating API guides here or in tool-specific instructions.
- Keep skill links relative. References outside the skill are checkout-only; packaged guidance must remain usable without repository sources.
- The project packs [.claude/skills](.claude/skills/) into `skills/` in NuGet. After changing its layout, inspect package entries and verify referenced resources are included.
