// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using System.Threading.Channels;

using Valkey.Glide.Internals;

namespace Valkey.Glide;

// CA1711 bans the "Queue" suffix on types that do not extend Queue.
// Disable it because this type mirrors StackExchange.Redis.
#pragma warning disable CA1711

/// <summary>
/// Represents a message queue of ordered pub/sub notifications.
/// Compatible with StackExchange.Redis <c>ChannelMessageQueue</c>.
/// </summary>
public sealed class ChannelMessageQueue : IAsyncEnumerable<ChannelMessage>
{
#pragma warning restore CA1711

    #region Private Fields

    private static readonly UnboundedChannelOptions UnboundedOptions = new()
    {
        SingleWriter = true,
        SingleReader = false,
        AllowSynchronousContinuations = false,
    };

    private readonly Channel<ChannelMessage> _queue;
    private Subscriber? _parent;
    private Delegate? _onMessageHandler;
    private ChannelMessageQueue? _next;

    #endregion
    #region Constructors

    internal ChannelMessageQueue(in ValkeyChannel channel, Subscriber parent)
    {
        Channel = channel;
        _parent = parent;
        _queue = System.Threading.Channels.Channel.CreateUnbounded<ChannelMessage>(UnboundedOptions);
    }

    #endregion
    #region Public Properties

    /// <summary>
    /// The Channel that was subscribed for this queue.
    /// </summary>
    public ValkeyChannel Channel { get; }

    /// <summary>
    /// An awaitable task the indicates completion of the queue (including drain of data).
    /// </summary>
    public Task Completion => _queue.Reader.Completion;

    #endregion
    #region Public Methods

    /// <inheritdoc/>
    public override string? ToString() => (string?)Channel;

    /// <summary>
    /// Consume a message from the channel.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token for the read operation.</param>
    public ValueTask<ChannelMessage> ReadAsync(CancellationToken cancellationToken = default)
        => _queue.Reader.ReadAsync(cancellationToken);

    /// <summary>
    /// Attempt to synchronously consume a message from the channel.
    /// </summary>
    /// <param name="item">When successful, the message that was consumed.</param>
    public bool TryRead(out ChannelMessage item) => _queue.Reader.TryRead(out item);

    /// <summary>
    /// Attempt to query the backlog length of the queue.
    /// </summary>
    /// <param name="count">When successful, the number of pending messages in the queue.</param>
    public bool TryGetCount(out int count)
    {
        var reader = _queue.Reader;
        if (reader.CanCount)
        {
            count = reader.Count;
            return true;
        }

        count = default;
        return false;
    }

    /// <summary>
    /// Create a message loop that processes messages sequentially.
    /// </summary>
    /// <param name="handler">The synchronous handler invoked for each message.</param>
    public void OnMessage(Action<ChannelMessage> handler)
    {
        AssertOnMessage(handler);
        _ = ThreadPool.QueueUserWorkItem(state => _ = ((ChannelMessageQueue)state!).OnMessageSyncCore(), this);
    }

    /// <summary>
    /// Create a message loop that processes messages sequentially.
    /// </summary>
    /// <param name="handler">The asynchronous handler invoked for each message.</param>
    public void OnMessage(Func<ChannelMessage, Task> handler)
    {
        AssertOnMessage(handler);
        _ = ThreadPool.QueueUserWorkItem(state => _ = ((ChannelMessageQueue)state!).OnMessageAsyncCore(), this);
    }

    /// <summary>
    /// Stop receiving messages on this channel.
    /// </summary>
    /// <param name="flags">Command flags (currently not supported by GLIDE).</param>
    /// <exception cref="NotImplementedException">Thrown if <paramref name="flags"/> is not <see cref="CommandFlags.None"/>.</exception>
    public void Unsubscribe(CommandFlags flags = CommandFlags.None)
        => UnsubscribeAsync(flags).GetAwaiter().GetResult();

    /// <summary>
    /// Stop receiving messages on this channel.
    /// </summary>
    /// <param name="flags">Command flags (currently not supported by GLIDE).</param>
    /// <exception cref="NotImplementedException">Thrown if <paramref name="flags"/> is not <see cref="CommandFlags.None"/>.</exception>
    public async Task UnsubscribeAsync(CommandFlags flags = CommandFlags.None)
    {
        GuardClauses.ThrowIfCommandFlags(flags);

        var parent = _parent;
        _parent = null;

        if (parent != null)
        {
            await parent.UnsubscribeAsync(this);
        }

        _ = _queue.Writer.TryComplete();
    }

    /// <inheritdoc/>
    public async IAsyncEnumerator<ChannelMessage> GetAsyncEnumerator(CancellationToken cancellationToken = default)
    {
        while (await _queue.Reader.WaitToReadAsync(cancellationToken).ConfigureAwait(false))
        {
            while (_queue.Reader.TryRead(out var item))
            {
                yield return item;
            }
        }
    }

    #endregion
    #region Internal Methods

    internal static void Combine(ref ChannelMessageQueue? head, ChannelMessageQueue queue)
    {
        if (queue != null)
        {
            ChannelMessageQueue? old;
            do
            {
                old = Volatile.Read(ref head);
                queue._next = old;
            }
            while (Interlocked.CompareExchange(ref head, queue, old) != old);
        }
    }

    internal static void Remove(ref ChannelMessageQueue? head, ChannelMessageQueue queue)
    {
        if (queue is null)
        {
            return;
        }

        bool found;
        do
        {
            var current = Volatile.Read(ref head);
            if (current == null)
            {
                return;
            }

            if (current == queue)
            {
                found = true;
                if (Interlocked.CompareExchange(ref head, Volatile.Read(ref current._next), current) == current)
                {
                    return;
                }
            }
            else
            {
                ChannelMessageQueue? previous = current;
                current = Volatile.Read(ref previous._next);
                found = false;
                do
                {
                    if (current == queue)
                    {
                        found = true;
                        if (Interlocked.CompareExchange(ref previous._next, Volatile.Read(ref current._next), current) == current)
                        {
                            return;
                        }

                        break;
                    }

                    previous = current;
                    current = Volatile.Read(ref previous!._next);
                }
                while (current != null);
            }
        }
        while (found);
    }

    internal static int Count(ref ChannelMessageQueue? head)
    {
        var current = Volatile.Read(ref head);
        int count = 0;
        while (current != null)
        {
            count++;
            current = Volatile.Read(ref current._next);
        }

        return count;
    }

    internal static void WriteAll(ref ChannelMessageQueue head, in ValkeyChannel channel, in ValkeyValue message)
    {
        var current = Volatile.Read(ref head);
        while (current != null)
        {
            current.Write(channel, message);
            current = Volatile.Read(ref current._next);
        }
    }

    internal static void MarkAllCompleted(ref ChannelMessageQueue? head)
    {
        var current = Interlocked.Exchange(ref head, null);
        while (current != null)
        {
            current._parent = null;
            _ = current._queue.Writer.TryComplete();
            current = Volatile.Read(ref current._next);
        }
    }

    internal void Write(in ValkeyChannel channel, in ValkeyValue value)
    {
        var writer = _queue.Writer;
        _ = writer.TryWrite(new ChannelMessage(this, channel, value));
    }

    #endregion
    #region Private Methods

    private void AssertOnMessage(Delegate handler)
    {
        if (handler == null)
        {
            throw new ArgumentNullException(nameof(handler));
        }

        if (Interlocked.CompareExchange(ref _onMessageHandler, handler, null) != null)
        {
            throw new InvalidOperationException("Only a single " + nameof(OnMessage) + " is allowed");
        }
    }

    private async Task OnMessageSyncCore()
    {
        var handler = (Action<ChannelMessage>?)_onMessageHandler;
        while (!Completion.IsCompleted)
        {
            ChannelMessage next;
            try
            {
                if (!TryRead(out next))
                {
                    next = await ReadAsync().ConfigureAwait(false);
                }
            }
            catch (ChannelClosedException) { break; }
            catch { break; }

            try { handler?.Invoke(next); }
            catch { }
        }
    }

    private async Task OnMessageAsyncCore()
    {
        var handler = (Func<ChannelMessage, Task>?)_onMessageHandler;
        while (!Completion.IsCompleted)
        {
            ChannelMessage next;
            try
            {
                if (!TryRead(out next))
                {
                    next = await ReadAsync().ConfigureAwait(false);
                }
            }
            catch (ChannelClosedException) { break; }
            catch { break; }

            try
            {
                var task = handler?.Invoke(next);
                if (task != null && task.Status != TaskStatus.RanToCompletion)
                {
                    await task.ConfigureAwait(false);
                }
            }
            catch { }
        }
    }

    #endregion
}
