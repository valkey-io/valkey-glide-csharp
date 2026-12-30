// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using static Valkey.Glide.Errors;

namespace Valkey.Glide.ServerModules;

// Extension members must be in a top-level static class (CS1109, CS9283), so this file has two
// top-level types. Disable SA1402 to keep the enum and its conversions together in one file.
#pragma warning disable SA1402

public static partial class Ft
{
    /// <summary>
    /// The distance metric used to measure similarity in a vector search index.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.create/">Valkey commands – FT.CREATE</seealso>
    public enum DistanceMetric
    {
        /// <summary>
        /// Cosine distance.
        /// </summary>
        Cosine,

        /// <summary>
        /// Euclidean (L2) distance.
        /// </summary>
        Euclidean,

        /// <summary>
        /// Inner product distance.
        /// </summary>
        InnerProduct,
    }
}

/// <summary>
/// Conversions for <see cref="Ft.DistanceMetric"/>.
/// </summary>
internal static class FtDistanceMetricExtensions
{
    /// <param name="metric">The distance metric to convert.</param>
    extension(Ft.DistanceMetric metric)
    {
        /// <summary>
        /// Converts the given server response to the corresponding <see cref="Ft.DistanceMetric"/>.
        /// </summary>
        /// <param name="value">The value to parse.</param>
        /// <exception cref="RequestException">Thrown if <paramref name="value"/> is not a valid <see cref="Ft.DistanceMetric"/>.</exception>
        internal static Ft.DistanceMetric Parse(string value) => value switch
        {
            "COSINE" => Ft.DistanceMetric.Cosine,
            "IP" => Ft.DistanceMetric.InnerProduct,
            "L2" => Ft.DistanceMetric.Euclidean,
            _ => throw new RequestException($"Unknown FT.INFO distance_metric: '{value}'"),
        };

        /// <summary>
        /// Converts the given <see cref="Ft.DistanceMetric"/> to the corresponding command arguments.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="metric"/> is not a supported <see cref="Ft.DistanceMetric"/> value.</exception>
        internal GlideString[] ToArgs() => metric switch
        {
            Ft.DistanceMetric.Cosine => [ValkeyLiterals.COSINE],
            Ft.DistanceMetric.Euclidean => [ValkeyLiterals.L2],
            Ft.DistanceMetric.InnerProduct => [ValkeyLiterals.IP],
            _ => throw new ArgumentOutOfRangeException(nameof(metric)),
        };
    }
}
