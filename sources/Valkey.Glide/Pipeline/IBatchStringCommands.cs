// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using Valkey.Glide.Commands.Options;

namespace Valkey.Glide.Pipeline;

/// <summary>
/// Supports commands for the "String Commands" group for batch requests.
/// </summary>
internal interface IBatchStringCommands
{
    /// <inheritdoc cref="IBaseClient.GetAsync(ValkeyKey)" path="/*[not(self::remarks) and not(self::returns)]" />
    /// <returns>Command Response - <inheritdoc cref="IBaseClient.GetAsync(ValkeyKey)" /></returns>
    IBatch Get(ValkeyKey key);

    /// <inheritdoc cref="IBaseClient.GetAsync(IEnumerable{ValkeyKey})" path="/*[not(self::remarks) and not(self::returns)]" />
    /// <returns>Command Response - <inheritdoc cref="IBaseClient.GetAsync(IEnumerable{ValkeyKey})" /></returns>
    IBatch Get(IEnumerable<ValkeyKey> keys);

    /// <inheritdoc cref="IBaseClient.SetAsync(ValkeyKey, ValkeyValue)" path="/*[not(self::remarks) and not(self::returns)]" />
    /// <returns>Command Response - <inheritdoc cref="IBaseClient.SetAsync(ValkeyKey, ValkeyValue)" /></returns>
    IBatch Set(ValkeyKey key, ValkeyValue value);

    /// <inheritdoc cref="IBaseClient.SetAsync(IEnumerable{KeyValuePair{ValkeyKey, ValkeyValue}})" path="/*[not(self::remarks) and not(self::returns)]" />
    /// <returns>Command Response - <inheritdoc cref="IBaseClient.SetAsync(IEnumerable{KeyValuePair{ValkeyKey, ValkeyValue}})" /></returns>
    IBatch Set(IEnumerable<KeyValuePair<ValkeyKey, ValkeyValue>> values);

    /// <inheritdoc cref="IBaseClient.SetIfNotExistsAsync(IEnumerable{KeyValuePair{ValkeyKey, ValkeyValue}})" path="/*[not(self::remarks) and not(self::returns)]" />
    /// <returns>Command Response - <inheritdoc cref="IBaseClient.SetIfNotExistsAsync(IEnumerable{KeyValuePair{ValkeyKey, ValkeyValue}})" /></returns>
    IBatch SetIfNotExists(IEnumerable<KeyValuePair<ValkeyKey, ValkeyValue>> values);

    /// <inheritdoc cref="IBaseClient.SetAsync(ValkeyKey, ValkeyValue, SetCondition)" path="/*[not(self::remarks) and not(self::returns)]" />
    /// <returns>Command Response - <inheritdoc cref="IBaseClient.SetAsync(ValkeyKey, ValkeyValue, SetCondition)" /></returns>
    IBatch Set(ValkeyKey key, ValkeyValue value, SetCondition condition);

    /// <inheritdoc cref="IBaseClient.SetAsync(ValkeyKey, ValkeyValue, SetOptions)" path="/*[not(self::remarks) and not(self::returns)]" />
    /// <returns>Command Response - <inheritdoc cref="IBaseClient.SetAsync(ValkeyKey, ValkeyValue, SetOptions)" /></returns>
    IBatch Set(ValkeyKey key, ValkeyValue value, SetOptions options);

    /// <inheritdoc cref="IBaseClient.SetAsync(ValkeyKey, ValkeyValue, SetExpiryOptions)" path="/*[not(self::remarks) and not(self::returns)]" />
    /// <returns>Command Response - <inheritdoc cref="IBaseClient.SetAsync(ValkeyKey, ValkeyValue, SetExpiryOptions)" /></returns>
    IBatch SetExpiry(ValkeyKey key, ValkeyValue value, SetExpiryOptions expiry);

    /// <inheritdoc cref="IBaseClient.GetSetAsync(ValkeyKey, ValkeyValue)" path="/*[not(self::remarks) and not(self::returns)]" />
    /// <returns>Command Response - <inheritdoc cref="IBaseClient.GetSetAsync(ValkeyKey, ValkeyValue)" /></returns>
    IBatch GetSet(ValkeyKey key, ValkeyValue value);

    /// <inheritdoc cref="IBaseClient.GetSetAsync(ValkeyKey, ValkeyValue, SetCondition)" path="/*[not(self::remarks) and not(self::returns)]" />
    /// <returns>Command Response - <inheritdoc cref="IBaseClient.GetSetAsync(ValkeyKey, ValkeyValue, SetCondition)" /></returns>
    IBatch GetSet(ValkeyKey key, ValkeyValue value, SetCondition condition);

    /// <inheritdoc cref="IBaseClient.GetSetAsync(ValkeyKey, ValkeyValue, SetOptions)" path="/*[not(self::remarks) and not(self::returns)]" />
    /// <returns>Command Response - <inheritdoc cref="IBaseClient.GetSetAsync(ValkeyKey, ValkeyValue, SetOptions)" /></returns>
    IBatch GetSet(ValkeyKey key, ValkeyValue value, SetOptions options);

    /// <inheritdoc cref="IBaseClient.GetSetExpiryAsync(ValkeyKey, ValkeyValue, SetExpiryOptions)" path="/*[not(self::remarks) and not(self::returns)]" />
    /// <returns>Command Response - <inheritdoc cref="IBaseClient.GetSetExpiryAsync(ValkeyKey, ValkeyValue, SetExpiryOptions)" /></returns>
    IBatch GetSetExpiry(ValkeyKey key, ValkeyValue value, SetExpiryOptions expiry);

    /// <inheritdoc cref="IBaseClient.GetRangeAsync(ValkeyKey, long, long)" path="/*[not(self::remarks) and not(self::returns)]" />
    /// <returns>Command Response - <inheritdoc cref="IBaseClient.GetRangeAsync(ValkeyKey, long, long)" /></returns>
    /// <remarks>
    /// <para>
    /// Not supported when compression is enabled.
    /// See <see href="https://glide.valkey.io/concepts/client-features/compression/#incompatible-commands">Valkey GLIDE – Data Compression</see>.
    /// </para>
    /// </remarks>
    IBatch GetRange(ValkeyKey key, long start, long end);

    /// <inheritdoc cref="IBaseClient.SetRangeAsync(ValkeyKey, long, ValkeyValue)" path="/*[not(self::remarks) and not(self::returns)]" />
    /// <returns>Command Response - <inheritdoc cref="IBaseClient.SetRangeAsync(ValkeyKey, long, ValkeyValue)" /></returns>
    /// <remarks>
    /// <para>
    /// Not supported when compression is enabled.
    /// See <see href="https://glide.valkey.io/concepts/client-features/compression/#incompatible-commands">Valkey GLIDE – Data Compression</see>.
    /// </para>
    /// </remarks>
    IBatch SetRange(ValkeyKey key, long offset, ValkeyValue value);

    /// <inheritdoc cref="IBaseClient.LengthAsync(ValkeyKey)" path="/*[not(self::remarks) and not(self::returns)]" />
    /// <returns>Command Response - <inheritdoc cref="IBaseClient.LengthAsync(ValkeyKey)" /></returns>
    /// <remarks>
    /// <para>
    /// Not supported when compression is enabled.
    /// See <see href="https://glide.valkey.io/concepts/client-features/compression/#incompatible-commands">Valkey GLIDE – Data Compression</see>.
    /// </para>
    /// </remarks>
    IBatch Length(ValkeyKey key);

    /// <inheritdoc cref="IBaseClient.AppendAsync(ValkeyKey, ValkeyValue)" path="/*[not(self::remarks) and not(self::returns)]" />
    /// <returns>Command Response - <inheritdoc cref="IBaseClient.AppendAsync(ValkeyKey, ValkeyValue)" /></returns>
    /// <remarks>
    /// <para>
    /// Not supported when compression is enabled.
    /// See <see href="https://glide.valkey.io/concepts/client-features/compression/#incompatible-commands">Valkey GLIDE – Data Compression</see>.
    /// </para>
    /// </remarks>
    IBatch Append(ValkeyKey key, ValkeyValue value);

    /// <inheritdoc cref="IBaseClient.DecrementAsync(ValkeyKey, long)" path="/*[not(self::remarks) and not(self::returns)]" />
    /// <returns>Command Response - <inheritdoc cref="IBaseClient.DecrementAsync(ValkeyKey, long)" /></returns>
    /// <remarks>
    /// <para>
    /// Not supported when compression is enabled.
    /// See <see href="https://glide.valkey.io/concepts/client-features/compression/#incompatible-commands">Valkey GLIDE – Data Compression</see>.
    /// </para>
    /// </remarks>
    IBatch Decrement(ValkeyKey key, long value = 1);

    /// <inheritdoc cref="IBaseClient.DecrementAsync(ValkeyKey, double)" path="/*[not(self::remarks) and not(self::returns)]" />
    /// <returns>Command Response - <inheritdoc cref="IBaseClient.DecrementAsync(ValkeyKey, double)" /></returns>
    /// <remarks>
    /// <para>
    /// Not supported when compression is enabled.
    /// See <see href="https://glide.valkey.io/concepts/client-features/compression/#incompatible-commands">Valkey GLIDE – Data Compression</see>.
    /// </para>
    /// </remarks>
    IBatch Decrement(ValkeyKey key, double value);

    /// <inheritdoc cref="IBaseClient.DeleteAsync(ValkeyKey, DeleteCondition)" path="/*[not(self::remarks) and not(self::returns)]" />
    /// <returns>Command Response - <inheritdoc cref="IBaseClient.DeleteAsync(ValkeyKey, DeleteCondition)" /></returns>
    /// <remarks>
    /// <para>Since Valkey 9.2.0.</para>
    /// <para>
    /// Not supported when compression is enabled.
    /// See <see href="https://glide.valkey.io/concepts/client-features/compression/#incompatible-commands">Valkey GLIDE – Data Compression</see>.
    /// </para>
    /// </remarks>
    IBatch Delete(ValkeyKey key, DeleteCondition condition);

    /// <inheritdoc cref="IBaseClient.DeleteIfEqualAsync(ValkeyKey, ValkeyValue)" path="/*[not(self::remarks) and not(self::returns)]" />
    /// <returns>Command Response - <inheritdoc cref="IBaseClient.DeleteIfEqualAsync(ValkeyKey, ValkeyValue)" /></returns>
    /// <remarks>
    /// <para>Since Valkey 9.0.0.</para>
    /// <para>
    /// Not supported when compression is enabled.
    /// See <see href="https://glide.valkey.io/concepts/client-features/compression/#incompatible-commands">Valkey GLIDE – Data Compression</see>.
    /// </para>
    /// </remarks>
    IBatch DeleteIfEqual(ValkeyKey key, ValkeyValue value);

    /// <inheritdoc cref="IBaseClient.IncrementAsync(ValkeyKey, long)" path="/*[not(self::remarks) and not(self::returns)]" />
    /// <returns>Command Response - <inheritdoc cref="IBaseClient.IncrementAsync(ValkeyKey, long)" /></returns>
    /// <remarks>
    /// <para>
    /// Not supported when compression is enabled.
    /// See <see href="https://glide.valkey.io/concepts/client-features/compression/#incompatible-commands">Valkey GLIDE – Data Compression</see>.
    /// </para>
    /// </remarks>
    IBatch Increment(ValkeyKey key, long value = 1);

    /// <inheritdoc cref="IBaseClient.IncrementAsync(ValkeyKey, double)" path="/*[not(self::remarks) and not(self::returns)]" />
    /// <returns>Command Response - <inheritdoc cref="IBaseClient.IncrementAsync(ValkeyKey, double)" /></returns>
    /// <remarks>
    /// <para>
    /// Not supported when compression is enabled.
    /// See <see href="https://glide.valkey.io/concepts/client-features/compression/#incompatible-commands">Valkey GLIDE – Data Compression</see>.
    /// </para>
    /// </remarks>
    IBatch Increment(ValkeyKey key, double value);

    /// <inheritdoc cref="IBaseClient.GetDeleteAsync(ValkeyKey)" path="/*[not(self::remarks) and not(self::returns)]" />
    /// <returns>Command Response - <inheritdoc cref="IBaseClient.GetDeleteAsync(ValkeyKey)" /></returns>
    IBatch GetDelete(ValkeyKey key);

    /// <inheritdoc cref="IBaseClient.GetExpiryAsync(ValkeyKey, GetExpiryOptions)" path="/*[not(self::remarks) and not(self::returns)]" />
    /// <returns>Command Response - <inheritdoc cref="IBaseClient.GetExpiryAsync(ValkeyKey, GetExpiryOptions)" /></returns>
    IBatch GetExpiry(ValkeyKey key, GetExpiryOptions options);
}
