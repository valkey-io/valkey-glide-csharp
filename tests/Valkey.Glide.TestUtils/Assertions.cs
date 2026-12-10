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

    // Accepted RESP3 result types for each kind of expected value.
    // TODO #678: Results do not currently report RESP3-only types (e.g. Set, Map, Double, Boolean).
    private static readonly ResultType[] StringTypes = [ResultType.SimpleString, ResultType.BulkString, ResultType.VerbatimString];
    private static readonly ResultType[] IntegerTypes = [ResultType.Integer, ResultType.BigInteger];
    private static readonly ResultType[] ScalarTypes = [.. StringTypes, .. IntegerTypes, ResultType.Double, ResultType.Boolean, ResultType.Null];
    private static readonly ResultType[] SetTypes = [ResultType.Array, ResultType.Set];
    private static readonly ResultType[] MapTypes = [ResultType.Array, ResultType.Map];

    #endregion
    #region Assert Extensions

    extension(Assert)
    {
        #region OK Assertions

        /// <summary>
        /// Asserts that the given result is an "OK" string value.
        /// </summary>
        /// <param name="actual">The result to test.</param>
        public static void Ok(ValkeyResult actual)
        {
            Assert.NotNull(actual);

            // TODO #678: Expect SimpleString once results preserve RESP3 scalar types.
            // Results currently report the server's "+OK" status reply as BulkString.
            Assert.Equal(ResultType.BulkString, actual.Resp3Type);
            Assert.Equal(ValkeyValue.Ok, (ValkeyValue)actual);
        }

        /// <summary>
        /// Asserts that the given value is "OK".
        /// </summary>
        /// <param name="actual">The value to test.</param>
        public static void Ok(object? actual)
            // glide-core returns the server's "OK" status reply as a string.
            => Assert.Equal(ValkeyValue.Ok, Assert.IsType<string>(actual));

        #endregion
        #region ValkeyResult Assertions

        /// <summary>
        /// Asserts that the given result is a single integer value that is equal to the expected integer.
        /// </summary>
        public static void Equal(long expected, ValkeyResult actual)
        {
            Assert.NotNull(actual);
            Assert.Contains(actual.Resp3Type, IntegerTypes);
            Assert.Equal(expected, (long)actual);
        }

        /// <summary>
        /// Asserts that the given result is an array equal to the expected integers.
        /// </summary>
        public static void Equal(long[] expected, ValkeyResult actual)
            => EqualElements(expected, actual, Assert.Equal);

        /// <summary>
        /// Asserts that the given result is a single string value that is equal to the expected string.
        /// </summary>
        public static void Equal(string expected, ValkeyResult actual)
        {
            Assert.NotNull(actual);
            Assert.Contains(actual.Resp3Type, StringTypes);
            Assert.Equal(expected, (string?)actual);
        }

        /// <summary>
        /// Asserts that the given result is an array equal to the expected strings.
        /// </summary>
        public static void Equal(string[] expected, ValkeyResult actual)
            => EqualElements(expected, actual, Assert.Equal);

        /// <summary>
        /// Asserts that the given result is a single string value that is equal to the expected key.
        /// </summary>
        public static void Equal(ValkeyKey expected, ValkeyResult actual)
        {
            Assert.NotNull(actual);
            Assert.Contains(actual.Resp3Type, StringTypes);
            Assert.Equal(expected, (ValkeyKey)actual);
        }

        /// <summary>
        /// Asserts that the given result is a single value that is equal to the expected value.
        /// </summary>
        public static void Equal(ValkeyValue expected, ValkeyResult actual)
        {
            Assert.NotNull(actual);
            Assert.Contains(actual.Resp3Type, ScalarTypes);
            Assert.Equal(expected, (ValkeyValue)actual);
        }

        /// <summary>
        /// Asserts that the given result is an array equal to the expected values.
        /// </summary>
        public static void Equal(ValkeyValue[] expected, ValkeyResult actual)
            => EqualElements(expected, actual, Assert.Equal);

        // TODO #678: Assert that the result is a set (Resp3Type is Set under RESP3).
        /// <summary>
        /// Asserts that the given result is an array containing exactly the expected strings, in any order.
        /// </summary>
        public static void Equal(ISet<string> expected, ValkeyResult actual)
        {
            Assert.NotNull(actual);
            Assert.Contains(actual.Resp3Type, SetTypes);
            Assert.EqualIgnoreOrder(expected, ((string?[]?)actual)!.Select(s => s!));
        }

        // TODO #678: Assert that the result is a map (Resp3Type is Map under RESP3).
        /// <summary>
        /// Asserts that the given result is a map equal to the expected string dictionary.
        /// </summary>
        public static void Equal(Dictionary<string, string> expected, ValkeyResult actual)
        {
            Assert.NotNull(actual);
            Assert.Contains(actual.Resp3Type, MapTypes);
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
    #region Helpers

    /// <summary>
    /// Asserts that the given result is an array with the same number of elements as expected,
    /// and that each element satisfies the given equality assertion.
    /// </summary>
    private static void EqualElements<T>(T[] expected, ValkeyResult actual, Action<T, ValkeyResult> equal)
    {
        Assert.NotNull(actual);
        Assert.Equal(ResultType.Array, actual.Resp3Type);

        var elements = (ValkeyResult[])actual!;
        Assert.Equal(expected.Length, elements.Length);
        Assert.All(expected.Zip(elements), pair => equal(pair.First, pair.Second));
    }

    #endregion
}
