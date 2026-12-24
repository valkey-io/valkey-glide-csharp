# Architecture

This document describes how a [command method](commands.md) sends a command through the Valkey GLIDE C# client.
The command goes from the command method, through glide-core, to the server, and back. It covers client, batch and
server module command methods, which share most of the same path.

[Structure](structure.md) describes how to organize the code. [Options](options.md) describes how options
convert to command arguments, and how response converters parse responses.

## Layers

Each command method passes through the same layers:

| Layer               | Location                                                                                    | Responsibility                                                     |
| ------------------- | ------------------------------------------------------------------------------------------- | ------------------------------------------------------------------ |
| Public API          | `Client/`, `Commands/`, `Abstract/`, `Pipeline/`, `ServerModules/`                          | Accepts caller input and returns public API types.                 |
| Options             | `Commands/Options/`, `abstract_APITypes/`, `abstract_Enums/`, `ServerModules/`              | Validate caller input and convert it to command arguments.         |
| Command builders    | `Internals/Request.*.cs`                                                                    | Create the `Cmd<R, T>` for a command method.                       |
| Execution           | `Client/BaseClient.cs`                                                                      | Sends a `Cmd<R, T>` or batch over FFI and awaits the response.     |
| FFI                 | `Internals/FFI.*.cs`, `rust/src/`                                                           | Passes requests to glide-core and responses back to C#.            |
| glide-core          | `valkey-glide/glide-core/` (submodule)                                                      | Manages connections, routes commands, and implements the protocol. |
| Response conversion | `Internals/ResponseHandler.cs`, `Internals/ResponseConverters.cs`, `Internals/Request.*.cs` | Converts the glide-core response to managed values, then to `T`.   |

A `Cmd<R, T>` contains all the data that the client needs to send a command and convert its response:

- `Request`: the glide-core request type (e.g. `RequestType.HGetAll`).
- `Args`: the command arguments. The command builder creates them from the method parameters and the
  `ToArgs` methods of the options.
- `Converter`: a function that converts the value that glide-core returns (`R`) to the public API
  type (`T`).
- `IsNullable`: whether `null` is a valid response.
- `AllowConverterToHandleNull`: whether the converter is called for a `null` response, rather than
  returning `null` directly.

## Client Command Methods

A client command method (e.g. `HashGetAsync`) creates a `Cmd` with a command builder and executes it with
`BaseClient.Command`:

```csharp
public async Task<IDictionary<ValkeyValue, ValkeyValue>> HashGetAsync(ValkeyKey key)
    => await Command(Request.HashGet(key));
```

StackExchange.Redis compatibility methods (e.g. `Database.HashGetAllAsync`) call the corresponding
Valkey GLIDE method and convert its result, so they follow the same path.

```mermaid
sequenceDiagram
    participant Caller
    participant Client as BaseClient
    participant Request as Request.*
    participant FFI as FFI / rust
    participant Core as glide-core
    participant Server as Valkey server

    Caller->>Client: HashGetAsync(key)
    Client->>Request: HashGet(key)
    Request-->>Client: Cmd<R, T> (request type, args, converter)
    Client->>FFI: CommandFfi(cmd, route)
    FFI->>Core: command
    Core->>Server: HGETALL key
    Server-->>Core: reply
    Core-->>FFI: response value
    FFI-->>Client: SuccessCallback (completes the awaited Message)
    Client->>Client: ResponseHandler.HandleResponse (to managed value R)
    Client->>Client: Cmd.Converter (R to T)
    Client-->>Caller: T
```

1. The command method calls a command builder in `Request.*.cs`, which builds the command arguments (using
   the `ToArgs` methods of the options) and returns a `Cmd<R, T>`.
1. `BaseClient.Command` converts the `Cmd` to an FFI struct and calls `CommandFfi`, with an optional
   `Route` for cluster clients.
1. glide-core sends the command to the server. When it receives the reply, the Rust FFI layer calls
   `SuccessCallback` (or `FailureCallback`). The callback completes the `Message` that `BaseClient.Command` awaits.
1. `ResponseHandler.HandleResponse` converts the glide-core response to managed values: `null`,
   `long`, `double`, `bool`, `GlideString`, `object[]`, `Dictionary<GlideString, object?>`,
   `HashSet<object>`, the string `"OK"`, or a `RequestException` for an error inside a batch.
1. `ResponseConverters.HandleServerValue` checks for `null` and calls the `Cmd` converter, which converts
   the managed value to the public API type.

If glide-core or the server returns an error, `BaseClient.Command` throws it as a typed exception
(see `Errors.cs`).

## Batch Command Methods

A batch is either atomic (a transaction, `new Batch(true)` or `new ClusterBatch(true)`) or non-atomic
(a pipeline, `new Batch(false)` or `new ClusterBatch(false)`). This section describes a transaction. Batch methods use
the same command builders as client command methods, but add each `Cmd` to the batch instead of executing it:

```csharp
public T HashGet(ValkeyKey key) => AddCmd(Request.HashGet(key));
```

```mermaid
sequenceDiagram
    participant Caller
    participant Batch as Batch / ClusterBatch
    participant Client as BaseClient
    participant FFI as FFI / rust
    participant Core as glide-core
    participant Server as Valkey server

    Caller->>Batch: HashGet(key), ...
    Batch->>Batch: AddCmd(Request.*(...))
    Caller->>Client: Exec(batch, raiseOnError)
    Client->>FFI: BatchFfi(batch, raiseOnError, options)
    FFI->>Core: batch
    Core->>Server: MULTI, commands, EXEC
    Server-->>Core: EXEC reply (or null if aborted)
    Core-->>FFI: response array
    FFI-->>Client: SuccessCallback (completes the awaited Message)
    Client->>Batch: ConvertResponse(values)
    Batch-->>Client: converts each value with the converter of its Cmd
    Client-->>Caller: object?[]?
```

1. Each batch method adds a `Cmd` to the batch.
1. `Exec` calls `BaseClient.Batch`, which converts every `Cmd` to an FFI struct and calls `BatchFfi`.
1. glide-core sends the commands in a `MULTI`/`EXEC` block. If a watched key changes (see `WatchAsync`),
   the server aborts the transaction and `Exec` returns `null`.
1. `BaseBatch.ConvertResponse` converts each value with the converter of the `Cmd` at the same
   position. If `raiseOnError` is `false`, `Exec` does not throw an error for a single
   command. Instead, the result array contains a `RequestException` value at the position of that command.

Pipelines follow the same path, without `MULTI`/`EXEC`. `WatchAsync` and
`UnwatchAsync` are client command methods. The StackExchange.Redis compatibility transaction
(`ITransaction`) also uses the batch path.

## Server Module Command Methods

Each [server module](structure.md#server-modules) is a static class whose methods take the client as
their first parameter. `Ft` command methods use the same command builders and execution path as client
command methods:

```csharp
public static Task<SearchResult> SearchAsync(BaseClient client, ValkeyKey index, ValkeyValue query)
    => client.Command(Request.FtSearch(index, query));
```

```mermaid
flowchart LR
    Ft["Ft.SearchAsync(client, ...)"] --> Request["Request.FtSearch(...)"]
    Request --> Cmd["Cmd#lt;R, T#gt;<br/>RequestType.FtSearch"]
    Cmd --> Command["BaseClient.Command"]
    Command --> Core["glide-core"]
    Core --> Command
    Command --> Converter["ParseFtSearchResponse"]
    Converter --> Result["Ft.SearchResult"]
```

glide-core has no request types for some modules (e.g. `GlideJson`). The command methods for these modules
do not use the `Request.*` command builders. They build their own command arguments, send them with the
public `CustomCommand` method of the client (or `batch.CustomCommand` in a batch), and convert the result
themselves. The first command argument is the name of the command.

## Summary

All three kinds of command methods share the same pieces:

```mermaid
flowchart TB
    subgraph API["Public API"]
        Client["Client command methods<br/>BaseClient.*, Database.*"]
        Batch["Batch command methods<br/>Batch, ClusterBatch"]
        Module["Server module command methods<br/>Ft, GlideJson"]
    end

    Options["Options<br/>ToArgs()"]
    Request["Command builders<br/>Request.*.cs to Cmd#lt;R, T#gt;"]
    Execute["BaseClient.Command / BaseClient.Batch"]
    FFI["FFI<br/>CommandFfi / BatchFfi"]
    Core["glide-core"]
    Server[("Valkey server")]
    Handler["ResponseHandler.HandleResponse<br/>(managed values)"]
    Converter["Cmd converters<br/>(public API types)"]

    Client --> Request
    Batch --> Request
    Module --> Request
    Options --> Request
    Request --> Execute
    Execute --> FFI --> Core --> Server
    Server --> Core --> FFI --> Handler --> Converter --> API
```
