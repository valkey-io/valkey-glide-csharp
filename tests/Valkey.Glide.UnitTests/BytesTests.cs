// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

namespace Valkey.Glide.UnitTests;

/// <summary>
/// Tests for <see cref="Bytes"/>.
/// </summary>
public class BytesTests
{
    [Fact]
    public void Equal_ReturnsTrue()
    {
        byte[] value = [0x61, 0x62, 0x63];

        Assert.True(Bytes.Equal(null, null));
        Assert.True(Bytes.Equal(value, value));
        Assert.True(Bytes.Equal([0x61, 0x62, 0x63], [0x61, 0x62, 0x63]));
    }

    [Fact]
    public void Equal_ReturnsFalse()
    {
        Assert.False(Bytes.Equal(null, []));
        Assert.False(Bytes.Equal([], null));
        Assert.False(Bytes.Equal(null, [0x61, 0x62, 0x63]));
        Assert.False(Bytes.Equal([0x61, 0x62, 0x63], [0x61, 0x62, 0x64]));
        Assert.False(Bytes.Equal([0x61, 0x62, 0x63], [0x61, 0x62]));
    }

    [Fact]
    public void GetHashCode_ReturnsEqualHashes()
        => Assert.Equal(Bytes.GetHashCode([0x61, 0x62, 0x63]), Bytes.GetHashCode([0x61, 0x62, 0x63]));
}
