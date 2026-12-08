// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

namespace Valkey.Glide.UnitTests;

public class TimeUtilsTests
{
    // Valid values
    private static readonly TimeSpan MinPositiveMs = TimeSpan.FromMilliseconds(1);
    private static readonly TimeSpan HalfSec = TimeSpan.FromMilliseconds(500);
    private static readonly TimeSpan RoundDownToOneSec = TimeSpan.FromMilliseconds(1400);
    private static readonly TimeSpan RoundUpToTwoSecs = TimeSpan.FromMilliseconds(1500);
    private static readonly TimeSpan OneMin = TimeSpan.FromMinutes(1);
    private static readonly TimeSpan MaxUintMs = TimeSpan.FromMilliseconds(uint.MaxValue);
    private static readonly TimeSpan MaxUintSecs = TimeSpan.FromSeconds(uint.MaxValue);

    // Invalid values
    private static readonly TimeSpan Negative = TimeSpan.FromMilliseconds(-1);
    private static readonly TimeSpan Zero = TimeSpan.Zero;
    private static readonly TimeSpan LessThanMinPositiveMs = TimeSpan.FromTicks(TimeSpan.TicksPerMillisecond - 1);
    private static readonly TimeSpan GreaterThanMaxUintMs = TimeSpan.FromMilliseconds((double)uint.MaxValue + 1);
    private static readonly TimeSpan GreaterThanMaxUintSecs = TimeSpan.FromSeconds((double)uint.MaxValue + 1);

    [Fact]
    public void ToNonNegativeDoubleSecs()
    {
        Assert.Equal(0.0, TimeUtils.ToNonNegativeDoubleSecs(Zero, "p"));
        Assert.Equal(0.5, TimeUtils.ToNonNegativeDoubleSecs(HalfSec, "p"));
        Assert.Equal(1.5, TimeUtils.ToNonNegativeDoubleSecs(RoundUpToTwoSecs, "p"));

        _ = Assert.Throws<ArgumentOutOfRangeException>(() => TimeUtils.ToNonNegativeDoubleSecs(Negative, "p"));
    }

    [Fact]
    public void ToPositiveUintMs()
    {
        Assert.Equal(1u, TimeUtils.ToPositiveUintMs(MinPositiveMs, "p"));
        Assert.Equal(500u, TimeUtils.ToPositiveUintMs(HalfSec, "p"));
        Assert.Equal(1500u, TimeUtils.ToPositiveUintMs(RoundUpToTwoSecs, "p"));
        Assert.Equal(uint.MaxValue, TimeUtils.ToPositiveUintMs(MaxUintMs, "p"));

        _ = Assert.Throws<ArgumentOutOfRangeException>(() => TimeUtils.ToPositiveUintMs(Negative, "p"));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => TimeUtils.ToPositiveUintMs(Zero, "p"));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => TimeUtils.ToPositiveUintMs(LessThanMinPositiveMs, "p"));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => TimeUtils.ToPositiveUintMs(GreaterThanMaxUintMs, "p"));
    }

    [Fact]
    public void ToPositiveUintSecs()
    {
        Assert.Equal(1u, TimeUtils.ToPositiveUintSecs(RoundDownToOneSec, "p"));
        Assert.Equal(2u, TimeUtils.ToPositiveUintSecs(RoundUpToTwoSecs, "p"));
        Assert.Equal(uint.MaxValue, TimeUtils.ToPositiveUintSecs(MaxUintSecs, "p"));

        _ = Assert.Throws<ArgumentOutOfRangeException>(() => TimeUtils.ToPositiveUintSecs(Negative, "p"));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => TimeUtils.ToPositiveUintSecs(Zero, "p"));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => TimeUtils.ToPositiveUintSecs(HalfSec, "p"));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => TimeUtils.ToPositiveUintSecs(GreaterThanMaxUintSecs, "p"));
    }

    [Fact]
    public void ToPositiveULongMs()
    {
        Assert.Equal(1UL, TimeUtils.ToPositiveULongMs(MinPositiveMs, "p"));
        Assert.Equal(500UL, TimeUtils.ToPositiveULongMs(HalfSec, "p"));
        Assert.Equal(60_000UL, TimeUtils.ToPositiveULongMs(OneMin, "p"));

        _ = Assert.Throws<ArgumentOutOfRangeException>(() => TimeUtils.ToPositiveULongMs(Negative, "p"));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => TimeUtils.ToPositiveULongMs(Zero, "p"));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => TimeUtils.ToPositiveULongMs(LessThanMinPositiveMs, "p"));
    }

    [Fact]
    public void ToLongMs()
    {
        Assert.Equal(-60_000L, TimeUtils.ToLongMs(-OneMin));
        Assert.Equal(-1L, TimeUtils.ToLongMs(Negative));
        Assert.Equal(0L, TimeUtils.ToLongMs(Zero));
        Assert.Equal(500L, TimeUtils.ToLongMs(HalfSec));
        Assert.Equal(60_000L, TimeUtils.ToLongMs(OneMin));
    }

    [Fact]
    public void ToULongMs()
    {
        Assert.Equal(0UL, TimeUtils.ToULongMs(Zero, "p"));
        Assert.Equal(500UL, TimeUtils.ToULongMs(HalfSec, "p"));
        Assert.Equal(60_000UL, TimeUtils.ToULongMs(OneMin, "p"));

        _ = Assert.Throws<ArgumentOutOfRangeException>(() => TimeUtils.ToULongMs(Negative, "p"));
    }

    [Fact]
    public void ToPositiveULongSecs()
    {
        Assert.Equal(1UL, TimeUtils.ToPositiveULongSecs(RoundDownToOneSec, "p"));
        Assert.Equal(2UL, TimeUtils.ToPositiveULongSecs(RoundUpToTwoSecs, "p"));
        Assert.Equal(60UL, TimeUtils.ToPositiveULongSecs(OneMin, "p"));

        _ = Assert.Throws<ArgumentOutOfRangeException>(() => TimeUtils.ToPositiveULongSecs(Zero, "p"));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => TimeUtils.ToPositiveULongSecs(HalfSec, "p"));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => TimeUtils.ToPositiveULongSecs(Negative, "p"));
    }

    [Fact]
    public void ToULongSecs()
    {
        Assert.Equal(0UL, TimeUtils.ToULongSecs(Zero, "p"));
        Assert.Equal(1UL, TimeUtils.ToULongSecs(RoundDownToOneSec, "p"));
        Assert.Equal(2UL, TimeUtils.ToULongSecs(RoundUpToTwoSecs, "p"));
        Assert.Equal(60UL, TimeUtils.ToULongSecs(OneMin, "p"));

        _ = Assert.Throws<ArgumentOutOfRangeException>(() => TimeUtils.ToULongSecs(Negative, "p"));
    }
}
