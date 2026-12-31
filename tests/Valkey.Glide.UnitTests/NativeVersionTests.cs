// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

namespace Valkey.Glide.UnitTests;

/// <summary>
/// Tests for <see cref="NativeVersion"/>.
/// </summary>
public class NativeVersionTests
{
    #region Tests

    [Theory]
    [InlineData("1.4.0", "1.4.0")]
    [InlineData("1.4.0+2db0fe7", "1.4.0")]
    [InlineData("1.4.0-rc1+2db0fe7", "1.4.0-rc1")]
    [InlineData("1.4.0+build.2db0fe7", "1.4.0+build")]
    public void Check_SameRelease_Passes(string managed, string native)
        => NativeVersion.Check(managed, () => native);

    [Theory]
    [InlineData("1.4.0+2db0fe7", "1.3.0")]
    [InlineData("1.3.0+2db0fe7", "1.4.0")]
    [InlineData("1.4.0+2db0fe7", "1.4.0-rc1")]
    [InlineData("1.4.0+2db0fe7", "unknown")]
    [InlineData("1.4.0+2db0fe7", null)]
    public void Check_DifferentRelease_Throws(string managed, string? native)
    {
        var e = Assert.Throws<InvalidOperationException>(() => NativeVersion.Check(managed, () => native));

        Assert.Contains($"version '{managed.Split('+')[0]}'", e.Message);
        Assert.Contains($"is version '{native}'", e.Message);
    }

    [Theory]
    [InlineData("unknown")]
    [InlineData("1.4.0")]
    public void Check_SourceBuild_AcceptsAnyNativeVersion(string native)
        => NativeVersion.Check("255.255.255+2db0fe7", () => native);

    [Theory]
    [InlineData("1.4.0+2db0fe7")]
    [InlineData("255.255.255+2db0fe7")]
    public void Check_NativeWithoutVersionExport_Throws(string managed)
    {
        var missing = new EntryPointNotFoundException("get_native_version");

        var e = Assert.Throws<InvalidOperationException>(() => NativeVersion.Check(managed, () => throw missing));

        Assert.Same(missing, e.InnerException);
        Assert.Contains("older release", e.Message);
    }

    [Fact]
    public void Verify_BuiltNativeLibrary_Passes()
    {
        // The test run loads the library built from this source tree.
        NativeVersion.Verify();

        // `rust/.cargo/config.toml` supplies "unknown" when the variable is not set.
        string expected = Environment.GetEnvironmentVariable("GLIDE_VERSION") ?? "unknown";
        Assert.Equal(expected, Marshal.PtrToStringUTF8(FFI.GetNativeVersionFfi()));
    }

    // Port 1 has no server, so a call that skips the check cannot reach a real one.
    [Fact]
    public async Task CreateClient_Standalone_VerifiesNativeVersion()
        => await AssertVerifiesAsync(() => GlideClient.CreateClient(
            new ConnectionConfiguration.StandaloneClientConfigurationBuilder().WithAddress("127.0.0.1", 1).Build()));

    [Fact]
    public async Task CreateClient_Cluster_VerifiesNativeVersion()
        => await AssertVerifiesAsync(() => GlideClusterClient.CreateClient(
            new ConnectionConfiguration.ClusterClientConfigurationBuilder().WithAddress("127.0.0.1", 1).Build()));

    [Fact]
    public async Task CreateClient_Monitor_VerifiesNativeVersion()
    {
        using var config = new MonitorConfig("127.0.0.1", 1);

        await AssertVerifiesAsync(() => MonitorClient.CreateClient(config));
    }

    [Fact]
    public async Task Script_VerifiesNativeVersion()
        => await AssertVerifiesAsync(() => Task.FromResult(new Script("return 1")));

    [Fact]
    public async Task GetStatistics_VerifiesNativeVersion()
        => await AssertVerifiesAsync(() => Task.FromResult(BaseClient.GetStatistics()));

    [Fact]
    public async Task SetLoggerConfig_VerifiesNativeVersion()
        => await AssertVerifiesAsync(() =>
        {
            Logger.SetLoggerConfig(Level.Warn);
            return Task.CompletedTask;
        });

    [Fact]
    public async Task OpenTelemetryInit_VerifiesNativeVersion()
    {
        var config = OpenTelemetryConfig.CreateBuilder()
            .WithMetrics(MetricsConfig.CreateBuilder().WithEndpoint("http://127.0.0.1:1").Build())
            .Build();

        await AssertVerifiesAsync(() =>
        {
            OpenTelemetry.Init(config);
            return Task.CompletedTask;
        });
    }

    #endregion
    #region Helpers

    // Makes the check fail, then asserts that `firstNativeCall` runs it. The override flows only
    // with this test, so tests running in parallel are not affected.
    private static async Task AssertVerifiesAsync(Func<Task> firstNativeCall)
    {
        var failure = new InvalidOperationException("native version check");
        NativeVersion.CheckOverride.Value = () => throw failure;

        var thrown = await Assert.ThrowsAsync<InvalidOperationException>(firstNativeCall);

        Assert.Same(failure, thrown);
    }

    #endregion
}
