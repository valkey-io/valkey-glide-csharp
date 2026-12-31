// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using System.Runtime.InteropServices;

using Valkey.Glide.Internals;

using static Valkey.Glide.Internals.FFI;

namespace Valkey.Glide;

/// <summary>
/// Configuration classes and builders for establishing connections to Valkey servers.
/// </summary>
/// <seealso href="https://glide.valkey.io/reference/connection-options/">Valkey GLIDE – Connection Options</seealso>
/// <seealso href="https://glide.valkey.io/how-to/connections/timeouts-and-reconnect-strategy/">Valkey GLIDE – Timeouts and Reconnect Strategy</seealso>
public abstract class ConnectionConfiguration
{
    #region Constants

    /// <summary>
    /// Maximum certificate/key size (10 MB).
    /// </summary>
    public const int CertificateMaxSize = 10 * 1024 * 1024;

    private const string DEFAULT_HOST = "localhost";
    private const ushort DEFAULT_PORT = 6379;

    #endregion
    #region Delegates

    // TODO #785: Rename to AddressResolver.
    // CA1711 bans the "Delegate" suffix on delegate types.
#pragma warning disable CA1711

    /// <summary>
    /// A callback for resolving server addresses before connection.
    /// </summary>
    /// <param name="host">The host name or IP address to connect to.</param>
    /// <param name="port">The port number to connect to.</param>
    /// <returns>The resolved (host, port) to use for the actual connection.</returns>
    /// <remarks>
    /// The resolver must be thread-safe and should avoid blocking operations, as it is
    /// called synchronously during the connection process.
    /// <para/>
    /// If the resolver throws an exception or returns an invalid value, the client falls back
    /// to the original (unresolved) address and logs an error at <see cref="Level.Error"/>.
    /// <para/>
    /// The resolver is invoked for every node address the client connects to, including configured
    /// addresses, nodes discovered during topology refreshes, and redirect targets.
    /// </remarks>
    public delegate (string host, ushort port) AddressResolverDelegate(string host, ushort port);

#pragma warning restore CA1711

    #endregion
    #region Enums

    /// <summary>
    /// Represents the client's read from strategy.
    /// </summary>
    /// <remarks>
    /// The numeric values are part of the FFI contract and must match the <c>ReadFromStrategy</c>
    /// enum in <c>rust/src/enums.rs</c>; they are assigned explicitly so inserting a member cannot
    /// silently renumber the others.
    /// </remarks>
    /// <seealso href="https://glide.valkey.io/how-to/connections/read-strategy/">Valkey GLIDE – Read Strategy</seealso>
    public enum ReadFromStrategy : uint
    {
        /// <summary>
        /// Always read from the primary, to get the freshest data.
        /// </summary>
        Primary = 0,

        /// <summary>
        /// Read from replicas in round-robin, falling back to the primary if none are available.
        /// </summary>
        PreferReplica = 1,

        /// <summary>
        /// Read from replicas in the client's Availability Zone (AZ), falling back to other nodes if needed.
        /// </summary>
        AzAffinity = 2,

        /// <summary>
        /// Read from replicas or the primary in the client's Availability Zone (AZ), falling back to other nodes if needed.
        /// </summary>
        AzAffinityReplicasAndPrimary = 3,

        /// <summary>
        /// Read from all nodes (primary and replicas) in round-robin.
        /// </summary>
        AllNodes = 4,

        /// <summary>
        /// Reads from all nodes within the client's Availability Zone (AZ) in a round-robin manner,
        /// falling back to other nodes if needed.
        /// </summary>
        AzAffinityAllNodes = 5,
    }

    /// <summary>
    /// Represents the communication protocol with the server.
    /// </summary>
    public enum Protocol : uint
    {
        /// <summary>
        /// Use RESP2 to communicate with the server nodes.
        /// </summary>
        RESP2 = 0,

        /// <summary>
        /// Use RESP3 to communicate with the server nodes.
        /// </summary>
        RESP3 = 1,
    }

    #endregion
    #region Internal Methods

    /// <summary>
    /// Returns <see langword="true"/> if the strategy requires an Availability Zone (AZ).
    /// </summary>
    /// <param name="strategy">The read-from strategy to check.</param>
    internal static bool IsAzReadFromStrategy(ReadFromStrategy strategy) =>
        strategy is ReadFromStrategy.AzAffinity
            or ReadFromStrategy.AzAffinityReplicasAndPrimary
            or ReadFromStrategy.AzAffinityAllNodes;

    #endregion
    #region Structs

    /// <summary>
    /// Represents the strategy used to determine how and when to reconnect, in case of connection
    /// failures. The time between attempts grows exponentially, to the formula
    /// <c>rand(0 ... factor * (exponentBase ^ N))</c>, where <c>N</c> is the number of failed attempts.
    /// <para />
    /// Once the maximum value is reached, that will remain the time between retry attempts until a
    /// reconnect attempt is successful. The client will attempt to reconnect indefinitely.
    /// </summary>
    /// <param name="numberOfRetries"><inheritdoc cref="NumberOfRetries" path="/summary" /></param>
    /// <param name="factor"><inheritdoc cref="Factor" path="/summary" /></param>
    /// <param name="exponentBase"><inheritdoc cref="ExponentBase" path="/summary" /></param>
    /// <param name="jitterPercent"><inheritdoc cref="JitterPercent" path="/summary" /></param>
    [StructLayout(LayoutKind.Sequential)]
    public struct RetryStrategy(uint numberOfRetries, uint factor, uint exponentBase, uint? jitterPercent = null)
    {
        /// <summary>
        /// The exponent base configured for the strategy.
        /// </summary>
        public uint ExponentBase = exponentBase;

        /// <summary>
        /// The multiplier that will be applied to the waiting time between each retry.
        /// </summary>
        public uint Factor = factor;

        /// <summary>
        /// Number of retry attempts that the client should perform when disconnected from the server,
        /// where the time between retries increases. Once the retries have reached the maximum value, the
        /// time between retries will remain constant until a reconnect attempt is successful.
        /// </summary>
        public uint NumberOfRetries = numberOfRetries;

        // TODO #246: Remove this suppression once RetryStrategy is separated from its FFI struct.
#pragma warning disable SA1202 // Field order must match the native layout
        [MarshalAs(UnmanagedType.U1)]
        internal bool HasJitterPercent = jitterPercent is not null;

        /// <summary>
        /// The Jitter precent configured for the strategy.
        /// </summary>
        public uint JitterPercent = jitterPercent ?? 0;
#pragma warning restore SA1202
    }

    /// <summary>
    /// Represents the client's read from strategy and Availability zone if applicable.
    /// </summary>
    /// <remarks>
    /// The AZ-affinity <see cref="ReadFromStrategy"/> values are not compatible with read-only mode;
    /// combining them is rejected when the client is created.
    /// </remarks>
    [StructLayout(LayoutKind.Sequential)]
    public struct ReadFrom
    {
        /// <summary>
        /// The read from strategy.
        /// </summary>
        public ReadFromStrategy Strategy;

        /// <summary>
        /// The Availability Zone (AZ) identifier.
        /// </summary>
        [MarshalAs(UnmanagedType.LPUTF8Str)]
        public string? Az;

        /// <summary>
        /// Constructs a read from strategy without an Availability Zone (AZ).
        /// </summary>
        /// <param name="strategy">A strategy that does not require an Availability Zone.</param>
        /// <exception cref="ArgumentException">Thrown if <paramref name="strategy"/> requires an Availability Zone.</exception>
        public ReadFrom(ReadFromStrategy strategy)
        {
            if (IsAzReadFromStrategy(strategy))
            {
                throw new ArgumentException($"Availability zone must be specified for strategy '{strategy}'.");
            }

            Strategy = strategy;
            Az = null;
        }

        /// <summary>
        /// Constructs a read from strategy with an Availability Zone (AZ).
        /// </summary>
        /// <param name="strategy">A strategy that requires an Availability Zone.</param>
        /// <param name="az">The corresponding Availability Zone.</param>
        /// <exception cref="ArgumentException">Thrown if <paramref name="strategy"/> does not accept an Availability Zone.</exception>
        /// <exception cref="ArgumentException">Thrown if <paramref name="az"/> is empty or whitespace.</exception>
        public ReadFrom(ReadFromStrategy strategy, string az)
        {
            if (!IsAzReadFromStrategy(strategy))
            {
                throw new ArgumentException($"Availability zone cannot be specified for strategy '{strategy}'.");
            }

            if (string.IsNullOrWhiteSpace(az))
            {
                throw new ArgumentException("Availability zone cannot be empty or whitespace");
            }

            Strategy = strategy;

            // The core matches availability zones by exact equality, so a padded value would match
            // no node and silently disable AZ affinity. Trim so a surrounding-whitespace value still
            // engages the strategy.
            Az = az.Trim();
        }
    }

    #endregion
    #region Client Configurations

    /// <summary>
    /// Basic class which holds common configuration for all types of clients.<br />
    /// Refer to derived classes for more details: <see cref="StandaloneClientConfiguration" /> and <see cref="ClusterClientConfiguration" />.
    /// </summary>
    public abstract class BaseClientConfiguration
    {
        internal ConnectionConfig Request = new();

        internal ConnectionConfig ToRequest() => Request;
    }

    /// <summary>
    /// Configuration for a standalone client. <br />
    /// Use <see cref="StandaloneClientConfigurationBuilder" /> or
    /// <see cref="StandaloneClientConfiguration(List{ValueTuple{string?, ushort?}}, bool?, TimeSpan?, TimeSpan?, ReadFrom?, RetryStrategy?, string?, string?, uint?, Protocol?, string?, bool)" /> to create an instance.
    /// </summary>
    public sealed class StandaloneClientConfiguration : BaseClientConfiguration
    {
        /// <summary>
        /// Configuration for a standalone client.
        /// </summary>
        /// <param name="addresses"><inheritdoc cref="ClientConfigurationBuilder{T}.Addresses" path="/summary" /></param>
        /// <param name="useTls"><inheritdoc cref="ClientConfigurationBuilder{T}.UseTls" path="/summary" /></param>
        /// <param name="requestTimeout"><inheritdoc cref="ClientConfigurationBuilder{T}.RequestTimeout" path="/summary" /></param>
        /// <param name="connectionTimeout"><inheritdoc cref="ClientConfigurationBuilder{T}.ConnectionTimeout" path="/summary" /></param>
        /// <param name="readFrom"><inheritdoc cref="ClientConfigurationBuilder{T}.ReadFrom" path="/summary" /></param>
        /// <param name="retryStrategy"><inheritdoc cref="ClientConfigurationBuilder{T}.ConnectionRetryStrategy" path="/summary" /></param>
        /// <param name="username">The username for authentication.</param>
        /// <param name="password">The password for authentication.</param>
        /// <param name="databaseId"><inheritdoc cref="ClientConfigurationBuilder{T}.DatabaseId" path="/summary" /></param>
        /// <param name="protocol"><inheritdoc cref="ClientConfigurationBuilder{T}.ProtocolVersion" path="/summary" /></param>
        /// <param name="clientName"><inheritdoc cref="ClientConfigurationBuilder{T}.ClientName" path="/summary" /></param>
        /// <param name="lazyConnect"><inheritdoc cref="ClientConfigurationBuilder{T}.LazyConnect" path="/summary" /></param>
        public StandaloneClientConfiguration(
            List<(string? host, ushort? port)> addresses,
            bool? useTls = null,
            TimeSpan? requestTimeout = null,
            TimeSpan? connectionTimeout = null,
            ReadFrom? readFrom = null,
            RetryStrategy? retryStrategy = null,
            string? username = null,
            string? password = null,
            uint? databaseId = null,
            Protocol? protocol = null,
            string? clientName = null,
            bool lazyConnect = false
            )
        {
            StandaloneClientConfigurationBuilder builder = new();
            addresses.ForEach(addr => builder.Addresses += addr);
            builder.UseTls = useTls ?? false;
            _ = requestTimeout.HasValue ? builder.RequestTimeout = requestTimeout.Value : new();
            _ = connectionTimeout.HasValue ? builder.ConnectionTimeout = connectionTimeout.Value : new();
            _ = readFrom.HasValue ? builder.ReadFrom = readFrom.Value : new();
            _ = retryStrategy.HasValue ? builder.ConnectionRetryStrategy = retryStrategy.Value : new();
            _ = (username ?? password) is not null ? builder.WithAuthentication(username, password!) : new();
            _ = databaseId.HasValue ? builder.DatabaseId = databaseId.Value : new();
            _ = protocol.HasValue ? builder.ProtocolVersion = protocol.Value : new();
            _ = clientName is not null ? builder.ClientName = clientName : "";
            builder.LazyConnect = lazyConnect;
            Request = builder.Build().Request;
        }

        internal StandaloneClientConfiguration() { }
    }

    /// <summary>
    /// Configuration for a cluster client. Use <see cref="ClusterClientConfigurationBuilder" /> to create an instance.
    /// </summary>
    public sealed class ClusterClientConfiguration : BaseClientConfiguration
    {
        /// <summary>
        /// Configuration for a cluster client.
        /// </summary>
        /// <param name="addresses"><inheritdoc cref="ClientConfigurationBuilder{T}.Addresses" path="/summary" /></param>
        /// <param name="useTls"><inheritdoc cref="ClientConfigurationBuilder{T}.UseTls" path="/summary" /></param>
        /// <param name="requestTimeout"><inheritdoc cref="ClientConfigurationBuilder{T}.RequestTimeout" path="/summary" /></param>
        /// <param name="connectionTimeout"><inheritdoc cref="ClientConfigurationBuilder{T}.ConnectionTimeout" path="/summary" /></param>
        /// <param name="readFrom"><inheritdoc cref="ClientConfigurationBuilder{T}.ReadFrom" path="/summary" /></param>
        /// <param name="retryStrategy"><inheritdoc cref="ClientConfigurationBuilder{T}.ConnectionRetryStrategy" path="/summary" /></param>
        /// <param name="username">The username for authentication.</param>
        /// <param name="password">The password for authentication.</param>
        /// <param name="databaseId"><inheritdoc cref="ClientConfigurationBuilder{T}.DatabaseId" path="/summary" /></param>
        /// <param name="protocol"><inheritdoc cref="ClientConfigurationBuilder{T}.ProtocolVersion" path="/summary" /></param>
        /// <param name="clientName"><inheritdoc cref="ClientConfigurationBuilder{T}.ClientName" path="/summary" /></param>
        /// <param name="lazyConnect"><inheritdoc cref="ClientConfigurationBuilder{T}.LazyConnect" path="/summary" /></param>
        public ClusterClientConfiguration(
            List<(string? host, ushort? port)> addresses,
            bool? useTls = null,
            TimeSpan? requestTimeout = null,
            TimeSpan? connectionTimeout = null,
            ReadFrom? readFrom = null,
            RetryStrategy? retryStrategy = null,
            string? username = null,
            string? password = null,
            uint? databaseId = null,
            Protocol? protocol = null,
            string? clientName = null,
            bool lazyConnect = false
            )
        {
            ClusterClientConfigurationBuilder builder = new();
            addresses.ForEach(addr => builder.Addresses += addr);
            builder.UseTls = useTls ?? false;
            _ = requestTimeout.HasValue ? builder.RequestTimeout = requestTimeout.Value : new();
            _ = connectionTimeout.HasValue ? builder.ConnectionTimeout = connectionTimeout.Value : new();
            _ = readFrom.HasValue ? builder.ReadFrom = readFrom.Value : new();
            _ = retryStrategy.HasValue ? builder.ConnectionRetryStrategy = retryStrategy.Value : new();
            _ = (username ?? password) is not null ? builder.WithAuthentication(username, password!) : new();
            _ = databaseId.HasValue ? builder.DatabaseId = databaseId.Value : new();
            _ = protocol.HasValue ? builder.ProtocolVersion = protocol.Value : new();
            _ = clientName is not null ? builder.ClientName = clientName : "";
            builder.LazyConnect = lazyConnect;
            Request = builder.Build().Request;
        }

        internal ClusterClientConfiguration() { }
    }

    #endregion
    #region Client Configuration Builders

    /// <summary>
    /// Builder for configuration of common parameters for standalone and cluster client.
    /// </summary>
    /// <typeparam name="T">Derived builder class</typeparam>
    public abstract class ClientConfigurationBuilder<T>
        where T : ClientConfigurationBuilder<T>, new()
    {
        #region Internal Fields

        internal ConnectionConfig Config;

        #endregion
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the ClientConfigurationBuilder class.
        /// </summary>
        /// <param name="clusterMode">Whether this is a cluster mode configuration.</param>
        protected ClientConfigurationBuilder(bool clusterMode)
        {
            Config = new ConnectionConfig { ClusterMode = clusterMode };
        }

        #endregion
        #region Public Properties

        /// <summary>
        /// DNS Addresses and ports of known nodes in the cluster. If the server is in cluster mode the
        /// list can be partial, as the client will attempt to map out the cluster and find all nodes. If
        /// the server is in standalone mode, only nodes whose addresses were provided will be used by the
        /// client.
        /// <para />
        /// For example: <code>
        /// [
        ///   ("sample-address-0001.use1.cache.amazonaws.com", 6378),
        ///   ("sample-address-0002.use2.cache.amazonaws.com"),
        ///   ("sample-address-0002.use3.cache.amazonaws.com", 6380)
        /// ]</code>
        /// </summary>
        public AddressBuilder Addresses
        {
            get => new(this);
            set { } // needed for +=
        }

        /// <summary>
        /// Configure whether to use Transport Layer Security (TLS) when connecting to the server.
        /// <br />
        /// Must match the TLS connection of the server or cluster.
        /// </summary>
        /// <seealso href="https://glide.valkey.io/tutorials/tls/">Valkey GLIDE – Setting up TLS</seealso>
        /// <seealso href="https://glide.valkey.io/how-to/security/tls/">Valkey GLIDE – Configure TLS</seealso>
        public bool UseTls
        {
            get => Config.TlsMode is TlsMode.SecureTls or TlsMode.InsecureTls;
            set
            {
                if (value)
                {
                    if (Config.TlsMode == TlsMode.NoTls)
                    {
                        Config.TlsMode = TlsMode.SecureTls;
                    }
                }
                else
                {
                    Config.TlsMode = TlsMode.NoTls;
                }
            }
        }

        /// <summary>
        /// Configure whether to bypass certificate verification when using
        /// Transport Layer Security (TLS) to connect to the server.
        /// <br />
        /// <b>SECURITY WARNING</b>: Insecure mode is only for development and testing environments.
        /// <b>It is strongly discouraged in production environments</b> as it introduces security risks such as man-in-the-middle attacks.
        /// <br />
        /// Requires <see cref="UseTls"/> to be enabled, otherwise throws <see cref="ArgumentException"/>.
        /// </summary>
        /// <exception cref="ArgumentException">If <see cref="UseTls"/> is not enabled.</exception>
        /// <seealso href="https://glide.valkey.io/how-to/security/tls/#insecure-tls-mode">Valkey GLIDE – Configure TLS</seealso>
        public bool UseInsecureTls
        {
            get => Config.TlsMode == TlsMode.InsecureTls;
            set
            {
                if (Config.TlsMode == TlsMode.NoTls)
                {
                    throw new ArgumentException("Cannot configure insecure TLS when TLS is disabled.");
                }

                if (value)
                {
                    var msg = "SECURITY WARNING: Insecure TLS mode enabled. "
                        + "Certificate verification is disabled. "
                        + "This is strongly discouraged in production environments."
                        + "See https://glide.valkey.io/how-to/security/tls/#insecure-tls-mode for more details.";
                    Logger.Log(Level.Warn, GetType().Name, msg);
                }

                Config.TlsMode =
                    value
                    ? TlsMode.InsecureTls
                    : TlsMode.SecureTls;
            }
        }

        /// <summary>
        /// The duration that the client should wait for a request to complete. This
        /// duration encompasses sending the request, awaiting for a response from the server, and any
        /// required reconnections or retries. If the specified timeout is exceeded for a pending request,
        /// it will result in a timeout error.<br />
        /// If not set, a default value of <c>250</c> milliseconds is used.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if the value is zero, negative, or more than <see cref="uint.MaxValue"/> milliseconds.</exception>
        // TODO #512: Make nullable and default to GLIDE core.
        public TimeSpan RequestTimeout
        {
            get => TimeSpan.FromMilliseconds(Config.RequestTimeoutMs ?? 250);
            set => Config.RequestTimeoutMs = TimeUtils.ToPositiveUintMs(value, nameof(RequestTimeout));
        }

        /// <summary>
        /// The duration to wait for a TCP/TLS connection to complete.
        /// This applies both during initial client creation and any reconnections that may occur during request processing.<br />
        /// <b>Note</b>: A high connection timeout may lead to prolonged blocking of the entire command pipeline.<br />
        /// If not set, a default value of <c>250</c> milliseconds is used.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if the value is zero, negative, or more than <see cref="uint.MaxValue"/> milliseconds.</exception>
        // TODO #512: Make nullable and default to GLIDE core.
        public TimeSpan ConnectionTimeout
        {
            get => TimeSpan.FromMilliseconds(Config.ConnectionTimeoutMs ?? 250);
            set => Config.ConnectionTimeoutMs = TimeUtils.ToPositiveUintMs(value, nameof(ConnectionTimeout));
        }

        /// <summary>
        /// Configure the client's read from strategy. If not set, <seealso cref="ReadFromStrategy.Primary" /> will be used.
        /// </summary>
        public ReadFrom ReadFrom
        {
            set => Config.ReadFrom = value;
        }

        /// <summary>
        /// Configure the protocol version to use. If not set, <seealso cref="Protocol.RESP3" /> will be used.<br />
        /// See also <seealso cref="Protocol" />.
        /// </summary>
        public Protocol ProtocolVersion
        {
            get => Config.Protocol ?? Protocol.RESP3;
            set => Config.Protocol = value;
        }

        /// <summary>
        /// Client name to be used for the client. Will be used with <c>CLIENT SETNAME</c> command during connection establishment.
        /// </summary>
        public string? ClientName
        {
            get => Config.ClientName;
            set => Config.ClientName = value;
        }

        /// <summary>
        /// Full override for the library name reported via <c>CLIENT SETINFO LIB-NAME</c> during connection establishment.
        /// Defaults to <c>GlideC#</c>. When set, this replaces the default identifier entirely.
        /// <para/>
        /// Use <see cref="ClientInfoTag"/> instead if you want to preserve the GLIDE identity while adding a framework tag.
        /// </summary>
        /// <seealso cref="ClientInfoTag"/>
        public string? LibraryName
        {
            get => Config.LibName ?? Internals.Utils.DefaultLibraryName;
            set => Config.LibName = value;
        }

        /// <summary>
        /// A tag appended to the library name reported via <c>CLIENT SETINFO LIB-NAME</c>.
        /// The tag is appended in parentheses to preserve the underlying GLIDE identity for adoption tracking.
        /// <para/>
        /// For example, setting <c>ClientInfoTag = "my-framework:1.0"</c> produces <c>GlideC#(my-framework:1.0)</c>.
        /// <para/>
        /// A <see langword="null"/> value is treated as absent: the base library name is reported
        /// unchanged, with no <c>()</c> suffix. Any other value — including empty or
        /// whitespace-only — is passed through as supplied. Character validation is performed
        /// entirely by the GLIDE core, which permits only printable ASCII from <c>!</c> through
        /// <c>~</c> (excluding space) plus at most one matched, non-empty trailing <c>(tag)</c>
        /// group; a malformed value fails client creation with a configuration error rather than
        /// being silently dropped.
        /// </summary>
        /// <seealso cref="LibraryName"/>
        public string? ClientInfoTag
        {
            get => Config.ClientInfoTag;
            set => Config.ClientInfoTag = value;
        }

        /// <summary>
        /// Strategy used to determine how and when to reconnect, in case of connection failures.<br />
        /// See also <seealso cref="RetryStrategy" />
        /// </summary>
        public RetryStrategy ConnectionRetryStrategy
        {
            set => Config.RetryStrategy = value;
        }

        /// <summary>
        /// Index of the logical database to connect to. Must be non-negative and within the range
        /// supported by the server configuration. If not specified, defaults to database 0.
        /// For cluster mode, requires Valkey 9.0+ with cluster-databases configuration enabled.
        /// </summary>
        public uint DatabaseId
        {
            set => Config.DatabaseId = value;
        }

        /// <summary>
        /// Configure whether to defer connections until the first command is executed.<br />
        /// If not explicitly set, a default value of <c>false</c> will be used.
        /// </summary>
        public bool LazyConnect
        {
            get => Config.LazyConnect;
            set => Config.LazyConnect = value;
        }

        /// <summary>
        /// The interval between pub/sub subscription reconciliation attempts.
        /// </summary>
        public TimeSpan? PubSubReconciliationInterval
        {
            get => Config.PubSubReconciliationIntervalMs is { } ms ? TimeSpan.FromMilliseconds(ms) : null;
            set => Config.PubSubReconciliationIntervalMs = value.HasValue ? TimeUtils.ToPositiveUintMs(value.Value, nameof(PubSubReconciliationInterval)) : null;
        }

        /// <summary>
        /// Compression configuration for transparent value compression.
        /// When enabled, values are automatically compressed before sending to the server
        /// and decompressed when receiving from the server.
        /// </summary>
        public CompressionConfig? CompressionConfig
        {
            get => Config.CompressionConfig;
            set => Config.CompressionConfig = value;
        }

        /// <summary>
        /// Client-side cache configuration for local caching of read command responses.
        /// When enabled, the client stores responses locally to reduce network round-trips
        /// and server load. The cache uses TTL-based expiration.
        /// </summary>
        /// <seealso cref="ClientSideCacheConfig"/>
        public ClientSideCacheConfig? ClientSideCacheConfig
        {
            get => Config.ClientSideCacheConfig;
            set => Config.ClientSideCacheConfig = value;
        }

        /// <summary>
        /// Circuit breaker configuration for the client. When set, enables a circuit breaker
        /// that detects unhealthy core state and rejects requests at the client boundary.
        /// </summary>
        /// <seealso cref="CircuitBreakerConfig"/>
        public CircuitBreakerConfig? CircuitBreakerConfig
        {
            get => Config.CircuitBreakerConfig;
            set => Config.CircuitBreakerConfig = value;
        }

        /// <summary>
        /// The maximum number of concurrent requests allowed to be in-flight. When this limit is
        /// reached, new requests will immediately fail with a <see cref="Errors.RequestException"/>.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if value is zero.</exception>
        /// <seealso href="https://glide.valkey.io/how-to/connections/limit-inflight-requests/">Valkey GLIDE – Limit Inflight Requests</seealso>
        public uint? InflightRequestsLimit
        {
            get => Config.InflightRequestsLimit;
            set
            {
                if (value.HasValue)
                {
                    ArgumentOutOfRangeException.ThrowIfZero(value.Value, nameof(value));
                }

                Config.InflightRequestsLimit = value;
            }
        }

        /// <summary>
        /// Optional callback for resolving server addresses before connection.
        /// When set, the callback is invoked for every node address the client connects to, including
        /// configured addresses, nodes discovered during topology refreshes, and redirect targets,
        /// and can return a different host/port.
        /// </summary>
        /// <seealso cref="AddressResolverDelegate"/>
        public AddressResolverDelegate? AddressResolver
        {
            get => Config.AddressResolver;
            set => Config.AddressResolver = value;
        }

        #endregion
        #region Internal Properties

        /// <summary>
        /// Trusted root certificates for TLS connections.
        /// When provided, these certificates will be used instead of the system's default trust store.
        /// </summary>
        internal List<byte[]> TrustedCertificates => Config.RootCertificates;

        #endregion
        #region Protected Properties

        /// <inheritdoc cref="Addresses" />
        /// <b>Add</b> a new address to the list.<br />
        /// See also <seealso cref="Addresses" />.
        protected (string? host, ushort? port) Address
        {
            set => Config.Addresses.Add(new NodeAddress
                (
                    value.host ?? DEFAULT_HOST,
                    value.port ?? DEFAULT_PORT
                ));
        }

        #endregion
        #region Public Methods

        /// <summary>
        /// <b>Add</b> a new address to the list with default port.
        /// </summary>
        /// <param name="host">The host to add.</param>
        public T WithAddress(string host)
        {
            Address = (host, DEFAULT_PORT);
            return (T)this;
        }

        /// <inheritdoc cref="Address" />
        public T WithAddress(string? host, ushort? port)
        {
            Address = (host, port);
            return (T)this;
        }

        /// <inheritdoc cref="UseTls" />
        public T WithTls(bool useTls = true)
        {
            UseTls = useTls;
            return (T)this;
        }

        /// <inheritdoc cref="UseInsecureTls" />
        public T WithInsecureTls(bool useInsecure = true)
        {
            UseInsecureTls = useInsecure;
            return (T)this;
        }

        /// <summary>
        /// Adds an additional trusted certificate for TLS connections.
        /// </summary>
        /// <param name="certificatePath">Path to a PEM-encoded trusted certificate file</param>
        /// <returns>This builder for method chaining</returns>
        /// <exception cref="ArgumentException">If the certificate is null, empty, or too large.</exception>
        /// <exception cref="FileNotFoundException">If the certificate file does not exist</exception>
        /// <seealso href="https://glide.valkey.io/tutorials/tls/">Valkey GLIDE – Setting up TLS</seealso>
        /// <seealso href="https://glide.valkey.io/how-to/security/tls/">Valkey GLIDE – Configure TLS</seealso>
        public T WithTrustedCertificate(string certificatePath)
        {
            GuardClauses.ThrowIfCertificateNotSupported(certificatePath, nameof(certificatePath));
            return WithTrustedCertificate(File.ReadAllBytes(certificatePath));
        }

        /// <summary>
        /// Adds an additional trusted certificate for TLS connections.
        /// </summary>
        /// <param name="certificateData">PEM-encoded trusted certificate data</param>
        /// <returns>This builder for method chaining</returns>
        /// <exception cref="ArgumentException">If the certificate is empty or too large.</exception>
        /// <seealso href="https://glide.valkey.io/tutorials/tls/">Valkey GLIDE – Setting up TLS</seealso>
        /// <seealso href="https://glide.valkey.io/how-to/security/tls/">Valkey GLIDE – Configure TLS</seealso>
        public T WithTrustedCertificate(byte[] certificateData)
        {
            GuardClauses.ThrowIfCertificateNotSupported(certificateData, nameof(certificateData));
            TrustedCertificates.Add(certificateData);
            return (T)this;
        }

        /// <summary>
        /// Configures mutual TLS for the given client certificate and key data.
        /// </summary>
        /// <param name="certificateData">Client certificate data</param>
        /// <param name="keyData">Client key data</param>
        /// <returns>This builder for method chaining.</returns>
        /// <exception cref="ArgumentNullException">If <paramref name="certificateData"/> or <paramref name="keyData"/> is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="certificateData"/> or <paramref name="keyData"/> is empty or too large.</exception>
        /// <seealso href="https://glide.valkey.io/how-to/security/tls/">Valkey GLIDE – Configure TLS</seealso>
        public T WithClientCertificate(byte[] certificateData, byte[] keyData)
        {
            GuardClauses.ThrowIfCertificateNotSupported(certificateData, nameof(certificateData));
            GuardClauses.ThrowIfCertificateNotSupported(keyData, nameof(keyData));

            ClearMutualTls();

            Config.ClientCertificate = certificateData;
            Config.ClientKey = keyData;

            return (T)this;
        }

        /// <summary>
        /// Configures mutual TLS for the given client certificate and key path.<p/>
        /// The client periodically reloads the client certificate and key to support certificate rotation.
        /// </summary>
        /// <param name="certificatePath">Client certificate file path</param>
        /// <param name="keyPath">Client key file path</param>
        /// <returns>This builder for method chaining.</returns>
        /// <exception cref="ArgumentNullException">If <paramref name="certificatePath"/> or <paramref name="keyPath"/> is null.</exception>
        /// <exception cref="ArgumentException">If <paramref name="certificatePath"/> or <paramref name="keyPath"/> is empty.</exception>
        /// <seealso href="https://glide.valkey.io/how-to/security/tls/">Valkey GLIDE – Configure TLS</seealso>
        public T WithClientCertificate(string certificatePath, string keyPath)
        {
            ArgumentException.ThrowIfNullOrEmpty(certificatePath, nameof(certificatePath));
            ArgumentException.ThrowIfNullOrEmpty(keyPath, nameof(keyPath));

            ClearMutualTls();

            Config.ClientCertificatePath = certificatePath;
            Config.ClientKeyPath = keyPath;
            Config.CertReloadEnabled = true;

            return (T)this;
        }

        /// <summary>
        /// Configures mutual TLS for the given client certificate and key path.<p/>
        /// The client reloads the client certificate and key at the specified interval to support certificate rotation.
        /// </summary>
        /// <param name="certificatePath">Client certificate file path</param>
        /// <param name="keyPath">Client key file path</param>
        /// <param name="reloadInterval">The interval at which to reload the client certificate and key. Rounded to the nearest second.</param>
        /// <returns>This builder for method chaining.</returns>
        /// <exception cref="ArgumentNullException">If <paramref name="certificatePath"/> or <paramref name="keyPath"/> is null.</exception>
        /// <exception cref="ArgumentException">If <paramref name="certificatePath"/> or <paramref name="keyPath"/> is empty.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="reloadInterval"/> rounds to less than 1 second or more than <see cref="uint.MaxValue"/> seconds.</exception>
        /// <seealso href="https://glide.valkey.io/how-to/security/tls/">Valkey GLIDE – Configure TLS</seealso>
        public T WithClientCertificate(string certificatePath, string keyPath, TimeSpan reloadInterval)
        {
            ArgumentException.ThrowIfNullOrEmpty(certificatePath, nameof(certificatePath));
            ArgumentException.ThrowIfNullOrEmpty(keyPath, nameof(keyPath));

            ClearMutualTls();

            Config.ClientCertificatePath = certificatePath;
            Config.ClientKeyPath = keyPath;
            Config.CertReloadEnabled = true;
            Config.CertReloadIntervalSeconds = TimeUtils.ToPositiveUintSecs(reloadInterval, nameof(reloadInterval));

            return (T)this;
        }

        /// <inheritdoc cref="RequestTimeout" />
        public T WithRequestTimeout(TimeSpan requestTimeout)
        {
            RequestTimeout = requestTimeout;
            return (T)this;
        }

        /// <inheritdoc cref="ConnectionTimeout" />
        public T WithConnectionTimeout(TimeSpan connectionTimeout)
        {
            ConnectionTimeout = connectionTimeout;
            return (T)this;
        }

        /// <inheritdoc cref="ReadFrom" />
        public T WithReadFrom(ReadFrom readFrom)
        {
            ReadFrom = readFrom;
            return (T)this;
        }

        /// <summary>
        /// Configure server credentials for authentication process.
        /// Supports both password-based and IAM authentication.
        /// </summary>
        /// <param name="credentials">The server credentials for authentication.</param>
        /// <returns>The builder instance for method chaining.</returns>
        /// <exception cref="ArgumentNullException">Thrown if <paramref name="credentials"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if the IAM authentication service type is not a supported <see cref="ServiceType"/> value.</exception>
        public T WithCredentials(ServerCredentials credentials)
        {
            ArgumentNullException.ThrowIfNull(credentials);

            IamCredentials? iamCredentials = null;
            if (credentials.IamAuthConfig != null)
            {
                FFI.ServiceType serviceType = credentials.IamAuthConfig.ServiceType switch
                {
                    ServiceType.ElastiCache => FFI.ServiceType.ElastiCache,
                    ServiceType.MemoryDB => FFI.ServiceType.MemoryDB,
                    _ => throw new ArgumentOutOfRangeException(nameof(credentials.IamAuthConfig.ServiceType))
                };

                iamCredentials = new IamCredentials(
                    credentials.IamAuthConfig.ClusterName,
                    credentials.IamAuthConfig.Region,
                    serviceType,
                    credentials.IamAuthConfig.RefreshIntervalSeconds
                );
            }

            Config.AuthenticationInfo = new AuthenticationInfo
            (
                credentials.Username,
                credentials.Password != null ? new string(credentials.Password) : null,
                iamCredentials
            );

            return (T)this;
        }

        /// <summary>
        /// Configure server credentials for password-based authentication with username "default".
        /// </summary>
        /// <param name="password">The password for authentication.</param>
        /// <returns>The builder instance for method chaining.</returns>
        public T WithAuthentication(string password)
            => WithCredentials(new ServerCredentials(password));

        /// <summary>
        /// Configure server credentials for password-based authentication.
        /// </summary>
        /// <param name="username">The username for authentication. If null, "default" will be used.</param>
        /// <param name="password">The password for authentication.</param>
        /// <returns>The builder instance for method chaining.</returns>
        public T WithAuthentication(string? username, string password)
            => WithCredentials(new ServerCredentials(username, password));

        /// <summary>
        /// Configure server credentials for IAM authentication.
        /// </summary>
        /// <param name="username">The username for authentication.</param>
        /// <param name="iamConfig">The IAM authentication configuration.</param>
        /// <returns>The builder instance for method chaining.</returns>
        public T WithAuthentication(string username, IamAuthConfig iamConfig)
            => WithCredentials(new ServerCredentials(username, iamConfig));

        /// <inheritdoc cref="ProtocolVersion" />
        public T WithProtocolVersion(Protocol protocol)
        {
            ProtocolVersion = protocol;
            return (T)this;
        }

        /// <inheritdoc cref="ClientName" />
        public T WithClientName(string? clientName)
        {
            ClientName = clientName;
            return (T)this;
        }

        /// <inheritdoc cref="LibraryName" />
        public T WithLibraryName(string? libraryName)
        {
            LibraryName = libraryName;
            return (T)this;
        }

        /// <inheritdoc cref="ClientInfoTag" />
        public T WithClientInfoTag(string? clientInfoTag)
        {
            ClientInfoTag = clientInfoTag;
            return (T)this;
        }

        /// <inheritdoc cref="ConnectionRetryStrategy" />
        public T WithConnectionRetryStrategy(RetryStrategy connectionRetryStrategy)
        {
            ConnectionRetryStrategy = connectionRetryStrategy;
            return (T)this;
        }

        /// <inheritdoc cref="ConnectionRetryStrategy" />
        /// <inheritdoc cref="RetryStrategy(uint, uint, uint, uint?)" />
        public T WithConnectionRetryStrategy(uint numberOfRetries, uint factor, uint exponentBase, uint? jitterPercent = null)
            => WithConnectionRetryStrategy(new RetryStrategy(numberOfRetries, factor, exponentBase, jitterPercent));

        /// <inheritdoc cref="DatabaseId" />
        public T WithDatabaseId(uint dataBaseId)
        {
            DatabaseId = dataBaseId;
            return (T)this;
        }

        /// <inheritdoc cref="LazyConnect" />
        public T WithLazyConnect(bool lazyConnect)
        {
            LazyConnect = lazyConnect;
            return (T)this;
        }

        /// <inheritdoc cref="PubSubReconciliationInterval" />
        public T WithPubSubReconciliationInterval(TimeSpan interval)
        {
            PubSubReconciliationInterval = interval;
            return (T)this;
        }

        /// <inheritdoc cref="CompressionConfig" />
        public T WithCompression(CompressionConfig compressionConfig)
        {
            CompressionConfig = compressionConfig;
            return (T)this;
        }

        /// <inheritdoc cref="ClientSideCacheConfig" />
        public T WithClientSideCache(ClientSideCacheConfig clientSideCacheConfig)
        {
            ArgumentNullException.ThrowIfNull(clientSideCacheConfig);
            ClientSideCacheConfig = clientSideCacheConfig;
            return (T)this;
        }

        /// <inheritdoc cref="CircuitBreakerConfig" />
        public T WithCircuitBreaker(CircuitBreakerConfig circuitBreakerConfig)
        {
            ArgumentNullException.ThrowIfNull(circuitBreakerConfig, nameof(circuitBreakerConfig));
            CircuitBreakerConfig = circuitBreakerConfig;
            return (T)this;
        }

        /// <inheritdoc cref="InflightRequestsLimit" />
        public T WithInflightRequestsLimit(uint inflightRequestsLimit)
        {
            InflightRequestsLimit = inflightRequestsLimit;
            return (T)this;
        }

        /// <inheritdoc cref="AddressResolver" />
        public T WithAddressResolver(AddressResolverDelegate addressResolver)
        {
            AddressResolver = addressResolver;
            return (T)this;
        }

        #endregion
        #region Internal Methods

        internal ConnectionConfig Build() => Config;

        #endregion
        #region Private Methods

        /// <summary>
        /// Clears the mutual TLS properties.
        /// </summary>
        private void ClearMutualTls()
        {
            Config.ClientCertificate = null;
            Config.ClientKey = null;
            Config.ClientCertificatePath = null;
            Config.ClientKeyPath = null;
            Config.CertReloadEnabled = false;
            Config.CertReloadIntervalSeconds = null;
        }

        #endregion
        #region Nested Types

        /// <summary>
        /// Syntax sugar helper class for adding addresses.
        /// </summary>
        public sealed class AddressBuilder
        {
            private readonly ClientConfigurationBuilder<T> _owner;

            internal AddressBuilder(ClientConfigurationBuilder<T> owner)
            {
                _owner = owner;
            }

            /// <inheritdoc cref="WithAddress(string?, ushort?)" />
            public static AddressBuilder operator +(AddressBuilder builder, (string? host, ushort? port) address)
            {
                _ = builder._owner.WithAddress(address.host, address.port);
                return builder;
            }

            /// <inheritdoc cref="WithAddress(string)" />
            public static AddressBuilder operator +(AddressBuilder builder, string host)
            {
                _ = builder._owner.WithAddress(host);
                return builder;
            }
        }

        #endregion
    }

    /// <summary>
    /// Represents the configuration settings for a Standalone GLIDE client.
    /// </summary>
    public class StandaloneClientConfigurationBuilder : ClientConfigurationBuilder<StandaloneClientConfigurationBuilder>
    {
        /// <summary>
        /// Initializes a new instance of the StandaloneClientConfigurationBuilder class.
        /// </summary>
        public StandaloneClientConfigurationBuilder() : base(false) { }

        /// <summary>
        /// Controls how the client discovers node roles and topology during connection
        /// initialization. If not set, defaults to <see cref="NodeDiscoveryMode.Standard" />.
        /// See <see cref="NodeDiscoveryMode" /> for the available modes and their details.
        /// </summary>
        public NodeDiscoveryMode NodeDiscoveryMode
        {
            get => Config.NodeDiscoveryMode;
            set => Config.NodeDiscoveryMode = value;
        }

        /// <summary>
        /// Complete the configuration with given settings.
        /// </summary>
        public new StandaloneClientConfiguration Build() => new() { Request = base.Build() };

        /// <inheritdoc cref="NodeDiscoveryMode" />
        public StandaloneClientConfigurationBuilder WithNodeDiscoveryMode(NodeDiscoveryMode nodeDiscoveryMode)
        {
            NodeDiscoveryMode = nodeDiscoveryMode;
            return this;
        }

        /// <summary>
        /// Configure PubSub subscriptions for the standalone client.
        /// </summary>
        /// <param name="config">The PubSub subscription configuration.</param>
        /// <returns>This configuration builder instance for method chaining.</returns>
        /// <exception cref="ArgumentNullException">Thrown if config is null.</exception>
        /// <exception cref="ArgumentException">Thrown if config is invalid.</exception>
        public StandaloneClientConfigurationBuilder WithPubSubSubscriptions(StandalonePubSubSubscriptionConfig config)
        {
            ArgumentNullException.ThrowIfNull(config);

            Config.PubSubSubscriptions = config;
            return this;
        }
    }

    /// <summary>
    /// Represents the configuration settings for a Cluster GLIDE client.
    /// </summary>
    public class ClusterClientConfigurationBuilder : ClientConfigurationBuilder<ClusterClientConfigurationBuilder>
    {
        /// <summary>
        /// Initializes a new instance of the ClusterClientConfigurationBuilder class.
        /// </summary>
        public ClusterClientConfigurationBuilder() : base(true) { }

        /// <summary>
        /// Enables refreshing the cluster topology using only the initial nodes.
        /// <para />
        /// When this option is enabled, all topology updates (both the periodic checks and on-demand
        /// refreshes triggered by topology changes) will query only the initial nodes provided when
        /// creating the client, rather than using the internal cluster view.
        /// <para />
        /// If not set, defaults to <c>false</c> (uses internal cluster view for topology refresh).
        /// </summary>
        public bool RefreshTopologyFromInitialNodes
        {
            get => Config.RefreshTopologyFromInitialNodes;
            set => Config.RefreshTopologyFromInitialNodes = value;
        }

        // TODO valkey-io/valkey-glide-docs#411: Link the docs page once published.
        /// <summary>
        /// Configures whether Valkey search commands are routed to a random slot, eligible for replicas,
        /// instead of the index's slot.
        /// Requires the valkey-search coordinator on every shard.<br />
        /// If not set, a default value of <c>false</c> will be used.
        /// </summary>
        /// <seealso href="https://valkey.io/commands/ft.search/">Valkey commands – FT.SEARCH</seealso>
        /// <seealso href="https://valkey.io/commands/ft.aggregate/">Valkey commands – FT.AGGREGATE</seealso>
        public bool UseSearchCoordinator
        {
            get => Config.UseSearchCoordinator;
            set => Config.UseSearchCoordinator = value;
        }

        /// <summary>
        /// Complete the configuration with given settings.
        /// </summary>
        public new ClusterClientConfiguration Build() => new() { Request = base.Build() };

        /// <inheritdoc cref="RefreshTopologyFromInitialNodes" />
        public ClusterClientConfigurationBuilder WithRefreshTopologyFromInitialNodes(bool refreshTopologyFromInitialNodes = true)
        {
            RefreshTopologyFromInitialNodes = refreshTopologyFromInitialNodes;
            return this;
        }

        /// <inheritdoc cref="UseSearchCoordinator" />
        public ClusterClientConfigurationBuilder WithSearchCoordinator(bool useSearchCoordinator = true)
        {
            UseSearchCoordinator = useSearchCoordinator;
            return this;
        }

        /// <summary>
        /// Enables periodic topology checks.
        /// </summary>
        /// <seealso href="https://glide.valkey.io/how-to/connections/periodic-checks/">Valkey GLIDE – Configure Periodic Checks</seealso>
        /// <returns>This configuration builder instance for method chaining.</returns>
        public ClusterClientConfigurationBuilder WithPeriodicChecks()
        {
            Config.PeriodicChecksMode = PeriodicChecksMode.Enabled;
            Config.PeriodicChecksIntervalSecs = null;
            return this;
        }

        /// <summary>
        /// Enables periodic topology checks at the specified interval.
        /// </summary>
        /// <seealso href="https://glide.valkey.io/how-to/connections/periodic-checks/">Valkey GLIDE – Configure Periodic Checks</seealso>
        /// <param name="interval">The interval between periodic topology checks.</param>
        /// <returns>This configuration builder instance for method chaining.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="interval"/> rounds to less than 1 second or more than <see cref="uint.MaxValue"/> seconds.</exception>
        public ClusterClientConfigurationBuilder WithPeriodicChecks(TimeSpan interval)
        {
            Config.PeriodicChecksMode = PeriodicChecksMode.ManualInterval;
            Config.PeriodicChecksIntervalSecs = TimeUtils.ToPositiveUintSecs(interval, nameof(interval));
            return this;
        }

        /// <summary>
        /// Disables periodic topology checks.
        /// </summary>
        /// <seealso href="https://glide.valkey.io/how-to/connections/periodic-checks/">Valkey GLIDE – Configure Periodic Checks</seealso>
        /// <returns>This configuration builder instance for method chaining.</returns>
        public ClusterClientConfigurationBuilder WithoutPeriodicChecks()
        {
            Config.PeriodicChecksMode = PeriodicChecksMode.Disabled;
            Config.PeriodicChecksIntervalSecs = null;
            return this;
        }

        /// <summary>
        /// Configure PubSub subscriptions for the cluster client.
        /// </summary>
        /// <param name="config">The PubSub subscription configuration.</param>
        /// <returns>This configuration builder instance for method chaining.</returns>
        /// <exception cref="ArgumentNullException">Thrown if config is null.</exception>
        /// <exception cref="ArgumentException">Thrown if config is invalid.</exception>
        public ClusterClientConfigurationBuilder WithPubSubSubscriptions(ClusterPubSubSubscriptionConfig config)
        {
            ArgumentNullException.ThrowIfNull(config);
            Config.PubSubSubscriptions = config;
            return this;
        }
    }

    #endregion
    #region Internal Types

    internal record ConnectionConfig
    {
        public List<NodeAddress> Addresses = [];
        public bool ClusterMode;
        public uint? RequestTimeoutMs;
        public uint? ConnectionTimeoutMs;
        public ReadFrom? ReadFrom;
        public RetryStrategy? RetryStrategy;
        public AuthenticationInfo? AuthenticationInfo;
        public uint DatabaseId;
        public Protocol? Protocol;
        public string? ClientName;
        public string? LibName;
        public string? ClientInfoTag;
        public bool LazyConnect;
        public bool RefreshTopologyFromInitialNodes;
        public bool UseSearchCoordinator;
        public BasePubSubSubscriptionConfig? PubSubSubscriptions;
        public uint? PubSubReconciliationIntervalMs;
        public CompressionConfig? CompressionConfig;

        /// <summary>
        /// Whether the client connects in read-only mode. Not compatible with the AZ-affinity read
        /// strategies (see <see cref="ReadFrom"/>); the core rejects that combination when a
        /// standalone client is created. No public builder exposes this yet; it is set internally.
        /// </summary>
        public bool ReadOnly;
        public NodeDiscoveryMode NodeDiscoveryMode = NodeDiscoveryMode.Standard;
        public ClientSideCacheConfig? ClientSideCacheConfig;
        public CircuitBreakerConfig? CircuitBreakerConfig;
        public AddressResolverDelegate? AddressResolver;

        // TLS
        public TlsMode TlsMode = TlsMode.NoTls;
        public readonly List<byte[]> RootCertificates = [];

        // Mutual TLS
        public byte[]? ClientCertificate;
        public byte[]? ClientKey;
        public string? ClientCertificatePath;
        public string? ClientKeyPath;
        public bool CertReloadEnabled;
        public uint? CertReloadIntervalSeconds;

        // Inflight requests limit
        public uint? InflightRequestsLimit;

        // Periodic checks
        public PeriodicChecksMode? PeriodicChecksMode;
        public uint? PeriodicChecksIntervalSecs;

        /// <summary>
        /// Computes the resolved library name to send via CLIENT SETINFO LIB-NAME.
        /// </summary>
        internal FFI.ConnectionConfig ToFfi() => new(
            Addresses,
            ClusterMode,
            RequestTimeoutMs,
            ConnectionTimeoutMs,
            ReadFrom,
            RetryStrategy,
            AuthenticationInfo,
            DatabaseId,
            Protocol,
            ClientName,
            LazyConnect,
            RefreshTopologyFromInitialNodes,
            UseSearchCoordinator,
            PubSubSubscriptions,
            PubSubReconciliationIntervalMs,
            CompressionConfig?.ToFfi(),
            ReadOnly,
            NodeDiscoveryMode,
            ClientSideCacheConfig?.ToFfi(),
            CircuitBreakerConfig?.ToFfi(),

            // TLS
            TlsMode,
            RootCertificates,

            // Mutual TLS
            ClientCertificate,
            ClientKey,
            ClientCertificatePath,
            ClientKeyPath,
            CertReloadEnabled,
            CertReloadIntervalSeconds,

            // Inflight requests limit
            InflightRequestsLimit,

            // Periodic checks
            PeriodicChecksMode,
            PeriodicChecksIntervalSecs,

            // CLIENT SETINFO LIB-NAME
            Internals.Utils.ResolveLibraryName(LibName, ClientInfoTag)
        );
    }

    #endregion
}
