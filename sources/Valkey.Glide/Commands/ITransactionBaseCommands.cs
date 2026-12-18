// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

namespace Valkey.Glide.Commands;

// ATTENTION: Methods should only be added to this interface if they are implemented
// by both Valkey GLIDE clients and StackExchange.Redis databases. See docs/api.md for details.

/// <summary>
/// Transaction commands for clients.
/// </summary>
/// <seealso href="https://valkey.io/commands/#transactions">Valkey – Transaction Commands</seealso>
public interface ITransactionBaseCommands
{
    /// <summary>
    /// Marks the given keys to be watched for conditional execution of a transaction. Transactions
    /// will only execute commands if the watched keys are not modified before execution of the
    /// transaction. Keys that do not exist are watched as if they were empty.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/watch/">Valkey commands – WATCH</seealso>
    /// <param name="keys">The keys to watch.</param>
    /// <exception cref="Errors.RequestException">Thrown if the command fails to execute on the server.</exception>
    /// <example>
    /// <code>
    /// await client.WatchAsync(["sampleKey"]);
    ///
    /// // Execute transaction
    /// var batch = new Batch(true)
    ///     .SetAsync("sampleKey", "foobar");
    /// var transactionResult = await client.Exec(batch, false);
    /// // transactionResult is not null if transaction executed successfully
    ///
    /// // Watch key again
    /// await client.WatchAsync(["sampleKey"]);
    /// var batch2 = new Batch(true)
    ///     .SetAsync("sampleKey", "foobar");
    /// // Modify the watched key from another client/connection
    /// await client.SetAsync("sampleKey", "hello world");
    /// var transactionResult2 = await client.Exec(batch2, true);
    /// // transactionResult2 is null because the watched key was modified
    /// </code>
    /// </example>
    /// <remarks>
    /// <para>In cluster mode, if keys in <paramref name="keys"/> map to different hash slots, the command
    /// will be split across these slots and executed separately for each. This means the command
    /// is atomic only at the slot level. If one or more slot-specific requests fail, the entire
    /// call will return the first encountered error, even though some requests may have succeeded
    /// while others did not. If this behavior impacts your application logic, consider splitting
    /// the request into sub-requests per slot to ensure atomicity.</para>
    /// </remarks>
    Task WatchAsync(IEnumerable<ValkeyKey> keys);

    /// <summary>
    /// Flushes all the previously watched keys for a transaction.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/unwatch/">Valkey commands – UNWATCH</seealso>
    /// <exception cref="Errors.RequestException">Thrown if the command fails to execute on the server.</exception>
    /// <example>
    /// <code>
    /// await client.WatchAsync(["sampleKey"]);
    /// await client.UnwatchAsync();
    /// // "sampleKey" is no longer watched
    /// </code>
    /// </example>
    /// <remarks>
    /// In cluster mode, the command is sent to all primary nodes.
    /// </remarks>
    Task UnwatchAsync();
}
