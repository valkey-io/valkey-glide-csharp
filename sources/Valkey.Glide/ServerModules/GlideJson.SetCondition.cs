// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using System.ComponentModel;

namespace Valkey.Glide.ServerModules;

// Extension members must be in a top-level static class (CS1109, CS9283), so this file has two
// top-level types. Disable SA1402 to keep the enum and its conversions together in one file.
#pragma warning disable SA1402

public static partial class GlideJson
{
    /// <summary>
    /// Specifies the condition for JSON.SET command execution.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/json.set/">Valkey commands – JSON.SET</seealso>
    public enum SetCondition
    {
        /// <summary>
        /// Always set the value (default behavior).
        /// </summary>
        None,

        /// <summary>
        /// Only set if the key/path does not already exist (NX).
        /// </summary>
        OnlyIfNotExists,

        /// <summary>
        /// Only set if the key/path already exists (XX).
        /// </summary>
        OnlyIfExists,

        // TODO #671: Remove deprecated value.
        /// <inheritdoc cref="OnlyIfNotExists"/>
        [Obsolete("Use " + nameof(OnlyIfNotExists) + " instead. See https://github.com/valkey-io/valkey-glide-csharp/issues/671")]
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        OnlyIfDoesNotExist = OnlyIfNotExists,
    }
}

/// <summary>
/// Conversions for <see cref="GlideJson.SetCondition"/>.
/// </summary>
internal static class GlideJsonSetConditionExtensions
{
    /// <param name="condition">The set condition to convert.</param>
    extension(GlideJson.SetCondition condition)
    {
        /// <summary>
        /// Converts the given <see cref="GlideJson.SetCondition"/> to the corresponding command arguments.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="condition"/> is not a supported <see cref="GlideJson.SetCondition"/> value.</exception>
        internal GlideString[] ToArgs() => condition switch
        {
            GlideJson.SetCondition.None => [],
            GlideJson.SetCondition.OnlyIfNotExists => [ValkeyLiterals.NX],
            GlideJson.SetCondition.OnlyIfExists => [ValkeyLiterals.XX],
            _ => throw new ArgumentOutOfRangeException(nameof(condition)),
        };
    }
}
