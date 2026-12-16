// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using Valkey.Glide.Commands;
using Valkey.Glide.Commands.Options;

namespace Valkey.Glide;

// ATTENTION: Methods should only be added to this interface if they are implemented
// by StackExchange.Redis databases but NOT by Valkey GLIDE clients. Methods implemented
// by both should be added to IHashBaseCommands instead.

/// <summary>
/// Hash commands for StackExchange.Redis databases.
/// </summary>
/// <seealso href="https://valkey.io/commands/#hash">Valkey – Hash Commands</seealso>
public partial interface IDatabaseAsync
{
    /// <inheritdoc cref="IHashBaseCommands.HashGetAsync(ValkeyKey, ValkeyValue)"/>
    /// <param name="flags">Command flags (currently not supported by GLIDE).</param>
    /// <exception cref="NotImplementedException">Thrown if <paramref name="flags"/> is not <see cref="CommandFlags.None"/>.</exception>
    Task<ValkeyValue> HashGetAsync(ValkeyKey key, ValkeyValue hashField, CommandFlags flags);

    /// <inheritdoc cref="IHashBaseCommands.HashGetAsync(ValkeyKey, IEnumerable{ValkeyValue})"/>
    /// <param name="flags">Command flags (currently not supported by GLIDE).</param>
    /// <exception cref="NotImplementedException">Thrown if <paramref name="flags"/> is not <see cref="CommandFlags.None"/>.</exception>
    Task<ValkeyValue[]> HashGetAsync(ValkeyKey key, IEnumerable<ValkeyValue> hashFields, CommandFlags flags);

    /// <inheritdoc cref="IBaseClient.HashGetAsync(ValkeyKey)" path="/*[not(self::returns)]"/>
    /// <param name="flags">Command flags (currently not supported by GLIDE).</param>
    /// <returns>An array of <see cref="HashEntry"/>, or an empty array if the key does not exist.</returns>
    /// <exception cref="NotImplementedException">Thrown if <paramref name="flags"/> is not <see cref="CommandFlags.None"/>.</exception>
    Task<HashEntry[]> HashGetAllAsync(ValkeyKey key, CommandFlags flags = CommandFlags.None);

    /// <inheritdoc cref="IHashBaseCommands.HashSetAsync(ValkeyKey, IEnumerable{KeyValuePair{ValkeyValue, ValkeyValue}})" path="/*[not(self::param[@name='hashFieldsAndValues']) and not(self::returns)]"/>
    /// <param name="hashFields">The entries to set in the hash.</param>
    /// <param name="flags">Command flags (currently not supported by GLIDE).</param>
    /// <exception cref="NotImplementedException">Thrown if <paramref name="flags"/> is not <see cref="CommandFlags.None"/>.</exception>
    Task HashSetAsync(ValkeyKey key, IEnumerable<HashEntry> hashFields, CommandFlags flags = CommandFlags.None);

    /// <inheritdoc cref="IHashBaseCommands.HashSetAsync(ValkeyKey, ValkeyValue, ValkeyValue)" path="/*[not(self::returns)]"/>
    /// <param name="when">The conditions under which to set the field value.</param>
    /// <param name="flags">Command flags (currently not supported by GLIDE).</param>
    /// <returns><see langword="true"/> if the field was set, <see langword="false"/> if the condition was not met.</returns>
    /// <exception cref="ArgumentException">Thrown if <paramref name="when"/> is <see cref="When.Exists"/>.</exception>
    /// <exception cref="NotImplementedException">Thrown if <paramref name="flags"/> is not <see cref="CommandFlags.None"/>.</exception>
    Task<bool> HashSetAsync(ValkeyKey key, ValkeyValue hashField, ValkeyValue value, When when, CommandFlags flags = CommandFlags.None);

    /// <inheritdoc cref="IHashBaseCommands.HashDeleteAsync(ValkeyKey, ValkeyValue)"/>
    /// <param name="flags">Command flags (currently not supported by GLIDE).</param>
    /// <exception cref="NotImplementedException">Thrown if <paramref name="flags"/> is not <see cref="CommandFlags.None"/>.</exception>
    Task<bool> HashDeleteAsync(ValkeyKey key, ValkeyValue hashField, CommandFlags flags);

    /// <inheritdoc cref="IHashBaseCommands.HashDeleteAsync(ValkeyKey, IEnumerable{ValkeyValue})"/>
    /// <param name="flags">Command flags (currently not supported by GLIDE).</param>
    /// <exception cref="NotImplementedException">Thrown if <paramref name="flags"/> is not <see cref="CommandFlags.None"/>.</exception>
    Task<long> HashDeleteAsync(ValkeyKey key, IEnumerable<ValkeyValue> hashFields, CommandFlags flags);

    /// <inheritdoc cref="IHashBaseCommands.HashExistsAsync(ValkeyKey, ValkeyValue)"/>
    /// <param name="flags">Command flags (currently not supported by GLIDE).</param>
    /// <exception cref="NotImplementedException">Thrown if <paramref name="flags"/> is not <see cref="CommandFlags.None"/>.</exception>
    Task<bool> HashExistsAsync(ValkeyKey key, ValkeyValue hashField, CommandFlags flags);

    /// <inheritdoc cref="IHashBaseCommands.HashIncrementByAsync(ValkeyKey, ValkeyValue, long)"/>
    /// <param name="flags">Command flags (currently not supported by GLIDE).</param>
    /// <exception cref="NotImplementedException">Thrown if <paramref name="flags"/> is not <see cref="CommandFlags.None"/>.</exception>
    Task<long> HashIncrementAsync(ValkeyKey key, ValkeyValue hashField, long value = 1, CommandFlags flags = CommandFlags.None);

    /// <inheritdoc cref="IHashBaseCommands.HashIncrementByAsync(ValkeyKey, ValkeyValue, double)"/>
    /// <param name="flags">Command flags (currently not supported by GLIDE).</param>
    /// <exception cref="NotImplementedException">Thrown if <paramref name="flags"/> is not <see cref="CommandFlags.None"/>.</exception>
    Task<double> HashIncrementAsync(ValkeyKey key, ValkeyValue hashField, double value, CommandFlags flags = CommandFlags.None);

    /// <inheritdoc cref="IBaseClient.HashKeysAsync(ValkeyKey)" path="/*[not(self::returns)]"/>
    /// <param name="flags">Command flags (currently not supported by GLIDE).</param>
    /// <returns>An array of field names, or an empty array if the key does not exist.</returns>
    /// <exception cref="NotImplementedException">Thrown if <paramref name="flags"/> is not <see cref="CommandFlags.None"/>.</exception>
    Task<ValkeyValue[]> HashKeysAsync(ValkeyKey key, CommandFlags flags = CommandFlags.None);

    /// <inheritdoc cref="IHashBaseCommands.HashLengthAsync(ValkeyKey)"/>
    /// <param name="flags">Command flags (currently not supported by GLIDE).</param>
    /// <exception cref="NotImplementedException">Thrown if <paramref name="flags"/> is not <see cref="CommandFlags.None"/>.</exception>
    Task<long> HashLengthAsync(ValkeyKey key, CommandFlags flags);

    /// <inheritdoc cref="IHashBaseCommands.HashStringLengthAsync(ValkeyKey, ValkeyValue)"/>
    /// <param name="flags">Command flags (currently not supported by GLIDE).</param>
    /// <exception cref="NotImplementedException">Thrown if <paramref name="flags"/> is not <see cref="CommandFlags.None"/>.</exception>
    Task<long> HashStringLengthAsync(ValkeyKey key, ValkeyValue hashField, CommandFlags flags);

    /// <inheritdoc cref="IBaseClient.HashValuesAsync(ValkeyKey)" path="/*[not(self::returns)]"/>
    /// <param name="flags">Command flags (currently not supported by GLIDE).</param>
    /// <returns>An array of values, or an empty array if the key does not exist.</returns>
    /// <exception cref="NotImplementedException">Thrown if <paramref name="flags"/> is not <see cref="CommandFlags.None"/>.</exception>
    Task<ValkeyValue[]> HashValuesAsync(ValkeyKey key, CommandFlags flags = CommandFlags.None);

    /// <inheritdoc cref="IHashBaseCommands.HashRandomFieldAsync(ValkeyKey)"/>
    /// <param name="flags">Command flags (currently not supported by GLIDE).</param>
    /// <exception cref="NotImplementedException">Thrown if <paramref name="flags"/> is not <see cref="CommandFlags.None"/>.</exception>
    Task<ValkeyValue> HashRandomFieldAsync(ValkeyKey key, CommandFlags flags);

    /// <inheritdoc cref="IHashBaseCommands.HashRandomFieldsAsync(ValkeyKey, long)"/>
    /// <param name="flags">Command flags (currently not supported by GLIDE).</param>
    /// <exception cref="NotImplementedException">Thrown if <paramref name="flags"/> is not <see cref="CommandFlags.None"/>.</exception>
    Task<ValkeyValue[]> HashRandomFieldsAsync(ValkeyKey key, long count, CommandFlags flags);

    /// <inheritdoc cref="IHashBaseCommands.HashRandomFieldsWithValuesAsync(ValkeyKey, long)" path="/*[not(self::returns)]"/>
    /// <param name="flags">Command flags (currently not supported by GLIDE).</param>
    /// <returns>An array of <see cref="HashEntry"/>, or an empty array if the hash does not exist.</returns>
    /// <exception cref="NotImplementedException">Thrown if <paramref name="flags"/> is not <see cref="CommandFlags.None"/>.</exception>
    Task<HashEntry[]> HashRandomFieldsWithValuesAsync(ValkeyKey key, long count, CommandFlags flags = CommandFlags.None);

    /// <summary>
    /// Gets the value of the specified hash field and optionally sets its expiry.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/hgetex/">Valkey commands – HGETEX</seealso>
    /// <param name="key">The hash key.</param>
    /// <param name="hashField">The field to get.</param>
    /// <param name="expiry">The expiry duration to set, or <see langword="null"/> to not change expiry.</param>
    /// <param name="persist">If <see langword="true"/>, removes expiration from the field.</param>
    /// <param name="flags">Command flags (currently not supported by GLIDE).</param>
    /// <returns>The value for the requested field, or <see cref="ValkeyValue.Null"/> if the field does not exist.</returns>
    /// <exception cref="NotImplementedException">Thrown if <paramref name="flags"/> is not <see cref="CommandFlags.None"/>.</exception>
    /// <example>
    /// <code>
    /// await db.HashSetAsync("myhash", "field1", "value1");
    /// var value = await db.HashFieldGetAndSetExpiryAsync("myhash", "field1", TimeSpan.FromSeconds(30));  // "value1"
    /// </code>
    /// </example>
    /// <remarks>
    /// <para>Since Valkey 9.0.0.</para>
    /// </remarks>
    Task<ValkeyValue> HashFieldGetAndSetExpiryAsync(ValkeyKey key, ValkeyValue hashField, TimeSpan? expiry = null, bool persist = false, CommandFlags flags = CommandFlags.None);

    /// <summary>
    /// Gets the value of the specified hash field and sets its expiry to the given <see cref="DateTime"/>.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/hgetex/">Valkey commands – HGETEX</seealso>
    /// <param name="key">The hash key.</param>
    /// <param name="hashField">The field to get.</param>
    /// <param name="expiry">The absolute expiry time to set.</param>
    /// <param name="flags">Command flags (currently not supported by GLIDE).</param>
    /// <returns>The value for the requested field, or <see cref="ValkeyValue.Null"/> if the field does not exist.</returns>
    /// <exception cref="NotImplementedException">Thrown if <paramref name="flags"/> is not <see cref="CommandFlags.None"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="expiry"/> is less than 1 millisecond after the Unix epoch.</exception>
    /// <example>
    /// <code>
    /// await db.HashSetAsync("myhash", "field1", "value1");
    /// var value = await db.HashFieldGetAndSetExpiryAsync("myhash", "field1", DateTime.UtcNow.AddMinutes(5));  // "value1"
    /// </code>
    /// </example>
    /// <remarks>
    /// <para>Since Valkey 9.0.0.</para>
    /// </remarks>
    Task<ValkeyValue> HashFieldGetAndSetExpiryAsync(ValkeyKey key, ValkeyValue hashField, DateTime expiry, CommandFlags flags = CommandFlags.None);

    /// <summary>
    /// Gets the values of the specified hash fields and optionally sets their expiry.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/hgetex/">Valkey commands – HGETEX</seealso>
    /// <param name="key">The hash key.</param>
    /// <param name="hashFields">The fields to get.</param>
    /// <param name="expiry">The expiry duration to set, or <see langword="null"/> to not change expiry.</param>
    /// <param name="persist">If <see langword="true"/>, removes expiration from the fields.</param>
    /// <param name="flags">Command flags (currently not supported by GLIDE).</param>
    /// <returns>An array of values for the requested fields.</returns>
    /// <exception cref="NotImplementedException">Thrown if <paramref name="flags"/> is not <see cref="CommandFlags.None"/>.</exception>
    /// <example>
    /// <code>
    /// await db.HashSetAsync("myhash", [new("field1", "value1"), new("field2", "value2")]);
    /// var values = await db.HashFieldGetAndSetExpiryAsync("myhash", ["field1", "field2"], TimeSpan.FromSeconds(30));  // ["value1", "value2"]
    /// </code>
    /// </example>
    /// <remarks>
    /// <para>Since Valkey 9.0.0.</para>
    /// </remarks>
    Task<ValkeyValue[]> HashFieldGetAndSetExpiryAsync(ValkeyKey key, IEnumerable<ValkeyValue> hashFields, TimeSpan? expiry = null, bool persist = false, CommandFlags flags = CommandFlags.None);

    /// <summary>
    /// Gets the values of the specified hash fields and sets their expiry to the given <see cref="DateTime"/>.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/hgetex/">Valkey commands – HGETEX</seealso>
    /// <param name="key">The hash key.</param>
    /// <param name="hashFields">The fields to get.</param>
    /// <param name="expiry">The absolute expiry time to set.</param>
    /// <param name="flags">Command flags (currently not supported by GLIDE).</param>
    /// <returns>An array of values for the requested fields.</returns>
    /// <exception cref="NotImplementedException">Thrown if <paramref name="flags"/> is not <see cref="CommandFlags.None"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="expiry"/> is less than 1 millisecond after the Unix epoch.</exception>
    /// <example>
    /// <code>
    /// await db.HashSetAsync("myhash", [new("field1", "value1"), new("field2", "value2")]);
    /// var values = await db.HashFieldGetAndSetExpiryAsync("myhash", ["field1", "field2"], DateTime.UtcNow.AddMinutes(5));  // ["value1", "value2"]
    /// </code>
    /// </example>
    /// <remarks>
    /// <para>Since Valkey 9.0.0.</para>
    /// </remarks>
    Task<ValkeyValue[]> HashFieldGetAndSetExpiryAsync(ValkeyKey key, IEnumerable<ValkeyValue> hashFields, DateTime expiry, CommandFlags flags = CommandFlags.None);

    /// <inheritdoc cref="IBaseClient.HashGetDeleteAsync(ValkeyKey, ValkeyValue)" path="/*[not(self::example)]"/>
    /// <param name="flags">Command flags (currently not supported by GLIDE).</param>
    /// <exception cref="NotImplementedException">Thrown if <paramref name="flags"/> is not <see cref="CommandFlags.None"/>.</exception>
    /// <example>
    /// <code>
    /// await db.HashSetAsync("myhash", "field1", "value1");
    /// var value = await db.HashFieldGetAndDeleteAsync("myhash", "field1");  // "value1"; field1 is deleted
    /// </code>
    /// </example>
    Task<ValkeyValue> HashFieldGetAndDeleteAsync(ValkeyKey key, ValkeyValue hashField, CommandFlags flags = CommandFlags.None);

    /// <inheritdoc cref="IBaseClient.HashGetDeleteAsync(ValkeyKey, IEnumerable{ValkeyValue})" path="/*[not(self::returns) and not(self::example) and not(self::remarks)]"/>
    /// <param name="flags">Command flags (currently not supported by GLIDE).</param>
    /// <returns>
    /// <inheritdoc cref="IBaseClient.HashGetDeleteAsync(ValkeyKey, IEnumerable{ValkeyValue})" path="/returns"/>
    /// Returns an empty array if <paramref name="hashFields"/> is empty.
    /// </returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="hashFields"/> is <see langword="null"/>.</exception>
    /// <exception cref="NotImplementedException">Thrown if <paramref name="hashFields"/> is not empty and <paramref name="flags"/> is not <see cref="CommandFlags.None"/>.</exception>
    /// <example>
    /// <code>
    /// await db.HashSetAsync("myhash", [new("field1", "value1"), new("field2", "value2")]);
    /// var values = await db.HashFieldGetAndDeleteAsync("myhash", ["field1", "missing"]);  // ["value1", ValkeyValue.Null]; field1 is deleted
    /// </code>
    /// </example>
    /// <remarks>
    /// <para>Since Valkey 9.1.0.</para>
    /// </remarks>
    Task<ValkeyValue[]> HashFieldGetAndDeleteAsync(ValkeyKey key, IEnumerable<ValkeyValue> hashFields, CommandFlags flags = CommandFlags.None);

    /// <summary>
    /// Sets the specified hash field and optionally sets its expiry.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/hsetex/">Valkey commands – HSETEX</seealso>
    /// <param name="key">The hash key.</param>
    /// <param name="hashField">The field to set.</param>
    /// <param name="value">The value to set.</param>
    /// <param name="expiry">The expiry duration to set, or <see langword="null"/> to not change expiry.</param>
    /// <param name="keepTtl">If <see langword="true"/>, retains the existing TTL on the field.</param>
    /// <param name="when">The conditions under which to set the field.</param>
    /// <param name="flags">Command flags (currently not supported by GLIDE).</param>
    /// <returns>A <see cref="ValkeyValue"/> of <c>1</c> if the field was set, <c>0</c> if no fields were set.</returns>
    /// <exception cref="NotImplementedException">Thrown if <paramref name="flags"/> is not <see cref="CommandFlags.None"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="expiry"/> is less than 1 millisecond.</exception>
    /// <example>
    /// <code>
    /// var wasSet = await db.HashFieldSetAndSetExpiryAsync("myhash", "field1", "value1", TimeSpan.FromSeconds(60));  // 1
    /// </code>
    /// </example>
    /// <remarks>
    /// <para>Since Valkey 9.0.0.</para>
    /// </remarks>
    Task<ValkeyValue> HashFieldSetAndSetExpiryAsync(ValkeyKey key, ValkeyValue hashField, ValkeyValue value, TimeSpan? expiry = null, bool keepTtl = false, When when = When.Always, CommandFlags flags = CommandFlags.None);

    /// <summary>
    /// Sets the specified hash field and sets its expiry to the given <see cref="DateTime"/>.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/hsetex/">Valkey commands – HSETEX</seealso>
    /// <param name="key">The hash key.</param>
    /// <param name="hashField">The field to set.</param>
    /// <param name="value">The value to set.</param>
    /// <param name="expiry">The absolute expiry time to set.</param>
    /// <param name="when">The conditions under which to set the field.</param>
    /// <param name="flags">Command flags (currently not supported by GLIDE).</param>
    /// <returns>A <see cref="ValkeyValue"/> of <c>1</c> if the field was set, <c>0</c> if no fields were set.</returns>
    /// <exception cref="NotImplementedException">Thrown if <paramref name="flags"/> is not <see cref="CommandFlags.None"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="expiry"/> is less than 1 millisecond after the Unix epoch.</exception>
    /// <example>
    /// <code>
    /// var wasSet = await db.HashFieldSetAndSetExpiryAsync("myhash", "field1", "value1", DateTime.UtcNow.AddMinutes(5));  // 1
    /// </code>
    /// </example>
    /// <remarks>
    /// <para>Since Valkey 9.0.0.</para>
    /// </remarks>
    Task<ValkeyValue> HashFieldSetAndSetExpiryAsync(ValkeyKey key, ValkeyValue hashField, ValkeyValue value, DateTime expiry, When when = When.Always, CommandFlags flags = CommandFlags.None);

    /// <summary>
    /// Sets the specified hash fields and optionally sets their expiry.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/hsetex/">Valkey commands – HSETEX</seealso>
    /// <param name="key">The hash key.</param>
    /// <param name="hashFields">The field-value pairs to set.</param>
    /// <param name="expiry">The expiry duration to set, or <see langword="null"/> to not change expiry.</param>
    /// <param name="keepTtl">If <see langword="true"/>, retains the existing TTL on the fields.</param>
    /// <param name="when">The conditions under which to set the fields.</param>
    /// <param name="flags">Command flags (currently not supported by GLIDE).</param>
    /// <returns>A <see cref="ValkeyValue"/> of <c>1</c> if all fields were set, <c>0</c> if no fields were set.</returns>
    /// <exception cref="NotImplementedException">Thrown if <paramref name="flags"/> is not <see cref="CommandFlags.None"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="expiry"/> is less than 1 millisecond.</exception>
    /// <example>
    /// <code>
    /// var wasSet = await db.HashFieldSetAndSetExpiryAsync(
    ///     "myhash",
    ///     [new("field1", "value1"), new("field2", "value2")],
    ///     TimeSpan.FromSeconds(60));  // 1
    /// </code>
    /// </example>
    /// <remarks>
    /// <para>Since Valkey 9.0.0.</para>
    /// </remarks>
    Task<ValkeyValue> HashFieldSetAndSetExpiryAsync(ValkeyKey key, IEnumerable<HashEntry> hashFields, TimeSpan? expiry = null, bool keepTtl = false, When when = When.Always, CommandFlags flags = CommandFlags.None);

    /// <summary>
    /// Sets the specified hash fields and sets their expiry to the given <see cref="DateTime"/>.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/hsetex/">Valkey commands – HSETEX</seealso>
    /// <param name="key">The hash key.</param>
    /// <param name="hashFields">The field-value pairs to set.</param>
    /// <param name="expiry">The absolute expiry time to set.</param>
    /// <param name="when">The conditions under which to set the fields.</param>
    /// <param name="flags">Command flags (currently not supported by GLIDE).</param>
    /// <returns>A <see cref="ValkeyValue"/> of <c>1</c> if all fields were set, <c>0</c> if no fields were set.</returns>
    /// <exception cref="NotImplementedException">Thrown if <paramref name="flags"/> is not <see cref="CommandFlags.None"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="expiry"/> is less than 1 millisecond after the Unix epoch.</exception>
    /// <example>
    /// <code>
    /// var wasSet = await db.HashFieldSetAndSetExpiryAsync(
    ///     "myhash",
    ///     [new("field1", "value1"), new("field2", "value2")],
    ///     DateTime.UtcNow.AddMinutes(5));  // 1
    /// </code>
    /// </example>
    /// <remarks>
    /// <para>Since Valkey 9.0.0.</para>
    /// </remarks>
    Task<ValkeyValue> HashFieldSetAndSetExpiryAsync(ValkeyKey key, IEnumerable<HashEntry> hashFields, DateTime expiry, When when = When.Always, CommandFlags flags = CommandFlags.None);

    /// <inheritdoc cref="IBaseClient.HashExpireAsync(ValkeyKey, IEnumerable{ValkeyValue}, TimeSpan, ExpireCondition)" path="/*[not(self::param[@name='condition'])]"/>
    /// <param name="when">The condition under which the expiry will be set.</param>
    /// <param name="flags">Command flags (currently not supported by GLIDE).</param>
    /// <exception cref="NotImplementedException">Thrown if <paramref name="flags"/> is not <see cref="CommandFlags.None"/>.</exception>
    Task<ExpireResult[]> HashFieldExpireAsync(ValkeyKey key, IEnumerable<ValkeyValue> hashFields, TimeSpan expiry, ExpireWhen when = ExpireWhen.Always, CommandFlags flags = CommandFlags.None);

    /// <inheritdoc cref="IBaseClient.HashExpireAtAsync(ValkeyKey, IEnumerable{ValkeyValue}, DateTimeOffset, ExpireCondition)" path="/*[not(self::param[@name='condition'])]"/>
    /// <param name="when">The condition under which the expiry will be set.</param>
    /// <param name="flags">Command flags (currently not supported by GLIDE).</param>
    /// <exception cref="NotImplementedException">Thrown if <paramref name="flags"/> is not <see cref="CommandFlags.None"/>.</exception>
    Task<ExpireResult[]> HashFieldExpireAsync(ValkeyKey key, IEnumerable<ValkeyValue> hashFields, DateTime expiry, ExpireWhen when = ExpireWhen.Always, CommandFlags flags = CommandFlags.None);

    /// <inheritdoc cref="IBaseClient.HashExpireTimeAsync(ValkeyKey, IEnumerable{ValkeyValue})" path="/*[not(self::returns)]"/>
    /// <param name="flags">Command flags (currently not supported by GLIDE).</param>
    /// <returns>An array of timestamps in milliseconds, -1 for persistent fields, -2 for non-existent fields.</returns>
    /// <exception cref="NotImplementedException">Thrown if <paramref name="flags"/> is not <see cref="CommandFlags.None"/>.</exception>
    Task<long[]> HashFieldGetExpireDateTimeAsync(ValkeyKey key, IEnumerable<ValkeyValue> hashFields, CommandFlags flags = CommandFlags.None);

    /// <inheritdoc cref="IBaseClient.HashTimeToLiveAsync(ValkeyKey, IEnumerable{ValkeyValue})" path="/*[not(self::returns)]"/>
    /// <param name="flags">Command flags (currently not supported by GLIDE).</param>
    /// <returns>An array of time to live values in milliseconds, -1 for persistent fields, -2 for non-existent fields.</returns>
    /// <exception cref="NotImplementedException">Thrown if <paramref name="flags"/> is not <see cref="CommandFlags.None"/>.</exception>
    Task<long[]> HashFieldGetTimeToLiveAsync(ValkeyKey key, IEnumerable<ValkeyValue> hashFields, CommandFlags flags = CommandFlags.None);

    /// <inheritdoc cref="IBaseClient.HashPersistAsync(ValkeyKey, IEnumerable{ValkeyValue})"/>
    /// <param name="flags">Command flags (currently not supported by GLIDE).</param>
    /// <exception cref="NotImplementedException">Thrown if <paramref name="flags"/> is not <see cref="CommandFlags.None"/>.</exception>
    Task<PersistResult[]> HashFieldPersistAsync(ValkeyKey key, IEnumerable<ValkeyValue> hashFields, CommandFlags flags = CommandFlags.None);
}
