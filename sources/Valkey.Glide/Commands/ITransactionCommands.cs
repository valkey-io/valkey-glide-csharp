// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

namespace Valkey.Glide.Commands;

/// <summary>
/// Transaction commands for standalone clients.
/// </summary>
/// <remarks>
/// Intentionally empty — no standalone-only transaction commands.
/// Shared methods are on <see cref="ITransactionBaseCommands"/>.
/// </remarks>
/// <seealso href="https://valkey.io/commands/#transactions">Valkey – Transaction Commands</seealso>
public interface ITransactionCommands : ITransactionBaseCommands;
