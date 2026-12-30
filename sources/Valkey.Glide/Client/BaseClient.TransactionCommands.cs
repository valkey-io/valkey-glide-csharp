// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using Valkey.Glide.Commands;
using Valkey.Glide.Internals;

namespace Valkey.Glide;

public abstract partial class BaseClient
{
    /// <inheritdoc cref="ITransactionBaseCommands.WatchAsync(IEnumerable{ValkeyKey})"/>
    public async Task WatchAsync(IEnumerable<ValkeyKey> keys)
        => _ = await Command(Request.Watch(keys));

    /// <inheritdoc cref="ITransactionBaseCommands.UnwatchAsync()"/>
    public async Task UnwatchAsync()
        => _ = await Command(Request.Unwatch());
}
