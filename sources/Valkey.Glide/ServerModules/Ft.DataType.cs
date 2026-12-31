// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using static Valkey.Glide.Errors;

namespace Valkey.Glide.ServerModules;

// Extension members must be in a top-level static class (CS1109, CS9283), so this file has two
// top-level types. Disable SA1402 to keep the enum and its conversions together in one file.
#pragma warning disable SA1402

public static partial class Ft
{
    /// <summary>
    /// The data type used to store documents in a search index.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.create/">Valkey commands – FT.CREATE</seealso>
    public enum DataType
    {
        /// <summary>
        /// Data stored in hashes. Field identifiers are hash field names.
        /// </summary>
        Hash,

        /// <summary>
        /// Data stored as JSON. Field identifiers are JSON paths.
        /// </summary>
        Json,
    }
}

/// <summary>
/// Conversions for <see cref="Ft.DataType"/>.
/// </summary>
internal static class FtDataTypeExtensions
{
    /// <param name="dataType">The data type to convert.</param>
    extension(Ft.DataType dataType)
    {
        /// <summary>
        /// Converts the given server response to the corresponding <see cref="Ft.DataType"/>.
        /// </summary>
        /// <param name="value">The value to parse.</param>
        /// <exception cref="RequestException">Thrown if <paramref name="value"/> is not a valid <see cref="Ft.DataType"/>.</exception>
        internal static Ft.DataType Parse(string value) => value switch
        {
            "HASH" => Ft.DataType.Hash,
            "JSON" => Ft.DataType.Json,
            _ => throw new RequestException($"Unknown FT.INFO key_type: '{value}'"),
        };

        /// <summary>
        /// Converts the given <see cref="Ft.DataType"/> to the corresponding command arguments.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="dataType"/> is not a supported <see cref="Ft.DataType"/> value.</exception>
        internal GlideString[] ToArgs() => dataType switch
        {
            Ft.DataType.Hash => [ValkeyLiterals.HASH],
            Ft.DataType.Json => [ValkeyLiterals.JSON],
            _ => throw new ArgumentOutOfRangeException(nameof(dataType)),
        };
    }
}
