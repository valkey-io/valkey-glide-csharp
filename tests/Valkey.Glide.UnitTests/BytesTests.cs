// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

namespace Valkey.Glide.UnitTests;

/// <summary>
/// Tests for <see cref="Bytes"/>.
/// </summary>
public class BytesTests
{
    private static readonly byte[] B1 = [0x61, 0x62, 0x63];
    private static readonly byte[] B2 = [0x61, 0x62, 0x64];

    [Fact]
    public void Equal_ReturnsTrue()
    {
        Assert.True(Bytes.Equal(null, null));
        Assert.True(Bytes.Equal(B1, B1));
        Assert.True(Bytes.Equal(B1, [.. B1]));
    }

    [Fact]
    public void Equal_ReturnsFalse()
    {
        Assert.False(Bytes.Equal(null, []));
        Assert.False(Bytes.Equal([], null));
        Assert.False(Bytes.Equal(null, B1));
        Assert.False(Bytes.Equal(B1, B2));
    }

    [Fact]
    public void GetHashCode_ReturnsEqualHashes()
    {
        Assert.Equal(Bytes.GetHashCode(B1), Bytes.GetHashCode(B1));
        Assert.Equal(Bytes.GetHashCode(B1), Bytes.GetHashCode([.. B1]));
    }
}
