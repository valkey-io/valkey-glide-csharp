# API

This document gives guidelines for organizing the public API of the
Valkey GLIDE C# client. The goal is a consistent, predictable API.

## Command Interfaces

<!-- TODO #743: Update this section once the command interfaces are merged and the client interfaces are renamed. -->

Command interfaces are organized by (a) whether the method is supported by Valkey GLIDE
clients and/or StackExchange.Redis databases, and (b) whether the command is supported
for standalone clients and/or cluster clients. StackExchange.Redis databases have the same
interface for both standalone and cluster databases.

- Valkey GLIDE clients and StackExchange.Redis databases:
  - Standalone and cluster: `I{Group}BaseCommands`
  - Standalone only: `I{Group}Commands`
  - Cluster only: `I{Group}ClusterCommands`
- Valkey GLIDE clients only:
  - Standalone and cluster: `IBaseClient`
  - Standalone only: `IGlideClient`
  - Cluster only: `IGlideClusterClient`
- StackExchange.Redis databases: `IDatabaseAsync`

Commands are separated into [Valkey command groups](https://valkey.io/commands/). The shared
command interfaces in `sources/Valkey.Glide/Commands/` have one interface per group (e.g.
`IGenericBaseCommands`), and the client and database interfaces have one partial file per
group (e.g. `IBaseClient.GenericCommands.cs`) in order to keep files to a manageable length.

For example, generic commands are declared on these interfaces:

```mermaid
classDiagram
    direction BT

    class IGenericBaseCommands {
        <<interface>>
        SortAsync(ValkeyKey, ...)
    }
    class IGenericCommands {
        <<interface>>
        Exec(Batch, bool)
    }
    class IGenericClusterCommands {
        <<interface>>
        Exec(ClusterBatch, bool)
    }
    class IBaseClient {
        <<interface>>
        SortAsync(ValkeyKey, SortOptions?)
    }
    class IGlideClient {
        <<interface>>
        MigrateAsync(IEnumerable~ValkeyKey~, MigrateOptions)
    }
    class IGlideClusterClient {
        <<interface>>
        ScanAsync(ScanOptions?)
    }
    class IDatabaseAsync {
        <<interface>>
        SortAsync(ValkeyKey, ..., CommandFlags)
    }

    IBaseClient --|> IGenericBaseCommands
    IGlideClient --|> IBaseClient
    IGlideClient --|> IGenericCommands
    IGlideClusterClient --|> IBaseClient
    IGlideClusterClient --|> IGenericClusterCommands
    IDatabaseAsync --|> IGenericBaseCommands
    IDatabaseAsync --|> IGenericCommands
```

<!-- TODO #745: Remove this note once the Valkey GLIDE-only methods are moved out of the shared interfaces. -->
> [!NOTE]
> Some shared command interfaces contain methods that StackExchange.Redis databases do not implement,
> so `IDatabaseAsync` exposes them: `IGenericCommands` (`CustomCommand` and `Exec`) and some
> `IHashBaseCommands` methods (`HashSetIfNotExistsAsync` and `HashIncrementByAsync`). They will be
> moved to the Valkey GLIDE client interfaces ([#745](https://github.com/valkey-io/valkey-glide-csharp/issues/745)).

<!-- TODO #743: Remove this note once the command interfaces are merged. -->
> [!NOTE]
> `IDatabaseAsync` does not inherit `ITransactionBaseCommands`, `IPubSubBaseCommands`, or any
> `I{Group}ClusterCommands` interface, so in practice those interfaces are implemented by Valkey
> GLIDE clients only ([#743](https://github.com/valkey-io/valkey-glide-csharp/issues/743)).

<!-- TODO #742: Remove this note once IServerManagementStandaloneCommands is renamed. -->
> [!NOTE]
> `IServerManagementStandaloneCommands` does not follow this convention. It will be renamed to
> `IServerManagementCommands` ([#742](https://github.com/valkey-io/valkey-glide-csharp/issues/742)).
