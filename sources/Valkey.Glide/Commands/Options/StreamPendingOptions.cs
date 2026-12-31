// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using static Valkey.Glide.Internals.TimeUtils;

namespace Valkey.Glide.Commands.Options;

/// <summary>
/// Optional arguments for the <c>XPENDING</c> command.
/// </summary>
/// <seealso href="https://valkey.io/commands/xpending/"/>
public sealed class StreamPendingOptions
{
    #region Public Properties

    /// <summary>
    /// The maximum number of messages to return.
    /// </summary>
    public required int Count { get; init; }

    /// <summary>
    /// The start of the ID range to query.
    /// </summary>
    public StreamIdBound Start { get; init; } = StreamIdBound.Min;

    /// <summary>
    /// The end of the ID range to query.
    /// </summary>
    public StreamIdBound End { get; init; } = StreamIdBound.Max;

    /// <summary>
    /// If specified, restricts the results to pending entries owned by a single consumer.
    /// </summary>
    public ValkeyValue ConsumerName { get; init; } = ValkeyValue.Null;

    /// <summary>
    /// If specified, restricts the results to entries idle for at least this long (IDLE).
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if the value is negative.</exception>
    public TimeSpan? MinIdleTime
    {
        get => MinIdleTimeMs is { } ms ? TimeSpan.FromMilliseconds(ms) : null;
        init => MinIdleTimeMs = value.HasValue ? ToULongMs(value.Value, nameof(MinIdleTime)) : null;
    }

    #endregion
    #region Internal Properties

    /// <summary>
    /// The minimum idle time in milliseconds.
    /// </summary>
    internal ulong? MinIdleTimeMs { get; private init; }

    #endregion
    #region Internal Methods

    /// <summary>
    /// Builds the command arguments for these options.
    /// </summary>
    internal GlideString[] ToArgs()
    {
        List<GlideString> args = [];

        if (MinIdleTimeMs.HasValue)
        {
            args.Add(ValkeyLiterals.IDLE);
            args.Add(MinIdleTimeMs.Value.ToGlideString());
        }

        args.Add(Start.Value);
        args.Add(End.Value);
        args.Add(Count.ToGlideString());

        if (!ConsumerName.IsNull)
        {
            args.Add(ConsumerName);
        }

        return [.. args];
    }

    #endregion
}
