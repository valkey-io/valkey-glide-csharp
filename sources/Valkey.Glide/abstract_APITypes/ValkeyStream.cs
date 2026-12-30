// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

namespace Valkey.Glide;

// CA1711 bans the "Stream" suffix on types that do not extend Stream.
// Disable it because this type mirrors StackExchange.Redis.
#pragma warning disable CA1711

/// <summary>
/// Describes a Valkey Stream with an associated array of entries.
/// </summary>
public readonly struct ValkeyStream
{
#pragma warning restore CA1711

    internal ValkeyStream(ValkeyKey key, StreamEntry[] entries)
    {
        Key = key;
        Entries = entries;
    }

    /// <summary>
    /// The key for the stream.
    /// </summary>
    public ValkeyKey Key { get; }

    /// <summary>
    /// An array of entries contained within the stream.
    /// </summary>
    public StreamEntry[] Entries { get; }
}
