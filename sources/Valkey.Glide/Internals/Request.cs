// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using System.Globalization;

using static Valkey.Glide.Errors;
using static Valkey.Glide.Internals.FFI;

namespace Valkey.Glide.Internals;

internal static partial class Request
{
    #region Private Fields

    private static readonly Func<string, ValkeyValue> ToOkConverter = _ => ValkeyValue.Ok;

    #endregion
    #region Command Builders

    public static Cmd<object?, object?> CustomCommand(GlideString[] args)
        => new(RequestType.CustomCommand, args, true, o => o);

    public static Cmd<object?, T> CustomCommand<T>(GlideString[] args, Func<object?, T> converter) where T : class?
        => new(RequestType.CustomCommand, args, true, converter);

    /// <summary>
    /// Convert a command that returns an array to one which returns only its first element.
    /// Used to build single-field variants of multi-field commands.
    /// </summary>
    /// <typeparam name="R">The raw response type.</typeparam>
    /// <typeparam name="T">The converted element type.</typeparam>
    /// <param name="cmd">The multi-field command to convert.</param>
    public static Cmd<R, T> ToFirstValue<R, T>(this Cmd<R, T[]> cmd)
        => new(cmd.Request, cmd.Args, cmd.IsNullable, response => cmd.Converter(response)[0], cmd.AllowConverterToHandleNull);

    #endregion
    #region Argument Builders

    /// <summary>
    /// Converts a keyword and items into a counted array: <c>keyword count item1 item2 ...</c>.
    /// </summary>
    /// <param name="keyword">The keyword to prepend.</param>
    /// <param name="items">The objects to convert.</param>
    internal static GlideString[] ToKeywordCountArgs(GlideString keyword, IEnumerable<ValkeyValue> items)
    {
        // Materialize so that the items are only enumerated once.
        ValkeyValue[] array = [.. items];
        return [keyword, array.Length.ToGlideString(), .. array];
    }

    /// <inheritdoc cref="ToKeywordCountArgs(GlideString, IEnumerable{ValkeyValue})"/>
    internal static GlideString[] ToKeywordCountArgs(GlideString keyword, IEnumerable<GlideString> items)
    {
        // Materialize so that the items are only enumerated once.
        GlideString[] array = [.. items];
        return [keyword, array.Length.ToGlideString(), .. array];
    }

    #endregion
    #region Command Factories

    /// <summary>
    /// Create a Cmd which does not need type conversion
    /// </summary>
    /// <typeparam name="T">The command response type.</typeparam>
    /// <param name="request">The request type.</param>
    /// <param name="args">The command arguments.</param>
    /// <param name="isNullable">Whether the response can be null.</param>
    private static Cmd<T, T> Simple<T>(RequestType request, GlideString[] args, bool isNullable = false)
        => new(request, args, isNullable, o => o);

    /// <summary>
    /// Create a Cmd which returns a Boolean value based on the response being 1 or not.
    /// </summary>
    /// <typeparam name="T">Any type that can be implicitly cast to a numeric value for comparison</typeparam>
    /// <param name="request">The request type</param>
    /// <param name="args">The command arguments</param>
    /// <returns>A command that converts the response to a boolean value (true if response equals 1)</returns>
    private static Cmd<T, bool> Boolean<T>(RequestType request, GlideString[] args)
        => new(request, args, false, response => Convert.ToInt64(response, CultureInfo.InvariantCulture) == 1);

    /// <summary>
    /// Create a Cmd which returns an optional Boolean value based on the response being 1, 0, or not.
    /// </summary>
    /// <param name="request">The request type</param>
    /// <param name="args">The command arguments</param>
    /// <returns>A command that converts the response to an optional boolean value (true if 1, false if 0, null otherwise)</returns>
    private static Cmd<long, bool?> OptionalBoolean(RequestType request, GlideString[] args)
        => new(
            request,
            args,
            false,
            response => response switch
                {
                    1 => true,
                    0 => false,
                    _ => null,
                });

    /// <summary>
    /// Create a Cmd which returns a Boolean value based on the response being OK or not, allowing null responses.
    /// </summary>
    /// <param name="request">The request type</param>
    /// <param name="args">The command arguments</param>
    /// <returns>A command that converts the response to a boolean value (true if response equals OK, false if null)</returns>
    private static Cmd<string?, bool> NullableOKToBool(RequestType request, GlideString[] args)
        => new(request, args, true, response => response == "OK", allowConverterToHandleNull: true);

    /// <summary>
    /// Create a Cmd which returns "OK" when it completes.
    /// </summary>
    /// <param name="request">The request type</param>
    /// <param name="args">The command arguments</param>
    /// <returns>A command that returns <see cref="ValkeyValue.Ok"/></returns>
    private static Cmd<string, ValkeyValue> Ok(RequestType request, GlideString[]? args = null)
        => new(request, args ?? [], false, ToOkConverter);

    /// <summary>
    /// Create a Cmd which converts the response to a string.
    /// </summary>
    /// <param name="request">The request type</param>
    /// <param name="args">The command arguments, or <see langword="null"/> for none</param>
    /// <returns>A command that converts the response to a string</returns>
    private static Cmd<GlideString, string> ToString(RequestType request, GlideString[]? args = null)
        => new(request, args ?? [], false, response => response.ToString());

    /// <summary>
    /// Create a Cmd which converts the response to a ValkeyValue.
    /// </summary>
    /// <param name="request">The request type</param>
    /// <param name="args">The command arguments</param>
    /// <param name="isNullable">Whether the response can be null</param>
    /// <returns>A command that converts the response to a ValkeyValue</returns>
    private static Cmd<GlideString, ValkeyValue> ToValkeyValue(RequestType request, GlideString[] args, bool isNullable = false)
        => new(request, args, isNullable, response => (ValkeyValue)response, allowConverterToHandleNull: true);

    /// <summary>
    /// Create a Cmd which converts an array of GlideStrings to an array of ValkeyValues.
    /// </summary>
    /// <param name="request">The request type</param>
    /// <param name="args">The command arguments</param>
    /// <returns>A command that converts an array to a ValkeyValue array</returns>
    private static Cmd<object[], ValkeyValue[]> ToValkeyValues(RequestType request, GlideString[] args)
        => new(request, args, false, ToValkeyValues);

    /// <summary>
    /// Create a Cmd which converts an array of GlideStrings to a set of ValkeyValues.
    /// </summary>
    /// <param name="request">The request type</param>
    /// <param name="args">The command arguments, or <see langword="null"/> for none</param>
    /// <returns>A command that converts an array to a ValkeyValue set</returns>
    private static Cmd<object[], ISet<ValkeyValue>> ToValkeyValueSet(RequestType request, GlideString[]? args = null)
        => new(request, args ?? [], false, ToValkeyValueSet);

    #endregion
    #region String Converters

    /// <summary>
    /// Converts the given objects to an <see cref="IReadOnlySet{String}"/>.
    /// </summary>
    /// <param name="items">The objects to convert.</param>
    private static IReadOnlySet<string> ToReadOnlyStringSet(IEnumerable<object> items)
        => new HashSet<string>(items.Cast<GlideString>().Select(gs => gs.ToString()));

    #endregion
    #region ValkeyKey Converters

    /// <summary>
    /// Converts the given <see cref="GlideString"/> to a <see cref="ValkeyKey"/>.
    /// </summary>
    /// <param name="value">The value to convert.</param>
    private static ValkeyKey ToValkeyKey(GlideString value)
        => (ValkeyKey)value.Bytes;

    /// <summary>
    /// Converts the given objects to a <see cref="ValkeyKey"/> set.
    /// </summary>
    /// <param name="items">The objects to convert.</param>
    private static ISet<ValkeyKey> ToValkeyKeySet(IEnumerable<object> items)
        => new HashSet<ValkeyKey>(items.Cast<GlideString>().Select(ToValkeyKey));

    /// <summary>
    /// Converts a <see cref="GlideString"/>-keyed dictionary to a <see cref="ValkeyKey"/>-keyed dictionary with <see langword="long"/> values.
    /// </summary>
    /// <param name="dict">The dictionary to convert.</param>
    private static Dictionary<ValkeyKey, long> ToValkeyKeyLongDict(Dictionary<GlideString, object> dict)
    {
        Dictionary<ValkeyKey, long> result = [];
        foreach (var kvp in dict)
        {
            result[(ValkeyKey)kvp.Key.Bytes] = Convert.ToInt64(kvp.Value, CultureInfo.InvariantCulture);
        }

        return result;
    }

    #endregion
    #region ValkeyValue Converters

    /// <summary>
    /// Converts the given object to a <see cref="ValkeyValue"/>.
    /// </summary>
    /// <param name="value">The object to convert.</param>
    private static ValkeyValue ToValkeyValue(object? value)
        => (GlideString?)value;

    /// <summary>
    /// Converts the given object to a <see cref="ValkeyValue"/> array.
    /// </summary>
    /// <param name="value">The object to convert.</param>
    private static ValkeyValue[] ToValkeyValues(object value)
        => ToValkeyValues((object[])value);

    /// <summary>
    /// Converts the given objects to a <see cref="ValkeyValue"/> array.
    /// </summary>
    /// <param name="items">The objects to convert.</param>
    private static ValkeyValue[] ToValkeyValues(object[] items)
        => [.. items.Select(ToValkeyValue)];

    /// <summary>
    /// Converts the given key-value pairs to a flattened <see cref="ValkeyValue"/> array: <c>key1 value1 key2 value2 ...</c>.
    /// </summary>
    /// <param name="pairs">The key-value pairs to convert.</param>
    private static ValkeyValue[] ToValkeyValues(IEnumerable<KeyValuePair<ValkeyValue, ValkeyValue>> pairs)
        => [.. pairs.SelectMany(p => (ValkeyValue[])[p.Key, p.Value])];

    /// <summary>
    /// Converts the given objects to a <see cref="ValkeyValue"/> set.
    /// </summary>
    /// <param name="items">The objects to convert.</param>
    private static ISet<ValkeyValue> ToValkeyValueSet(IEnumerable<object> items)
        => new HashSet<ValkeyValue>(items.Select(ToValkeyValue));

    /// <summary>
    /// Converts the given response map from <see cref="ValkeyValue"/> keys to <see cref="ValkeyValue"/> values.
    /// </summary>
    /// <param name="map">The response map to convert.</param>
    private static Dictionary<ValkeyValue, ValkeyValue> ToValkeyValueMap(Dictionary<GlideString, object> map)
        => map.ToDictionary(kvp => (ValkeyValue)kvp.Key, kvp => ToValkeyValue(kvp.Value));

    #endregion
    #region Value Parsers

    /// <summary>
    /// Parses a response value as a <see langword="int"/>.
    /// </summary>
    /// <param name="value">The response value to parse.</param>
    private static int ToInt(object value)
        => (int)ToLong(value);

    /// <summary>
    /// Parses a response value as a <see langword="long"/>.
    /// </summary>
    /// <param name="value">The response value to parse.</param>
    /// <exception cref="RequestException">Thrown if <paramref name="value"/> could not be parsed as a <see langword="long"/>.</exception>
    private static long ToLong(object value)
        => TryToLong(value) ?? throw new RequestException($"Could not convert {value.GetType()} value '{value}' to long.");

    /// <summary>
    /// Parses a response value as a <see langword="double"/>.
    /// </summary>
    /// <param name="value">The response value to parse.</param>
    /// <exception cref="RequestException">Thrown if <paramref name="value"/> could not be parsed as a <see langword="double"/>.</exception>
    private static double ToDouble(object value)
        => TryToDouble(value) ?? throw new RequestException($"Could not convert {value.GetType()} value '{value}' to double.");

    /// <summary>
    /// Parses the given response values as a <see langword="long"/> array.
    /// </summary>
    /// <param name="values">The response values to parse.</param>
    private static long[] ToLongs(object[] values)
        => [.. values.Select(ToLong)];

    /// <summary>
    /// Parses the given response values as a optional <see langword="long"/> array.
    /// </summary>
    /// <param name="values">The response values to parse.</param>
    private static long?[] ToNullableLongs(object?[] values)
        => [.. values.Select(TryToLong)];

    /// <summary>
    /// Parses a response value in Unix milliseconds as a <see cref="DateTimeOffset"/>.
    /// </summary>
    /// <param name="value">The response value to parse.</param>
    private static DateTimeOffset ToDateTimeOffset(object value)
        => DateTimeOffset.FromUnixTimeMilliseconds(ToLong(value));

    /// <summary>
    /// Parses a response value in milliseconds as a <see cref="TimeSpan"/>.
    /// </summary>
    /// <param name="value">The response value to parse.</param>
    private static TimeSpan ToTimeSpan(object value)
        => TimeSpan.FromMilliseconds(ToLong(value));

    /// <summary>
    /// Attempts to parse a response value as a <see langword="double"/>.
    /// </summary>
    /// <param name="value">The response value to parse.</param>
    /// <exception cref="RequestException">Thrown if <paramref name="value"/> could not be parsed as a <see langword="double"/>.</exception>
    /// <exception cref="FormatException">Thrown if <paramref name="value"/> is a non-numeric <see cref="GlideString"/>.</exception>
    private static double? TryToDouble(object? value) => value switch
    {
        null => null,
        double d => d,
        GlideString gs => double.Parse(gs.ToString(), CultureInfo.InvariantCulture),
        _ => throw new RequestException($"Could not convert {value.GetType()} value '{value}' to double."),
    };

    /// <summary>
    /// Attempts to parse a response value as a <see langword="long"/>.
    /// </summary>
    /// <param name="value">The response value to parse.</param>
    /// <exception cref="RequestException">Thrown if <paramref name="value"/> could not be parsed as a <see langword="long"/>.</exception>
    /// <exception cref="FormatException">Thrown if <paramref name="value"/> is a non-numeric <see cref="GlideString"/>.</exception>
    private static long? TryToLong(object? value) => value switch
    {
        null => null,
        long l => l,
        GlideString gs => long.Parse(gs.ToString(), CultureInfo.InvariantCulture),
        _ => throw new RequestException($"Could not convert {value.GetType()} value '{value}' to long."),
    };

    #endregion
    #region Response Map Helpers

    /// <summary>
    /// Returns a required <see langword="bool"/> value from the given response dictionary.
    /// </summary>
    /// <param name="map">The response dictionary.</param>
    /// <param name="key">The field key to read.</param>
    /// <exception cref="RequestException">Thrown if <paramref name="key"/> is missing from <paramref name="map"/>.</exception>
    private static bool GetBool(Dictionary<GlideString, object> map, string key)
        => TryGetBool(map, key) ?? throw new RequestException($"Response missing required field '{key}'");

    /// <summary>
    /// Returns an optional <see langword="bool"/> value from the given response dictionary.
    /// </summary>
    /// <param name="map">The response dictionary.</param>
    /// <param name="key">The field key to read.</param>
    private static bool? TryGetBool(Dictionary<GlideString, object> map, string key)
        => map.TryGetValue(key, out var value) ? ((GlideString)value).ToString() == "1" : null;

    /// <summary>
    /// Returns a required <see langword="char"/> value from the given response dictionary.
    /// </summary>
    /// <param name="map">The response dictionary.</param>
    /// <param name="key">The field key to read.</param>
    /// <exception cref="RequestException">Thrown if the value for <paramref name="key"/> is not a single character.</exception>
    private static char GetChar(Dictionary<GlideString, object> map, string key)
    {
        var s = GetString(map, key);
        return s.Length == 1 ? s[0] : throw new RequestException($"Could not convert '{key}' field string value '{s}' to char.");
    }

    /// <summary>
    /// Returns a required <see langword="double"/> value from the given response dictionary.
    /// </summary>
    /// <param name="map">The response dictionary.</param>
    /// <param name="key">The field key to read.</param>
    /// <exception cref="RequestException">Thrown if <paramref name="key"/> is missing from <paramref name="map"/>.</exception>
    private static double GetDouble(Dictionary<GlideString, object> map, string key)
        => TryGetDouble(map, key) ?? throw new RequestException($"Response missing required field '{key}'");

    /// <summary>
    /// Returns an optional <see langword="double"/> value from the given response dictionary.
    /// </summary>
    /// <param name="map">The response dictionary.</param>
    /// <param name="key">The field key to read.</param>
    /// <exception cref="RequestException">Thrown if the value for <paramref name="key"/> could not be parsed as a <see langword="double"/>.</exception>
    private static double? TryGetDouble(Dictionary<GlideString, object> map, string key)
    {
        if (!map.TryGetValue(key, out var value) || value is null)
        {
            return null;
        }

        return TryToDouble(value);
    }

    /// <summary>
    /// Returns a required <see langword="int"/> value from the given response dictionary.
    /// </summary>
    /// <param name="map">The response dictionary.</param>
    /// <param name="key">The field key to read.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if the value cannot be converted to an integer.</exception>
    private static int GetInt(Dictionary<GlideString, object> map, string key)
    {
        var value = GetLong(map, key);

        ArgumentOutOfRangeException.ThrowIfLessThan(value, int.MinValue);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(value, int.MaxValue);

        return (int)value;
    }

    /// <summary>
    /// Returns a required <see langword="long"/> value from the given response dictionary.
    /// </summary>
    /// <param name="map">The response dictionary.</param>
    /// <param name="key">The field key to read.</param>
    /// <exception cref="RequestException">Thrown if <paramref name="key"/> is missing from <paramref name="map"/>.</exception>
    private static long GetLong(Dictionary<GlideString, object> map, string key)
        => TryGetLong(map, key) ?? throw new RequestException($"Response missing required field '{key}'");

    /// <summary>
    /// Returns an optional <see langword="long"/> value from the given response dictionary.
    /// </summary>
    /// <param name="map">The response dictionary.</param>
    /// <param name="key">The field key to read.</param>
    /// <exception cref="RequestException">Thrown if the value for <paramref name="key"/> could not be parsed as a <see langword="long"/>.</exception>
    private static long? TryGetLong(Dictionary<GlideString, object> map, string key)
    {
        if (!map.TryGetValue(key, out var value) || value is null)
        {
            return null;
        }

        return TryToLong(value);
    }

    /// <summary>
    /// Returns a required <see langword="string"/> value from the given response dictionary.
    /// </summary>
    /// <param name="map">The response dictionary.</param>
    /// <param name="key">The field key to read.</param>
    /// <exception cref="RequestException">Thrown if <paramref name="key"/> is missing from <paramref name="map"/>.</exception>
    private static string GetString(Dictionary<GlideString, object> map, string key)
        => TryGetString(map, key) ?? throw new RequestException($"Response missing required field '{key}'");

    /// <summary>
    /// Returns an optional <see langword="string"/> value from the given response dictionary.
    /// </summary>
    /// <param name="map">The response dictionary.</param>
    /// <param name="key">The field key to read.</param>
    private static string? TryGetString(Dictionary<GlideString, object> map, string key)
        => map.TryGetValue(key, out var value) ? ((GlideString)value).ToString() : null;

    /// <summary>
    /// Returns a required <see langword="object"/> array from the given response dictionary.
    /// </summary>
    /// <param name="map">The response dictionary.</param>
    /// <param name="key">The field key to read.</param>
    /// <exception cref="RequestException">Thrown if <paramref name="key"/> is missing from <paramref name="map"/>.</exception>
    private static object[] GetObjects(Dictionary<GlideString, object> map, string key)
        // An empty array is represented by an explicit null value.
        => map.TryGetValue(key, out var value)
            ? (object[]?)value ?? []
            : throw new RequestException($"Response missing required field '{key}'");

    /// <summary>
    /// Returns a required <see cref="TimeSpan"/> value from the given response dictionary.
    /// </summary>
    /// <param name="map">The response dictionary.</param>
    /// <param name="key">The field key to read.</param>
    private static TimeSpan GetTimeSpan(Dictionary<GlideString, object> map, string key)
        // Expects a server duration string (e.g. "0.123 sec").
        => TimeSpan.FromSeconds(double.Parse(GetString(map, key).Replace(" sec", ""), CultureInfo.InvariantCulture));

    /// <summary>
    /// Returns a required <see cref="ValkeyValue"/> from the given response dictionary.
    /// </summary>
    /// <param name="map">The response dictionary.</param>
    /// <param name="key">The field key to read.</param>
    /// <exception cref="RequestException">Thrown if <paramref name="key"/> is missing from <paramref name="map"/>.</exception>
    private static ValkeyValue GetValkeyValue(Dictionary<GlideString, object> map, string key)
    {
        var result = TryGetValkeyValue(map, key);
        return result != ValkeyValue.Null ? result : throw new RequestException($"Response missing required field '{key}'");
    }

    /// <summary>
    /// Returns an optional <see cref="ValkeyValue"/> from the given response dictionary.
    /// </summary>
    /// <param name="map">The response dictionary.</param>
    /// <param name="key">The field key to read.</param>
    private static ValkeyValue TryGetValkeyValue(Dictionary<GlideString, object> map, string key)
        => map.TryGetValue(key, out var value) ? ToValkeyValue(value) : ValkeyValue.Null;

    /// <summary>
    /// Returns a required <see cref="ValkeyValue"/> array from the given response dictionary.
    /// </summary>
    /// <param name="map">The response dictionary.</param>
    /// <param name="key">The field key to read.</param>
    /// <exception cref="RequestException">Thrown if <paramref name="key"/> is missing from <paramref name="map"/>.</exception>
    private static ValkeyValue[] GetValkeyValues(Dictionary<GlideString, object> map, string key)
        => TryGetValkeyValues(map, key) ?? throw new RequestException($"Response missing required field '{key}'");

    /// <summary>
    /// Returns an optional <see cref="ValkeyValue"/> array from the given response dictionary.
    /// </summary>
    /// <param name="map">The response dictionary.</param>
    /// <param name="key">The field key to read.</param>
    /// <exception cref="RequestException">Thrown if the value for <paramref name="key"/> is not an array.</exception>
    private static ValkeyValue[]? TryGetValkeyValues(Dictionary<GlideString, object> map, string key)
    {
        if (!map.TryGetValue(key, out var value))
        {
            return null;
        }

        return value is object[] arr
            ? ToValkeyValues(arr)
            : throw new RequestException($"Could not convert '{key}' field {value.GetType()} value '{value}' to array.");
    }

    #endregion
}
