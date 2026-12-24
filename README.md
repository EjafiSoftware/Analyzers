# Analyzers

Ejafi.Analyzers enforces our C# standards at build time. It has six rules of its own and turns on a chosen set of existing ones, so a project adds one package.

```sh
dotnet add package Ejafi.Analyzers
```

It needs the .NET 10 SDK or later. Every rule is a warning, so set `TreatWarningsAsErrors` to make them fail the build.

## Our rules

### EJ1001

Await on its own line before using the result. A code fix moves the await into a local when that can't change the order in which the code runs.

```csharp
var name = (await GetOrderAsync()).Name;

var order = await GetOrderAsync();
var name = order.Name;
```

### EJ1002

Return a named record, not a tuple. The rule looks inside `Task`, `ValueTask`, and nullable tuples.

### EJ1003

Take at most three parameters. The cancellation token and an extension method's receiver don't count. Constructors, records, `extern` methods, and partial methods are exempt.

### EJ1004

Call the cancellation token `cancellationToken`. A code fix renames it. Lambdas, record members, and methods that take more than one token are exempt.

### EJ1005

Give an xUnit test name three parts, as in `Ship_RejectsOrder_WhenAlreadyShipped`.

### EJ1006

State the reason for a suppression, either in a comment on the `#pragma warning disable` line or in the attribute's `Justification`.

EJ1002, EJ1003, and EJ1004 skip overrides and interface implementations, because the contract sets their signature.

## Existing rules we turn on

| Standard | Rule |
| --- | --- |
| `I` prefix on interfaces, `_camelCase` private static readonly fields, `Async` suffix on async methods outside test projects | IDE1006 |
| Braces on every body | IDE0011 |
| No unused parameters | IDE0060 |
| A switch lists every enum member | IDE0072 |
| The namespace matches the project and folder | IDE0130 |
| A property rather than a `Get` method without arguments | CA1024 |
| No catch-all | CA1031 |
| The cancellation token comes last | CA1068 |
| Return the concrete type | CA1859 |
| No `using` alias | RCS1056 |
| One type per file | RCS1060 |
| `string.Empty`, never `""` | RCS1078 |
| An indexer rather than `First()` or `Last()` on a list | RCS1246 |
| `is null`, never `== null` | RCS1248 |
| No null-forgiving `!` | NX0001 |
| No `DateTime.Now` and similar, FluentAssertions, or AutoBogus | RS0030 |

The RCS rules come from Roslynator, NX0001 comes from Nullable.Extended.Analyzer, and RS0030 comes from BannedApiAnalyzers. The package turns off every other Roslynator rule, including in a project that already references Roslynator.

## Changing a rule

A project's `.editorconfig` overrides the package.

```ini
[*.cs]
dotnet_diagnostic.EJ1003.severity = none
```
