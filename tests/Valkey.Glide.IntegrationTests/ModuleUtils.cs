// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using Valkey.Glide.ServerModules;

namespace Valkey.Glide.IntegrationTests;

/// <summary>
/// Utility methods for checking Valkey module availability in integration tests.
/// </summary>
internal static class ModuleUtils
{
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
    /// Skips the test if the Search module is not available on the server.
    /// </summary>
    /// <param name="client">The client to use for the check.</param>
    public static async Task SkipIfSearchModuleNotAvailableAsync(BaseClient client)
    {
        // TODO #361: Use client.ModuleListAsync() once implemented.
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
    }

    /// <summary>
    /// Skips the test unless the Search module is available and is version 1.3 or later.
    /// </summary>
    /// <param name="client">The client to use for the check.</param>
    public static async Task SkipIfSearch13NotAvailableAsync(BaseClient client)
    {
        await SkipIfSearchModuleNotAvailableAsync(client);
        Assert.SkipUnless(await GetSearchModuleVersionAsync(client) >= 0x01_03_00, "Search module 1.3 or later is not available on the server");
    }

    /// <summary>
    /// Returns whether the Search module's active <c>search.emulate-release</c> level is 1.3.0 or later,
    /// which enables the 1.3 behaviour of options whose results differ between releases.
    /// </summary>
    /// <param name="client">The client to use for the check.</param>
    public static async Task<bool> IsSearchEmulateRelease13Async(BaseClient client)
    {
        GlideString[] args = ["CONFIG", "GET", "search.emulate-release"];
        object? reply = client switch
        {
            GlideClient standalone => await standalone.CustomCommand(args),
            GlideClusterClient cluster => (await cluster.CustomCommand(args, Route.Random)).SingleValue,
            _ => throw new ArgumentException($"Unsupported client type: {client.GetType()}", nameof(client)),
        };

        string? level = reply switch
        {
            Dictionary<GlideString, object> map when map.TryGetValue("search.emulate-release", out var value) => value?.ToString(),
            object[] pairs when pairs.Length >= 2 => pairs[1]?.ToString(),
            _ => null,
        };

        return System.Version.TryParse(level, out var version) && version >= new System.Version(1, 3, 0);
    }

    private static async Task<long> GetSearchModuleVersionAsync(BaseClient client)
    {
        GlideString[] args = ["MODULE", "LIST"];
        object? reply = client switch
        {
            GlideClient standalone => await standalone.CustomCommand(args),
            GlideClusterClient cluster => (await cluster.CustomCommand(args, Route.Random)).SingleValue,
            _ => throw new ArgumentException($"Unsupported client type: {client.GetType()}", nameof(client)),
        };

        foreach (object module in (object[])reply!)
        {
            Dictionary<string, string> fields = module switch
            {
                Dictionary<GlideString, object> map => map.ToDictionary(e => e.Key.ToString(), e => e.Value?.ToString() ?? string.Empty),
                object[] flat => Enumerable.Range(0, flat.Length / 2).ToDictionary(i => flat[2 * i].ToString()!, i => flat[(2 * i) + 1]?.ToString() ?? string.Empty),
                _ => [],
            };

            if (fields.TryGetValue("name", out string? name) && name == "search" && long.TryParse(fields["ver"], System.Globalization.CultureInfo.InvariantCulture, out long version))
            {
                return version;
            }
        }

        return 0;
    }
}
