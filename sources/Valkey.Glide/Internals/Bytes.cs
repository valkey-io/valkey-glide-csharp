// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

namespace Valkey.Glide.Internals;

/// <summary>
/// Equality and hashing helpers for raw byte data.
/// </summary>
internal static class Bytes
{
    /// <summary>
    /// Returns whether two byte arrays have the same contents.
    /// </summary>
    /// <param name="x">The first byte array.</param>
    /// <param name="y">The second byte array.</param>
    /// <returns>
    /// <see langword="true"/> if both arrays are <see langword="null"/>, or neither is and they contain
    /// the same bytes; otherwise <see langword="false"/>.
    /// </returns>
    public static bool Equal(byte[]? x, byte[]? y)
        => ReferenceEquals(x, y)
            || (x is not null && y is not null && x.AsSpan().SequenceEqual(y));

    /// <summary>
    /// Returns a hash code for the content of a byte span.
    /// </summary>
    /// <param name="bytes">The bytes to hash.</param>
    /// <returns>A hash code that is equal for spans with the same content.</returns>
    public static int GetHashCode(ReadOnlySpan<byte> bytes)
    {
        var hash = new HashCode();
        hash.AddBytes(bytes);
        return hash.ToHashCode();
    }
}
