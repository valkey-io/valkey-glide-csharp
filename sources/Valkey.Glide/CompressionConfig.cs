// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

namespace Valkey.Glide;

/// <summary>
/// Configuration for transparent compression feature.
/// Enables automatic compression of values before sending to the server
/// and decompression when receiving from the server.
/// </summary>
/// <remarks>
/// <para>For supported commands, see <see href="https://github.com/valkey-io/valkey-glide/blob/main/glide-core/src/request_type.rs">compression_behavior()</see>.</para>
/// <para>For incompatible commands, see <see href="https://github.com/valkey-io/valkey-glide/blob/main/glide-core/src/request_type.rs">compression_incompatibility_reason()</see>.</para>
/// </remarks>
public sealed class CompressionConfig
{
    /// <summary>
    /// Minimum allowed value for <see cref="MinCompressionSize"/>.
    /// </summary>
    public const nuint MinCompressionSizeLimit = 6;

    /// <summary>
    /// Default minimum compression size in bytes.
    /// </summary>
    public const nuint DefaultMinCompressionSize = 64;

    /// <summary>
    /// Creates a new compression configuration.
    /// </summary>
    /// <param name="backend">The compression backend to use.</param>
    /// <param name="compressionLevel">Optional compression level. If null, uses backend default.</param>
    /// <param name="minCompressionSize">Minimum value size to compress.</param>
    /// <param name="maxDecompressedSize">Maximum allowed size for decompressed data. If null, uses default (512 MB).</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if minCompressionSize is less than <see cref="MinCompressionSizeLimit"/> (6) bytes.</exception>
    public CompressionConfig(
        CompressionBackend backend,
        int? compressionLevel = null,
        nuint minCompressionSize = DefaultMinCompressionSize,
        ulong? maxDecompressedSize = null)
    {
        if (minCompressionSize < MinCompressionSizeLimit)
        {
            throw new ArgumentOutOfRangeException(
                nameof(minCompressionSize),
                $"minCompressionSize must be at least {MinCompressionSizeLimit} bytes");
        }

        MinCompressionSize = minCompressionSize;
        CompressionLevel = compressionLevel;
        Backend = backend;
        MaxDecompressedSize = maxDecompressedSize;
    }

    /// <summary>
    /// Minimum value size in bytes to compress.
    /// Values smaller than this will not be compressed.
    /// </summary>
    public nuint MinCompressionSize { get; }

    /// <summary>
    /// Compression level for the backend.
    /// Null means use backend default.
    /// </summary>
    public int? CompressionLevel { get; }

    /// <summary>
    /// The compression backend to use.
    /// </summary>
    public CompressionBackend Backend { get; }

    /// <summary>
    /// Maximum allowed size for decompressed data in bytes.
    /// This prevents decompression bombs by limiting the maximum decompressed size.
    /// Null means use the default (512 MB).
    /// </summary>
    public ulong? MaxDecompressedSize { get; }

    /// <summary>
    /// Creates a compression configuration with Zstd backend.
    /// </summary>
    /// <param name="compressionLevel">Optional compression level.</param>
    /// <param name="minCompressionSize">Minimum value size to compress.</param>
    /// <param name="maxDecompressedSize">Maximum allowed size for decompressed data. If null, uses default (512 MB).</param>
    /// <returns>A new CompressionConfig instance.</returns>
    public static CompressionConfig Zstd(
        int? compressionLevel = null,
        nuint minCompressionSize = DefaultMinCompressionSize,
        ulong? maxDecompressedSize = null) =>
        new(CompressionBackend.Zstd, compressionLevel, minCompressionSize, maxDecompressedSize);

    /// <summary>
    /// Creates a compression configuration with LZ4 backend.
    /// </summary>
    /// <param name="compressionLevel">Optional compression level.</param>
    /// <param name="minCompressionSize">Minimum value size to compress.</param>
    /// <param name="maxDecompressedSize">Maximum allowed size for decompressed data. If null, uses default (512 MB).</param>
    /// <returns>A new CompressionConfig instance.</returns>
    public static CompressionConfig Lz4(
        int? compressionLevel = null,
        nuint minCompressionSize = DefaultMinCompressionSize,
        ulong? maxDecompressedSize = null) =>
        new(CompressionBackend.Lz4, compressionLevel, minCompressionSize, maxDecompressedSize);

    /// <summary>
    /// Converts to the FFI representation for marshalling to Rust core.
    /// </summary>
    internal Internals.FFI.CompressionConfig ToFfi()
        => new(MinCompressionSize, CompressionLevel, Backend, true, MaxDecompressedSize);
}
