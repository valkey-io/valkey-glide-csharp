// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using Valkey.Glide.ServerModules;
using Valkey.Glide.TestUtils;

namespace Valkey.Glide.ModuleTests;

/// <summary>
/// Checks that the module servers have the search module loaded and that the clients created by
/// <see cref="ModuleTestConfiguration"/> can run search commands against them.
/// </summary>
public class ModuleSmokeTests(ModuleTestConfiguration config)
{
    public ModuleTestConfiguration Config { get; } = config;

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(ModuleTestConfiguration.TestClients), MemberType = typeof(ModuleTestConfiguration))]
    public async Task SearchIndex_CreateWaitInfoAndDrop(BaseClient client)
    {
        var index = $"idx_{Guid.NewGuid():N}";
        await Ft.CreateAsync(
            client,
            index,
            new Ft.CreateTextField("title"),
            new Ft.CreateOptions { Prefixes = [$"{index}:"] });

        try
        {
            await SearchIndexing.WaitForIndexingAsync(client, index);

            Assert.Contains((ValkeyValue)index, await Ft.ListAsync(client));
            Ft.InfoLocalResult info = await Ft.InfoLocalAsync(client, index);
            Assert.Equal(Ft.InfoState.Ready, info.State);
        }
        finally
        {
            await Ft.DropIndexAsync(client, index);
        }
    }
}
