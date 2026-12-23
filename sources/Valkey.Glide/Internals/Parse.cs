// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using Valkey.Glide.ServerModules;

using static Valkey.Glide.Errors;

namespace Valkey.Glide.Internals;

/// <summary>
/// Static methods for parsing enum values from server replies.
/// </summary>
internal static class Parse
{
    /// <summary>
    /// Parses the given value as a <see cref="Ft.DataType"/>.
    /// </summary>
    /// <param name="value">The value to parse.</param>
    /// <exception cref="RequestException">Thrown if <paramref name="value"/> is not a valid <see cref="Ft.DataType"/>.</exception>
    internal static Ft.DataType DataType(string value) => value switch
    {
        "HASH" => Ft.DataType.Hash,
        "JSON" => Ft.DataType.Json,
        _ => throw new RequestException($"Unknown FT.INFO key_type: '{value}'"),
    };

    /// <summary>
    /// Parses the given value as a <see cref="Ft.DistanceMetric"/>.
    /// </summary>
    /// <param name="value">The value to parse.</param>
    /// <exception cref="RequestException">Thrown if <paramref name="value"/> is not a valid <see cref="Ft.DistanceMetric"/>.</exception>
    internal static Ft.DistanceMetric DistanceMetric(string value) => value switch
    {
        "COSINE" => Ft.DistanceMetric.Cosine,
        "IP" => Ft.DistanceMetric.InnerProduct,
        "L2" => Ft.DistanceMetric.Euclidean,
        _ => throw new RequestException($"Unknown FT.INFO distance_metric: '{value}'"),
    };

    /// <summary>
    /// Parses the given value as a <see cref="Ft.InfoState"/>.
    /// </summary>
    /// <param name="value">The value to parse.</param>
    /// <exception cref="RequestException">Thrown if <paramref name="value"/> is not a valid <see cref="Ft.InfoState"/>.</exception>
    internal static Ft.InfoState InfoState(string value) => value switch
    {
        "ready" => Ft.InfoState.Ready,
        "backfill_in_progress" => Ft.InfoState.BackfillInProgress,
        "backfill_paused_by_oom" => Ft.InfoState.BackfillPausedByOom,
        _ => throw new RequestException($"Unknown FT.INFO state: '{value}'"),
    };

    /// <summary>
    /// Parses the given value as a <see cref="Ft.Language"/>.
    /// </summary>
    /// <param name="value">The value to parse.</param>
    /// <exception cref="RequestException">Thrown if <paramref name="value"/> is not a valid <see cref="Ft.Language"/>.</exception>
    internal static Ft.Language Language(string value) => value switch
    {
        "arabic" => Ft.Language.Arabic,
        "dutch" => Ft.Language.Dutch,
        "english" => Ft.Language.English,
        "french" => Ft.Language.French,
        "german" => Ft.Language.German,
        "indonesian" => Ft.Language.Indonesian,
        "italian" => Ft.Language.Italian,
        "portuguese" => Ft.Language.Portuguese,
        "russian" => Ft.Language.Russian,
        "spanish" => Ft.Language.Spanish,
        "swedish" => Ft.Language.Swedish,
        "turkish" => Ft.Language.Turkish,
        _ => throw new RequestException($"Unknown FT.INFO language: '{value}'"),
    };

    /// <summary>
    /// Parses the given value as a <see cref="Ft.VectorType"/>.
    /// </summary>
    /// <param name="value">The value to parse.</param>
    /// <exception cref="RequestException">Thrown if <paramref name="value"/> is not a valid <see cref="Ft.VectorType"/>.</exception>
    internal static Ft.VectorType VectorType(string value) => value switch
    {
        "BFLOAT16" => Ft.VectorType.BFloat16,
        "FLOAT16" => Ft.VectorType.Float16,
        "FLOAT32" => Ft.VectorType.Float32,
        _ => throw new RequestException($"Unknown FT.INFO data_type: '{value}'"),
    };
}
