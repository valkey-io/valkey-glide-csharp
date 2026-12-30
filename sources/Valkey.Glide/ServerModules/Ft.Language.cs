// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using static Valkey.Glide.Errors;

namespace Valkey.Glide.ServerModules;

// Extension members must be in a top-level static class (CS1109, CS9283), so this file has two
// top-level types. Disable SA1402 to keep the enum and its conversions together in one file.
#pragma warning disable SA1402

public static partial class Ft
{
    /// <summary>
    /// The language that controls lexical parsing and stemming of text fields.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.create/">Valkey commands – FT.CREATE</seealso>
    public enum Language
    {
        /// <summary>
        /// Arabic (<c>ARABIC</c>).
        /// </summary>
        Arabic,

        /// <summary>
        /// Dutch (<c>DUTCH</c>).
        /// </summary>
        Dutch,

        /// <summary>
        /// English (<c>ENGLISH</c>).
        /// </summary>
        English,

        /// <summary>
        /// French (<c>FRENCH</c>).
        /// </summary>
        French,

        /// <summary>
        /// German (<c>GERMAN</c>).
        /// </summary>
        German,

        /// <summary>
        /// Indonesian (<c>INDONESIAN</c>).
        /// </summary>
        Indonesian,

        /// <summary>
        /// Italian (<c>ITALIAN</c>).
        /// </summary>
        Italian,

        /// <summary>
        /// Portuguese (<c>PORTUGUESE</c>).
        /// </summary>
        Portuguese,

        /// <summary>
        /// Russian (<c>RUSSIAN</c>).
        /// </summary>
        Russian,

        /// <summary>
        /// Spanish (<c>SPANISH</c>).
        /// </summary>
        Spanish,

        /// <summary>
        /// Swedish (<c>SWEDISH</c>).
        /// </summary>
        Swedish,

        /// <summary>
        /// Turkish (<c>TURKISH</c>).
        /// </summary>
        Turkish,
    }
}

/// <summary>
/// Conversions for <see cref="Ft.Language"/>.
/// </summary>
internal static class FtLanguageExtensions
{
    /// <param name="language">The language to convert.</param>
    extension(Ft.Language language)
    {
        /// <summary>
        /// Converts the given server response to the corresponding <see cref="Ft.Language"/>.
        /// </summary>
        /// <param name="value">The value to parse.</param>
        /// <exception cref="RequestException">Thrown if <paramref name="value"/> is not a valid <see cref="Ft.Language"/>.</exception>
        internal static Ft.Language Parse(string value) => value switch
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
        /// Converts the given <see cref="Ft.Language"/> to the corresponding command arguments.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="language"/> is not a supported <see cref="Ft.Language"/> value.</exception>
        internal GlideString[] ToArgs() => language switch
        {
            Ft.Language.Arabic => [ValkeyLiterals.ARABIC],
            Ft.Language.Dutch => [ValkeyLiterals.DUTCH],
            Ft.Language.English => [ValkeyLiterals.ENGLISH],
            Ft.Language.French => [ValkeyLiterals.FRENCH],
            Ft.Language.German => [ValkeyLiterals.GERMAN],
            Ft.Language.Indonesian => [ValkeyLiterals.INDONESIAN],
            Ft.Language.Italian => [ValkeyLiterals.ITALIAN],
            Ft.Language.Portuguese => [ValkeyLiterals.PORTUGUESE],
            Ft.Language.Russian => [ValkeyLiterals.RUSSIAN],
            Ft.Language.Spanish => [ValkeyLiterals.SPANISH],
            Ft.Language.Swedish => [ValkeyLiterals.SWEDISH],
            Ft.Language.Turkish => [ValkeyLiterals.TURKISH],
            _ => throw new ArgumentOutOfRangeException(nameof(language)),
        };
    }
}
