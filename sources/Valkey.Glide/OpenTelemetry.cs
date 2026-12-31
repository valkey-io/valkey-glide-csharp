// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using System.Runtime.InteropServices;

using Valkey.Glide.Internals;

namespace Valkey.Glide;

/// <summary>
/// OpenTelemetry integration for Valkey GLIDE.
/// OpenTelemetry can only be initialized once per process.
/// </summary>
/// <seealso href="https://glide.valkey.io/how-to/monitoring/open-telemetry/">Valkey GLIDE – Configure OpenTelemetry</seealso>
public static class OpenTelemetry
{
    /// <summary>
    /// Internal delegate for FFI initialization.
    /// For testing purposes only.
    /// See <see cref="T:Valkey.Glide.Tests.OpenTelemetryTests"/>.
    /// </summary>
    internal static Func<IntPtr, IntPtr> InitOpenTelemetryFfi = FFI.InitOpenTelemetryFfi;

    private static readonly object Lock = new();
    private static OpenTelemetryConfig? s_config;

    /// <summary>
    /// Initialize OpenTelemetry with the provided configuration.
    /// Can only be called once per process. Subsequent calls will be ignored.
    /// </summary>
    /// <param name="config">The OpenTelemetry configuration.</param>
    /// <exception cref="ArgumentNullException">Thrown if config is null.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the native library is from a different release than this assembly.</exception>
    public static void Init(OpenTelemetryConfig config)
    {
        if (config == null)
        {
            throw new ArgumentNullException(nameof(config));
        }

        // Before the lock, so a mismatch does not leave OpenTelemetry marked as initialized.
        NativeVersion.Verify();

        lock (Lock)
        {
            if (s_config != null)
            {
                Logger.Log(Level.Warn, "GlideOpenTelemetry", "OpenTelemetry already initialized - ignoring new configuration");
                return;
            }

            s_config = config;

            // Initialize via FFI
            InitInternal();

            Logger.Log(Level.Info, "GlideOpenTelemetry", "OpenTelemetry initialized");
        }
    }

    /// <summary>
    /// Check if OpenTelemetry is initialized.
    /// </summary>
    /// <returns>True if initialized, false otherwise.</returns>
    public static bool IsInitialized()
    {
        lock (Lock)
        {
            return s_config != null;
        }
    }

    /// <summary>
    /// Get the current sample percentage for traces.
    /// </summary>
    /// <returns>The sample percentage if traces are configured, null otherwise.</returns>
    public static uint? GetSamplePercentage()
    {
        lock (Lock)
        {
            return s_config?.Traces?.SamplePercentage;
        }
    }

    /// <summary>
    /// Set the sample percentage for traces at runtime.
    /// </summary>
    /// <param name="percentage">The sample percentage (0-100).</param>
    /// <exception cref="ArgumentNullException">Thrown if percentage is null.</exception>
    /// <exception cref="ArgumentException">Thrown if percentage is greater than 100.</exception>
    /// <exception cref="InvalidOperationException">Thrown if OpenTelemetry is not initialized or traces are not configured.</exception>
    public static void SetSamplePercentage(uint percentage)
    {
        if (!IsInitialized())
        {
            throw new InvalidOperationException("OpenTelemetry not initialized");
        }

        lock (Lock)
        {
            if (s_config?.Traces == null)
            {
                throw new InvalidOperationException("OpenTelemetry traces not initialized");
            }

            s_config.Traces.SamplePercentage = percentage;
        }
    }

    /// <summary>
    /// Determine if the current request should be sampled for tracing.
    /// </summary>
    /// <returns>True if the request should be sampled, false otherwise.</returns>
    internal static bool ShouldSample()
    {
        if (!IsInitialized())
        {
            return false;
        }

        var percentage = GetSamplePercentage();
        return Random.Shared.Next(100) < percentage;
    }

    /// <summary>
    /// Clear the OpenTelemetry configuration.
    /// For testing purposes only.
    /// See <see cref="T:Valkey.Glide.Tests.OpenTelemetryTests"/>.
    ///
    /// Note that this method only clear OpenTelemetry in the C#
    /// client: the underlying Rust OpenTelemetry initialization
    /// remains active for the process lifetime.
    /// </summary>
    internal static void Clear()
    {
        lock (Lock)
        {
            s_config = null;
        }
    }

    /// <summary>
    /// Initialize OpenTelemetry via FFI.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown if OpenTelemetry initialization fails.</exception>
    private static void InitInternal()
    {
        var config = s_config!;

        var ffiConfig = new FFI.OpenTelemetryConfig(
            config.Traces != null ? new FFI.TracesConfig(config.Traces.Endpoint, config.Traces.SamplePercentage) : null,
            config.Metrics != null ? new FFI.MetricsConfig(config.Metrics.Endpoint) : null,
            config.FlushIntervalMs
        );

        // Marshal the config to unmanaged memory
        var configPtr = Marshal.AllocHGlobal(Marshal.SizeOf<FFI.OpenTelemetryConfig>());
        try
        {
            Marshal.StructureToPtr(ffiConfig, configPtr, false);
            var errorPtr = InitOpenTelemetryFfi(configPtr);

            if (errorPtr != IntPtr.Zero)
            {
                var errorMsg = Marshal.PtrToStringUTF8(errorPtr);
                FFI.FreeString(errorPtr);
                throw new InvalidOperationException($"Failed to initialize OpenTelemetry: {errorMsg}");
            }
        }
        finally
        {
            Marshal.FreeHGlobal(configPtr);
        }
    }
}
