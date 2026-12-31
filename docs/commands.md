# Command Methods

A [command method](glossary.md#command-method) is a public method that sends a command to the server, or adds
it to a batch.

This document gives guidelines for developers who add or change command methods. See
[Architecture](architecture.md) for how a command method flows to the server and back, and
[Documentation](documentation.md#command-methods) for how to document command methods.

Some existing command methods do not follow these guidelines (see [Known Exceptions](#known-exceptions)).
Follow these guidelines in new command methods. Do not copy the exceptions.

To add a command method, follow the steps in [Adding a New Command Method](#adding-a-new-command-method).

## Signatures

### Variants Instead of Optional Parameters

Declare one command method for each set of parameters (a variant), rather than one command method with optional parameters.
Each variant contains only the parameters that it uses.

- Do not give parameters default values. Optional parameters make it difficult to add parameters later
  without making calls ambiguous, and they hide which command arguments the client sends.
- Declare the variant with the fewest parameters first.
- Each variant adds parameters to the end of a shorter variant. For example:

  ```csharp
  Task<StreamEntry[]> StreamRangeAsync(ValkeyKey key);
  Task<StreamEntry[]> StreamRangeAsync(ValkeyKey key, StreamRangeOptions options);
  ```

- If a command needs an argument, the parameter for that argument is in every variant. For
  example, `StreamTrimAsync(ValkeyKey key, StreamTrimOptions options)` has no variant without options.
- If an optional command argument changes the return type, declare a command method with a different name, not a variant. For
  example, `SetIsMemberIfExistsAsync` returns `bool?`, and `SortedSetRangeWithScoresAsync` returns
  scores.

Exceptions:

- `CancellationToken cancellationToken = default` is the last parameter, by .NET convention.
- StackExchange.Redis compatibility command methods keep the default values of StackExchange.Redis (see
  [StackExchange.Redis Compatibility](#stackexchangeredis-compatibility)).

[`IBaseClient.StreamCommands.cs`](../sources/Valkey.Glide/Client/IBaseClient.StreamCommands.cs) is a
good reference for variants.

### Options

Use an [option](options.md) to contain the variability of a command method.

- Use a parameter for each required (positional) command argument, such as a key or a value.
- Use an option for optional command arguments, such as conditions, expiry or limits.
- An option parameter is not nullable. To let callers omit the option, declare a variant without it.
- Put the option after the other parameters. If a command method takes more than one option, put the main option
  first. For example, `Ft.AggregateAsync(..., AggregateOptions options, CursorOptions cursorOptions)`.
- If callers often use only one part of an option, you can add a shortcut variant that takes that part.
  The shortcut creates the full option and calls the full variant. For example:

  ```csharp
  Task<bool> SetAsync(ValkeyKey key, ValkeyValue value, SetCondition condition);   // new SetOptions { Condition = condition }
  Task<bool> SetAsync(ValkeyKey key, ValkeyValue value, SetOptions options);
  ```

### Single and Multiple Values

When a command accepts one or more keys, fields or values, declare a variant for one value and a
variant for many values.

- Use `T` for one value and `IEnumerable<T>` for many values. Do not use arrays or `params`.
- Use a singular parameter name for one value and a plural name for many values (`key` and `keys`,
  `hashField` and `hashFields`).
- Declare the variant for one value first.
- Use `IEnumerable<KeyValuePair<K, V>>` for pairs, and `IDictionary<K, V>` for maps such as members with
  scores.
- The return type can be different for each variant. For example, `DeleteAsync(ValkeyKey key)` returns
  `Task<bool>` and `DeleteAsync(IEnumerable<ValkeyKey> keys)` returns the key count as
  `Task<long>`.

### Cluster Routing

- Declare a separate variant with a `Route route` parameter. Do not use `Route? route = null`.
- `Route` is the last parameter, after any option.
- A variant with `Route` returns `ClusterValue<T>` if the reply can differ between nodes, and `Task` if the
  command replies `OK`.

## Naming

- Command methods for clients and server modules end in `Async`. Command methods for batches do not end in `Async`.
- For data type [command groups](glossary.md#command-group), use the group name as a prefix (`Hash`, `List`,
  `Set`, `SortedSet`, `Stream`, `Geo`). For example, `HashGetDeleteAsync`. String and generic command methods
  have no prefix (e.g. `GetAsync` and `DeleteAsync`).
- Use complete words, not command abbreviations. For example, `BackgroundSaveAsync` for `BGSAVE`.
- Server module command methods use the name of the command, without the module prefix. For example,
  `Ft.SearchAsync` for `FT.SEARCH`, and `GlideJson.ArrAppendAsync` for `JSON.ARRAPPEND`.
- Name the parameters as the [Valkey command reference](https://valkey.io/commands/) names the
  arguments, where possible.

## Return Types

- If the command replies `OK` and cannot fail a condition, return `Task`.
- If a condition can stop the command, return `Task<bool>`. For example,
  `SetAsync(ValkeyKey key, ValkeyValue value, SetCondition condition)`.
- Use a nullable type when the reply can be empty. For example, `Task<ValkeyKey?>` for `RandomKeyAsync`.
- Use a public result type for structured replies, rather than an `object[]` or a map. For example,
  `HashExpireResult` and `Ft.SearchResult`.
- Use arrays (`T[]`) for lists of values.

## StackExchange.Redis Compatibility

StackExchange.Redis compatibility command methods are on `IDatabaseAsync`, `IServer` and the related interfaces in
[`Abstract/`](../sources/Valkey.Glide/Abstract/). Their signatures must match
[StackExchange.Redis](https://github.com/StackExchange/StackExchange.Redis) v2.8.58. The API compatibility
workflow compares the public API with StackExchange.Redis for each pull request.

- Keep the names, parameter order, default values and return types of StackExchange.Redis.
- Replace `Redis*` types with the equivalent `Valkey*` types. For example, use `ValkeyKey` for `RedisKey`.
- Use `IEnumerable<T>` for collections, where StackExchange.Redis uses arrays.
- Put command methods that only StackExchange.Redis has in the `IDatabaseAsync.{Group}Commands.cs` partial.
  Put command methods that have the same signature in both APIs in the shared `I{Group}BaseCommands` interface.
  Put Valkey GLIDE command methods in `IBaseClient`.
- Implement a compatibility command method by calling the Valkey GLIDE command method and converting the result. Do not
  call a command builder directly. For example, `HashGetAllAsync` calls `HashGetAsync(key)` and converts
  the dictionary to `HashEntry[]`.
- Each compatibility command method sends exactly one command. Batches inherit the compatibility command methods,
  so convert the result only after the command completes.
- Put conversions from StackExchange.Redis types to options next to the StackExchange.Redis type, as
  extension members. For example, `ExpireWhen.ToExpireCondition()`. Do not write a second conversion.
- If Valkey GLIDE does not support a value or feature, throw `NotImplementedException`.
- Document each difference from StackExchange.Redis in a `<remarks>` tag, and in
  [StackExchange.Redis Compatibility](stack-exchange.md).

### Command Flags

Valkey GLIDE does not support command flags.

- `CommandFlags flags` is the last parameter of every compatibility command method that has it in
  StackExchange.Redis.
- Use `CommandFlags flags = CommandFlags.None` by default. If a shared interface already declares the
  command method without `flags`, `flags` has no default value, so that calls without flags are not ambiguous.
  For example:

  ```csharp
  Task<ValkeyValue> HashGetAsync(ValkeyKey key, ValkeyValue hashField);                       // IHashBaseCommands
  Task<ValkeyValue> HashGetAsync(ValkeyKey key, ValkeyValue hashField, CommandFlags flags);   // IDatabaseAsync
  ```

- Call `GuardClauses.ThrowIfCommandFlags(flags)` first in the implementation. It throws
  `NotImplementedException` for any value other than `CommandFlags.None`.
- Document `flags` and the exception as [Documentation](documentation.md#stackexchangeredis-compatibility)
  describes.
- Add a test for each command method to
  [`CommandFlagsTests.cs`](../tests/Valkey.Glide.IntegrationTests/StackExchange/CommandFlagsTests.cs).

## Batches

Each client command method has a batch command method with the same parameters and variants.

- Declare the batch command method in the internal `IBatch{Group}Commands` interface. Its name is the name of the
  client command method without `Async`, and it returns `IBatch`.
- Implement the command method in `BaseBatch<T>` as a public method that returns `T`, so that callers can chain
  command methods. Implement the interface method explicitly.
- Use the same options as the client command method.

## Known Exceptions

These existing command methods do not follow the guidelines. Fix them only in a pull request for that purpose.

- Optional parameters, instead of variants, in older command groups: sorted set (`Aggregate`, `Order`,
  `timeout`), geospatial, bitmap, `ExpireAsync`, `HashExpireAsync`, `CopyAsync`, `IncrementAsync`,
  `DecrementAsync`, `SetInterCardAsync` and `SortReadOnlyAsync`.
- Nullable options with default values: `RestoreAsync`, `ScanAsync`, `SetScanAsync` and `SortedSetScanAsync`.
- `GlideJson.ArrPopAsync(..., long index = -1)` has an optional parameter.
- `ConfigGetAsync(ValkeyValue pattern = default)` has an optional parameter.
- `SortAsync(ValkeyKey key, SortOptions? options)` has a nullable option, to prevent ambiguity with the
  shared `SortAsync`.
- The blocking list pop command methods declare the variant for many keys first.
- Some `BaseBatch` command methods end in `Async` (see issue #538).
- Some command methods return `ISet<T>`, `ICollection<T>` or `IDictionary<K, V>`, rather than arrays.
- Cluster command methods without `Route` return either `Dictionary<string, T>` or `ClusterValue<T>`.
- Some `Route` variants return a single value rather than `ClusterValue<T>`, e.g. `PingAsync`,
  `DatabaseSizeAsync`, `LatencyResetAsync` and `WaitAofAsync`.
- `Database.HashCommands.cs` has a private `ToExpireCondition(ExpireWhen)` that duplicates
  `ExpireWhen.ToExpireCondition()`.

## Adding a New Command Method

To add or change a command method:

1. Declare the command method on the interface that [API – Command Interfaces](api.md#command-interfaces)
   specifies, following the [Signatures](#signatures), [Naming](#naming) and [Return Types](#return-types)
   guidelines.
1. Add or reuse [options](options.md) for the optional command arguments.
1. Add a command builder in `Internals/Request.{Group}Commands.cs`, following the command method flow in
   [Architecture](architecture.md). Reuse the existing argument builders and response converters in the
   `Request` partials, and the existing enum extensions, rather than adding new ones.
1. Implement the command method in `Client/BaseClient.{Group}Commands.cs`. For cluster clients, add a `Route`
   variant if needed (see [Cluster Routing](#cluster-routing)).
1. Add the batch command method (see [Batches](#batches)).
1. If StackExchange.Redis has the command method, add the compatibility command method, its `CommandFlags`
   test, and any differences to [StackExchange.Redis Compatibility](stack-exchange.md) (see
   [StackExchange.Redis Compatibility](#stackexchangeredis-compatibility)).
1. Document all public members (see [Documentation](documentation.md#command-methods)).
1. Add unit tests for the options, command builder and response converter (see [Testing](testing.md)).
1. Add integration tests for the command method in `{Group}CommandTests.cs`, for standalone and cluster clients,
   and for the batch command method in `BatchTestUtils.cs`. Skip tests on server versions that do not
   support the command with `Version.SkipIfLessThan(...)`. Add server module tests if needed.
1. Run the [quality gates](developer.md#commands) and the relevant tests.

Before opening the pull request, check that it:

- Removes code that is no longer used, such as helpers replaced by shared ones.
- References an open GitHub issue in every new TODO comment. `task check:todos` checks this.
- Keeps unrelated changes out of the pull request (see [Keep Pull Requests Focused](reviewing.md#keep-pull-requests-focused)).
- Has a [Conventional Commit](commits.md#conventional-commit-format) title.
- Describes any behavior changes in the pull request description. This includes refactoring or cleanup changes
  that should not change behavior. For example, changes to the order of command arguments, or to the exceptions
  that a response converter throws.
