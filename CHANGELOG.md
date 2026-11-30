# Changelog

All notable changes to the Valkey GLIDE C# client will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html)

## Unreleased

### Added

- Valkey Search 1.3 support: `Ft.HybridAsync` (FT.HYBRID), cursor paging
  (`Ft.CursorOptions` overloads of `Ft.AggregateAsync` and `Ft.HybridAsync`, `Ft.CursorReadAsync`, `Ft.CursorDelAsync`), scoring (`WITHSCORES`,
  `SCORER`, `ADDSCORES`), `INKEYS`, `COUNT`, `TOLIST`/`FIRST_VALUE`/`RANDOM_SAMPLE` reducers,
  `FLOAT16`/`BFLOAT16` vectors, `FILTER`, `SCORE_FIELD`, `NOHL`, `UNF`, and `LOAD ... AS` aliases.
  See the [Valkey Search documentation](https://valkey.io/docs/topics/search/) for command details.
- Module test harness for valkey-search 1.3 (`tests/Valkey.Glide.ModuleTests`,
  `utils/start-valkey-docker-modules.sh`).

### Fixed

- `Ft.InfoLocalAsync` reads the nested sections of a valkey-search 1.3 `FT.INFO` reply.
- Array-valued reducer results (`TOLIST`, `RANDOM_SAMPLE`) are returned as JSON array strings
  instead of failing the call.

## 1.3.0

### Added

- Support new Valkey 9.x commands:
  - `DELEX` (#578)

### Deprecated

- `GlideJson.SetCondition.OnlyIfDoesNotExist` (#671)
- `HashSetKeyCondition.OnlyIfDoesNotExist` (#671)
- `SetCondition.OnlyIfDoesNotExist` (#671)

### Fixed

- Culture-sensitive formatting and parsing of command arguments and replies (#651)
- Loading parameterized scripts with `IServer.ScriptLoadAsync(LuaScript)` (#674)

## 1.2.0

### Added

- Support additional configuration options:
  - All nodes read-from strategy (#207)
  - AZ affinity across all nodes read-from strategy (#533)
  - Circuit breaker (#474)
  - Client library name and info tag (#514)
  - Inflight requests limit (#484)
  - Mutual TLS (#488)
  - Periodic topology checks (#485)
  - Custom socket address resolution support via callback (#392)
  - Node discovery mode option for standalone clients (#131)
- Support missing stream commands (#326):
  - `XAUTOCLAIM`
  - `XCLAIM`
  - `XGROUP CREATE`
  - `XGROUP CREATECONSUMER`
  - `XGROUP DELCONSUMER`
  - `XGROUP DESTROY`
  - `XGROUP SETID`
  - `XINFO CONSUMERS`
  - `XINFO GROUPS`
  - `XINFO STREAM FULL`
  - `XPENDING`
- Support missing commands (#435):
  - `BGREWRITEAOF` (#444)
  - `BGSAVE CANCEL` (#436)
  - `BGSAVE SCHEDULE` (#436)
  - `BGSAVE` (#436)
  - `CLIENT CACHING` (#451)
  - `CLIENT KILL` (#276)
  - `CLIENT PAUSE` (#437)
  - `CLIENT TRACKING` (#451)
  - `CLIENT TRACKINGINFO` (#451)
  - `CLIENT UNPAUSE` (#437)
  - `DELIFEQ` (#575)
  - `FAILOVER` (#446)
  - `HGETDEL` (#285)
  - `LATENCY HISTORY` (#438)
  - `LATENCY LATEST` (#438)
  - `LATENCY RESET` (#438)
  - `MEMORY DOCTOR` (#443)
  - `MEMORY MALLOC-STATS` (#443)
  - `MEMORY PURGE` (#443)
  - `MEMORY STATS` (#443)
  - `MIGRATE` (#447)
  - `MONITOR` (#456)
  - `REPLICAOF` (#446)
  - `RESET` (#435)
  - `SAVE` (#440)
- Support new Valkey 9.x commands:
  - `HSETEX` with `NX` and `XX` options (#582)
  - `INFO` with `cluster_info` section (#590)
  - `SET` with `IFNE` option (#579)
  - `SISMEMBER` with `XX` option (#581)
- Single-field batch overloads for hash field expiry commands (#285):
  - `HGETEX`
  - `HPERSIST`
  - `HPEXPIRE`
  - `HPEXPIREAT`
  - `HPEXPIRETIME`
  - `HPTTL`

### Changed

- For compatibility with StackExchange.Redis:
  - `IDatabaseAsync.StreamReadAsync` parameter renamed to `count` (#326)
  - `IDatabaseAsync.StreamAutoClaimIdsOnlyAsync` returns `StreamAutoClaimIdsOnlyResult` (#326)
  - `IDatabaseAsync.ExecuteAsync` and `IServer.ExecuteAsync` updated to match argument conversion logic.
    Unsupported argument types now throw `InvalidCastException` (#653)
- Updated released but previously unused stream types (#326):
  - Rename `StreamGroupFullInfo` to `StreamGroupInfoFull`
  - Rename `StreamConsumerFullInfo` to `StreamConsumerInfoFull`
  - Rename `StreamPendingEntryInfo` to `StreamPendingEntry`
  - Update `StreamClaimOptions` to use factory and fluent methods instead of an object initializer
- `Logger`, `InfoOptions`, and `Options` are now `static` classes.
- The Availability Zone (`ReadFrom.Az`) is trimmed of surrounding whitespace before it is used, so an AZ-affinity strategy configured with a padded value now engages AZ affinity instead of silently spreading reads across all nodes (#533)
- `SET` with `IFEQ` or `IFNE` now throws a `RequestException` when compression is enabled (#579)
- `CLIENT INFO` now reports `lib-name` and `lib-ver` correctly (#415)
- Log level defaults to `Warn` instead being implicitly set to the level of the first message.
  Use `Logger.SetLoggerConfig` or `Logger.Init` to set it explicitly (#632).

### Fixed

- Marshalling of non-ASCII characters on Windows (#501)
- Corrupted non-ASCII characters (#649):
  - `UpdateConnectionPasswordAsync` passwords and native error messages on Windows
  - `ScanAsync` for cluster client with `MATCH` patterns
- Configured IAM authentication refresh interval being ignored (#649)
- `RetryStrategy` number of retries and exponent base were swapped (#649)
- Possible use of freed memory when a client is disposed during a pending script invocation (#649)
- `FailoverOptions` throws `ArgumentOutOfRangeException` for zero timeout (#488)
- `StreamReadGroupAsync` returning only the first field-value pair per stream entry (#430)
- Incorrect default routes:
  - `SELECT` routed to Random instead of AllNodes in cluster mode (#491)
  - `CONFIG SET` routed to AllPrimaries instead of AllNodes in cluster mode (#492)
  - `CONFIG REWRITE` routed to Random instead of AllNodes in cluster mode (#493)
  - `CONFIG RESETSTAT` routed to AllPrimaries instead of AllNodes in cluster mode (#493)
  - `FUNCTION KILL` routed to AllPrimaries instead of AllNodes in cluster mode (#494)
- `GlideString(byte[])` no longer builds the hex-dump representation on construction (#522)
- `CompareTo(null)` returns a positive value for `ScoreBound` and `GlideString` (#550)
- `ClusterValue<T>.HasSingleData` returns expected result for value-type `T` (#547)
- Culture-invariant parsing of numeric string responses (#557)
- `ISubscriber` corrupting binary (non-UTF-8) channel names and messages (#594)
- Script invocation corrupting binary (non-UTF-8) keys and arguments (#653)
- `GETSET` custom command compresses its value when compression is enabled (#579)
- `ConnectionMultiplexer.GetServers()` throwing `FormatException` when cluster nodes are addressed by DNS hostname (#419)
- Race condition that could throw `ArgumentOutOfRangeException` on the thread pool when a response arrived after the client was disposed (#466)
- Client could be disposed by the garbage collector while a request was pending (#632)
- Client-side cache invalidations logged as invalid PubSub messages (#632)

### Security

- IAM authentication now requires TLS: configuring IAM auth without TLS is rejected at client creation instead of sending the IAM token over a plaintext connection (#611)

## 1.1.0

### Added

- Valkey JSON (JSON.*) command support for clients and batches (#358)
- Valkey Search (FT.*) command support for clients (#225)
- Client-side caching with TTL-based expiration, LRU/LFU eviction policies, and cache metrics API (#330)
- Compression support for CustomCommand with incompatible command detection and improved error messages (#348)

### Security

- Remove credential leakage vectors from FFI debug output (#371)

## 1.0.0

### Added

- StackExchange.Redis compatible pub/sub API (#202)
- Transparent compression support with Zstd and LZ4 backends (#213)
- Windows CI and testing with WSL (#184)
