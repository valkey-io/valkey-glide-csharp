# Documentation Guidelines

This document defines guidelines for documentation in the Valkey GLIDE C# client.

## General

### Requirements

The following rules are enforced as errors by the compiler and analyzers configured in
[`.editorconfig`](../.editorconfig):

- [CS1591](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/compiler-messages/cs1591): All publicly visible types and members must be documented.
- [RCS1139](https://josefpihrt.github.io/docs/roslynator/analyzers/RCS1139): All documentation comments must have a `<summary>` element.
- [RCS1140](https://josefpihrt.github.io/docs/roslynator/analyzers/RCS1140): All exceptions thrown by a member must be documented with `<exception>`.
- [RCS1141](https://josefpihrt.github.io/docs/roslynator/analyzers/RCS1141): All parameters must have a `<param>` element.
- [RCS1142](https://josefpihrt.github.io/docs/roslynator/analyzers/RCS1142): All type parameters must have a `<typeparam>` element.
- [RCS1228](https://josefpihrt.github.io/docs/roslynator/analyzers/RCS1228): Documentation comments must not contain empty elements.
- [RCS1232](https://josefpihrt.github.io/docs/roslynator/analyzers/RCS1232): `<param>` and `<typeparam>` elements must be in the same order as the parameters.
- [RCS1247](https://josefpihrt.github.io/docs/roslynator/analyzers/RCS1247): Documentation comment tags must be valid.
- [RCS1263](https://josefpihrt.github.io/docs/roslynator/analyzers/RCS1263): Parameter and type parameter names in documentation comments must exist.

Test projects are exempt from some documentation requirements.

### Language and Tone

- Use clear, concise, simple language to describe the member's purpose or action.
- Avoid unnecessarily verbose, technical, or complex language.
- Use third-person present tense (e.g. "Returns", "Sets", "Removes").

### Content

- Do not duplicate information that is available elsewhere, such as in the signature, in other tags or in
  linked references.
- Describe default values that are not obvious from the type or the signature.
- Describe special values whose meaning is not obvious (e.g. `null`, `ValkeyValue.Null` or an empty collection).
- State units and ranges that the type does not show (e.g. seconds or milliseconds for a `long`).
- Describe the behavior that callers can see, not implementation details.

### Formatting Conventions

- Use `<see cref="..."/>` for all references to types, members and constants.
- Use `<see langword="..." />` for language keywords (`true`, `false`, `null`).
- Use `<paramref name="..." />` when referring to parameters within descriptions.
- Use `<br/>` for line breaks within an XML element.
- Prefer reasonable line lengths (less than 120 characters).

### Inheritance

Use [`<inheritdoc>`](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/xmldoc/recommended-tags#inheritdoc)
to avoid duplicating documentation across related members:

- Always prefer explicit `<inheritdoc cref="..."/>` over bare `<inheritdoc/>`.
- Use path filter syntax to choose the tags that `<inheritdoc>` inherits:
  - Inherit a single tag: `path="/summary"` inherits only `<summary>`.
  - Inherit everything except one or more tags: `path="/*[not(self::returns)]"` inherits every tag except `<returns>`.
    Extend the predicate with `and` to exclude more tags, e.g. `path="/*[not(self::returns) and not(self::remarks)]"`.

### Tags

- `<summary>`
  - Describe what the member does or represents in one or two sentences.
  - Describe a default value in a second sentence. Format: `Defaults to <see cref="..."/>.`
- `<seealso>`
  - Link to related documentation.
    Format: `<seealso href="...">{Source} – {Title}</seealso>` (e.g. `Valkey – Stream Commands` or `Valkey GLIDE – Data Compression`).
  - For commands, use `<seealso href="https://valkey.io/commands/{command}/">Valkey commands – {COMMAND}</seealso>`.
- `<typeparam>` and `<param>`
  - Document every type parameter and every parameter, including those with default values.
  - For extension blocks, document the receiver once, on the `extension` block.
- `<returns>`
  - Describe the meaning of the return value, including special values. Do not restate its type.
- `<exception>`
  - Document exceptions that callers should be aware of, such as for invalid caller input.
  - Use `<exception cref="...">`, and start the description with "Thrown if".
- `<remarks>`
  - Use `<para>` blocks to separate remarks.

## Command Methods

This section covers documentation specific to [command methods](commands.md).
It applies to the shared (`I*Commands`), Valkey GLIDE (`IBaseClient.*`) and the
StackExchange.Redis compatibility (`IDatabaseAsync.*`, `IServer`) interfaces.

### Template

Command method documentation template:

```xml
/// <summary>...</summary>
/// <seealso href="https://valkey.io/commands/{command}/">Valkey commands – {COMMAND}</seealso>
/// <typeparam name="...">...</typeparam>
/// <param name="...">...</param>
/// <returns>...</returns>
/// <exception cref="...">Thrown if...</exception>
/// <example>
/// <code>
/// ...
/// </code>
/// </example>
/// <remarks>...</remarks>
```

### Content

Guidelines for command method documentation content, in addition to [Tags](#tags):

- **Required tags**: `<summary>`, `<seealso>`, `<example>`, a `<param>` for each parameter, a `<typeparam>`
  for each type parameter, and `<returns>` unless the command method returns `void` or `Task`.
  `<exception>` and `<remarks>` are optional.
- **Commands**:
  - Add a `<seealso>` for each command that the command method sends.
  - If the command method sends multiple commands, describe their combined behavior in the summary.
  - Do not duplicate information from the linked Valkey command reference.
- **Parameters and return values**:
  - Describe what each parameter represents in the context of the command.
  - Describe what the command method returns when the key does not exist (e.g. `ValkeyValue.Null`),
    and other special values (e.g. an empty array if no member matches).
- **Examples**:
  - Make each example self-contained. Include the setup that the reader needs to know the return value,
    such as the keys that the example reads (e.g. call `SetAsync` before `GetAsync`).
  - Follow the code format and style conventions of this project.
  - For command methods with notable edge cases, include multiple `<example>` blocks.
  - Use descriptive variable names, not generic names like `result`.
  - Annotate the return value with an inline comment:
    - strings: `// "value"`
    - numbers: `// 0`
    - lists/arrays: `// ["value1", "value2"]`
    - dictionaries: `// {key1: "value1", key2: "value2"}`
    - sets: `// {"value1", "value2"}`
  - If the return value is unknown (e.g. latency or server time) or difficult to set up, use
    `Console.WriteLine` to show how to use it. For example,
    `Console.WriteLine($"Received response after {latency.TotalSeconds} seconds")`.
  - Keep examples short. Use `var`, collection expressions (`["a", "b"]`) and other modern C# features.
- **Remarks**: common cases are:
  - Version requirements: the minimum Valkey version (e.g. `Since Valkey 6.2.0.`).
  - Cluster mode behavior: when a multi-key command is not atomic across hash slots.
  - Slot constraints: when keys must be in the same hash slot
    (e.g. `When in cluster mode, both key and newKey must map to the same hash slot.`).
  - Compression incompatibility: when a command method is not supported with compression, include this block:

    ```xml
    <para>
    Not supported when compression is enabled.
    See <see href="https://glide.valkey.io/concepts/client-features/compression/">Valkey GLIDE – Data Compression</see>.
    </para>
    ```

### StackExchange.Redis Compatibility

Whenever a StackExchange.Redis command method accepts a `CommandFlags` parameter,
the following tags are **always** present inline:

- `<param name="flags">Command flags (currently not supported by GLIDE).</param>`
- `<exception cref="NotImplementedException">Thrown if <paramref name="flags"/> is not <see cref="CommandFlags.None"/>.</exception>`

### Examples

#### Valkey GLIDE Command Methods

Basic command method:

```csharp
/// <summary>
/// Returns the values of keys.
/// </summary>
/// <seealso href="https://valkey.io/commands/mget/">Valkey commands – MGET</seealso>
/// <param name="keys">The keys to retrieve.</param>
/// <returns>An array with the value for each key, or <see cref="ValkeyValue.Null"/> if it does not exist.
/// </returns>
/// <example>
/// <code>
/// await client.SetAsync("key", "hello");
/// var values = await client.GetAsync(["key", "nonexistent"]);  // ["hello", ValkeyValue.Null]
/// </code>
/// </example>
/// <remarks>
/// <para>In cluster mode, if keys in <paramref name="keys"/> map to different hash slots, the command
/// is split across these slots and is atomic only at the slot level.</para>
/// </remarks>
Task<ValkeyValue[]> GetAsync(IEnumerable<ValkeyKey> keys);
```

Command method overload with `inheritdoc`:

```csharp
/// <inheritdoc cref="StreamReadGroupAsync(StreamPosition, ValkeyValue, ValkeyValue)" path="/*[not(self::returns)]"/>
/// <param name="options">The options for reading from the stream as a consumer group.</param>
/// <returns>An array of <see cref="StreamEntry"/> values read from the stream.</returns>
Task<StreamEntry[]> StreamReadGroupAsync(StreamPosition position, ValkeyValue groupName, ValkeyValue consumerName, StreamReadGroupOptions options);
```

#### StackExchange.Redis Command Methods

When the StackExchange.Redis command method has some elements that differ from the shared command method,
use `path` filtering to exclude inherited params and redocument them:

```csharp
/// <inheritdoc cref="IBaseClient.SetAsync(ValkeyKey, ValkeyValue, SetOptions)" path="/summary"/>
/// <param name="key">The key to store.</param>
/// <param name="value">The value to store.</param>
/// <param name="expiry">The expiry to set. <see langword="null"/> means no expiry.</param>
/// <param name="keepTtl">Whether to retain the existing TTL.</param>
/// <param name="when">The condition under which the key should be set.</param>
/// <param name="flags">Command flags (currently not supported by GLIDE).</param>
/// <returns><see langword="true"/> if the key was set, <see langword="false"/> if the condition was not met.</returns>
/// <exception cref="NotImplementedException">Thrown if <paramref name="flags"/> is not <see cref="CommandFlags.None"/>.</exception>
Task<bool> StringSetAsync(ValkeyKey key, ValkeyValue value, TimeSpan? expiry = null, bool keepTtl = false, When when = When.Always, CommandFlags flags = CommandFlags.None);
```

When `<inheritdoc>` is not suitable, write the documentation inline using StackExchange.Redis wording with
type substitutions. This is the only exception to the [third-person present tense](#language-and-tone) rule.
StackExchange.Redis compatibility command methods do not need `<seealso>` or `<example>` tags:

```csharp
/// <summary>
/// Get the value of key. If the key does not exist the special value <see cref="ValkeyValue.Null"/> is returned.
/// An error is returned if the value stored at key is not a string, because GET only handles string values.
/// </summary>
/// <param name="key">The key of the string.</param>
/// <param name="flags">Command flags (currently not supported by GLIDE).</param>
/// <returns>The value of key, or <see cref="ValkeyValue.Null"/> when key does not exist.</returns>
/// <exception cref="NotImplementedException">Thrown if <paramref name="flags"/> is not <see cref="CommandFlags.None"/>.</exception>
Task<ValkeyValue> StringGetAsync(ValkeyKey key, CommandFlags flags = CommandFlags.None);
```

## Options

This section covers documentation specific to [options](options.md) and their members.

### Template

Option documentation template:

```xml
/// <summary>...</summary>
/// <seealso href="https://valkey.io/commands/{command}/">Valkey commands – {COMMAND}</seealso>
```

Option member documentation template:

```xml
/// <summary>... (<c>{KEYWORD} {arguments}</c>).</summary>
/// <param name="...">...</param>
/// <exception cref="...">Thrown if...</exception>
```

Option `ToArgs` method template (for other types, use `Converts this {type} to command arguments.`):

```csharp
/// <summary>
/// Converts these options to command arguments.
/// </summary>
internal GlideString[] ToArgs()
```

Enum extension members template:

```csharp
/// <param name="{name}">The {description} to convert.</param>
extension({Enum} {name})
{
    /// <summary>
    /// Converts the given server response to the corresponding <see cref="{Enum}"/>.
    /// </summary>
    /// <param name="value">The value to parse.</param>
    /// <exception cref="RequestException">Thrown if <paramref name="value"/> is not a valid <see cref="{Enum}"/>.</exception>
    internal static {Enum} Parse(string value)

    /// <summary>
    /// Converts the given <see cref="{Enum}"/> to the corresponding command arguments.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="{name}"/> is not a supported <see cref="{Enum}"/> value.</exception>
    internal GlideString[] ToArgs()
}
```

### Content

Guidelines for option documentation content, in addition to [Tags](#tags):

- **Required tags**: a `<summary>` for the option and each member, a `<seealso>` for the option, and a
  `<param>` for each parameter of constructors, operators and methods. `<exception>` is optional.
- **Commands**: add a `<seealso>` to the option for each command that uses it. Do not add `<seealso>` to
  members of the option.
- **Members**: in the summary of each property and enum member, include the command keyword and command
  arguments that the value sets.
- **Special values**: describe special values, such as `Ft.LoadNone` (empty) and `Ft.LoadAll` (`null`).

### Examples

Option (from `Ft.SearchSortBy`):

```csharp
/// <summary>
/// Sort options for results from a search operation.
/// </summary>
/// <seealso href="https://valkey.io/commands/ft.search/">Valkey commands – FT.SEARCH</seealso>
public sealed class SearchSortBy
{
    /// <summary>
    /// The field name to sort by (<c>field</c>).
    /// </summary>
    public required ValkeyValue Field { get; init; }

    /// <summary>
    /// The sort direction (<c>ASC</c>/<c>DESC</c>).
    /// Defaults to <see cref="SortOrder.Default"/>.
    /// </summary>
    public SortOrder Order { get; init; } = SortOrder.Default;

    /// <summary>
    /// Whether to include the sort key value in each result (<c>WITHSORTKEYS</c>).
    /// </summary>
    public bool WithSortKeys { get; init; }
}
```

For an example of enum extension members, see [Enum Extensions](options.md#enum-extensions).
