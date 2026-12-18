# Structure Guidelines

This document defines guidelines for organizing code in the Valkey GLIDE C# client.
The goal is to organize code elements consistently so that the codebase is as easy
as possible for developers to read and understand.

## Lists

Order lists and other sequences of items to maximize readability.

Within a list:

1. Group related items together and separate groups with a blank line.
2. Order items using a logical order when one exists. For example:
   - Reference: match the order of a related definition (e.g. glide-core or StackExchange.Redis).
   - Lifecycle: order items in the sequence they occur (e.g. create, use, dispose).
   - Magnitude: order items by numeric value, size, or severity.
   - Dependency: place items before the items that depend on them.
3. If there is no other logical order, consider ordering items alphabetically (e.g. a set of command names).

> [!WARNING]
> Do not reorder items when it would change behavior or cause a breaking change. For example,
> reordering enum members without explicit values changes their values, and reordering overlapping
> switch arms changes which arm matches.

## Members

Order the members of a type consistently to make it easier for developers to find what they're looking for.

Members should be ordered first by kind, next by access level, and finally by modifier.
This is enforced automatically by [StyleCop.Analyzers](https://github.com/DotNetAnalyzers/StyleCopAnalyzers) rules.
Within these groups, order methods following the [Lists](#lists) guidelines.

<!-- TODO #246: Remove this note once RetryStrategy is separated from its FFI struct. -->
> [!NOTE]
> `RetryStrategy` currently suppresses [SA1202](https://github.com/DotNetAnalyzers/StyleCopAnalyzers/blob/master/documentation/SA1202.md)
> because its fields must match the field order of the glide-core FFI struct, which requires an internal
> field between public fields. Do not reorder these fields. This will be resolved by separating the public
> API type from its FFI struct ([#246](https://github.com/valkey-io/valkey-glide-csharp/issues/246)).

## Regions

Use region directives (`#region`) to make types easier to read and maintain by breaking them into manageable sections.

Guidelines for using regions:

- Regions are an organizational aid, not a requirement.
  They should only be used when they make the type easier to read and/or maintain.
- Name each region after what its members have in common (e.g. `Public Methods` or `Subscriber Commands`).
- Leave a blank line after `#region` ([RCS0002](https://josefpihrt.github.io/docs/roslynator/analyzers/RCS0002/))
  and before `#endregion` ([RCS0005](https://josefpihrt.github.io/docs/roslynator/analyzers/RCS0005/)).

Some common patterns:

- **Instance types**: regions correspond to the kind and access level groups in [Members](#members).
  For example, `Private Constants` and `Public Properties` in [`CircuitBreakerConfig`](../sources/Valkey.Glide/CircuitBreakerConfig.cs).
- **Static types**: regions group related methods with a similar purpose.
  For example, `Command Builders`, `Argument Builders`, `Response Converters` and `Converter Helpers` in [`Request.FtCommands`](../sources/Valkey.Glide/Internals/Request.FtCommands.cs).
- **Tests**: regions separate the test methods from the code that supports them.
  For example, `Constants`, `Test Data`, `Tests` and `Helpers` in [`DnsTests`](../tests/Valkey.Glide.IntegrationTests/DnsTests.cs).

## Server Modules

Each [server module](https://valkey.io/topics/modules-intro/) is implemented as a static class
named after its command prefix in `ServerModules/`, so that calls mirror the Valkey command syntax.
Use partials to split the class into one file per command or group of related commands.

For example, for Valkey Search (`FT`) commands:

```text
ServerModules/
├── Ft.cs                   // Shared constants and types, FT.DROPINDEX and FT._LIST
├── Ft.Aggregate.cs         // FT.AGGREGATE commands and types
├── Ft.Create.cs            // FT.CREATE commands and types
└── ...
```
