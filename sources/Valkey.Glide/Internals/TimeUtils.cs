// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

namespace Valkey.Glide.Internals;

/// <summary>
/// Time utility methods.
/// </summary>
internal static class TimeUtils
{
    #region To Uint

    private static readonly TimeSpan MinPositiveMs = TimeSpan.FromMilliseconds(1);
    private static readonly TimeSpan MaxUintMs = TimeSpan.FromMilliseconds(uint.MaxValue);

    /// <summary>
    /// Converts a <see cref="TimeSpan"/> to <see cref="uint"/> milliseconds.
    /// </summary>
    /// <param name="timeSpan">The time span to convert.</param>
    /// <param name="paramName">The name of the argument being validated.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown if <paramref name="timeSpan"/> is less than 1 millisecond or more than <see cref="uint.MaxValue"/> milliseconds.
    /// </exception>
    public static uint ToPositiveUintMs(TimeSpan timeSpan, string paramName)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(timeSpan, MinPositiveMs, paramName);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(timeSpan, MaxUintMs, paramName);

        // Use tick-based arithmetic to avoid floating-point precision loss.
        return (uint)(timeSpan.Ticks / TimeSpan.TicksPerMillisecond);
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
    /// Converts a <see cref="TimeSpan"/> to <see cref="ulong"/> milliseconds.
    /// </summary>
    /// <param name="timeSpan">The time span to convert.</param>
    /// <param name="paramName">The name of the argument being validated.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="timeSpan"/> is less than 1 millisecond.</exception>
    public static ulong ToPositiveULongMs(TimeSpan timeSpan, string paramName)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(timeSpan, MinPositiveMs, paramName);
        return ToULongMs(timeSpan, paramName);
    }

    /// <summary>
    /// Converts a <see cref="TimeSpan"/> to <see cref="ulong"/> milliseconds.
    /// </summary>
    /// <param name="timeSpan">The time span to convert.</param>
    /// <param name="paramName">The name of the argument being validated.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="timeSpan"/> is negative.</exception>
    public static ulong ToULongMs(TimeSpan timeSpan, string paramName)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(timeSpan, TimeSpan.Zero, paramName);

        // Round up a positive time span under 1 millisecond, since many commands treat
        // zero as an error (e.g. SET PX) or a special value (e.g. WAIT blocks forever).
        if (timeSpan > TimeSpan.Zero && timeSpan < MinPositiveMs)
        {
            return 1;
        }

        // Use tick-based arithmetic to avoid floating-point precision loss.
        return (ulong)(timeSpan.Ticks / TimeSpan.TicksPerMillisecond);
    }

    /// <summary>
    /// Converts a <see cref="DateTimeOffset"/> to <see cref="ulong"/> Unix time in milliseconds.
    /// </summary>
    /// <param name="timestamp">The timestamp to convert.</param>
    /// <param name="paramName">The name of the argument being validated.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="timestamp"/> is less than 1 millisecond after the Unix epoch.</exception>
    public static ulong ToPositiveULongUnixMs(DateTimeOffset timestamp, string paramName)
    {
        var unixMs = ToULongUnixMs(timestamp, paramName);
        ArgumentOutOfRangeException.ThrowIfZero(unixMs, paramName);
        return unixMs;
    }

    /// <summary>
    /// Converts a <see cref="DateTimeOffset"/> to <see cref="ulong"/> Unix time in milliseconds.
    /// </summary>
    /// <param name="timestamp">The timestamp to convert.</param>
    /// <param name="paramName">The name of the argument being validated.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="timestamp"/> is before the Unix epoch.</exception>
    public static ulong ToULongUnixMs(DateTimeOffset timestamp, string paramName)
    {
        var unixMs = timestamp.ToUnixTimeMilliseconds();
        ArgumentOutOfRangeException.ThrowIfNegative(unixMs, paramName);
        return (ulong)unixMs;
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
