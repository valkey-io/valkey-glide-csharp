// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using Valkey.Glide.Commands;

namespace Valkey.Glide;

// ATTENTION: Methods should only be added to this interface if they are implemented
// by StackExchange.Redis databases but NOT by Valkey GLIDE clients. Methods implemented
// by both should be added to ITransactionBaseCommands instead.
// See docs/api.md for details.

/// <summary>
/// Transaction commands for StackExchange.Redis databases.
/// </summary>
/// <seealso href="https://valkey.io/commands/#transactions">Valkey – Transaction Commands</seealso>
public partial interface IDatabaseAsync
{
    /// <inheritdoc cref="ITransactionBaseCommands.WatchAsync(IEnumerable{ValkeyKey})"/>
    /// <param name="flags">Command flags (currently not supported by GLIDE).</param>
    /// <exception cref="NotImplementedException">Thrown if <paramref name="flags"/> is not <see cref="CommandFlags.None"/>.</exception>
    Task WatchAsync(IEnumerable<ValkeyKey> keys, CommandFlags flags);

    /// <inheritdoc cref="ITransactionBaseCommands.UnwatchAsync()"/>
    /// <param name="flags">Command flags (currently not supported by GLIDE).</param>
    /// <exception cref="NotImplementedException">Thrown if <paramref name="flags"/> is not <see cref="CommandFlags.None"/>.</exception>
    Task UnwatchAsync(CommandFlags flags);

    /// <inheritdoc cref="ITransactionClusterCommands.UnwatchAsync(Route)"/>
    /// <param name="flags">Command flags (currently not supported by GLIDE).</param>
    /// <exception cref="NotImplementedException">Thrown if <paramref name="flags"/> is not <see cref="CommandFlags.None"/>.</exception>
    Task UnwatchAsync(Route route, CommandFlags flags);
}
