# AGENTS: Context for Agentic Tools

This document contains information and instructions that are specific for agentic tools.
Generic information for developers and contributors can be found in the corresponding guides:

- [`developer.md`](docs/developer.md) provides instructions for development work.
- [`contributing.md`](docs/contributing.md) provides instructions for contributing to this project.

## Repository Overview

- Primary language: `C#` with a Rust core ([glide-core](docs/glossary.md#glide-core)) accessed via FFI.
- Solution: `Valkey.Glide.sln` – single-target library (`net8.0`) with an async public API.
- Command methods are declared on interfaces (see [`docs/api.md`](docs/api.md#command-interfaces)) and implemented in
  `Client/BaseClient.*.cs` partials; cluster features use routing (`Route`, `ClusterValue<T>`).

## Working Effectively (Agents)

- ALWAYS use `task` runner commands — do NOT invoke `dotnet`, `dotnet format`, `cargo`,
  `cargo clippy`, or `cargo fmt` directly. `task` applies required flags (framework
  scoping, analyzer/warning-as-error rules) that raw commands miss. Fall back to a raw
  command only if no `task` target exists, and scope .NET to `--framework net8.0`.
- `task test:integration` auto-starts throwaway servers; it just needs `python3` and a
  `valkey-server`/`redis-server` binary on `PATH`. A `*-server not found on PATH` error
  means the binary is missing — fix `PATH`, don't treat it as a test failure.
- Scope tests with `task test:unit filter=...` or `task test:integration filter=...`, never by file path.
- Commit with `git commit -s` (DCO signoff is enforced) using Conventional Commit messages.

## Guardrails & Policies

- Submodule: `valkey-glide/` is a read-only submodule — do not edit it. Only
  `valkey-glide/glide-core/` is relevant here; ignore other language folders.
- API compatibility: maintain StackExchange.Redis API compatibility (target version 2.8.58)
  in the public API surface whenever possible.
- Documentation: all public and protected members need XML doc comments (`CS1591` should
  produce zero warnings). Follow [`docs/documentation.md`](docs/documentation.md).
- Guidelines: follow the engineering guidelines listed in [`docs/developer.md`](docs/developer.md#guidelines).

## Common Tasks

- Adding or changing a command method: follow
  [Adding a New Command Method](docs/commands.md#adding-a-new-command-method).
- Writing unit tests: follow [`docs/testing.md`](docs/testing.md).
- Terms used in the docs and code: see [`docs/glossary.md`](docs/glossary.md).
- How a command method flows to the server and back: see [`docs/architecture.md`](docs/architecture.md).

## Project Structure (Essential)

- `sources/Valkey.Glide/` – the library. See [Architecture – Layers](docs/architecture.md#layers) for which folder
  contains each layer (`Client/`, `Abstract/`, `Commands/`, `Internals/`, `Pipeline/`, `ServerModules/`, ...), and
  [Structure](docs/structure.md) for how to organize code.
- `rust/` – the FFI layer between C# and glide-core.
- `tests/`
  - `Valkey.Glide.UnitTests/` – unit-level validation, parsing, API construction
  - `Valkey.Glide.IntegrationTests/` – end-to-end standalone and cluster tests, batching, AZ Affinity, error handling

## Quality Gates (Agent Checklist)

Run each via `task` (see [`docs/developer.md`](docs/developer.md) for the commands):

- [ ] [Build](docs/developer.md#build)
- [ ] [Format](docs/developer.md#format)
- [ ] [Lint](docs/developer.md#lint)
- [ ] [Checks](docs/developer.md#checks) pass.
- [ ] [Unit and integration tests](docs/developer.md#tests) pass. Use filters to scope to relevant tests only.
- [ ] Public API changes respect StackExchange.Redis compatibility.
- [ ] All commits include DCO signoff (see [`docs/commits.md`](docs/commits.md)).

## Quick Facts for Reasoners

- Engines tested in CI: see [`server-matrix.json`](.github/json_matrices/server-matrix.json).
- Features include AZ Affinity, PubSub auto-reconnect, sharded PubSub, cluster MGET/MSET/DEL/FLUSHALL, cluster scan, batching, OpenTelemetry.
- Error handling via typed exceptions; async-first API.
