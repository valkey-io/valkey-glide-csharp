// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using static Valkey.Glide.Errors;

namespace Valkey.Glide.ServerModules;

// Extension members must be in a top-level static class (CS1109, CS9283), so this file has two
// top-level types. Disable SA1402 to keep the enum and its conversions together in one file.
#pragma warning disable SA1402

public static partial class Ft
{
    /// <summary>
    /// The element type and encoding of a vector search index field.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.create/">Valkey commands – FT.CREATE</seealso>
    public enum VectorType
    {
        /// <summary>
        /// 4 bytes per element, IEEE 754 single precision (<c>FLOAT32</c>).
        /// </summary>
        Float32,

        /// <summary>
        /// 2 bytes per element, IEEE 754 half precision (<c>FLOAT16</c>).
        /// </summary>
        Float16,

        /// <summary>
        /// 2 bytes per element, brain floating point (<c>BFLOAT16</c>).
        /// </summary>
        BFloat16,
    }
}

/// <summary>
/// Conversions for <see cref="Ft.VectorType"/>.
/// </summary>
internal static class FtVectorTypeExtensions
{
    /// <param name="vectorType">The vector type to convert.</param>
    extension(Ft.VectorType vectorType)
    {
        /// <summary>
        /// Converts the given server response to the corresponding <see cref="Ft.VectorType"/>.
        /// </summary>
        /// <param name="value">The value to parse.</param>
        /// <exception cref="RequestException">Thrown if <paramref name="value"/> is not a valid <see cref="Ft.VectorType"/>.</exception>
        internal static Ft.VectorType Parse(string value) => value switch
        {
            "BFLOAT16" => Ft.VectorType.BFloat16,
            "FLOAT16" => Ft.VectorType.Float16,
            "FLOAT32" => Ft.VectorType.Float32,
            _ => throw new RequestException($"Unknown FT.INFO data_type: '{value}'"),
        };

        /// <summary>
        /// Converts the given <see cref="Ft.VectorType"/> to the corresponding command arguments.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="vectorType"/> is not a supported <see cref="Ft.VectorType"/> value.</exception>
        internal GlideString[] ToArgs() => vectorType switch
        {
            Ft.VectorType.Float32 => [ValkeyLiterals.FLOAT32],
            Ft.VectorType.Float16 => [ValkeyLiterals.FLOAT16],
            Ft.VectorType.BFloat16 => [ValkeyLiterals.BFLOAT16],
            _ => throw new ArgumentOutOfRangeException(nameof(vectorType)),
        };
    }
}
