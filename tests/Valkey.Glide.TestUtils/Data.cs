// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using System.Text;

namespace Valkey.Glide.TestUtils;

/// <summary>
/// Common test data.
/// </summary>
public static class Data
{
    #region Time Spans

    /// <summary>
    /// A positive time span that is one tick less than <see cref="OneMs"/>.
    /// </summary>
    public static readonly TimeSpan LessThanOneMs = TimeSpan.FromTicks(TimeSpan.TicksPerMillisecond - 1);

    /// <summary>
    /// The smallest time span equal to a positive number of milliseconds.
    /// </summary>
    public static readonly TimeSpan OneMs = TimeSpan.FromMilliseconds(1);

    /// <summary>
    /// A time span that is one tick more than <see cref="OneMs"/>.
    /// </summary>
    public static readonly TimeSpan MoreThanOneMs = TimeSpan.FromTicks(TimeSpan.TicksPerMillisecond + 1);

    /// <summary>
    /// The largest time span that converts to <see cref="uint"/> milliseconds.
    /// </summary>
    public static readonly TimeSpan MaxUintMs = TimeSpan.FromMilliseconds(uint.MaxValue);

    /// <summary>
    /// A time span that is greater than <see cref="MaxUintMs"/>.
    /// </summary>
    public static readonly TimeSpan GreaterThanMaxUintMs = TimeSpan.FromMilliseconds((double)uint.MaxValue + 1);

    /// <summary>
    /// The largest time span that converts to <see cref="uint"/> seconds.
    /// </summary>
    public static readonly TimeSpan MaxUintSecs = TimeSpan.FromSeconds(uint.MaxValue);

    /// <summary>
    /// A time span that is greater than <see cref="MaxUintSecs"/>.
    /// </summary>
    public static readonly TimeSpan GreaterThanMaxUintSecs = TimeSpan.FromSeconds((double)uint.MaxValue + 1);

    #endregion
    #region Timestamps

    /// <summary>
    /// A timestamp that is before the Unix epoch.
    /// </summary>
    public static readonly DateTimeOffset BeforeUnixEpoch = DateTimeOffset.UnixEpoch.AddMilliseconds(-1);

    #endregion
    #region Private Fields

    /// <summary>
    /// Bytes that are not valid UTF-8.
    /// Used to verify binary safety.
    /// </summary>
    private static readonly byte[] InvalidUtf8 = [0xFF, 0x00, 0x80, 0xC3, 0x28, 0xFE];

    #endregion
    #region Theory Data

    /// <summary>
    /// RESP protocol versions for testing.
    /// </summary>
    public static TheoryData<ConnectionConfiguration.Protocol> Protocols =>
        [ConnectionConfiguration.Protocol.RESP2, ConnectionConfiguration.Protocol.RESP3];

    /// <summary>
    /// Cluster modes for testing.
    /// </summary>
    public static TheoryData<bool> ClusterMode => [true, false];

    /// <summary>
    /// Batch atomicity modes for testing.
    /// </summary>
    public static TheoryData<bool> IsAtomic => [true, false];

    /// <summary>
    /// All node discovery modes for testing.
    /// </summary>
    public static TheoryData<NodeDiscoveryMode> NodeDiscoveryModes
        => [.. Enum.GetValues<NodeDiscoveryMode>()];

    /// <summary>
    /// Server IP addresses for testing.
    /// </summary>
    public static TheoryData<string> IpAddresses => [
        Constants.Ipv4Address,
        Constants.Ipv6Address];

    /// <summary>
    /// Valid endpoints for testing.
    /// </summary>
    public static TheoryData<string> ValidEndpoints =>
        [
            "http://localhost:4321",         // HTTP endpoint
            "https://example.com:4318",      // HTTPS endpoint
            "file:///tmp/example.txt",       // Unix-style file URI
            "file:///C:/Users/example.txt",   // Windows-style file URI
        ];

    /// <summary>
    /// Invalid endpoints for testing.
    /// </summary>
    public static TheoryData<string> InvalidEndpoints =>
        [
            (string)null!,        // null
            "",                   // empty
            "\t",                 // whitespace only
            "not-a-url",          // no scheme
            "://missing-scheme",  // malformed scheme
            "just some text",     // plain text
        ];

    #endregion
    #region Data Builders

    /// <summary>
    /// Returns a unique key for testing.
    /// The key includes bytes that are not valid UTF-8 to verify binary safety.
    /// </summary>
    public static ValkeyKey BuildKey()
        => (byte[])[.. Encoding.UTF8.GetBytes($"{Guid.NewGuid()}:"), .. InvalidUtf8];

    /// <summary>
    /// Returns a unique key for testing with the given prefix.
    /// The key includes bytes that are not valid UTF-8 to verify binary safety.
    /// </summary>
    public static ValkeyKey BuildKey(string prefix)
        => (byte[])[.. Encoding.UTF8.GetBytes($"{prefix}{Guid.NewGuid()}:"), .. InvalidUtf8];

    /// <summary>
    /// Returns unique keys for testing, one on each primary of the test cluster.
    /// </summary>
    public static ValkeyKey[] BuildKeysOnAllPrimaries()
        // Hash tags {a}, {b}, and {c} map to different slots in a
        // cluster with three primaries and the default slot layout.
        => [BuildKey("{a}"), BuildKey("{b}"), BuildKey("{c}")];

    /// <summary>
    /// Returns a unique value for testing.
    /// The value includes bytes that are not valid UTF-8 to verify binary safety.
    /// </summary>
    public static ValkeyValue BuildValue()
        => (byte[])[.. Encoding.UTF8.GetBytes($"{Guid.NewGuid()}:"), .. InvalidUtf8];

    #endregion
}
