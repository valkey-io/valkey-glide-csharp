// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using System.Collections.Concurrent;

namespace Valkey.Glide.Internals;

internal class MessageContainer(BaseClient client) : IDisposable
{
    #region Private Fields

    private readonly List<Message> _messages = [];
    private readonly ConcurrentQueue<Message> _availableMessages = new();
    private readonly BaseClient _client = client;
    private volatile bool _disposed;

    #endregion
    #region Public Methods

    /// <inheritdoc/>
    public void Dispose()
    {
        lock (_messages)
        {
            _disposed = true;

            // Pairs with the barrier in GetMessageForCall (see there).
            Interlocked.MemoryBarrier();

            // Complete all pending messages with TaskCanceledException so awaiting callers unblock.
            List<Message> incompleteMessages = [.. _messages.Where(message => !message.IsCompleted)];

            if (incompleteMessages.Count > 0)
            {
                Logger.Log(Level.Error, GetType().Name, $"Client is closing, but there are {incompleteMessages.Count} ongoing requests");
            }

            foreach (Message message in incompleteMessages)
            {
                try
                {
                    message.SetException(new TaskCanceledException($"Client {_client} closed"));
                }
                catch (Exception ex)
                {
                    Logger.Log(Level.Warn, GetType().Name, $"Failed to cancel pending request during dispose: {ex.Message}");
                }
            }
        }
    }

    #endregion
    #region Internal Methods

    internal Message GetMessage(int index) => _messages[index];

    internal Message GetMessageForCall()
    {
        // Throw before taking a message, so that calls after Dispose leave the messages alone.
        ObjectDisposedException.ThrowIf(_disposed, _client);
        Message message = GetFreeMessage();
        message.SetupTask(_client);

        // Dispose may have run since the check above, and its sweep skips a message that was not
        // set up yet. With the barriers, either the sweep sees this message as pending and cancels
        // it, or this read sees that the container is disposed.
        Interlocked.MemoryBarrier();
        if (_disposed)
        {
            message.SetException(new TaskCanceledException($"Client {_client} closed"));
            ObjectDisposedException.ThrowIf(true, _client);
        }

        return message;
    }

    internal void ReturnFreeMessage(Message message)
    {
        // Once disposed, drop the message instead of reusing it: native code may still answer a
        // message that Dispose cancelled.
        if (!_disposed)
        {
            _availableMessages.Enqueue(message);
        }
    }

    #endregion
    #region Private Methods

    private Message GetFreeMessage()
    {
        if (!_availableMessages.TryDequeue(out Message? message))
        {
            lock (_messages)
            {
                int index = _messages.Count;
                message = new Message(index, this);
                _messages.Add(message);
            }
        }

        return message;
    }

    #endregion
}
