// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using System.Collections.Concurrent;
using System.Runtime.CompilerServices;

namespace Valkey.Glide;

// TODO #787: Replace PubSubMessageQueue with ChannelReader<PubSubMessage>.
// CA1711 bans the "Queue" suffix on types that do not extend Queue.
// Disable it because renaming this public type would break the public API.
#pragma warning disable CA1711

/// <summary>
/// Thread-safe queue for PubSub messages with async support.
/// Provides both blocking and non-blocking message retrieval methods.
/// </summary>
public sealed class PubSubMessageQueue : IDisposable
{
#pragma warning restore CA1711

    private readonly ConcurrentQueue<PubSubMessage> _messages;
    private readonly SemaphoreSlim _messageAvailable;
    private readonly CancellationTokenSource _disposalCts;
    private readonly object _lock = new();
    private volatile bool _disposed;

    /// <summary>
    /// Initializes a new instance of the <see cref="PubSubMessageQueue"/> class.
    /// </summary>
    public PubSubMessageQueue()
    {
        _messages = new ConcurrentQueue<PubSubMessage>();
        _messageAvailable = new SemaphoreSlim(0);
        _disposalCts = new CancellationTokenSource();
    }

    /// <summary>
    /// Gets the current number of queued messages.
    /// </summary>
    public int Count => _messages.Count;

    /// <summary>
    /// Try to get a message from the queue without blocking.
    /// </summary>
    /// <param name="message">The retrieved message, or null if no message is available.</param>
    /// <returns>true if a message was retrieved; otherwise, false.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the queue has been disposed.</exception>
    public bool TryGetMessage(out PubSubMessage? message)
    {
        ThrowIfDisposed();

        if (_messages.TryDequeue(out message))
        {
            // Consume one semaphore count since we dequeued a message
            _ = _messageAvailable.Wait(0);
            return true;
        }

        message = null;
        return false;
    }

    /// <summary>
    /// Waits for and retrieves a message from the queue.
    /// </summary>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The retrieved message.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the queue has been disposed.</exception>
    /// <exception cref="OperationCanceledException">Thrown if the operation is cancelled.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the queue is in an inconsistent state.</exception>
    public async Task<PubSubMessage> GetMessageAsync(CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();

        // Combine user cancellation with disposal cancellation
        using CancellationTokenSource combined = CancellationTokenSource.CreateLinkedTokenSource(
            cancellationToken,
            _disposalCts.Token);

        try
        {
            // Wait for a message to be available
            await _messageAvailable.WaitAsync(combined.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (_disposalCts.Token.IsCancellationRequested)
        {
            // Convert disposal cancellation to ObjectDisposedException for consistent API
            throw new ObjectDisposedException(nameof(PubSubMessageQueue));
        }

        // Check if disposed after waiting (additional safety check)
        ThrowIfDisposed();

        // Try to dequeue the message
        if (_messages.TryDequeue(out PubSubMessage? message))
        {
            return message;
        }

        // This should not happen under normal circumstances, but handle it gracefully
        throw new InvalidOperationException("Message queue is in an inconsistent state");
    }

    /// <summary>
    /// Get an async enumerable for continuous message processing.
    /// </summary>
    /// <param name="cancellationToken">Token to cancel the enumeration.</param>
    /// <returns>An async enumerable that yields messages as they become available.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the queue has been disposed.</exception>
    public async IAsyncEnumerable<PubSubMessage> GetMessagesAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        while (!_disposed && !cancellationToken.IsCancellationRequested)
        {
            PubSubMessage message;
            try
            {
                message = await GetMessageAsync(cancellationToken).ConfigureAwait(false);
            }
            catch (ObjectDisposedException)
            {
                // Queue was disposed, exit enumeration
                yield break;
            }
            catch (OperationCanceledException)
            {
                // Operation was cancelled, exit enumeration
                yield break;
            }

            yield return message;
        }
    }

    /// <summary>
    /// Releases all resources used by the <see cref="PubSubMessageQueue"/>.
    /// </summary>
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        lock (_lock)
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
        }

        // Cancel all waiting operations - this wakes up ALL waiting threads immediately
        try
        {
            _disposalCts.Cancel();
        }
        catch (ObjectDisposedException)
        {
            // CancellationTokenSource was already disposed, ignore
        }

        // Give cancellation a moment to propagate before disposing resources
        // This ensures waiting tasks have time to observe the cancellation
        Thread.Sleep(10);

        // Dispose resources
        _messageAvailable.Dispose();
        _disposalCts.Dispose();
    }

    /// <summary>
    /// Enqueue a message to the queue.
    /// This method is intended for internal use by the PubSub message handler.
    /// </summary>
    /// <param name="message">The message to enqueue.</param>
    /// <exception cref="ArgumentNullException">Thrown if message is null.</exception>
    /// <exception cref="ObjectDisposedException">Thrown if the queue has been disposed.</exception>
    internal void EnqueueMessage(PubSubMessage message)
    {
        ArgumentNullException.ThrowIfNull(message);
        ThrowIfDisposed();

        _messages.Enqueue(message);
        _ = _messageAvailable.Release();
    }

    /// <summary>
    /// Throws an ObjectDisposedException if the queue has been disposed.
    /// </summary>
    /// <exception cref="ObjectDisposedException">Thrown if the queue has been disposed.</exception>
    private void ThrowIfDisposed()
    {
        if (_disposed)
        {
            throw new ObjectDisposedException(nameof(PubSubMessageQueue));
        }
    }
}
