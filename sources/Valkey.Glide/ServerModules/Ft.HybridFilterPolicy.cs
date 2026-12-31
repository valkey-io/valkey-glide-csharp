// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

namespace Valkey.Glide.ServerModules;

// Extension members must be in a top-level static class (CS1109, CS9283), so this file has two
// top-level types. Disable SA1402 to keep the enum and its conversions together in one file.
#pragma warning disable SA1402

public static partial class Ft
{
    /// <summary>
    /// Controls how a VSIM pre-filter (see <see cref="HybridVsimFilter"/>) is applied against the vector search.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.hybrid/">Valkey commands – FT.HYBRID</seealso>
    public enum HybridFilterPolicy
    {
        /// <summary>
        /// Applies the filter to each candidate as it is produced (<c>ADHOC</c>).
        /// </summary>
        Adhoc,

        /// <summary>
        /// Applies the filter to batches of candidates drawn from the vector index (<c>BATCHES</c>).
        /// </summary>
        Batches,
    }
}

/// <summary>
/// Conversions for <see cref="Ft.HybridFilterPolicy"/>.
/// </summary>
internal static class FtHybridFilterPolicyExtensions
{
    /// <param name="policy">The filter policy to convert.</param>
    extension(Ft.HybridFilterPolicy policy)
    {
        /// <summary>
        /// Converts the given <see cref="Ft.HybridFilterPolicy"/> to the corresponding command arguments.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="policy"/> is not a supported <see cref="Ft.HybridFilterPolicy"/> value.</exception>
        internal GlideString[] ToArgs() => policy switch
        {
            Ft.HybridFilterPolicy.Adhoc => [ValkeyLiterals.ADHOC],
            Ft.HybridFilterPolicy.Batches => [ValkeyLiterals.BATCHES],
            _ => throw new ArgumentOutOfRangeException(nameof(policy)),
        };
    }
}
