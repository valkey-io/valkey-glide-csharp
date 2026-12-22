// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

namespace Valkey.Glide.Commands;

/// <summary>
/// Transaction commands for cluster clients.
/// </summary>
/// <seealso href="https://valkey.io/commands/#transactions">Valkey – Transaction Commands</seealso>
public interface ITransactionClusterCommands : ITransactionBaseCommands
{
    // TODO #755: Remove this redeclaration, which preserves binary compatibility with 1.x.
    /// <inheritdoc cref="ITransactionBaseCommands.UnwatchAsync"/>
    new Task UnwatchAsync();

    /// <summary>
    /// Flushes all the previously watched keys for a transaction.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/unwatch/">Valkey commands – UNWATCH</seealso>
    /// <param name="route">Specifies the routing configuration for the command. The client will route the
    /// command to the nodes defined by <paramref name="route"/>.</param>
    /// <exception cref="Errors.RequestException">Thrown if the command fails to execute on the server.</exception>
    /// <example>
    /// <code>
    /// await clusterClient.WatchAsync(["sampleKey"]);
    /// await clusterClient.UnwatchAsync(Route.AllPrimaries);
    /// // "sampleKey" is no longer watched on all primary nodes
    /// </code>
    /// </example>
    Task UnwatchAsync(Route route);
}
