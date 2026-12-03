// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

namespace Valkey.Glide.TestUtils;

/// <summary>
/// Custom test assertions for Valkey GLIDE integration tests.
/// </summary>
public static class Assertions
{
    #region Constants

    private static readonly TimeSpan ReconnectTimeout = TimeSpan.FromSeconds(30);
    private static readonly TimeSpan RetryInterval = TimeSpan.FromSeconds(0.5);

    #endregion
    #region Assert Extensions

    extension(Assert)
    {
        #region ValkeyResult Assertions

        /// <summary>
        /// Asserts that the given result is a single value that is equal to the expected string.
        /// </summary>
        public static void Equal(string expected, ValkeyResult actual)
        {
            Assert.NotNull(actual);
            Assert.Equal(expected, (string?)actual);
        }

        /// <summary>
        /// Asserts that the given result is a single value that is equal to the expected key.
        /// </summary>
        public static void Equal(ValkeyKey expected, ValkeyResult actual)
        {
            Assert.NotNull(actual);
            Assert.Equal(expected, (ValkeyKey)actual);
        }

        /// <summary>
        /// Asserts that the given result is a single value that is equal to the expected value.
        /// </summary>
        public static void Equal(ValkeyValue expected, ValkeyResult actual)
        {
            Assert.NotNull(actual);
            Assert.Equal(expected, (ValkeyValue)actual);
        }

        /// <summary>
        /// Asserts that the given result is an array equal to the expected booleans.
        /// </summary>
        public static void Equal(bool[] expected, ValkeyResult actual)
        {
            Assert.NotNull(actual);
            Assert.Equal(expected, (bool[]?)actual);
        }

        /// <summary>
        /// Asserts that the given result is an array equal to the expected strings.
        /// </summary>
        public static void Equal(string?[] expected, ValkeyResult actual)
        {
            Assert.NotNull(actual);
            Assert.Equal(expected, (string?[]?)actual);
        }

        // TODO #678: Assert that the result is a set (Resp3Type is Set under RESP3).
        /// <summary>
        /// Asserts that the given result is an array containing exactly the expected strings, in any order.
        /// </summary>
        public static void Equal(ISet<string> expected, ValkeyResult actual)
        {
            Assert.NotNull(actual);
            Assert.False(actual.IsNull);
            Assert.EqualIgnoreOrder(expected, ((string?[]?)actual)!.Select(s => s!));
        }

        // TODO #678: Assert that the result is a map (Resp3Type is Map under RESP3).
        /// <summary>
        /// Asserts that the given result is a map equal to the expected string dictionary.
        /// </summary>
        public static void Equal(Dictionary<string, string> expected, ValkeyResult actual)
        {
            Assert.NotNull(actual);
            Assert.False(actual.IsNull);
            Assert.Equal(expected, actual.ToDictionary(StringComparer.Ordinal).ToDictionary(kv => kv.Key, kv => (string)kv.Value!));
        }

        #endregion
        #region Collection Assertions

        /// <summary>
        /// Asserts that the given collections contain equal elements with equal multiplicities, in any order.
        /// </summary>
        /// <typeparam name="T">The element type.</typeparam>
        /// <param name="expected">The expected elements.</param>
        /// <param name="actual">The actual elements.</param>
        public static void EqualIgnoreOrder<T>(IEnumerable<T> expected, IEnumerable<T> actual)
        {
            List<T> unexpected = [.. actual];
            List<T> missing = [.. expected.Where(item => !unexpected.Remove(item))];

            if (missing.Count > 0 || unexpected.Count > 0)
            {
                Assert.Fail(
                    "Collections differ (ignoring order).\n" +
                        $"Missing:    [{string.Join(", ", missing)}]\n" +
                        $"Unexpected: [{string.Join(", ", unexpected)}]");
            }
        }

        #endregion
        #region Server Assertions

        /// <summary>
        /// Asserts that the given server is connected.
        /// </summary>
        /// <param name="server">The server to test.</param>
        public static async Task ConnectedAsync(IServer server)
            => Assert.True(await server.PingAsync() > TimeSpan.Zero);

        /// <summary>
        /// Asserts that the given server connection reconnects within the timeout.
        /// </summary>
        /// <param name="server">The server to test.</param>
        public static async Task ReconnectedAsync(IServer server)
        {
            using CancellationTokenSource cts = new(ReconnectTimeout);
            while (!cts.Token.IsCancellationRequested)
            {
                try
                {
                    await Assert.ConnectedAsync(server);
                    return;
                }
                catch when (!cts.Token.IsCancellationRequested)
                {
                    await Task.Delay(RetryInterval);
                }
            }

            Assert.Fail("Reconnection failed.");
        }

        #endregion
        #region Database Assertions

        /// <summary>
        /// Asserts that the given database is connected.
        /// </summary>
        /// <param name="database">The database to test.</param>
        public static async Task ConnectedAsync(IDatabaseAsync database)
            => Assert.True(await database.PingAsync() > TimeSpan.Zero);

        #endregion
        #region Client Assertions

        /// <summary>
        /// Asserts that the given client is connected.
        /// </summary>
        /// <param name="client">The client to test.</param>
        public static async Task ConnectedAsync(BaseClient client)
            => Assert.Equal("PONG", await client.PingAsync());

        /// <summary>
        /// Asserts that the given client reconnects within the timeout.
        /// </summary>
        /// <param name="client">The client to test.</param>
        public static async Task ReconnectedAsync(BaseClient client)
        {
            using CancellationTokenSource cts = new(ReconnectTimeout);
            while (!cts.Token.IsCancellationRequested)
            {
                try
                {
                    await Assert.ConnectedAsync(client);
                    return;
                }
                catch when (!cts.Token.IsCancellationRequested)
                {
                    await Task.Delay(RetryInterval);
                }
            }

            Assert.Fail("Reconnection failed.");
        }

        #endregion
    }

    #endregion
}
