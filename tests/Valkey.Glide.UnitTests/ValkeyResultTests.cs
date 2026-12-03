// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

namespace Valkey.Glide.UnitTests;

public class ValkeyResultTests
{
    // Scalars
    private static readonly ValkeyResult Nil = ValkeyResult.Create(ValkeyValue.Null);
    private static readonly ValkeyResult String = ValkeyResult.Create((ValkeyValue)"hello");
    private static readonly ValkeyResult Integer = ValkeyResult.Create((ValkeyValue)42L);

    // Arrays
    private static readonly ValkeyResult NilArray = ValkeyResult.Create((ValkeyValue[])null!);
    private static readonly ValkeyResult EmptyArray = ValkeyResult.Create(System.Array.Empty<ValkeyValue>());
    private static readonly ValkeyResult OneElementArray = ValkeyResult.Create([(ValkeyValue)"only"]);
    private static readonly ValkeyResult TwoElementArray = ValkeyResult.Create([(ValkeyValue)"a", (ValkeyValue)"b"]);

    [Fact]
    public void IsNull_ReturnsExpected()
    {
        Assert.True(Nil.IsNull);
        Assert.False(String.IsNull);
        Assert.False(Integer.IsNull);

        Assert.True(NilArray.IsNull);
        Assert.False(EmptyArray.IsNull);
        Assert.False(OneElementArray.IsNull);
        Assert.False(TwoElementArray.IsNull);
    }

    [Fact]
    public void Cast_ToString_ReturnsExpected()
    {
        Assert.Null((string?)Nil);
        Assert.Equal("hello", (string?)String);
        Assert.Equal("42", (string?)Integer);

        _ = Assert.Throws<InvalidCastException>(() => (string?)TwoElementArray);
    }

    [Fact]
    public void Cast_ToByteArray_ReturnsExpected()
    {
        Assert.Null((byte[]?)Nil);
        Assert.Equal("hello"u8.ToArray(), (byte[]?)String);
        Assert.Equal("42"u8.ToArray(), (byte[]?)Integer);

        _ = Assert.Throws<InvalidCastException>(() => (byte[]?)TwoElementArray);
    }

    [Fact]
    public void Cast_ToDouble_ReturnsExpected()
    {
        Assert.Equal(0d, (double)Nil);
        _ = Assert.Throws<InvalidCastException>(() => (double)String);
        Assert.Equal(42d, (double)Integer);

        _ = Assert.Throws<InvalidCastException>(() => (double)TwoElementArray);
    }

    [Fact]
    public void Cast_ToLong_ReturnsExpected()
    {
        Assert.Equal(0L, (long)Nil);
        _ = Assert.Throws<InvalidCastException>(() => (long)String);
        Assert.Equal(42L, (long)Integer);

        _ = Assert.Throws<InvalidCastException>(() => (long)TwoElementArray);
    }

    [Fact]
    public void Cast_ToULong_ReturnsExpected()
    {
        Assert.Equal(0UL, (ulong)Nil);
        _ = Assert.Throws<InvalidCastException>(() => (ulong)String);
        Assert.Equal(42UL, (ulong)Integer);

        _ = Assert.Throws<InvalidCastException>(() => (ulong)TwoElementArray);
    }

    [Fact]
    public void Cast_ToInt_ReturnsExpected()
    {
        Assert.Equal(0, (int)Nil);
        _ = Assert.Throws<InvalidCastException>(() => (int)String);
        Assert.Equal(42, (int)Integer);

        _ = Assert.Throws<InvalidCastException>(() => (int)TwoElementArray);
    }

    [Fact]
    public void Cast_ToBool_ReturnsExpected()
    {
        Assert.False((bool)Nil);
        _ = Assert.Throws<InvalidCastException>(() => (bool)String);
        _ = Assert.Throws<InvalidCastException>(() => (bool)Integer);

        _ = Assert.Throws<InvalidCastException>(() => (bool)TwoElementArray);
    }

    [Fact]
    public void Cast_ToValkeyValue_ReturnsExpected()
    {
        Assert.Equal(ValkeyValue.Null, (ValkeyValue)Nil);
        Assert.Equal((ValkeyValue)"hello", (ValkeyValue)String);
        Assert.Equal((ValkeyValue)42L, (ValkeyValue)Integer);

        _ = Assert.Throws<InvalidCastException>(() => (ValkeyValue)TwoElementArray);
    }

    [Fact]
    public void Cast_ToValkeyKey_ReturnsExpected()
    {
        Assert.Equal(default, (ValkeyKey)Nil);
        Assert.Equal((ValkeyKey)"hello", (ValkeyKey)String);
        Assert.Equal((ValkeyKey)"42", (ValkeyKey)Integer);

        _ = Assert.Throws<InvalidCastException>(() => (ValkeyKey)TwoElementArray);
    }

    [Fact]
    public void Cast_ToNullableDouble_ReturnsExpected()
    {
        Assert.Null((double?)Nil);
        _ = Assert.Throws<InvalidCastException>(() => (double?)String);
        Assert.Equal(42d, (double?)Integer);

        _ = Assert.Throws<InvalidCastException>(() => (double?)TwoElementArray);
    }

    [Fact]
    public void Cast_ToNullableLong_ReturnsExpected()
    {
        Assert.Null((long?)Nil);
        _ = Assert.Throws<InvalidCastException>(() => (long?)String);
        Assert.Equal(42L, (long?)Integer);

        _ = Assert.Throws<InvalidCastException>(() => (long?)TwoElementArray);
    }

    [Fact]
    public void Cast_ToNullableULong_ReturnsExpected()
    {
        Assert.Null((ulong?)Nil);
        _ = Assert.Throws<InvalidCastException>(() => (ulong?)String);
        Assert.Equal(42UL, (ulong?)Integer);

        _ = Assert.Throws<InvalidCastException>(() => (ulong?)TwoElementArray);
    }

    [Fact]
    public void Cast_ToNullableInt_ReturnsExpected()
    {
        Assert.Null((int?)Nil);
        _ = Assert.Throws<InvalidCastException>(() => (int?)String);
        Assert.Equal(42, (int?)Integer);

        _ = Assert.Throws<InvalidCastException>(() => (int?)TwoElementArray);
    }

    [Fact]
    public void Cast_ToNullableBool_ReturnsExpected()
    {
        Assert.Null((bool?)Nil);
        _ = Assert.Throws<InvalidCastException>(() => (bool?)String);
        _ = Assert.Throws<InvalidCastException>(() => (bool?)Integer);

        _ = Assert.Throws<InvalidCastException>(() => (bool?)TwoElementArray);
    }

    [Fact]
    public void Cast_ToStringArray_ReturnsExpected()
    {
        Assert.Null((string?[]?)NilArray);
        Assert.Empty(((string?[]?)EmptyArray)!);
        Assert.Equal(["only"], ((string?[]?)OneElementArray)!);
        Assert.Equal(["a", "b"], ((string?[]?)TwoElementArray)!);

        Assert.Equal(["hello"], ((string?[]?)String)!);
    }

    [Fact]
    public void Cast_ToByteArrayArray_ReturnsExpected()
    {
        Assert.Null((byte[]?[]?)NilArray);
        Assert.Empty(((byte[]?[]?)EmptyArray)!);
        Assert.Equal(["only"u8.ToArray()], (byte[]?[]?)OneElementArray);
        Assert.Equal(["a"u8.ToArray(), "b"u8.ToArray()], (byte[]?[]?)TwoElementArray);

        Assert.Equal(["hello"u8.ToArray()], (byte[]?[]?)String);
    }

    [Fact]
    public void Cast_ToDoubleArray_ReturnsExpected()
    {
        Assert.Null((double[]?)NilArray);
        Assert.Empty(((double[]?)EmptyArray)!);
        _ = Assert.Throws<InvalidCastException>(() => (double[]?)OneElementArray);
        _ = Assert.Throws<InvalidCastException>(() => (double[]?)TwoElementArray);

        _ = Assert.Throws<InvalidCastException>(() => (double[]?)String);
    }

    [Fact]
    public void Cast_ToLongArray_ReturnsExpected()
    {
        Assert.Null((long[]?)NilArray);
        Assert.Empty(((long[]?)EmptyArray)!);
        _ = Assert.Throws<InvalidCastException>(() => (long[]?)OneElementArray);
        _ = Assert.Throws<InvalidCastException>(() => (long[]?)TwoElementArray);

        _ = Assert.Throws<InvalidCastException>(() => (long[]?)String);
    }

    [Fact]
    public void Cast_ToULongArray_ReturnsExpected()
    {
        Assert.Null((ulong[]?)NilArray);
        Assert.Empty(((ulong[]?)EmptyArray)!);
        _ = Assert.Throws<InvalidCastException>(() => (ulong[]?)OneElementArray);
        _ = Assert.Throws<InvalidCastException>(() => (ulong[]?)TwoElementArray);

        _ = Assert.Throws<InvalidCastException>(() => (ulong[]?)String);
    }

    [Fact]
    public void Cast_ToIntArray_ReturnsExpected()
    {
        Assert.Null((int[]?)NilArray);
        Assert.Empty(((int[]?)EmptyArray)!);
        _ = Assert.Throws<InvalidCastException>(() => (int[]?)OneElementArray);
        _ = Assert.Throws<InvalidCastException>(() => (int[]?)TwoElementArray);

        _ = Assert.Throws<InvalidCastException>(() => (int[]?)String);
    }

    [Fact]
    public void Cast_ToBoolArray_ReturnsExpected()
    {
        Assert.Null((bool[]?)NilArray);
        Assert.Empty(((bool[]?)EmptyArray)!);
        _ = Assert.Throws<InvalidCastException>(() => (bool[]?)OneElementArray);
        _ = Assert.Throws<InvalidCastException>(() => (bool[]?)TwoElementArray);

        _ = Assert.Throws<InvalidCastException>(() => (bool[]?)String);
    }

    [Fact]
    public void Cast_ToValkeyValueArray_ReturnsExpected()
    {
        Assert.Null((ValkeyValue[]?)NilArray);
        Assert.Empty(((ValkeyValue[]?)EmptyArray)!);
        Assert.Equal([(ValkeyValue)"only"], ((ValkeyValue[]?)OneElementArray)!);
        Assert.Equal([(ValkeyValue)"a", (ValkeyValue)"b"], ((ValkeyValue[]?)TwoElementArray)!);

        Assert.Equal([(ValkeyValue)"hello"], ((ValkeyValue[]?)String)!);
    }

    [Fact]
    public void Cast_ToValkeyKeyArray_ReturnsExpected()
    {
        Assert.Null((ValkeyKey[]?)NilArray);
        Assert.Empty(((ValkeyKey[]?)EmptyArray)!);
        Assert.Equal([(ValkeyKey)"only"], ((ValkeyKey[]?)OneElementArray)!);
        Assert.Equal([(ValkeyKey)"a", (ValkeyKey)"b"], ((ValkeyKey[]?)TwoElementArray)!);

        Assert.Equal([(ValkeyKey)"hello"], ((ValkeyKey[]?)String)!);
    }

    [Fact]
    public void Cast_ToValkeyResultArray_ReturnsExpected()
    {
        Assert.Null((ValkeyResult[]?)NilArray);
        Assert.Empty(((ValkeyResult[]?)EmptyArray)!);
        Assert.Equal(["only"], ((ValkeyResult[]?)OneElementArray)!.Select(r => r.ToString()));
        Assert.Equal(["a", "b"], ((ValkeyResult[]?)TwoElementArray)!.Select(r => r.ToString()));

        _ = Assert.Throws<InvalidCastException>(() => (ValkeyResult[]?)String);
    }

    [Fact]
    public void ToString_ReturnsExpected()
    {
        Assert.Equal("", Nil.ToString());
        Assert.Equal("hello", String.ToString());
        Assert.Equal("42", Integer.ToString());

        Assert.Equal("(nil)", NilArray.ToString());
        Assert.Equal("0 element(s)", EmptyArray.ToString());
        Assert.Equal("1 element(s)", OneElementArray.ToString());
        Assert.Equal("2 element(s)", TwoElementArray.ToString());
    }
}
