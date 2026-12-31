// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using System.Collections.Concurrent;

using Valkey.Glide.ServerModules;

namespace Valkey.Glide.IntegrationTests;

/// <summary>
/// Utility methods for checking Valkey module availability in integration tests.
/// </summary>
internal static class ModuleUtils
{
    private static readonly System.Version MinimumSearchFeatureLevel = new(1, 3, 0);

    private static readonly ConcurrentDictionary<bool, Lazy<Task<string?>>> SearchFeatureChecks = new();

    /// <summary>
    /// Checks if the JSON module is available on the server.
    /// </summary>
    /// <param name="client">The client to use for the check.</param>
    /// <returns>True if the JSON module is available, false otherwise.</returns>
    public static async Task<bool> IsJsonModuleAvailableAsync(BaseClient client)
    {
        try
        {
            // Try a simple JSON.SET command to check if the module is loaded
            string testKey = $"__json_module_check_{Guid.NewGuid()}";
            GlideString[] args = ["JSON.SET", testKey, "$", "{}"];

            if (client is GlideClient standaloneClient)
            {
                _ = await standaloneClient.CustomCommand(args);
            }
            else if (client is GlideClusterClient clusterClient)
            {
                _ = await clusterClient.CustomCommand(args);
            }
            else
            {
                return false;
            }

            // Clean up the test key
            _ = await client.DeleteAsync(testKey);
            return true;
        }
        catch (Errors.RequestException)
        {
            // JSON module is not available
            return false;
        }
    }

    /// <summary>
    /// Skips the test if the JSON module is not available on the server.
    /// </summary>
    /// <param name="client">The client to use for the check.</param>
    public static async Task SkipIfJsonModuleNotAvailableAsync(BaseClient client)
    {
        bool isAvailable = await IsJsonModuleAvailableAsync(client);
        Assert.SkipWhen(!isAvailable, "JSON module is not available on the server");
    }

    /// <summary>
    /// Skips the test if the Search module is not available on the server. When it is available, fails the test
    /// unless every server runs Search 1.3 or later with <c>search.emulate-release</c> at 1.3.0 or later.
    /// </summary>
    /// <param name="client">The client to use for the check.</param>
    public static async Task SkipIfSearchModuleNotAvailableAsync(BaseClient client)
    {
        // TODO #361: Use client.ModuleListAsync() once implemented.
        // TODO #697: Fail instead of skip when the Search module is missing from a module server.
        try
        {
            _ = await Ft.ListAsync(client);
        }
        catch (Exception ex) when (
            ex.Message.Contains("unknown command", StringComparison.OrdinalIgnoreCase) ||
                ex.Message.Contains("ERR unknown", StringComparison.OrdinalIgnoreCase) ||
                ex.Message.Contains("not loaded", StringComparison.OrdinalIgnoreCase))
        {
            Assert.Skip("Search module is not available on the server");
        }

        // TODO #698: Verify the Search 1.3 requirement once in the module job's CI step and remove this per-server check.
        Lazy<Task<string?>> check = SearchFeatureChecks.GetOrAdd(
            client is GlideClusterClient,
            _ => new Lazy<Task<string?>>(() => UnmetSearchFeaturesAsync(client)));

        if (await check.Value is { } unmet)
        {
            Assert.Fail(unmet);
        }
    }

    private static async Task<string?> UnmetSearchFeaturesAsync(BaseClient client)
    {
        Dictionary<string, object?> moduleLists = await CustomCommandOnEachServerAsync(client, ["MODULE", "LIST"]);
        Dictionary<string, object?> emulateReleases = await CustomCommandOnEachServerAsync(client, ["CONFIG", "GET", "search.emulate-release"]);

        List<string> unmet = [];
        foreach ((string server, object? moduleList) in moduleLists)
        {
            System.Version searchVersion = SearchModuleVersion((object[])moduleList!);
            if (searchVersion < MinimumSearchFeatureLevel)
            {
                unmet.Add($"{server} runs search module {searchVersion}");
            }

            string? emulateRelease = ConfigValue(emulateReleases[server]);
            if (!(System.Version.TryParse(emulateRelease, out System.Version? emulateVersion) && emulateVersion >= MinimumSearchFeatureLevel))
            {
                unmet.Add($"{server} has search.emulate-release {emulateRelease ?? "unset"}");
            }
        }

        return unmet.Count == 0
            ? null
            : "Search 1.3 features need search module 1.3.0 or later and search.emulate-release 1.3.0 or later on every server "
                + $"(see Module Tests in docs/developer.md). Unmet: {string.Join("; ", unmet)}";
    }

    private static async Task<Dictionary<string, object?>> CustomCommandOnEachServerAsync(BaseClient client, GlideString[] args)
        => client switch
        {
            GlideClient standalone => new Dictionary<string, object?> { ["standalone"] = await standalone.CustomCommand(args) },
            GlideClusterClient cluster => (await cluster.CustomCommand(args, Route.AllNodes)).MultiValue,
            _ => throw new ArgumentException($"Unsupported client type: {client.GetType()}", nameof(client)),
        };

    private static System.Version SearchModuleVersion(object[] modules)
    {
        foreach (object module in modules)
        {
            Dictionary<string, string> fields = module switch
            {
                Dictionary<GlideString, object> map => map.ToDictionary(e => e.Key.ToString(), e => e.Value?.ToString() ?? string.Empty),
                object[] flat => Enumerable.Range(0, flat.Length / 2).ToDictionary(i => flat[2 * i].ToString()!, i => flat[(2 * i) + 1]?.ToString() ?? string.Empty),
                _ => [],
            };

            if (fields.TryGetValue("name", out string? name) && name == "search" && long.TryParse(fields["ver"], System.Globalization.CultureInfo.InvariantCulture, out long packed))
            {
                return new System.Version((int)(packed >> 16), (int)((packed >> 8) & 0xff), (int)(packed & 0xff));
            }
        }

        return new System.Version(0, 0, 0);
    }

    private static string? ConfigValue(object? reply)
        => reply switch
        {
            Dictionary<GlideString, object> map when map.TryGetValue("search.emulate-release", out var value) => value?.ToString(),
            object[] pairs when pairs.Length >= 2 => pairs[1]?.ToString(),
            _ => null,
        };
}
