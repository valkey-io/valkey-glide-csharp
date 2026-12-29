// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

use crate::enums::{PeriodicChecksMode, PushKind, ReadFromStrategy, RouteType, ServiceType};
use std::{
    ffi::{CStr, c_char},
    slice::from_raw_parts,
};

use glide_core::{
    client::{
        AuthenticationInfo as CoreAuthenticationInfo, ConnectionRequest,
        ConnectionRetryStrategy as CoreConnectionRetryStrategy, NodeAddress,
        ReadFrom as coreReadFrom, TlsMode,
    },
    request_type::RequestType,
};
use redis::{
    Cmd, Pipeline, PipelineRetryStrategy, Value,
    cluster_routing::{
        MultipleNodeRoutingInfo, ResponsePolicy, Routable, Route, RoutingInfo,
        SingleNodeRoutingInfo, SlotAddr,
    },
};

/// Convert raw C string to a rust string.
///
/// Returns an error if the pointer is non-null but the data is not valid UTF-8.
///
/// # Safety
///
/// * `ptr` must be able to be safely casted to a valid [`CStr`] via [`CStr::from_ptr`]. See the safety documentation of [`std::ffi::CStr::from_ptr`].
pub(crate) unsafe fn ptr_to_str(ptr: *const c_char) -> Result<String, String> {
    if !ptr.is_null() {
        unsafe { CStr::from_ptr(ptr) }
            .to_str()
            .map(|s| s.to_owned())
            .map_err(|e| format!("Invalid UTF-8 in C string: {e}"))
    } else {
        Ok(String::new())
    }
}

/// Convert raw C string to a rust string wrapped by [Option].
///
/// Returns an error if the pointer is non-null but the data is not valid UTF-8.
///
/// # Safety
///
/// * `ptr` must be able to be safely casted to a valid [`CStr`] via [`CStr::from_ptr`]. See the safety documentation of [`std::ffi::CStr::from_ptr`].
unsafe fn ptr_to_opt_str(ptr: *const c_char) -> Result<Option<String>, String> {
    if !ptr.is_null() {
        unsafe { ptr_to_str(ptr) }.map(Some)
    } else {
        Ok(None)
    }
}

/// Convert a raw byte pointer and length to an owned `Vec<u8>`.
/// Returns an empty Vec if the pointer is null.
///
/// # Safety
///
/// * If non-null, `ptr` must point to `len` valid bytes.
unsafe fn ptr_to_bytes(ptr: *const u8, len: usize) -> Vec<u8> {
    if ptr.is_null() {
        Vec::new()
    } else {
        unsafe { from_raw_parts(ptr, len) }.to_vec()
    }
}

// TODO #650: Add layout assertions for the remaining FFI structs.

/// A mirror of [`ConnectionRequest`] adopted for FFI.
#[repr(C)]
#[derive(Clone, Copy)]
pub struct CompressionConfig {
    pub min_compression_size: usize,
    pub has_compression_level: bool,
    pub compression_level: i32,
    pub backend: CompressionBackend,
    pub enabled: bool,
    pub has_max_decompressed_size: bool,
    pub max_decompressed_size: u64,
}

#[repr(u32)]
#[derive(Clone, Copy)]
pub enum CompressionBackend {
    Zstd = 0,
    Lz4 = 1,
}

/// A mirror of [`EvictionPolicy`] adopted for FFI.
#[repr(u32)]
#[derive(Clone, Copy)]
pub enum EvictionPolicy {
    Lru = 0,
    Lfu = 1,
}

/// A mirror of [`glide_core::client::NodeDiscoveryMode`] adopted for FFI.
///
/// The discriminants must match the C# `ConnectionConfiguration.NodeDiscoveryMode` enum.
#[repr(u32)]
#[derive(Clone, Copy)]
pub enum NodeDiscoveryMode {
    Standard = 0,
    Static = 1,
    DiscoverAll = 2,
}

/// A mirror of [`glide_core::client::ClientSideCache`] adopted for FFI.
#[repr(C)]
#[derive(Clone, Copy)]
pub struct ClientSideCacheConfig {
    pub cache_id: *const c_char,
    pub max_cache_kb: u64,
    pub entry_ttl_ms: u64,
    pub has_eviction_policy: bool,
    pub eviction_policy: EvictionPolicy,
    pub enable_metrics: bool,
    pub server_assisted: bool,
}

/// A mirror of [`glide_core::client::ClientCircuitBreakerConfig`] adopted for FFI.
#[repr(C)]
#[derive(Clone, Copy)]
pub struct CircuitBreakerConfig {
    pub window_size_ms: u32,
    pub failure_rate_threshold: f32,
    pub min_errors: u32,
    pub open_timeout_ms: u32,
    pub count_timeouts: bool,
    pub consecutive_successes: u32,
}

/// A mirror of [`ConnectionRequest`] adopted for FFI.
#[repr(C)]
#[derive(Clone, Copy)]
pub struct ConnectionConfig {
    pub address_count: usize,
    /// Pointer to an array.
    pub addresses: *const *const Address,
    pub cluster_mode: bool,
    pub has_request_timeout: bool,
    pub request_timeout: u32,
    pub has_connection_timeout: bool,
    pub connection_timeout: u32,
    pub has_read_from: bool,
    pub read_from: ReadFrom,
    pub has_connection_retry_strategy: bool,
    pub connection_retry_strategy: ConnectionRetryStrategy,
    pub has_authentication_info: bool,
    pub authentication_info: AuthenticationInfo,
    pub database_id: u32,
    pub has_protocol: bool,
    pub protocol: redis::ProtocolVersion,
    /// zero pointer is valid, means no client name is given (`None`)
    pub client_name: *const c_char,
    /// Library name override for CLIENT SETINFO LIB-NAME. Always provided by the C# layer
    /// (defaults to "GlideC#"); must be non-null.
    pub lib_name: *const c_char,
    pub lazy_connect: bool,
    pub refresh_topology_from_initial_nodes: bool,
    pub search_coordinator: bool,
    pub pubsub_config: PubSubConfigInfo,

    pub has_pubsub_reconciliation_interval_ms: bool,
    pub pubsub_reconciliation_interval_ms: u32,

    pub has_compression_config: bool,
    pub compression_config: CompressionConfig,

    pub read_only: bool,

    pub node_discovery_mode: NodeDiscoveryMode,

    pub has_client_side_cache_config: bool,
    pub client_side_cache_config: ClientSideCacheConfig,

    pub has_circuit_breaker_config: bool,
    pub circuit_breaker_config: CircuitBreakerConfig,

    // TLS
    pub tls_mode: TlsMode,
    pub root_certs_count: usize,
    pub root_certs: *const *const u8,
    pub root_certs_len: *const usize,

    // Mutual TLS
    pub client_cert_len: usize,
    pub client_cert_ptr: *const u8,
    pub client_key_len: usize,
    pub client_key_ptr: *const u8,
    pub client_cert_path: *const c_char,
    pub client_key_path: *const c_char,
    pub cert_reload_enabled: bool,
    pub has_cert_reload_interval_seconds: bool,
    pub cert_reload_interval_seconds: u32,

    // Inflight requests limit
    pub has_inflight_requests_limit: bool,
    pub inflight_requests_limit: u32,

    // Periodic checks
    pub has_periodic_checks_config: bool,
    pub periodic_checks_mode: PeriodicChecksMode,
    pub periodic_checks_interval_sec: u32,
}

#[repr(C)]
#[derive(Clone, Copy)]
pub struct PubSubConfigInfo {
    pub channels_ptr: *const *const c_char,
    pub channel_count: u32,
    pub patterns_ptr: *const *const c_char,
    pub pattern_count: u32,
    pub sharded_channels_ptr: *const *const c_char,
    pub sharded_channel_count: u32,
}

/// Convert a C string array to a `Vec` of `Vec<u8>`
///
/// # Safety
///
/// * `ptr` must point to an array of `count` valid C string pointers
/// * Each C string pointer must be valid and null-terminated
unsafe fn convert_string_array(ptr: *const *const c_char, count: u32) -> Vec<Vec<u8>> {
    if ptr.is_null() || count == 0 {
        return Vec::new();
    }

    let slice = unsafe { std::slice::from_raw_parts(ptr, count as usize) };
    slice
        .iter()
        .map(|&str_ptr| {
            let c_str = unsafe { CStr::from_ptr(str_ptr) };
            c_str.to_bytes().to_vec()
        })
        .collect()
}

/// Convert PubSubConfigInfo to the format expected by glide-core
///
/// # Safety
///
/// * All pointers in `config` must be valid or null
/// * String arrays must contain valid C strings
unsafe fn convert_pubsub_config(
    config: &PubSubConfigInfo,
) -> std::collections::HashMap<redis::PubSubSubscriptionKind, std::collections::HashSet<Vec<u8>>> {
    use redis::PubSubSubscriptionKind;
    use std::collections::{HashMap, HashSet};

    let mut subscriptions = HashMap::new();

    // Convert exact channels
    if config.channel_count > 0 {
        let channels = unsafe { convert_string_array(config.channels_ptr, config.channel_count) };
        subscriptions.insert(
            PubSubSubscriptionKind::Exact,
            channels.into_iter().collect::<HashSet<_>>(),
        );
    }

    // Convert patterns
    if config.pattern_count > 0 {
        let patterns = unsafe { convert_string_array(config.patterns_ptr, config.pattern_count) };
        subscriptions.insert(
            PubSubSubscriptionKind::Pattern,
            patterns.into_iter().collect::<HashSet<_>>(),
        );
    }

    // Convert sharded channels
    if config.sharded_channel_count > 0 {
        let sharded = unsafe {
            convert_string_array(config.sharded_channels_ptr, config.sharded_channel_count)
        };
        subscriptions.insert(
            PubSubSubscriptionKind::Sharded,
            sharded.into_iter().collect::<HashSet<_>>(),
        );
    }

    subscriptions
}

/// Convert connection configuration to a corresponding object.
///
/// # Safety
///
/// * `config_ptr` must not be `null`.
/// * `config_ptr` must be a valid pointer to a [`ConnectionConfig`] struct.
/// * Dereferenced [`ConnectionConfig`] struct and all nested structs must contain valid pointers.
///   See the safety documentation of [`convert_node_addresses`], [`ptr_to_str`] and [`ptr_to_opt_str`].
pub(crate) unsafe fn create_connection_request(
    config_ptr: *const ConnectionConfig,
) -> Result<ConnectionRequest, String> {
    let config = unsafe { *config_ptr };
    Ok(ConnectionRequest {
        read_from: if config.has_read_from {
            Some(match config.read_from.strategy {
                ReadFromStrategy::Primary => coreReadFrom::Primary,
                ReadFromStrategy::PreferReplica => coreReadFrom::PreferReplica,
                ReadFromStrategy::AZAffinity => {
                    coreReadFrom::AZAffinity(unsafe { ptr_to_str(config.read_from.az) }?)
                }
                ReadFromStrategy::AZAffinityReplicasAndPrimary => {
                    coreReadFrom::AZAffinityReplicasAndPrimary(unsafe {
                        ptr_to_str(config.read_from.az)
                    }?)
                }
                ReadFromStrategy::AllNodes => coreReadFrom::AllNodes,
                ReadFromStrategy::AZAffinityAllNodes => {
                    coreReadFrom::AZAffinityAllNodes(unsafe { ptr_to_str(config.read_from.az) }?)
                }
            })
        } else {
            None
        },
        client_name: unsafe { ptr_to_opt_str(config.client_name) }?,
        lib_name: Some(unsafe { ptr_to_str(config.lib_name) }?),
        lib_ver: None,
        authentication_info: if config.has_authentication_info {
            let auth_info = config.authentication_info;
            let iam_config = if auth_info.has_iam_credentials {
                Some(glide_core::client::IamAuthenticationConfig {
                    cluster_name: unsafe { ptr_to_str(auth_info.iam_credentials.cluster_name) }?,
                    region: unsafe { ptr_to_str(auth_info.iam_credentials.region) }?,
                    service_type: match auth_info.iam_credentials.service_type {
                        ServiceType::ElastiCache => glide_core::iam::ServiceType::ElastiCache,
                        ServiceType::MemoryDB => glide_core::iam::ServiceType::MemoryDB,
                    },
                    refresh_interval_seconds: auth_info
                        .iam_credentials
                        .has_refresh_interval_seconds
                        .then_some(auth_info.iam_credentials.refresh_interval_seconds),
                    credentials_provider: None,
                })
            } else {
                None
            };

            Some(CoreAuthenticationInfo {
                username: unsafe { ptr_to_opt_str(auth_info.username) }?,
                password: unsafe { ptr_to_opt_str(auth_info.password) }?,
                iam_config,
            })
        } else {
            None
        },
        database_id: config.database_id.into(),
        protocol: config.has_protocol.then_some(config.protocol),
        addresses: unsafe { convert_node_addresses(config.addresses, config.address_count) }?,
        cluster_mode_enabled: config.cluster_mode,
        request_timeout: config.has_request_timeout.then_some(config.request_timeout),
        connection_timeout: config
            .has_connection_timeout
            .then_some(config.connection_timeout),
        connection_retry_strategy: config.has_connection_retry_strategy.then(|| {
            let strategy = config.connection_retry_strategy;
            CoreConnectionRetryStrategy {
                exponent_base: strategy.exponent_base,
                factor: strategy.factor,
                number_of_retries: strategy.number_of_retries,
                jitter_percent: strategy
                    .has_jitter_percent
                    .then_some(strategy.jitter_percent),
            }
        }),
        lazy_connect: config.lazy_connect,
        refresh_topology_from_initial_nodes: config.refresh_topology_from_initial_nodes,
        search_coordinator: config.search_coordinator,
        pubsub_subscriptions: Some(unsafe { convert_pubsub_config(&config.pubsub_config) }),
        pubsub_reconciliation_interval_ms: config
            .has_pubsub_reconciliation_interval_ms
            .then_some(config.pubsub_reconciliation_interval_ms),

        compression_config: config.has_compression_config.then(|| {
            let compression = &config.compression_config;
            let backend = match compression.backend {
                CompressionBackend::Zstd => glide_core::compression::CompressionBackendType::Zstd,
                CompressionBackend::Lz4 => glide_core::compression::CompressionBackendType::Lz4,
            };

            glide_core::compression::CompressionConfig::new(backend)
                .with_enabled(compression.enabled)
                .with_compression_level(
                    compression
                        .has_compression_level
                        .then_some(compression.compression_level),
                )
                .with_min_compression_size(compression.min_compression_size)
                .with_max_decompressed_size(
                    compression
                        .has_max_decompressed_size
                        .then_some(compression.max_decompressed_size as usize),
                )
        }),

        read_only: config.read_only,

        // Node discovery mode
        node_discovery_mode: match config.node_discovery_mode {
            NodeDiscoveryMode::Standard => glide_core::client::NodeDiscoveryMode::Standard,
            NodeDiscoveryMode::Static => glide_core::client::NodeDiscoveryMode::Static,
            NodeDiscoveryMode::DiscoverAll => glide_core::client::NodeDiscoveryMode::DiscoverAll,
        },

        // Client-side cache configuration
        client_side_cache: if config.has_client_side_cache_config {
            use redis::cache::EvictionPolicy as CoreEvictionPolicy;
            let csc = config.client_side_cache_config;
            Some(glide_core::client::ClientSideCache {
                cache_id: unsafe { ptr_to_str(csc.cache_id) }?,
                max_cache_kb: csc.max_cache_kb,
                entry_ttl_ms: csc.entry_ttl_ms,
                eviction_policy: csc
                    .has_eviction_policy
                    .then_some(match csc.eviction_policy {
                        EvictionPolicy::Lru => CoreEvictionPolicy::Lru,
                        EvictionPolicy::Lfu => CoreEvictionPolicy::Lfu,
                    }),
                enable_metrics: csc.enable_metrics,
                server_assisted: csc.server_assisted,
            })
        } else {
            None
        },

        // Circuit breaker configuration
        client_circuit_breaker: config.has_circuit_breaker_config.then_some(
            glide_core::client::ClientCircuitBreakerConfig {
                window_size_ms: config.circuit_breaker_config.window_size_ms,
                failure_rate_threshold: config.circuit_breaker_config.failure_rate_threshold,
                min_errors: config.circuit_breaker_config.min_errors,
                open_timeout_ms: config.circuit_breaker_config.open_timeout_ms,
                count_timeouts: config.circuit_breaker_config.count_timeouts,
                consecutive_successes: config.circuit_breaker_config.consecutive_successes,
            },
        ),

        // TLS configuration
        tls_mode: Some(config.tls_mode),
        root_certs: unsafe {
            convert_byte_array_to_owned(
                config.root_certs,
                config.root_certs_count,
                config.root_certs_len,
            )
        },

        // Mutual TLS configuration
        client_cert: unsafe { ptr_to_bytes(config.client_cert_ptr, config.client_cert_len) },
        client_key: unsafe { ptr_to_bytes(config.client_key_ptr, config.client_key_len) },
        client_cert_path: unsafe { ptr_to_opt_str(config.client_cert_path) }?,
        client_key_path: unsafe { ptr_to_opt_str(config.client_key_path) }?,
        cert_reload: config
            .cert_reload_enabled
            .then_some(glide_core::client::CertReloadConfig {
                enabled: true,
                interval_seconds: config
                    .has_cert_reload_interval_seconds
                    .then_some(config.cert_reload_interval_seconds),
            }),

        // Inflight requests limit
        inflight_requests_limit: config
            .has_inflight_requests_limit
            .then_some(config.inflight_requests_limit),

        // Periodic checks configuration
        periodic_checks: config.has_periodic_checks_config.then_some(
            match config.periodic_checks_mode {
                PeriodicChecksMode::Enabled => glide_core::client::PeriodicCheck::Enabled,
                PeriodicChecksMode::Disabled => glide_core::client::PeriodicCheck::Disabled,
                PeriodicChecksMode::ManualInterval => {
                    glide_core::client::PeriodicCheck::ManualInterval(
                        std::time::Duration::from_secs(config.periodic_checks_interval_sec as u64),
                    )
                }
            },
        ),

        // Address resolver
        // Initialized to `None` because FFI clients pass the resolver as a function pointer
        // directly to `create_client`, which patches it onto the request after construction.
        address_resolver: None,

        // Unimplemented configuration options
        // -----------------------------------
        connect_in_background: false, // TODO #747: Support background connect.
        rdma: glide_core::rdma::RdmaSetting::Absent,
        recovery_requests_queue_size: None, // TODO #624: Expose recovery request queue size.
        tcp_nodelay: false,                 // TODO #490: Expose TCP_NODELAY.
    })
}

/// A mirror of [`NodeAddress`] adopted for FFI.
#[repr(C)]
pub struct Address {
    pub host: *const c_char,
    pub port: u16,
}

/// Convert raw array pointer of [`Address`]es to a vector of [`NodeAddress`]es.
///
/// # Safety
///
/// * `len` must not be greater than [`isize::MAX`]. See the safety documentation of [`std::slice::from_raw_parts`].
/// * `data` must not be `null`.
/// * `data` must point to `len` consecutive properly initialized [`Address`] structs.
/// * Each [`Address`] dereferenced by `data` must contain a valid string pointer. See the safety documentation of [`ptr_to_str`].
unsafe fn convert_node_addresses(
    data: *const *const Address,
    len: usize,
) -> Result<Vec<NodeAddress>, String> {
    unsafe { std::slice::from_raw_parts(data as *mut Address, len) }
        .iter()
        .map(|addr| {
            Ok(NodeAddress {
                host: unsafe { ptr_to_str(addr.host) }?,
                port: addr.port,
                unix_socket_path: None,
            })
        })
        .collect()
}

/// A mirror of [`coreReadFrom`] adopted for FFI.
#[repr(C)]
#[derive(Clone, Copy)]
pub struct ReadFrom {
    pub strategy: ReadFromStrategy,
    pub az: *const c_char,
}

/// A mirror of [`CoreConnectionRetryStrategy`] adopted for FFI.
#[repr(C)]
#[derive(Clone, Copy)]
pub struct ConnectionRetryStrategy {
    pub exponent_base: u32,
    pub factor: u32,
    pub number_of_retries: u32,
    pub has_jitter_percent: bool,
    pub jitter_percent: u32,
}

// Layout checked by `FFITests.RetryStrategy_MatchesRustLayout` in the C# unit tests.
const _: () = {
    use std::mem::{offset_of, size_of};
    assert!(size_of::<ConnectionRetryStrategy>() == 20);
    assert!(offset_of!(ConnectionRetryStrategy, exponent_base) == 0);
    assert!(offset_of!(ConnectionRetryStrategy, factor) == 4);
    assert!(offset_of!(ConnectionRetryStrategy, number_of_retries) == 8);
    assert!(offset_of!(ConnectionRetryStrategy, has_jitter_percent) == 12);
    assert!(offset_of!(ConnectionRetryStrategy, jitter_percent) == 16);
};

/// A mirror of [`AuthenticationInfo`] adopted for FFI.
#[repr(C)]
#[derive(Clone, Copy)]
pub struct AuthenticationInfo {
    pub username: *const c_char,
    pub password: *const c_char,
    pub has_iam_credentials: bool,
    pub iam_credentials: IamCredentials,
}

/// A mirror of [`IamCredentials`] adopted for FFI.
#[repr(C)]
#[derive(Clone, Copy)]
pub struct IamCredentials {
    pub cluster_name: *const c_char,
    pub region: *const c_char,
    pub service_type: ServiceType,
    pub has_refresh_interval_seconds: bool,
    pub refresh_interval_seconds: u32,
}

// Layout checked by `FFITests.IamCredentials_MatchesRustLayout` in the C# unit tests.
const _: () = {
    use std::mem::{offset_of, size_of};
    assert!(size_of::<IamCredentials>() == 32);
    assert!(offset_of!(IamCredentials, cluster_name) == 0);
    assert!(offset_of!(IamCredentials, region) == 8);
    assert!(offset_of!(IamCredentials, service_type) == 16);
    assert!(offset_of!(IamCredentials, has_refresh_interval_seconds) == 20);
    assert!(offset_of!(IamCredentials, refresh_interval_seconds) == 24);
};

/// A mirror of [`SlotAddr`]
#[repr(C)]
#[derive(Clone, Copy)]
pub enum SlotType {
    Primary,
    Replica,
}

impl From<&SlotType> for SlotAddr {
    fn from(val: &SlotType) -> Self {
        match val {
            SlotType::Primary => SlotAddr::Master,
            SlotType::Replica => SlotAddr::ReplicaRequired,
        }
    }
}

/// A structure which represents a route. To avoid extra pointer mandgling, it has fields for all route types.
/// Depending on [`RouteType`], the struct stores:
/// * Only `route_type` is filled, if route is a simple route;
/// * `route_type`, `slot_id` and `slot_type`, if route is a Slot ID route;
/// * `route_type`, `slot_key` and `slot_type`, if route is a Slot key route;
/// * `route_type`, `hostname` and `port`, if route is a Address route;
#[repr(C)]
#[derive(Clone, Copy)]
pub struct RouteInfo {
    pub route_type: RouteType,
    pub slot_id: i32,
    /// zero pointer is valid, means no slot key is given (`None`)
    pub slot_key: *const c_char,
    pub slot_type: SlotType,
    /// zero pointer is valid, means no hostname is given (`None`)
    pub hostname: *const c_char,
    pub port: i32,
}

/// Convert route configuration to a corresponding object.
///
/// # Safety
/// * `route_ptr` could be `null`, but if it is not `null`, it must be a valid pointer to a [`RouteInfo`] struct.
/// * `slot_key` and `hostname` in dereferenced [`RouteInfo`] struct must contain valid string pointers when corresponding `route_type` is set.
///   See description of [`RouteInfo`] and the safety documentation of [`ptr_to_str`].
pub(crate) unsafe fn create_route(
    route_ptr: *const RouteInfo,
    cmd: Option<&Cmd>,
) -> Result<Option<RoutingInfo>, String> {
    if route_ptr.is_null() {
        return Ok(None);
    }
    let route = unsafe { *route_ptr };
    match route.route_type {
        RouteType::Random => Ok(Some(RoutingInfo::SingleNode(SingleNodeRoutingInfo::Random))),
        RouteType::AllNodes => Ok(Some(RoutingInfo::MultiNode((
            MultipleNodeRoutingInfo::AllNodes,
            cmd.and_then(|c| ResponsePolicy::for_command(&c.command().unwrap())),
        )))),
        RouteType::AllPrimaries => Ok(Some(RoutingInfo::MultiNode((
            MultipleNodeRoutingInfo::AllMasters,
            cmd.and_then(|c| ResponsePolicy::for_command(&c.command().unwrap())),
        )))),
        RouteType::SlotId => Ok(Some(RoutingInfo::SingleNode(
            SingleNodeRoutingInfo::SpecificNode(Route::new(
                route.slot_id as u16,
                (&route.slot_type).into(),
            )),
        ))),
        RouteType::SlotKey => Ok(Some(RoutingInfo::SingleNode(
            SingleNodeRoutingInfo::SpecificNode(Route::new(
                redis::cluster_topology::get_slot(
                    unsafe { ptr_to_str(route.slot_key) }?.as_bytes(),
                ),
                (&route.slot_type).into(),
            )),
        ))),
        RouteType::ByAddress => Ok(Some(RoutingInfo::SingleNode(
            SingleNodeRoutingInfo::ByAddress {
                host: unsafe { ptr_to_str(route.hostname) }?,
                port: route.port as u16,
            },
        ))),
    }
}

/// Converts a double pointer to borrowed byte slices.
///
/// # Safety
///
/// * `data` and `data_len` must not be `null`.
/// * `data` must point to `len` consecutive byte array pointers.
/// * `data_len` must point to `len` consecutive array lengths.
/// * `data`, `data_len` and also each pointer stored in `data` must be able to be safely casted to a valid slice via [`from_raw_parts`].
///   See the safety documentation of [`from_raw_parts`].
/// * The returned slices borrow from the caller's memory and must not outlive it.
pub(crate) unsafe fn convert_byte_array_to_slices<'a>(
    data: *const *const u8,
    len: usize,
    data_len: *const usize,
) -> Vec<&'a [u8]> {
    if len == 0 {
        return Vec::new();
    }

    let array_ptrs = unsafe { from_raw_parts(data, len) };
    let array_lengths = unsafe { from_raw_parts(data_len, len) };
    let mut result = Vec::with_capacity(array_ptrs.len());
    for (i, &arr_ptr) in array_ptrs.iter().enumerate() {
        let slice = unsafe { from_raw_parts(arr_ptr, array_lengths[i]) };
        result.push(slice);
    }
    result
}

/// Converts a double pointer to owned byte vectors by copying the data.
///
/// # Safety
/// * See the safety documentation of [`convert_byte_array_to_slices`].
/// * The returned vectors own their data and are safe to use after the caller's memory is freed.
pub(crate) unsafe fn convert_byte_array_to_owned(
    data: *const *const u8,
    len: usize,
    data_len: *const usize,
) -> Vec<Vec<u8>> {
    unsafe { convert_byte_array_to_slices(data, len, data_len) }
        .into_iter()
        .map(|slice| slice.to_vec())
        .collect()
}

pub(crate) fn convert_vec_to_pointer<T>(mut vec: Vec<T>) -> (*const T, usize) {
    vec.shrink_to_fit();
    let vec_ptr = vec.as_ptr();
    let len = vec.len();
    std::mem::forget(vec);
    (vec_ptr, len)
}

#[repr(C)]
#[derive(Default, Clone)]
pub enum ValueType {
    #[default]
    Null = 0,
    Int = 1,
    Float = 2,
    Bool = 3,
    String = 4,
    Array = 5,
    Map = 6,
    Set = 7,
    BulkString = 8,
    OK = 9,
    Error = 10,
}

/// Represents FFI-safe variant of [`Value`].
/// * For [`Value::Nil`] and [`Value::Okay`], only [`ResponseValue::typ`] is stored.
/// * Simple values such as [`Value::Int`], [`Value::Double`], and [`Value::Boolean`] are stored in [`ResponseValue::val`],
///   while corresponding [`ResponseValue::typ`] is set.
/// * For complex values, such as [`Value::BulkString`], [`Value::VerbatimString`], [`Value::SimpleString`], only a pointer
///   is stored in [`ResponseValue::val`], while corresponding [`ResponseValue::typ`] and [`ResponseValue::size`] are set.
/// * Way more complex types are stored by reference. For [`Value::Array`], [`Value::Set`] and [`Value::Map`], in
///   [`ResponseValue::val`] a pointer to an array of another [`ResponseValue`] is stored and [`ResponseValue::size`] contains
///   the array length (for a map - it is 2x map size).
#[repr(C)]
#[derive(Default, Clone)]
pub struct ResponseValue {
    pub typ: ValueType,
    pub val: i64,
    /// For [`Value::BulkString`], [`Value::VerbatimString`], [`Value::SimpleString`] - size in bytes.
    /// For Maps, sets and arrays - amount of values [`ResponseValue::val`] points to.
    pub size: u32,
}

impl ResponseValue {
    /// Validate that `vec.len()` fits in `u32`, then transfer ownership of the vec to a raw
    /// pointer with the validated size. The size check happens *before* the ownership transfer,
    /// so the vec is dropped normally if validation fails.
    fn convert_vec_to_ffi<T>(vec: Vec<T>, context: &str) -> Result<(*const T, u32), String> {
        let size = u32::try_from(vec.len()).map_err(|_| {
            format!(
                "Response {} size ({}) exceeds maximum FFI size ({})",
                context,
                vec.len(),
                u32::MAX
            )
        })?;
        let (ptr, _) = convert_vec_to_pointer(vec);
        Ok((ptr, size))
    }

    /// Build [`ResponseValue`] from a [`Value`].
    ///
    /// Returns an error if any size component exceeds `u32::MAX`, preventing
    /// silent truncation across the FFI boundary.
    pub(crate) fn from_value(value: Value) -> Result<Self, String> {
        match value {
            Value::Nil => Ok(ResponseValue {
                typ: ValueType::Null,
                ..Default::default()
            }),
            Value::Int(int) => Ok(ResponseValue {
                typ: ValueType::Int,
                val: int,
                size: 0,
            }),
            Value::BulkString(text) => {
                let (vec_ptr, size) = Self::convert_vec_to_ffi(text.into(), "BulkString")?;
                Ok(ResponseValue {
                    typ: ValueType::BulkString,
                    val: vec_ptr as i64,
                    size,
                })
            }
            Value::Array(values) => {
                let vec: Vec<ResponseValue> = values
                    .into_iter()
                    .map(ResponseValue::from_value)
                    .collect::<Result<Vec<_>, _>>()?;
                let (vec_ptr, size) = Self::convert_vec_to_ffi(vec, "Array")?;
                Ok(ResponseValue {
                    typ: ValueType::Array,
                    val: vec_ptr as i64,
                    size,
                })
            }
            Value::Set(values) => {
                let vec: Vec<ResponseValue> = values
                    .into_iter()
                    .map(ResponseValue::from_value)
                    .collect::<Result<Vec<_>, _>>()?;
                let (vec_ptr, size) = Self::convert_vec_to_ffi(vec, "Set")?;
                Ok(ResponseValue {
                    typ: ValueType::Set,
                    val: vec_ptr as i64,
                    size,
                })
            }
            Value::Okay => Ok(ResponseValue {
                typ: ValueType::OK,
                ..Default::default()
            }),
            Value::Map(items) => {
                let vec: Vec<ResponseValue> = items
                    .into_iter()
                    .map(|(k, v)| {
                        Ok::<_, String>(vec![
                            ResponseValue::from_value(k)?,
                            ResponseValue::from_value(v)?,
                        ])
                    })
                    .collect::<Result<Vec<_>, _>>()?
                    .into_iter()
                    .flatten()
                    .collect();
                let (vec_ptr, size) = Self::convert_vec_to_ffi(vec, "Map")?;
                Ok(ResponseValue {
                    typ: ValueType::Map,
                    val: vec_ptr as i64,
                    size,
                })
            }
            Value::Double(num) => Ok(ResponseValue {
                typ: ValueType::Float,
                val: num.to_bits() as i64,
                size: 0,
            }),
            Value::Boolean(boolean) => Ok(ResponseValue {
                typ: ValueType::Bool,
                val: if boolean { 1 } else { 0 },
                size: 0,
            }),
            Value::VerbatimString { format: _, text } | Value::SimpleString(text) => {
                let (vec_ptr, size) = Self::convert_vec_to_ffi(text.into_bytes(), "String")?;
                Ok(ResponseValue {
                    typ: ValueType::String,
                    val: vec_ptr as i64,
                    size,
                })
            }
            Value::ServerError(err) => {
                let (vec_ptr, size) =
                    Self::convert_vec_to_ffi(err.details().unwrap().as_bytes().to_vec(), "Error")?;
                Ok(ResponseValue {
                    typ: ValueType::Error,
                    val: vec_ptr as i64,
                    size,
                })
            }
            _ => Err("Unsupported Redis value type in FFI response serialization".into()),
        }
    }

    /// Restore ownership and free all memory allocated by the current [`ResponseValue`] and referenced [`ResponseValue`] recursively.
    ///
    /// # Safety
    /// * [`ResponseValue::val`] must not be `null` if [`ResponseValue::typ`] is [`ValueType::Array`] or [`ValueType::Set`] or [`ValueType::Map`] or [`ValueType::String`] or [`ValueType::BulkString`].
    /// * [`ResponseValue::val`] must be able to be safely casted to a valid [`Vec<u8>`] (when [`ResponseValue::typ`] is [`ValueType::String`] or [`ValueType::BulkString`])
    ///   or [`Vec<ResponseValue>`] in other cases via [`Vec::from_raw_parts`]. See the safety documentation of [`Vec::from_raw_parts`].
    pub(crate) unsafe fn free_memory(&self) {
        match self.typ {
            ValueType::Array | ValueType::Set | ValueType::Map => {
                let vec = unsafe {
                    Vec::from_raw_parts(
                        self.val as *mut ResponseValue,
                        self.size as usize,
                        self.size as usize,
                    )
                };
                for val in vec {
                    unsafe { val.free_memory() };
                }
            }
            ValueType::String | ValueType::BulkString | ValueType::Error => {
                let _ = unsafe {
                    Vec::from_raw_parts(self.val as *mut u8, self.size as usize, self.size as usize)
                };
            }
            _ => (),
        }
    }
}

#[repr(C)]
#[derive(Clone, Copy)]
pub struct CmdInfo {
    pub request_type: RequestType,
    pub args: *const *const u8,
    pub arg_count: usize,
    pub args_len: *const usize,
}

#[repr(C)]
#[derive(Clone, Copy)]
pub struct BatchInfo {
    pub cmd_count: usize,
    pub cmds: *const *const CmdInfo,
    pub is_atomic: bool,
}

#[repr(C)]
#[derive(Clone, Copy)]
pub struct BatchOptionsInfo {
    // two params from PipelineRetryStrategy
    pub retry_server_error: bool,
    pub retry_connection_error: bool,
    pub has_timeout: bool,
    pub timeout: u32,
    pub route_info: *const RouteInfo,
}

/// Convert [`CmdInfo`] to a [`Cmd`].
///
/// # Safety
/// * `cmd_ptr` must be able to be safely casted to a valid [`CmdInfo`]
/// * `args` and `args_len` in a referred [`CmdInfo`] structure must not be `null`.
/// * `args` in a referred [`CmdInfo`] structure must point to `arg_count` consecutive byte array pointers.
/// * `args_len` in a referred [`CmdInfo`] structure must point to `arg_count` consecutive array lengths. See the safety documentation of [`convert_byte_array_to_slices`].
pub(crate) unsafe fn create_cmd(
    ptr: *const CmdInfo,
    compression_manager: Option<&std::sync::Arc<glide_core::compression::CompressionManager>>,
) -> Result<Cmd, String> {
    let info = unsafe { *ptr };
    let arg_vec = unsafe { convert_byte_array_to_slices(info.args, info.arg_count, info.args_len) };

    let Some(mut cmd) = info.request_type.get_command() else {
        return Err("Couldn't fetch command type".into());
    };

    // Check if compression is enabled
    let should_process_compression = compression_manager
        .as_ref()
        .map(|cm| cm.is_enabled())
        .unwrap_or(false);

    if should_process_compression {
        // Convert arg_vec to owned Vec<Vec<u8>> for compression processing
        let mut owned_args: Vec<Vec<u8>> = arg_vec.iter().map(|&arg| arg.to_vec()).collect();

        // For CustomCommand, we need to determine the actual command type from the first argument
        // and process compression on args[1..] since args[0] is the command name
        let is_custom_command = matches!(info.request_type, RequestType::CustomCommand);
        let effective_command_type = if is_custom_command {
            resolve_custom_command_type(&owned_args)?
        } else {
            info.request_type
        };

        // Apply compression to command arguments
        // For CustomCommand, skip the first argument (command name) when processing compression
        let args_to_compress = if is_custom_command && !owned_args.is_empty() {
            &mut owned_args[1..]
        } else {
            &mut owned_args[..]
        };

        if let Err(err) = glide_core::compression::process_command_args_for_compression(
            args_to_compress,
            effective_command_type,
            compression_manager.map(|m| m.as_ref()),
        ) {
            return Err(format!("Compression failed: {}", err));
        }

        // Use the compressed arguments
        for command_arg in &owned_args {
            cmd.arg(command_arg);
        }
    } else {
        // Use the original arguments
        for command_arg in arg_vec {
            cmd.arg(command_arg);
        }
    }

    Ok(cmd)
}

/// Resolves the actual RequestType for a CustomCommand by parsing the command name from the first argument.
fn resolve_custom_command_type(args: &[Vec<u8>]) -> Result<RequestType, String> {
    if args.is_empty() {
        return Err("CustomCommand requires at least one argument (the command name)".into());
    }

    let command_name = &args[0];
    let command_str = String::from_utf8_lossy(command_name);

    Ok(RequestType::from_command_name(&command_str).unwrap_or(RequestType::CustomCommand))
}

/// Convert [`BatchInfo`] to a [`Pipeline`].
///
/// # Safety
/// * `ptr` must be able to be safely casted to a valid [`BatchInfo`].
/// * `cmds` in a referred [`BatchInfo`] structure must not be `null`.
/// * `cmds` in a referred [`BatchInfo`] structure must point to `cmd_count` consecutive [`CmdInfo`] pointers.
///   They must be able to be safely casted to a valid to a slice of the corresponding type via [`from_raw_parts`]. See the safety documentation of [`from_raw_parts`].
/// * Every pointer stored in `cmds` must not be `null` and must point to a valid [`CmdInfo`] structure.
/// * All data in referred [`CmdInfo`] structure(s) should be valid. See the safety documentation of [`create_cmd`].
pub(crate) unsafe fn create_pipeline(
    ptr: *const BatchInfo,
    compression_manager: Option<&std::sync::Arc<glide_core::compression::CompressionManager>>,
) -> Result<Pipeline, String> {
    let info = unsafe { *ptr };
    let cmd_pointers = unsafe { from_raw_parts(info.cmds, info.cmd_count) };
    let mut pipeline = Pipeline::with_capacity(info.cmd_count);
    for (i, cmd_ptr) in cmd_pointers.iter().enumerate() {
        match unsafe { create_cmd(*cmd_ptr, compression_manager) } {
            Ok(cmd) => pipeline.add_command(cmd),
            Err(err) => return Err(format!("Coudln't create {i:?}'th command: {err:?}")),
        };
    }
    if info.is_atomic {
        pipeline.atomic();
    }

    Ok(pipeline)
}

/// Convert [`BatchOptionsInfo`] to a tuple of corresponding values.
///
/// # Safety
/// * `ptr` could be `null`, but if it is not `null`, it must be a valid pointer to a [`BatchOptionsInfo`] struct.
/// * `route_info` in dereferenced [`BatchOptionsInfo`] struct must contain a [`RouteInfo`] pointer.
///   See description of [`RouteInfo`] and the safety documentation of [`create_route`].
pub(crate) unsafe fn get_pipeline_options(
    ptr: *const BatchOptionsInfo,
) -> Result<(Option<RoutingInfo>, Option<u32>, PipelineRetryStrategy), String> {
    if ptr.is_null() {
        return Ok((None, None, PipelineRetryStrategy::new(false, false)));
    }
    let info = unsafe { *ptr };
    let timeout = if info.has_timeout {
        Some(info.timeout)
    } else {
        None
    };
    let route = unsafe { create_route(info.route_info, None) }?;

    Ok((
        route,
        timeout,
        PipelineRetryStrategy::new(info.retry_server_error, info.retry_connection_error),
    ))
}

impl From<&redis::PushKind> for PushKind {
    fn from(kind: &redis::PushKind) -> Self {
        match kind {
            redis::PushKind::Disconnection => PushKind::Disconnection,
            redis::PushKind::Other(_) => PushKind::Other,
            redis::PushKind::Invalidate => PushKind::Invalidate,
            redis::PushKind::Message => PushKind::Message,
            redis::PushKind::PMessage => PushKind::PMessage,
            redis::PushKind::SMessage => PushKind::SMessage,
            redis::PushKind::Unsubscribe => PushKind::Unsubscribe,
            redis::PushKind::PUnsubscribe => PushKind::PUnsubscribe,
            redis::PushKind::SUnsubscribe => PushKind::SUnsubscribe,
            redis::PushKind::Subscribe => PushKind::Subscribe,
            redis::PushKind::PSubscribe => PushKind::PSubscribe,
            redis::PushKind::SSubscribe => PushKind::SSubscribe,
        }
    }
}

/// FFI callback function type for PubSub messages.
/// This callback is invoked by Rust when a PubSub message is received.
/// The callback signature matches the C# expectations for marshaling PubSub data.
///
/// # Parameters
/// * `push_kind` - The type of push notification. See [`PushKind`] for valid values.
/// * `message_ptr` - Pointer to the raw message bytes
/// * `message_len` - Length of the message data in bytes (unsigned, cannot be negative)
/// * `channel_ptr` - Pointer to the raw channel name bytes
/// * `channel_len` - Length of the channel name in bytes (unsigned, cannot be negative)
/// * `pattern_ptr` - Pointer to the raw pattern bytes (null if no pattern)
/// * `pattern_len` - Length of the pattern in bytes (unsigned, 0 if no pattern)
pub type PubSubCallback = unsafe extern "C" fn(
    push_kind: PushKind,
    message_ptr: *const u8,
    message_len: u64,
    channel_ptr: *const u8,
    channel_len: u64,
    pattern_ptr: *const u8,
    pattern_len: u64,
);
