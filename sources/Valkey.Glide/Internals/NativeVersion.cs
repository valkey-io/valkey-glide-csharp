// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using System.Reflection;
using System.Runtime.InteropServices;

namespace Valkey.Glide.Internals;

/// <summary>
/// Rejects a native library that is from a different release than this assembly. The two exchange
/// structs with no other check, so a mismatch can abort the process or change the client's settings.
/// </summary>
internal static class NativeVersion
{
    #region Internal Fields

    // Replaces the check in the current asynchronous flow only. For testing purposes only.
    internal static readonly AsyncLocal<Action?> CheckOverride = new();

    #endregion
    #region Constants

    // The assembly version of a build from source, which has no release version to compare.
    private const string SourceBuildVersion = "255.255.255";

    #endregion
    #region Private Fields

    // Stops checking after the first success. `PublicationOnly` does not cache exceptions, so a call
    // that failed because the library could not be loaded can be retried.
    private static readonly Lazy<bool> Verified = new(
        () =>
        {
            Check(AssemblyInformationalVersion, ReadNativeVersion);
            return true;
        },
        LazyThreadSafetyMode.PublicationOnly);

    #endregion
    #region Private Properties

    private static string AssemblyInformationalVersion
        => typeof(NativeVersion).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion
            ?? SourceBuildVersion;

    #endregion
    #region Internal Methods

    /// <summary>
    /// Verifies the loaded native library. Call before the first native call of a feature.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown if the native library is from a different release.</exception>
    internal static void Verify()
    {
        if (CheckOverride.Value is { } check)
        {
            check();
            return;
        }

        _ = Verified.Value;
    }

    /// <summary>
    /// Compares the version of this assembly with the version the native library reports.
    /// </summary>
    /// <param name="managedVersion">The informational version of this assembly.</param>
    /// <param name="readNativeVersion">Reads the version of the native library.</param>
    /// <exception cref="InvalidOperationException">Thrown if the versions differ, or the library cannot report one.</exception>
    internal static void Check(string managedVersion, Func<string?> readNativeVersion)
    {
        string managed = WithoutBuildMetadata(managedVersion);
        string native;

        try
        {
            native = WithoutBuildMetadata(readNativeVersion() ?? string.Empty);
        }
        catch (EntryPointNotFoundException e)
        {
            throw Mismatch(managed, "is from an older release that does not report its version", e);
        }

        if (managed != SourceBuildVersion && managed != native)
        {
            throw Mismatch(managed, $"is version '{native}'");
        }
    }

    #endregion
    #region Private Methods

    private static string? ReadNativeVersion() => Marshal.PtrToStringUTF8(FFI.GetNativeVersionFfi());

    // Removes the `+<commit>` suffix that the build appends.
    private static string WithoutBuildMetadata(string version) => version.Split('+')[0];

    private static InvalidOperationException Mismatch(string managed, string nativeProblem, Exception? inner = null)
        => new(
            $"Valkey.Glide version '{managed}' cannot use the loaded native library 'libglide_rs', which {nativeProblem}. "
                + "Deploy both from the same Valkey.Glide package.",
            inner);

    #endregion
}
