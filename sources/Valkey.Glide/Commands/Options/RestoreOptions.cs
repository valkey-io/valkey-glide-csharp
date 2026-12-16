// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using static Valkey.Glide.Internals.TimeUtils;

namespace Valkey.Glide.Commands.Options;

/// <summary>
/// Optional arguments for the RESTORE command.
/// </summary>
/// <remarks>
/// <para>Expiry options (<see cref="Ttl"/> and <see cref="ExpireAt"/>) are mutually exclusive.</para>
/// <para>IDLETIME and FREQ modifiers cannot be set at the same time.</para>
/// <para>See <a href="https://valkey.io/commands/restore/">valkey.io</a></para>
/// </remarks>
public class RestoreOptions
{
    /// <summary>
    /// The time-to-live duration for the key. If not set, the key will persist indefinitely.
    /// </summary>
    /// <remarks>Mutually exclusive with <see cref="ExpireAt"/>.</remarks>
    public TimeSpan? Ttl { get; set; }

    /// <summary>
    /// The absolute expiration time for the key. If not set, the key will persist indefinitely.
    /// </summary>
    /// <remarks>Mutually exclusive with <see cref="Ttl"/>.</remarks>
    public DateTimeOffset? ExpireAt { get; set; }

    /// <summary>
    /// When true, replaces the key if it already exists.
    /// </summary>
    public bool Replace { get; set; }

    /// <summary>
    /// The idle time of the object in seconds (for eviction purposes).
    /// </summary>
    /// <remarks>Mutually exclusive with <see cref="Frequency"/>.</remarks>
    public long? IdleTime { get; set; }

    /// <summary>
    /// The frequency counter of the object (for LFU eviction).
    /// </summary>
    /// <remarks>Mutually exclusive with <see cref="IdleTime"/>.</remarks>
    public long? Frequency { get; set; }

    /// <summary>
    /// Creates the TTL argument for the RESTORE command.
    /// </summary>
    /// <returns>The TTL in milliseconds, the absolute expiry as Unix time in milliseconds, or 0 for no expiry.</returns>
    /// <exception cref="ArgumentException">Thrown if both Ttl and ExpireAt are set.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if Ttl is negative or ExpireAt is before the Unix epoch.</exception>
    internal ulong GetTtlMs()
    {
        if (Ttl.HasValue && ExpireAt.HasValue)
        {
            throw new ArgumentException("Ttl and ExpireAt cannot be set at the same time.");
        }

        if (Ttl.HasValue)
        {
            return ToULongMs(Ttl.Value, nameof(Ttl));
        }

        if (ExpireAt.HasValue)
        {
            return ToULongUnixMs(ExpireAt.Value, nameof(ExpireAt));
        }

        return 0;
    }

    /// <summary>
    /// Creates the argument array for the RESTORE command (excluding TTL).
    /// </summary>
    /// <returns>A string array that holds the subcommands and their arguments.</returns>
    /// <exception cref="ArgumentException">Thrown if both IdleTime and Frequency are set.</exception>
    internal GlideString[] ToArgs()
    {
        List<GlideString> resultList = [];

        if (ExpireAt.HasValue)
        {
            resultList.Add(ValkeyLiterals.ABSTTL);
        }

        if (Replace)
        {
            resultList.Add(ValkeyLiterals.REPLACE);
        }

        if (IdleTime.HasValue && Frequency.HasValue)
        {
            throw new ArgumentException("IdleTime and Frequency cannot be set at the same time.");
        }

        if (IdleTime.HasValue)
        {
            resultList.Add(ValkeyLiterals.IDLETIME);
            resultList.Add(IdleTime.Value.ToGlideString());
        }

        if (Frequency.HasValue)
        {
            resultList.Add(ValkeyLiterals.FREQ);
            resultList.Add(Frequency.Value.ToGlideString());
        }

        return [.. resultList];
    }
}
