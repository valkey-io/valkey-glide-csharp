// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using static Valkey.Glide.Internals.TimeUtils;

namespace Valkey.Glide.Commands.Options;

/// <summary>
/// Options for the <see href="https://valkey.io/commands/failover/">FAILOVER</see> command.
/// </summary>
/// <seealso href="https://valkey.io/commands/failover/"/>
public sealed class FailoverOptions
{
    #region Private Fields

    private string? _host;
    private int _port;
    private bool _force;
    private bool _abort;
    private ulong? _timeoutMs;

    #endregion
    #region Constructors

    private FailoverOptions() { }

    #endregion
    #region Public Methods

    /// <summary>
    /// Creates options for an abort failover command.
    /// </summary>
    public static FailoverOptions Abort()
        => new() { _abort = true };

    /// <summary>
    /// Creates options for a failover with timeout.
    /// </summary>
    /// <param name="timeout">The maximum time to wait before aborting the failover.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="timeout"/> is less than 1 millisecond.</exception>
    public static FailoverOptions Timeout(TimeSpan timeout)
        => new() { _timeoutMs = ToPositiveULongMs(timeout, nameof(timeout)) };

    /// <summary>
    /// Creates options for a failover with a specified replica.
    /// </summary>
    /// <param name="host">The host of the target replica.</param>
    /// <param name="port">The port of the target replica.</param>
    public static FailoverOptions To(string host, int port)
        => new() { _host = host, _port = port };

    /// <summary>
    /// Creates options for a failover with a specified replica and timeout.
    /// </summary>
    /// <param name="host">The host of the target replica.</param>
    /// <param name="port">The port of the target replica.</param>
    /// <param name="timeout">The maximum time to wait before aborting.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="timeout"/> is less than 1 millisecond.</exception>
    public static FailoverOptions To(string host, int port, TimeSpan timeout)
        => new() { _host = host, _port = port, _timeoutMs = ToPositiveULongMs(timeout, nameof(timeout)) };

    /// <summary>
    /// Creates options for a forced failover with a specified replica and timeout.
    /// </summary>
    /// <param name="host">The host of the target replica.</param>
    /// <param name="port">The port of the target replica.</param>
    /// <param name="timeout">The maximum time before forcing the failover.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="timeout"/> is less than 1 millisecond.</exception>
    public static FailoverOptions Forced(string host, int port, TimeSpan timeout)
        => new() { _host = host, _port = port, _force = true, _timeoutMs = ToPositiveULongMs(timeout, nameof(timeout)) };

    #endregion
    #region Internal Methods

    /// <summary>
    /// Converts the options to command arguments.
    /// </summary>
    internal GlideString[] ToArgs()
    {
        List<GlideString> args = [];

        if (_abort)
        {
            args.Add(ValkeyLiterals.ABORT);
        }
        else
        {
            if (_host is not null)
            {
                args.Add(ValkeyLiterals.TO);
                args.Add(_host);
                args.Add(_port.ToGlideString());

                if (_force)
                {
                    args.Add(ValkeyLiterals.FORCE);
                }
            }

            if (_timeoutMs is not null)
            {
                args.Add(ValkeyLiterals.TIMEOUT);
                args.Add(_timeoutMs.Value.ToGlideString());
            }
        }

        return [.. args];
    }

    #endregion
}
