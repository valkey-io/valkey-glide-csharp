// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

namespace Valkey.Glide.Internals;

/// <summary>
/// Time utility methods.
/// </summary>
internal static class TimeUtils
{
    #region To Uint

    private static readonly TimeSpan MaxUintMs = TimeSpan.FromMilliseconds(uint.MaxValue);

    /// <summary>
    /// Converts a <see cref="TimeSpan"/> to <see cref="uint"/> milliseconds, rounded up to the nearest millisecond.
    /// </summary>
    /// <param name="timeSpan">The time span to convert.</param>
    /// <param name="paramName">The name of the argument being validated.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown if <paramref name="timeSpan"/> is zero, negative, or more than <see cref="uint.MaxValue"/> milliseconds.
    /// </exception>
    public static uint ToPositiveUintMs(TimeSpan timeSpan, string paramName)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(timeSpan, TimeSpan.Zero, paramName);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(timeSpan, MaxUintMs, paramName);
        return (uint)ToULongMs(timeSpan, paramName);
    }

    /// <summary>
    /// Converts a <see cref="TimeSpan"/> to <see cref="uint"/> seconds, rounded to the nearest second.
    /// </summary>
    /// <param name="timeSpan">The time span to convert.</param>
    /// <param name="paramName">The name of the argument being validated.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="timeSpan"/> rounds to less than 1 second or more than <see cref="uint.MaxValue"/> seconds.</exception>
    public static uint ToPositiveUintSecs(TimeSpan timeSpan, string paramName)
    {
        var secs = Math.Round(timeSpan.TotalSeconds);

        ArgumentOutOfRangeException.ThrowIfLessThan(secs, 1, paramName);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(secs, uint.MaxValue, paramName);

        return (uint)secs;
    }

    #endregion
    #region To Long

    /// <summary>
    /// Converts a <see cref="TimeSpan"/> to <see cref="long"/> milliseconds.
    /// </summary>
    /// <param name="timeSpan">The time span to convert.</param>
    public static long ToLongMs(TimeSpan timeSpan)
        // Use tick-based arithmetic to avoid floating-point precision loss.
        => timeSpan.Ticks / TimeSpan.TicksPerMillisecond;

    #endregion
    #region To ULong

    /// <summary>
    /// Converts a <see cref="TimeSpan"/> to <see cref="ulong"/> milliseconds, rounded up to the nearest millisecond.
    /// </summary>
    /// <param name="timeSpan">The time span to convert.</param>
    /// <param name="paramName">The name of the argument being validated.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="timeSpan"/> is zero or negative.</exception>
    public static ulong ToPositiveULongMs(TimeSpan timeSpan, string paramName)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(timeSpan, TimeSpan.Zero, paramName);
        return ToULongMs(timeSpan, paramName);
    }

    /// <summary>
    /// Converts a <see cref="TimeSpan"/> to <see cref="ulong"/> milliseconds, rounded up to the nearest millisecond.
    /// </summary>
    /// <param name="timeSpan">The time span to convert.</param>
    /// <param name="paramName">The name of the argument being validated.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="timeSpan"/> is negative.</exception>
    public static ulong ToULongMs(TimeSpan timeSpan, string paramName)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(timeSpan, TimeSpan.Zero, paramName);

        // Round up, so that a positive time span is never sent as zero, which is often
        // a special value for commands (e.g. WAIT blocks forever). Use integer arithmetic
        // to avoid floating-point precision loss.

        var (quotient, remainder) = Math.DivRem(timeSpan.Ticks, TimeSpan.TicksPerMillisecond);
        return (ulong)(remainder > 0 ? quotient + 1 : quotient);
    }

    /// <summary>
    /// Converts a <see cref="DateTimeOffset"/> to <see cref="ulong"/> Unix time in milliseconds, rounded up to the nearest millisecond.
    /// </summary>
    /// <param name="timestamp">The timestamp to convert.</param>
    /// <param name="paramName">The name of the argument being validated.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="timestamp"/> is at or before the Unix epoch.</exception>
    public static ulong ToPositiveULongUnixMs(DateTimeOffset timestamp, string paramName)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(timestamp, DateTimeOffset.UnixEpoch, paramName);
        return ToPositiveULongMs(timestamp - DateTimeOffset.UnixEpoch, paramName);
    }

    /// <summary>
    /// Converts a <see cref="DateTimeOffset"/> to <see cref="ulong"/> Unix time in milliseconds, rounded up to the nearest millisecond.
    /// </summary>
    /// <param name="timestamp">The timestamp to convert.</param>
    /// <param name="paramName">The name of the argument being validated.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="timestamp"/> is before the Unix epoch.</exception>
    public static ulong ToULongUnixMs(DateTimeOffset timestamp, string paramName)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(timestamp, DateTimeOffset.UnixEpoch, paramName);
        return ToULongMs(timestamp - DateTimeOffset.UnixEpoch, paramName);
    }

    /// <summary>
    /// Converts a <see cref="TimeSpan"/> to <see cref="ulong"/> seconds, rounded to the nearest second.
    /// </summary>
    /// <param name="timeSpan">The time span to convert.</param>
    /// <param name="paramName">The name of the argument being validated.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="timeSpan"/> rounds to less than 1 second.</exception>
    public static ulong ToPositiveULongSecs(TimeSpan timeSpan, string paramName)
    {
        var secs = ToULongSecs(timeSpan, paramName);
        ArgumentOutOfRangeException.ThrowIfZero(secs, paramName);
        return secs;
    }

    /// <summary>
    /// Converts a <see cref="TimeSpan"/> to <see cref="ulong"/> seconds, rounded to the nearest second.
    /// </summary>
    /// <param name="timeSpan">The time span to convert.</param>
    /// <param name="paramName">The name of the argument being validated.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="timeSpan"/> is negative.</exception>
    public static ulong ToULongSecs(TimeSpan timeSpan, string paramName)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(timeSpan, TimeSpan.Zero, paramName);
        return (ulong)Math.Round(timeSpan.TotalSeconds);
    }

    #endregion
    #region To Double

    /// <summary>
    /// Converts a <see cref="TimeSpan"/> to <see cref="double"/> seconds.
    /// </summary>
    /// <param name="timeSpan">The time span to convert.</param>
    /// <param name="paramName">The name of the argument being validated.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="timeSpan"/> is negative.</exception>
    public static double ToNonNegativeDoubleSecs(TimeSpan timeSpan, string paramName)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(timeSpan, TimeSpan.Zero, paramName);
        return timeSpan.TotalSeconds;
    }

    #endregion
}
