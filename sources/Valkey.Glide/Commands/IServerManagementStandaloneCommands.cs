// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

namespace Valkey.Glide.Commands;

// ATTENTION: Methods should only be added to this interface if they are implemented
// by both Valkey GLIDE clients and StackExchange.Redis databases. See docs/api.md for details.

// TODO #742: Rename to IServerManagementCommands.

/// <summary>
/// Server management commands for standalone clients.
/// </summary>
/// <seealso href="https://valkey.io/commands/#server">Valkey – Server Management Commands</seealso>
public interface IServerManagementStandaloneCommands;
