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
    #region Public Properties

    /// <summary>
    /// The time-to-live duration for the key. If not set, the key will persist indefinitely.
    /// </summary>
    /// <remarks>Mutually exclusive with <see cref="ExpireAt"/>.</remarks>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if the value is less than 1 millisecond.</exception>
    public TimeSpan? Ttl
    {
        get => TtlMs is { } ms ? TimeSpan.FromMilliseconds(ms) : null;
        set => TtlMs = value.HasValue ? ToPositiveULongMs(value.Value, nameof(Ttl)) : null;
    }

    /// <summary>
    /// The absolute expiration time for the key. If not set, the key will persist indefinitely.
    /// </summary>
    /// <remarks>Mutually exclusive with <see cref="Ttl"/>.</remarks>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if the value is less than 1 millisecond after the Unix epoch.</exception>
    public DateTimeOffset? ExpireAt
    {
        get => ExpireAtMs is { } ms ? DateTimeOffset.FromUnixTimeMilliseconds((long)ms) : null;
        set => ExpireAtMs = value.HasValue ? ToPositiveULongUnixMs(value.Value, nameof(ExpireAt)) : null;
    }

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

    #endregion
    #region Internal Properties

    /// <summary>
    /// The time-to-live in milliseconds.
    /// </summary>
    internal ulong? TtlMs { get; private set; }

    /// <summary>
    /// The absolute expiry as Unix time in milliseconds.
    /// </summary>
    internal ulong? ExpireAtMs { get; private set; }

    #endregion
    #region Internal Methods

    /// <summary>
    /// Creates the TTL argument for the RESTORE command.
    /// </summary>
    /// <returns>The TTL in milliseconds, the absolute expiry as Unix time in milliseconds, or 0 for no expiry.</returns>
    /// <exception cref="ArgumentException">Thrown if both Ttl and ExpireAt are set.</exception>
    internal ulong GetTtlMs()
        => TtlMs.HasValue && ExpireAtMs.HasValue
            ? throw new ArgumentException("Ttl and ExpireAt cannot be set at the same time.")
            : TtlMs ?? ExpireAtMs ?? 0;

    /// <summary>
    /// Creates the argument array for the RESTORE command (excluding TTL).
    /// </summary>
    /// <returns>A string array that holds the subcommands and their arguments.</returns>
    /// <exception cref="ArgumentException">Thrown if both IdleTime and Frequency are set.</exception>
    internal GlideString[] ToArgs()
    {
        List<GlideString> resultList = [];

        if (ExpireAtMs.HasValue)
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

    #endregion
}
