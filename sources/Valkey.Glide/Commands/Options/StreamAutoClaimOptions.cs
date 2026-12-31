// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using static Valkey.Glide.Internals.TimeUtils;

namespace Valkey.Glide.Commands.Options;

/// <summary>
/// Arguments for the <c>XAUTOCLAIM</c> command.
/// </summary>
/// <seealso href="https://valkey.io/commands/xautoclaim/"/>
public sealed class StreamAutoClaimOptions
{
    #region Constructors

    private StreamAutoClaimOptions(TimeSpan minIdleTime, ValkeyValue startAtId)
    {
        MinIdleTimeMs = ToULongMs(minIdleTime, nameof(minIdleTime));
        StartAtId = startAtId;
    }

    #endregion
    #region Public Properties

    /// <summary>
    /// The minimum idle time an entry must have to be claimed.
    /// </summary>
    public TimeSpan MinIdleTime => TimeSpan.FromMilliseconds(MinIdleTimeMs);

    /// <summary>
    /// The stream ID at which to start scanning pending entries.
    /// </summary>
    public ValkeyValue StartAtId { get; }

    /// <summary>
    /// The maximum number of entries to scan (<c>COUNT</c>),
    /// or <see langword="null"/> to use the server default.
    /// </summary>
    public int? Count { get; private set; }

    #endregion
    #region Internal Properties

    /// <summary>
    /// The minimum idle time in milliseconds.
    /// </summary>
    internal ulong MinIdleTimeMs { get; }

    #endregion
    #region Public Methods

    /// <summary>
    /// Creates options that scan pending entries from the beginning of the pending entries list.
    /// </summary>
    /// <param name="minIdleTime">The minimum idle time an entry must have to be claimed.</param>
    /// <returns>Options that scan pending entries from the beginning of the pending entries list.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="minIdleTime"/> is negative.</exception>
    public static StreamAutoClaimOptions FromStart(TimeSpan minIdleTime)
        => new(minIdleTime, StreamPosition.Beginning);

    /// <summary>
    /// Creates options that scan pending entries starting from the given stream ID.
    /// </summary>
    /// <param name="minIdleTime">The minimum idle time an entry must have to be claimed.</param>
    /// <param name="startAtId">The stream ID at which to start scanning pending entries.</param>
    /// <returns>Options that scan pending entries starting from the given stream ID.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="minIdleTime"/> is negative.</exception>
    public static StreamAutoClaimOptions FromId(TimeSpan minIdleTime, ValkeyValue startAtId)
        => new(minIdleTime, startAtId);

    /// <summary>
    /// Sets the maximum number of entries to scan (<c>COUNT</c>).
    /// </summary>
    /// <param name="count">The maximum number of entries to scan (COUNT).</param>
    /// <returns>The same <see cref="StreamAutoClaimOptions"/> instance, for chaining.</returns>
    public StreamAutoClaimOptions WithCount(int count)
    {
        Count = count;
        return this;
    }

    #endregion
    #region Internal Methods

    /// <summary>
    /// Builds the command arguments for these options.
    /// </summary>
    internal GlideString[] ToArgs()
    {
        List<GlideString> args = [MinIdleTimeMs.ToGlideString(), StartAtId];

        if (Count.HasValue)
        {
            args.Add(ValkeyLiterals.COUNT);
            args.Add(Count.Value.ToGlideString());
        }

        return [.. args];
    }

    #endregion
}
