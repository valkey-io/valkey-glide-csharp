// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using Valkey.Glide.ServerModules;

namespace Valkey.Glide.IntegrationTests.ServerModules;

/// <summary>
/// Utility methods for search integration tests.
/// </summary>
public static class FtUtils
{
    /// <summary>
    /// Maximum duration to wait for index operations.
    /// </summary>
    public static readonly TimeSpan MaxDuration = TimeSpan.FromSeconds(10);

    /// <summary>
    /// Retry interval when polling index state.
    /// </summary>
    public static readonly TimeSpan RetryInterval = TimeSpan.FromMilliseconds(200);

    /// <summary>
    /// Polls <c>FT.INFO LOCAL</c> until the index is ready, backfill is complete,
    /// and the mutation queue is drained.
    /// </summary>
    /// <param name="client">The client to execute the command.</param>
    /// <param name="indexName">The name of the index to wait for.</param>
    /// <exception cref="TimeoutException">If the index does not finish indexing within <see cref="MaxDuration"/>.</exception>
    public static async Task WaitForIndexingAsync(BaseClient client, string indexName)
    {
        using CancellationTokenSource cts = new(MaxDuration);

        while (!cts.Token.IsCancellationRequested)
        {
            var info = await Ft.InfoLocalAsync(client, indexName);
            if (info.State == Ft.InfoState.Ready && !info.BackfillInProgress && info.MutationQueueSize == 0)
            {
                return;
            }

            await Task.Delay(RetryInterval, cts.Token);
        }

        throw new TimeoutException($"Index '{indexName}' did not finish indexing within {MaxDuration}");
    }

    /// <summary>
    /// Creates a index with text, numeric, and tag fiels and a unique prefix,
    /// populates 3 hash documents, waits for indexing, and returns the index name,
    /// prefix, and document keys.
    /// </summary>
    /// <param name="client">The client to execute the commands.</param>
    /// <returns>A tuple containing the index name, prefix, and document keys.</returns>
    public static async Task<(string IndexName, string Prefix, string[] DocKeys)> CreateSearchIndexAsync(
        BaseClient client)
    {
        var index = Guid.NewGuid().ToString();
        var prefix = $"{index}:";
        var tag = $"{{{index}}}";

        await Ft.CreateAsync(
            client,
            index,
            [
                    new Ft.CreateTextField("title"),
                    new Ft.CreateNumericField("price"),
                    new Ft.CreateTagField("category"),
                ],
            new Ft.CreateOptions
            {
                DataType = Ft.DataType.Hash,
                Prefixes = [prefix],
            });

        string[] keys =
        [
            $"{prefix}{tag}:1",
            $"{prefix}{tag}:2",
            $"{prefix}{tag}:3",
        ];

        _ = await client.HashSetAsync(
            keys[0],
            [
                    new("title", "Alpha Widget"),
                    new("price", "10"),
                    new("category", "electronics"),
                ]);

        _ = await client.HashSetAsync(
            keys[1],
            [
                    new("title", "Beta Gadget"),
                    new("price", "25"),
                    new("category", "electronics"),
                ]);

        _ = await client.HashSetAsync(
            keys[2],
            [
                    new("title", "Gamma Tool"),
                    new("price", "50"),
                    new("category", "hardware"),
                ]);

        await WaitForIndexingAsync(client, index);

        return (index, prefix, keys);
    }

    /// <summary>
    /// Creates a text+numeric+tag index with a unique prefix, populates 5 hash documents,
    /// waits for indexing, and returns the index name, prefix, and document keys.
    /// </summary>
    /// <param name="client">The client to execute the commands.</param>
    /// <returns>A tuple containing the index name, prefix, and document keys.</returns>
    public static async Task<(string IndexName, string Prefix, string[] DocKeys)> CreateAggregateIndexAsync(
        BaseClient client)
    {
        var index = Guid.NewGuid().ToString();
        var prefix = $"{index}:";
        var tag = $"{{{index}}}";

        await Ft.CreateAsync(
            client,
            index,
            [
                    new Ft.CreateTextField("title"),
                    new Ft.CreateNumericField("price"),
                    new Ft.CreateTagField("category"),
                ],
            new Ft.CreateOptions
            {
                DataType = Ft.DataType.Hash,
                Prefixes = [prefix],
            });

        string[] keys =
        [
            $"{prefix}{tag}:1",
            $"{prefix}{tag}:2",
            $"{prefix}{tag}:3",
            $"{prefix}{tag}:4",
            $"{prefix}{tag}:5",
        ];

        _ = await client.HashSetAsync(
            keys[0],
            [
                    new("title", "Alpha Widget"),
                    new("price", "10"),
                    new("category", "electronics"),
                ]);

        _ = await client.HashSetAsync(
            keys[1],
            [
                    new("title", "Beta Gadget"),
                    new("price", "25"),
                    new("category", "electronics"),
                ]);

        _ = await client.HashSetAsync(
            keys[2],
            [
                    new("title", "Gamma Tool"),
                    new("price", "50"),
                    new("category", "hardware"),
                ]);

        _ = await client.HashSetAsync(
            keys[3],
            [
                    new("title", "Delta Device"),
                    new("price", "30"),
                    new("category", "electronics"),
                ]);

        _ = await client.HashSetAsync(
            keys[4],
            [
                    new("title", "Epsilon Wrench"),
                    new("price", "15"),
                    new("category", "hardware"),
                ]);

        await WaitForIndexingAsync(client, index);

        return (index, prefix, keys);
    }

    /// <summary>
    /// Returns a unique index name in braces, so that keys under the prefix <c>{name}:</c> hash to the
    /// same cluster slot as the index.
    /// </summary>
    public static string NewIndexName() => $"{{idx_{Guid.NewGuid():N}}}";

    /// <summary>
    /// Creates an index with a sortable text field <c>title</c> and the prefix <c>{index}:</c>.
    /// </summary>
    /// <param name="client">The client to execute the command.</param>
    /// <returns>The index name.</returns>
    public static async Task<string> CreateBasicIndexAsync(BaseClient client)
    {
        var index = NewIndexName();
        await Ft.CreateAsync(
            client,
            index,
            new Ft.CreateTextField("title") { Sortable = true },
            new Ft.CreateOptions { Prefixes = [$"{index}:"] });
        return index;
    }

    /// <summary>
    /// Creates an index with a text field <c>title</c>, a numeric field <c>price</c>, a 4-dimensional
    /// FLAT vector field <c>vec</c>, and the prefix <c>{index}:</c>.
    /// </summary>
    /// <param name="client">The client to execute the command.</param>
    /// <returns>The index name.</returns>
    public static async Task<string> CreateVectorIndexAsync(BaseClient client)
    {
        var index = NewIndexName();
        await Ft.CreateAsync(
            client,
            index,
            [
                new Ft.CreateTextField("title"),
                new Ft.CreateNumericField("price"),
                new Ft.CreateVectorFieldFlat { Identifier = "vec", Dimensions = 4, DistanceMetric = Ft.DistanceMetric.Euclidean },
            ],
            new Ft.CreateOptions { Prefixes = [$"{index}:"] });
        return index;
    }

    /// <summary>
    /// Encodes the values as a <c>FLOAT32</c> vector.
    /// </summary>
    /// <param name="values">The vector elements.</param>
    public static byte[] PackVector(params float[] values)
    {
        byte[] bytes = new byte[values.Length * sizeof(float)];
        Buffer.BlockCopy(values, 0, bytes, 0, bytes.Length);
        return bytes;
    }

    /// <summary>
    /// Encodes the values as a <c>FLOAT16</c> vector.
    /// </summary>
    /// <param name="values">The vector elements.</param>
    public static byte[] PackHalfVector(params float[] values)
    {
        byte[] bytes = new byte[values.Length * 2];
        for (int i = 0; i < values.Length; i++)
        {
            _ = BitConverter.TryWriteBytes(bytes.AsSpan(i * 2, 2), (Half)values[i]);
        }

        return bytes;
    }

    /// <summary>
    /// Encodes the values as a <c>BFLOAT16</c> vector.
    /// </summary>
    /// <param name="values">The vector elements.</param>
    public static byte[] PackBFloat16Vector(params float[] values)
    {
        byte[] bytes = new byte[values.Length * 2];
        for (int i = 0; i < values.Length; i++)
        {
            ushort truncated = (ushort)(BitConverter.SingleToUInt32Bits(values[i]) >> 16);
            _ = BitConverter.TryWriteBytes(bytes.AsSpan(i * 2, 2), truncated);
        }

        return bytes;
    }
}
