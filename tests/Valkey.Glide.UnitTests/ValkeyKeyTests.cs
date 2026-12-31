// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using System.Text;

namespace Valkey.Glide.UnitTests;

/// <summary>
/// Tests for <see cref="ValkeyKey"/>.
/// </summary>
public class ValkeyKeyTests
{
    private const string S1 = "abc";
    private const string S2 = "abd";

    private static readonly byte[] B1 = Encoding.UTF8.GetBytes(S1);
    private static readonly byte[] B2 = Encoding.UTF8.GetBytes(S2);

    private static readonly ValkeyKey K1 = S1;
    private static readonly ValkeyKey K2 = S2;

    [Fact]
    public void Equals_ReturnsTrue()
    {
        Assert.True(default(ValkeyKey).Equals(default));
        Assert.True(K1.Equals(S1));
        Assert.True(K1.Equals((ValkeyKey)S1));
        Assert.True(K1.Equals((ValkeyKey)B1));
        Assert.True(((ValkeyKey)"").Equals((ValkeyKey)Array.Empty<byte>()));
        Assert.True(K1.Equals(((ValkeyKey)S1[2..]).Prepend(S1[..2])));
    }

    [Fact]
    public void Equals_ReturnsFalse()
    {
        Assert.False(default(ValkeyKey).Equals((ValkeyKey)""));
        Assert.False(((ValkeyKey)"").Equals(default));
        Assert.False(K1.Equals(K2));
        Assert.False(K1.Equals((ValkeyKey)S1[..2]));
        Assert.False(K1.Equals((ValkeyKey)B2));
    }

    [Fact]
    public void GetHashCode_ReturnsEqualHashes()
    {
        Assert.Equal(default(ValkeyKey).GetHashCode(), default(ValkeyKey).GetHashCode());
        Assert.Equal(K1.GetHashCode(), ((ValkeyKey)S1).GetHashCode());
        Assert.Equal(K1.GetHashCode(), ((ValkeyKey)B1).GetHashCode());
        Assert.Equal(((ValkeyKey)"").GetHashCode(), ((ValkeyKey)Array.Empty<byte>()).GetHashCode());
        Assert.Equal(K1.GetHashCode(), ((ValkeyKey)S1[2..]).Prepend(S1[..2]).GetHashCode());
    }
}
