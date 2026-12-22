// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using System.Reflection;

namespace Valkey.Glide.IntegrationTests;

/// <summary>
/// Tests that the compiled assembly reports the version it was released as, not the
/// <c>255.255.255</c> placeholder from the project file.
/// </summary>
public class AssemblyVersionTests
{
    [Fact]
    public void TestAssembly_ReportsPackageVersion()
    {
        // Set by the CD workflow when it tests the packed NuGet package, and
        // "unknown" or unset for local and CI builds from source.
        var packageVersion = Environment.GetEnvironmentVariable("GLIDE_VERSION");
        if (string.IsNullOrEmpty(packageVersion) || packageVersion == "unknown")
        {
            Assert.Skip("GLIDE_VERSION is not set: the assembly is not built from a release version.");
        }

        var assembly = typeof(ConnectionMultiplexer).Assembly;
        var informationalVersion = assembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?
            .InformationalVersion;

        // The SDK appends "+<commit>" to the version.
        Assert.NotNull(informationalVersion);
        Assert.StartsWith(packageVersion, informationalVersion, StringComparison.Ordinal);
        Assert.DoesNotContain("255.255.255", informationalVersion, StringComparison.Ordinal);
    }
}
