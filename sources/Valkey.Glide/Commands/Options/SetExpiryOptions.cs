// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using Valkey.Glide.Internals;

namespace Valkey.Glide.Commands.Options;

/// <summary>
/// The options for a command to set the value and expiry for a field or key.
/// </summary>
/// <seealso href="https://valkey.io/commands/set/"/>
/// <seealso href="https://valkey.io/commands/hsetex/"/>
public sealed class SetExpiryOptions
{
    #region Constructors

    private SetExpiryOptions(ulong? durationMs = null, ulong? timestampMs = null)
    {
        DurationMs = durationMs;
        TimestampMs = timestampMs;
    }

    #endregion
    #region Internal Properties

    /// <summary>
    /// The expiry duration to set in milliseconds.
    /// </summary>
    internal ulong? DurationMs { get; }

    /// <summary>
    /// The expiry timestamp to set as Unix time in milliseconds.
    /// </summary>
    internal ulong? TimestampMs { get; }

    #endregion
    #region Public Methods

    /// <summary>
    /// Set expiry to a duration from now (EX/PX).
    /// </summary>
    /// <param name="duration">The duration until expiry.</param>
    /// <returns>A new <see cref="SetExpiryOptions"/> instance.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="duration"/> is less than 1 millisecond.</exception>
    public static SetExpiryOptions ExpireIn(TimeSpan duration)
        => new(durationMs: TimeUtils.ToPositiveULongMs(duration, nameof(duration)));

    /// <summary>
    /// Set expiry to a timestamp (EXAT/PXAT).
    /// </summary>
    /// <param name="timestamp">The expiry timestamp.</param>
    /// <returns>A new <see cref="SetExpiryOptions"/> instance.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="timestamp"/> is less than 1 millisecond after the Unix epoch.</exception>
    public static SetExpiryOptions ExpireAt(DateTimeOffset timestamp)
        => new(timestampMs: TimeUtils.ToPositiveULongUnixMs(timestamp, nameof(timestamp)));

    /// <summary>
    /// Retain existing expiry (KEEPTTL).
    /// </summary>
    /// <returns>A new <see cref="SetExpiryOptions"/> instance.</returns>
    public static SetExpiryOptions KeepTimeToLive() => new();

    #endregion
    #region Internal Methods

    /// <summary>
    /// Converts to command arguments.
    /// </summary>
    internal GlideString[] ToArgs()
    {
        if (DurationMs.HasValue)
        {
            return [ValkeyLiterals.PX, DurationMs.Value.ToGlideString()];
        }

        if (TimestampMs.HasValue)
        {
            return [ValkeyLiterals.PXAT, TimestampMs.Value.ToGlideString()];
        }

        return [ValkeyLiterals.KEEPTTL];
    }

    #endregion
}
