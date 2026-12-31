// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

namespace Valkey.Glide.ServerModules;

// Extension members must be in a top-level static class (CS1109, CS9283), so this file has two
// top-level types. Disable SA1402 to keep the enum and its conversions together in one file.
#pragma warning disable SA1402

public static partial class Ft
{
    // TODO #685: Remove ReducerFunction.
    /// <summary>
    /// Reducer functions for an aggregate command.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.aggregate/">Valkey commands – FT.AGGREGATE</seealso>
    public enum ReducerFunction
    {
        /// <summary>
        /// Counts the number of records in each group (<c>COUNT</c>).
        /// </summary>
        Count,

        /// <summary>
        /// Counts the number of distinct values of an expression (<c>COUNT_DISTINCT</c>).
        /// </summary>
        CountDistinct,

        /// <summary>
        /// Sums the values of an expression (<c>SUM</c>).
        /// </summary>
        Sum,

        /// <summary>
        /// Returns the minimum value of an expression (<c>MIN</c>).
        /// </summary>
        Min,

        /// <summary>
        /// Returns the maximum value of an expression (<c>MAX</c>).
        /// </summary>
        Max,

        /// <summary>
        /// Returns the average value of an expression (<c>AVG</c>).
        /// </summary>
        Avg,

        /// <summary>
        /// Returns the standard deviation of the values of an expression (<c>STDDEV</c>).
        /// </summary>
        Stddev,

        /// <summary>
        /// Returns all values of an expression as a list (<c>TOLIST</c>).
        /// </summary>
        ToList,

        /// <summary>
        /// Returns the value of an expression from a single record, optionally the first when ordered by
        /// another expression (<c>FIRST_VALUE</c>).
        /// </summary>
        FirstValue,

        /// <summary>
        /// Returns a random sample of the values of an expression (<c>RANDOM_SAMPLE</c>).
        /// </summary>
        RandomSample,

        /// <summary>
        /// Returns the approximate number of distinct values of an expression (<c>COUNT_DISTINCTISH</c>).
        /// </summary>
        CountDistinctish,

        /// <summary>
        /// Returns an approximation of the value at a given quantile of an expression (<c>QUANTILE</c>).
        /// </summary>
        Quantile,
    }
}

/// <summary>
/// Conversions for <see cref="Ft.ReducerFunction"/>.
/// </summary>
internal static class FtReducerFunctionExtensions
{
    /// <param name="function">The reducer function to convert.</param>
    extension(Ft.ReducerFunction function)
    {
        /// <summary>
        /// Converts the given <see cref="Ft.ReducerFunction"/> to the corresponding command arguments.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="function"/> is not a supported <see cref="Ft.ReducerFunction"/> value.</exception>
        internal GlideString[] ToArgs() => function switch
        {
            Ft.ReducerFunction.Count => [ValkeyLiterals.COUNT],
            Ft.ReducerFunction.CountDistinct => [ValkeyLiterals.COUNT_DISTINCT],
            Ft.ReducerFunction.Sum => [ValkeyLiterals.SUM],
            Ft.ReducerFunction.Min => [ValkeyLiterals.MIN],
            Ft.ReducerFunction.Max => [ValkeyLiterals.MAX],
            Ft.ReducerFunction.Avg => [ValkeyLiterals.AVG],
            Ft.ReducerFunction.Stddev => [ValkeyLiterals.STDDEV],
            Ft.ReducerFunction.ToList => [ValkeyLiterals.TOLIST],
            Ft.ReducerFunction.FirstValue => [ValkeyLiterals.FIRST_VALUE],
            Ft.ReducerFunction.RandomSample => [ValkeyLiterals.RANDOM_SAMPLE],
            Ft.ReducerFunction.CountDistinctish => [ValkeyLiterals.COUNT_DISTINCTISH],
            Ft.ReducerFunction.Quantile => [ValkeyLiterals.QUANTILE],
            _ => throw new ArgumentOutOfRangeException(nameof(function)),
        };
    }
}
