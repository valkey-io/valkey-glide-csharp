# Options

An [option](glossary.md#option) is a public enum, struct or class that represents one or more
command arguments. Callers pass options to command methods.

Examples:

- [`ExpireCondition`](../sources/Valkey.Glide/Commands/Options/ExpireCondition.cs) enum
- [`SortedSetAddOptions`](../sources/Valkey.Glide/abstract_APITypes/SortedSetAddOptions.cs) struct
- [`SetExpiryOptions`](../sources/Valkey.Glide/Commands/Options/SetExpiryOptions.cs) class

This document gives guidelines for developers who work on options. The
goals are a public API that is consistent, documented and easy to use, and code
that is easy to understand and change.

See [Architecture](architecture.md) for how options fit into the flow of a command method,
and [Documentation](documentation.md#options) for how to document them.

## Converting to Command Arguments

Each option converts itself to command arguments, so that the code that defines an
option is next to the code that converts it.

- Classes and structs define an `internal GlideString[] ToArgs()` method.
- Enums define an `internal GlideString[] ToArgs()` extension member in an
  `internal static class {Enum}Extensions` (see [Enum Extensions](#enum-extensions)).
- If the option adds no command arguments, `ToArgs` returns an empty array. Command builders
  can then spread the result directly: `[key, .. options.ToArgs()]`.
- When an option has subtypes, each subtype overrides an `internal virtual` (or
  `internal abstract`) `ToArgs` method, rather than having one method that switches on the
  subtype. For example, see [`Range`](../sources/Valkey.Glide/abstract_APITypes/Range.cs) and
  [`GeoSearchShape`](../sources/Valkey.Glide/abstract_APITypes/GeoSearchShape.cs). `Ft.CreateField`
  does not follow this guideline yet: `Request.FtCommands.cs` switches on its subtypes.
- Emit command arguments in the order given by the syntax of the command in the
  [Valkey command reference](https://valkey.io/commands/). This makes `ToArgs` easy to compare
  with the reference.
- In command builders, use the shared argument builders in
  [`Request.cs`](../sources/Valkey.Glide/Internals/Request.cs) before writing new ones. For example,
  use `ToArgs(keyword, items)` for counted arguments (`KEYWORD count item1 item2 ...`). These helpers
  are private to the `Request` partials.
- The client must convert some property values before it sends them (e.g. a `TimeSpan` that the
  client sends in milliseconds). Store these values in a private backing field, and set the field
  in the property's `init` accessor. Document the field with
  `<inheritdoc cref="Property" path="/summary"/>`.

> [!WARNING]
> Changing the order of command arguments changes the command that the client sends to the
> server. Only change the order if the server accepts the command arguments in any order. Then
> update the unit tests for the command arguments.

## Parsing from Server Responses

Response converters convert the values that glide-core returns to public API types. Each command
builder in `Request.*.cs` passes a converter to the `Cmd` that it creates.

- glide-core returns `null`, `long`, `double`, `bool`, `GlideString`, `object[]`,
  `Dictionary<GlideString, object?>` or `HashSet<object>` values, or the string `"OK"`. The first type parameter of
  `Cmd<R, T>` is the type glide-core returns, and the second is the public API type.
- Use the shared converters and response map helpers in
  [`Request.cs`](../sources/Valkey.Glide/Internals/Request.cs) before writing new ones. For
  example, use `ToValkeyValues` to convert an array, and `GetLong` or `TryGetLong` to read a
  required or optional map field.
- Parse server strings that represent an enum value with a static `Parse(string value)`
  extension member, as the reverse of the enum's `ToArgs` method (see
  [Enum Extensions](#enum-extensions)). Match the exact strings that the server returns.

## Enum Extensions

Define the conversions of an enum from server responses (`Parse`) and to command arguments (`ToArgs`)
together. Put them in a single
[extension block](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/extension)
in an `internal static class` for the enum:

- `Parse` is a static extension member. Code calls it on the enum type, like a static method:
  `Ft.DataType.Parse("HASH")`.
- `ToArgs` is an instance extension member. Code calls it on an enum value: `dataType.ToArgs()`.
- `Parse` comes before `ToArgs`, because static members come before instance members
  ([SA1204](https://github.com/DotNetAnalyzers/StyleCopAnalyzers/blob/master/documentation/SA1204.md)).

```csharp
internal static class FtDataTypeExtensions
{
    /// <param name="dataType">The data type to convert.</param>
    extension(Ft.DataType dataType)
    {
        /// <summary>
        /// Converts the given server response to the corresponding <see cref="Ft.DataType"/>.
        /// </summary>
        /// <param name="value">The value to parse.</param>
        /// <exception cref="RequestException">Thrown if <paramref name="value"/> is not a valid <see cref="Ft.DataType"/>.</exception>
        internal static Ft.DataType Parse(string value) => value switch
        {
            "HASH" => Ft.DataType.Hash,
            "JSON" => Ft.DataType.Json,
            _ => throw new RequestException($"Unknown FT.INFO key_type: '{value}'"),
        };

        /// <summary>
        /// Converts the given <see cref="Ft.DataType"/> to the corresponding command arguments.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="dataType"/> is not a supported <see cref="Ft.DataType"/> value.</exception>
        internal GlideString[] ToArgs() => dataType switch
        {
            Ft.DataType.Hash => [ValkeyLiterals.HASH],
            Ft.DataType.Json => [ValkeyLiterals.JSON],
            _ => throw new ArgumentOutOfRangeException(nameof(dataType)),
        };
    }
}
```

> [!NOTE]
> No enum uses an extension block yet. Existing enums define `ToArgs` as a classic
> `internal static GlideString[] ToArgs(this TEnum value)` extension method (e.g. in
> [`Ft.cs`](../sources/Valkey.Glide/ServerModules/Ft.cs) for the `Ft` enums), and parse server strings
> with private `Parse*` helpers in `Request.*.cs`. Callers use both forms of `ToArgs` in the same way.
> Use an extension block for new enums, and convert an existing enum the next time that you change it.

Define the extensions class in the same file as the enum:

- **Top-level enums** (e.g. [`SortOrder`](../sources/Valkey.Glide/abstract_Enums/SortOrder.cs)):
  a `{Enum}Extensions` class.
- **Enums nested in a server module class** (e.g. `Ft.DataType`): a `{Module}{Enum}Extensions`
  class, in a `{Module}.{Enum}.cs` file that declares the enum in a `partial` part of the module
  class (e.g. `Ft.DataType.cs`).

> [!NOTE]
> The compiler requires extension members to be in a top-level static class (errors CS1109 and
> CS9283). So you cannot nest the extensions class for an enum in the server module class. Each
> file therefore contains two classes, and disables
> [SA1402](https://github.com/DotNetAnalyzers/StyleCopAnalyzers/blob/master/documentation/SA1402.md)
> (one class per file).
>
> Each enum needs its own extensions class. Static extension members have no receiver parameter,
> so two `Parse(string)` members in the same class conflict, even for different enums.

## Error Handling and Validation

Validate caller input in options, and trust the responses from glide-core.

Caller input:

- Throw `ArgumentException` or `ArgumentOutOfRangeException` for invalid caller input, and
  document it with an `<exception>` tag.
- Validate a single property in its `init` accessor, so that the accessor throws the exception
  when the caller sets the invalid value (e.g. a negative `TimeSpan`).
- Validate combinations of properties in `ToArgs` (e.g. two properties that cannot both be set).
- Throw `ArgumentOutOfRangeException` from enum `ToArgs` methods for values that are not defined.
- Leave validation that the server already performs to the server, which returns a
  `RequestException`.

Server responses:

- Trust that glide-core returns the expected response shape and value types. Cast values to the
  expected types directly. Do not validate their types or lengths first.
- Use `Get*` map helpers for fields that the server always returns. Use `TryGet*` helpers for
  fields that the server may omit (e.g. depending on its version or configuration).
- Throw `RequestException` for values that the client cannot represent, such as an unknown enum
  string in `Parse`.
