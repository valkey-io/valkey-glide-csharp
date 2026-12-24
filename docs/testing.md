# Testing

This document gives guidelines for tests in the Valkey GLIDE C# client. See
[Tests](developer.md#tests) for how to run them.

Many existing tests do not follow these guidelines yet. Follow them in new and changed tests.

## Unit Tests for Command Methods

This section covers unit tests for [options](options.md), [command builders](glossary.md#command-builder) and
[response converters](glossary.md#response-converter). Each kind of type is tested once, at its own level, so that
higher-level tests only need to check how the pieces fit together.

### General

- In each test class, split the `Tests` region (see [Structure](structure.md#regions)) into one region per kind of
  test (e.g. `ToArgs Tests`, `Converter Tests`, `Exception Tests` and `Implicit Conversion Tests`), and order the
  tests in each region alphabetically.
- Name tests `TypeOrCommand_Behavior` (e.g. `ScoreBound_ToArgs` and `StreamInfo_Converter`).
- Extract values that are repeated across tests into constants, and keep helpers to the minimum that removes real
  duplication.
- Test only documented behavior. Do not test guards against response shapes that the server or glide-core cannot
  produce.

### Enums

Each enum that is sent to or parsed from the server has one test for each direction.

- **Arguments:** map every value to its expected command argument, then check every value returned by
  `Enum.GetValues` against the map. A new value without a mapping then fails the test. An unsupported value (e.g.
  `int.MaxValue`) must throw `ArgumentOutOfRangeException`.
- **Parsing:** map every value to the exact string that the server returns (including its case), and check that
  each one parses. An unknown value (e.g. `*UNKNOWN*`) must throw `RequestException`.
- Add a helper to the test class that checks one enum value, so that each test is a single line.

### Options and Argument Types

Each option, and each other type that converts to command arguments (e.g. a nested clause or field type), has
one `ToArgs` test.

- Check the command arguments with default values, with every property set (in the order they are sent), and for
  each alternative shape that the command syntax allows (e.g. counted lists, sentinel values such as "all" or
  "none", and zero or empty values).
- Do not repeat every enum value: the enum tests already cover them.
- Put documented exceptions (e.g. invalid values rejected when set, or properties that cannot be combined) in
  separate `X_Throws` tests.
- Put implicit conversions (e.g. from `string` and `ValkeyValue`) in separate `X_ImplicitConversion` tests that
  check the converted value and the defaults of the other properties.

### Command Builders

Each command builder has one `CommandName_ToArgs` test.

- Add one case for each command method variant (e.g. each overload), with a few non-trivial options.
- Use `CmdAssert` to check the request type and the full list of command arguments.
- These tests check that the options are passed through and placed correctly. Option permutations belong in the
  options tests.

### Response Converters

Each command whose response is converted has one `CommandName_Converter` test.

- Add one case for each response shape (e.g. with and without scores, or with and without a cursor), using
  non-trivial values.
- For responses with optional fields, start with only the required fields and check every value, including that
  the optional ones are empty. Then add the optional fields, convert again, and check them.
- Commands whose response is passed through unchanged (e.g. `OK`) do not need a converter test.
- Put documented conversion errors in separate `CommandName_Throws` tests.

## Integration Tests

- Test each command method in the `{Group}CommandTests.cs` class for its command group, with both standalone and
  cluster clients.
- Test each batch command method in [`BatchTestUtils.cs`](../tests/Valkey.Glide.IntegrationTests/BatchTestUtils.cs).
- Skip tests on server versions that do not support the command with `Version.SkipIfLessThan(...)`.
- Test that each StackExchange.Redis compatibility command method rejects command flags in
  [`CommandFlagsTests.cs`](../tests/Valkey.Glide.IntegrationTests/StackExchange/CommandFlagsTests.cs).
- Put server module tests in `ServerModules/` (see [Module Tests](developer.md#module-tests)).
