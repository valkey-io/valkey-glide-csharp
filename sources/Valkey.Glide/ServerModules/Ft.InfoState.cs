// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using static Valkey.Glide.Errors;

namespace Valkey.Glide.ServerModules;

// Extension members must be in a top-level static class (CS1109, CS9283), so this file has two
// top-level types. Disable SA1402 to keep the enum and its conversions together in one file.
#pragma warning disable SA1402

public static partial class Ft
{
    /// <summary>
    /// The state of a search index.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.info/">Valkey commands – FT.INFO</seealso>
    public enum InfoState
    {
        /// <summary>
        /// The index is ready (<c>ready</c>).
        /// </summary>
        Ready,

        /// <summary>
        /// The index is backfilling existing data (<c>backfill_in_progress</c>).
        /// </summary>
        BackfillInProgress,

        /// <summary>
        /// The index backfill has been paused due to an out-of-memory condition (<c>backfill_paused_by_oom</c>).
        /// </summary>
        BackfillPausedByOom,
    }
}

/// <summary>
/// Conversions for <see cref="Ft.InfoState"/>.
/// </summary>
internal static class FtInfoStateExtensions
{
    extension(Ft.InfoState)
    {
        /// <summary>
        /// Converts the given server response to the corresponding <see cref="Ft.InfoState"/>.
        /// </summary>
        /// <param name="value">The value to parse.</param>
        /// <exception cref="RequestException">Thrown if <paramref name="value"/> is not a valid <see cref="Ft.InfoState"/>.</exception>
        internal static Ft.InfoState Parse(string value) => value switch
        {
            "ready" => Ft.InfoState.Ready,
            "backfill_in_progress" => Ft.InfoState.BackfillInProgress,
            "backfill_paused_by_oom" => Ft.InfoState.BackfillPausedByOom,
            _ => throw new RequestException($"Unknown FT.INFO state: '{value}'"),
        };

    }
}
