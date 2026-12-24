# Developer Guide

This document is the central guide for developers who work on the Valkey GLIDE C# client. It describes how to set up your development environment, build and test the client, and find the process documents and engineering guidelines.

## Development Overview

The Valkey GLIDE C# client is released and available for use. Contributions and feedback are welcome as we continue to improve it.

The C# client contains the following parts:

1. Rust part of the C# client located in `rust/src`; it communicates with [GLIDE core rust library](../valkey-glide/glide-core/README.md).
2. C# part of the client located in `sources`; it translates Rust async API into .NET async API.
3. Tests for the C# client located in `tests` directory.

## Setup

Install the following dependencies using the instructions below.

Valkey GLIDE C# dependencies:

- [.NET](https://dotnet.microsoft.com/en-us/)
  - .NET 8 runtime to test
  - .NET 10 SDK to build
- [Git](https://git-scm.com/)
- [Task](https://taskfile.dev/)
- [Valkey](https://valkey.io/)
- [WSL](https://learn.microsoft.com/en-us/windows/wsl/install) (Windows only)

Dependencies for building the [GLIDE core](../valkey-glide/glide-core/README.md):

- [cargo-zigbuild](https://github.com/rust-cross/cargo-zigbuild) (GNU Linux only)
- [cmake](https://cmake.org/)
- [gcc](https://gcc.gnu.org/)
- [openssl](https://www.openssl.org/)
- [pkg-config](https://wiki.freedesktop.org/Software/pkg-config/)
- [protobuf](https://github.com/protocolbuffers/protobuf)
- [rustup](https://rustup.rs/)
- [ziglang](https://ziglang.org/) (GNU Linux only)

Developer tools:

- [actionlint](https://github.com/rhysd/actionlint)
- [cargo-deny](https://github.com/EmbarkStudios/cargo-deny)
- [lychee](https://github.com/lycheeverse/lychee)
- [Node.js](https://nodejs.org/en)
- [pyflakes](https://pypi.org/project/pyflakes/)
- [Python 3](https://www.python.org/)
- [shellcheck](https://github.com/koalaman/shellcheck)
- [uv](https://github.com/astral-sh/uv)

### macOS

```bash
# 1. Install Homebrew packages:
brew update
brew install \
    actionlint \
    cmake \
    coreutils \
    dotnet@8 \
    dotnet@10 \
    git \
    go-task/tap/go-task \
    lychee \
    node \
    openssl \
    pyflakes \
    python \
    shellcheck \
    uv \
    valkey

# 2. Install Rust:
curl --proto '=https' --tlsv1.2 -sSf https://sh.rustup.rs | sh
source "$HOME/.cargo/env"
cargo install --locked cargo-deny

# 3. Install protoc:
# Download a binary from https://github.com/protocolbuffers/protobuf/releases/tag/v25.1 and put it on your PATH.
```

### Linux

```bash
# 1. Install apt packages:
sudo apt-get update -y
sudo apt install -y \
    cmake \
    dotnet-sdk-8.0 \
    dotnet-sdk-10.0 \
    gcc \
    git \
    libssl-dev \
    nodejs \
    npm \
    openssl \
    pkg-config \
    python3 \
    shellcheck \
    valkey

# 2. Install Rust:
curl --proto '=https' --tlsv1.2 -sSf https://sh.rustup.rs | sh
source "$HOME/.cargo/env"
cargo install --locked cargo-deny lychee

# 3. Install uv and packages:
# See https://github.com/astral-sh/uv for other install methods.
curl -LsSf https://releases.astral.sh/installers/uv/latest/uv-installer.sh | sh
source "$HOME/.local/bin/env"
uv tool install pyflakes

# 4. Install actionlint (x64):
# See https://github.com/rhysd/actionlint/releases for other architectures.
curl -fsSL https://github.com/rhysd/actionlint/releases/download/v1.7.12/actionlint_1.7.12_linux_amd64.tar.gz | sudo tar xz -C /usr/local/bin actionlint

# 5. Install protoc:
# Download a binary from https://github.com/protocolbuffers/protobuf/releases/tag/v25.1, then: sudo cp protoc /usr/bin/

# 6. Install Task:
# See https://taskfile.dev/docs/installation for other methods.
curl -1sLf 'https://dl.cloudsmith.io/public/task/task/setup.deb.sh' | sudo -E bash
sudo apt install task
```

#### GNU Linux

To build the Rust core on GNU Linux, additionally install [ziglang](https://ziglang.org/)
(via pip) and [cargo-zigbuild](https://github.com/rust-cross/cargo-zigbuild):

```bash
# 1. Install ziglang (via pip):
sudo apt install -y python3-pip
pip3 install ziglang

# 2. Install cargo-zigbuild:
cargo install --locked cargo-zigbuild
```

### Windows

```powershell
# 1. Install Chocolatey packages:
choco install `
    actionlint `
    cmake `
    dotnet-8.0-sdk `
    dotnet-10.0-sdk `
    git `
    go-task `
    mingw `
    nodejs `
    openssl `
    pkgconfiglite `
    python `
    shellcheck

# 2. Install Rust:
# Install from https://rust-lang.org/tools/install/, then:
cargo install --locked cargo-deny lychee

# 3. Install uv and packages:
choco install uv
# Add the uv tool directory to PATH and open a new shell.
uv tool update-shell
uv tool install pyflakes

# 4. Install protoc:
# Download a binary from https://github.com/protocolbuffers/protobuf/releases/tag/v25.1 and put it on your PATH.
```

On Windows, integration tests additionally require [Windows Subsystem for Linux](https://learn.microsoft.com/en-us/windows/wsl/about) (WSL). Start by [installing WSL](https://learn.microsoft.com/en-us/windows/wsl/install), then install Python 3 within it:

```bash
sudo apt-get update -y
sudo apt install -y python3
```

## Commands

The project uses [Task](https://taskfile.dev/) for standardized development workflows.
Run `task --list` to view all available tasks.

### Build

```bash
task build             # Build the solution
task build target=lib  # Build only Valkey.Glide
```

### Checks

Run checks to validate examples, links, and TODOs.

```bash
task check           # Run all checks
task check:examples  # Check C# examples in comments
task check:links     # Check for broken links
task check:todos     # Check that TODOs reference an open GitHub issue
```

For additional details:

- Check examples script: `dev/scripts/check_examples.py`
- Check links configuration: `dev/conf/lychee.toml`
- Check TODOs script: `dev/scripts/check_todos.py`

### Format

Run automated formatters to ensure consistent code style.

```bash
task format           # Run all formatters
task format:csharp    # Run C# formatter
task format:markdown  # Run Markdown formatter
task format:python    # Run Python formatter
task format:rust      # Run Rust formatter
task format:yaml      # Run YAML formatter
```

### Lint

Run linters to catch style issues and static analysis warnings.

```bash
task lint           # Run all linters
task lint:actions   # Run GitHub Actions linter
task lint:csharp    # Run C# linter
task lint:markdown  # Run Markdown linter
task lint:python    # Run Python linter
task lint:rust      # Run Rust linter
task lint:yaml      # Run YAML linter
```

C# style and analysis rules are defined in the repository [`.editorconfig`](../.editorconfig).

### Tests

Run unit and integration tests to verify expected behavior. See [Testing](testing.md) for how to write tests.

```bash
# Run tests
task test
task test:unit
task test:integration

# Run specific tests
task test:unit filter=MyTestClass          # Filter by test class
task test:integration filter=MyMethodName  # Filter by test method
```

By default, integration tests start Valkey servers automatically. To run against
existing servers instead, set the endpoint environment variables:

- `standalone-endpoints` — standalone server(s)
- `cluster-endpoints` — cluster server(s).
- `tls=true` — connect over TLS.

Each endpoint variable takes one or more comma-separated `host:port` values. If only
standalone or cluster endpoint are specified, the other suite is skipped.

```bash
# Standalone integration tests only.
env standalone-endpoints=localhost:6379 task test:integration

# Standalone and cluster integration tests with TLS, filtered to one class:
env standalone-endpoints=localhost:6379 cluster-endpoints=localhost:7000,localhost:7001,localhost:7002 tls=true task test:integration filter=ReadFromTests
```

### Module Tests

The `ServerModules` integration tests cover the Valkey Search commands (`FT.*`) and need Search 1.3 with
`search.emulate-release` at 1.3.0 or later on every server. They run in CI against the `valkey/valkey-bundle:9.2.0`
image. Locally, start the module servers with the submodule's `start-valkey-docker-modules.sh`, which starts one
standalone server (`:6389`) and a six-node cluster (`:8001` to `:8006`) in Docker:

```bash
IMAGE=valkey/valkey-bundle:9.2.0 ENGINE_VERSION=9.2 SEARCH_MODULE_ARGS="--emulate-release 1.3.0" \
  valkey-glide/utils/start-valkey-docker-modules.sh
source valkey-glide/.module-ci-local-scratch/endpoints.env

env standalone-endpoints="$MODULES_STANDALONE_ENDPOINT" cluster-endpoints="$MODULES_CLUSTER_ENDPOINTS" \
  task test:integration filter=ServerModules

docker rm -f valkey-modules-standalone valkey-modules-cluster-{8001..8006}
```

Docker and `valkey-cli` must be on `PATH`. On macOS, enable host networking in Docker Desktop (Settings > Resources >
Network > Enable host networking), or the containers start but their ports stay unreachable.

Before the first module test runs, the suite reads `MODULE LIST` and `CONFIG GET search.emulate-release` from every
server (each cluster node included). If the search module is absent, its tests are skipped. If the module is
present but older than Search 1.3, or `search.emulate-release` is below 1.3.0, every module test fails with a message
naming the server and the unmet value. The `valkey/valkey-bundle:9.1.3` image ships an older Search, so it fails this
check by design.

### IAM Authentication Tests

To run [IAM authentication tests](../tests/Valkey.Glide.IntegrationTests/IamAuthTests.cs) locally, set the following environment variables:

```bash
export AWS_ACCESS_KEY_ID=test_access_key
export AWS_SECRET_ACCESS_KEY=test_secret_key
export AWS_SESSION_TOKEN=test_session_token
```

If any of these environment variables are not set, IAM authentication tests will be skipped.

IAM auth requires TLS, so these tests run against the TLS-enabled fixture (`TlsServerFixture`), which starts the TLS test servers and trusts the harness CA automatically. No extra setup or `tls=true` flag is needed.

**Note:** The credential values shown above (`test_access_key`, etc.) are arbitrary placeholder strings. The AWS SDK uses them to generate an authentication token, but the local test server doesn't validate the token. These tests verify that the IAM authentication flow works correctly (token generation, connection establishment, and token refresh), not that the credentials are valid.

### DNS Tests

To run [DNS tests](../tests/Valkey.Glide.IntegrationTests/DnsTests.cs) locally:

1. Add the following entries to your hosts file:
   - Linux/macOS: `/etc/hosts`
   - Windows: `C:\Windows\System32\drivers\etc\hosts`

   ```text
   127.0.0.1 valkey.glide.test.tls.com
   127.0.0.1 valkey.glide.test.no_tls.com
   ::1 valkey.glide.test.tls.com
   ::1 valkey.glide.test.no_tls.com
   ```

2. Set the environment variable:

   ```bash
   export VALKEY_GLIDE_DNS_TESTS_ENABLED=1
   ```

If the environment variable is not set, DNS tests will be skipped.

### Test Coverage

This project includes support for measuring line and branch coverage,
including a coverage baseline and checks to ensure coverage does not decrease.
See [docs/coverage.md](coverage.md) for more details.

```bash
# Run tests with coverage.
task test coverage=true              # Run all tests with coverage
task test:unit coverage=true         # Unit tests with coverage
task test:integration coverage=true  # Integration tests with coverage

# Coverage commands
task coverage:install # Install coverage reporting tools
task coverage:report  # Generate HTML + JSON coverage reports
task coverage:check   # Compare measured coverage against baseline
task coverage:update  # Update the coverage baseline
task coverage:clean   # Remove coverage results and reports
```

## Documentation

- [Valkey GLIDE](<https://glide.valkey.io/getting-started/quickstart/?lang=c%23>) – Official Valkey GLIDE documentation for users, including quick start guides, tutorials, and how-to guides.
- [Contributing](contributing.md) – How to report issues and contribute changes.

## Guidelines

Process:

- [Commits](commits.md) – Requirements for commit messages, signoffs, and pull request titles.
- [GitHub Labels](github-labels.md) – Label scheme for issues and pull requests.
- [Reviewing and Merging Pull Requests](reviewing.md) – How pull requests are reviewed, merged, or
  closed.

Engineering:

- [API](api.md) – General principles for designing the public API.
- [Architecture](architecture.md) – How command methods send commands through the client to glide-core and back.
- [CI/CD Test Matrices](ci-cd.md) – How CI/CD test matrices and profiles are configured.
- [Code Coverage](coverage.md) – How to collect, report, and update test coverage baselines.
- [Command Methods](commands.md) – Guidelines for adding or changing command methods.
- [Documentation](documentation.md) – Guidelines for writing and editing documentation.
- [Glossary](glossary.md) – Definitions of terms to use throughout the codebase.
- [Options](options.md) – Guidelines for adding or updating options.
- [StackExchange.Redis Compatibility](stack-exchange.md) – Known differences from StackExchange.Redis.
- [Structure](structure.md) – Guidelines for organizing code.
- [Testing](testing.md) – Guidelines for unit tests of options, command builders and response converters.
- [Time](time.md) – Guidelines for durations and points in time.
- [TODOs](todos.md) – Format and checks for TODO comments.

## Benchmarking

Performance benchmarking for the C# client can be performed using [resp-bench](https://github.com/ikolomi/resp-bench), a multi-language benchmark suite for RESP protocol compatible databases. It supports Valkey GLIDE C# and StackExchange.Redis out of the box.

Refer to the [resp-bench README](https://github.com/ikolomi/resp-bench/blob/main/README.md) and [C# benchmark docs](https://github.com/ikolomi/resp-bench/blob/main/docs/BENCHMARKS_CSHARP.md) for setup and usage instructions.

## Community and Feedback

We encourage you to join our community to support, share feedback, and ask questions. You can approach us for anything on our Valkey Slack: [Join Valkey Slack](https://valkey.io/slack/).
