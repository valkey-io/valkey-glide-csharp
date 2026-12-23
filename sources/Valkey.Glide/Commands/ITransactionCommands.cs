// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

namespace Valkey.Glide.Commands;

/// <summary>
/// Transaction commands for standalone clients.
/// </summary>
/// <seealso href="https://valkey.io/commands/#transactions">Valkey – Transaction Commands</seealso>
public interface ITransactionCommands : ITransactionBaseCommands
{
    // TODO #755: Remove this redeclaration, which preserves binary compatibility with 1.x.
    /// <inheritdoc cref="ITransactionBaseCommands.UnwatchAsync"/>
    new Task UnwatchAsync();
}
