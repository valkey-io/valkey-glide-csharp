// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using Valkey.Glide.Commands;

namespace Valkey.Glide;

// ATTENTION: Methods should only be added to this interface if they are implemented
// by StackExchange.Redis databases but NOT by Valkey GLIDE clients. Methods implemented
// by both should be added to the corresponding <c>Commands</c> interface instead.
// See docs/api.md for details.

/// <summary>
/// Describes functionality that is common to both standalone and cluster servers.<br />
/// See also <see cref="GlideClient" /> and <see cref="GlideClusterClient" />.
/// </summary>
public partial interface IDatabaseAsync :
    IRedisAsync,
    IBitmapBaseCommands,
    IConnectionManagementBaseCommands,
    IGeospatialBaseCommands,
    // TODO #745: Remove, since StackExchange.Redis databases do not implement these methods.
    IGenericCommands,
    IGenericBaseCommands,
    IHashBaseCommands,
    IHyperLogLogBaseCommands,
    IListBaseCommands,
    IScriptingAndFunctionBaseCommands,
    ISetBaseCommands,
    ISortedSetBaseCommands,
    IStreamBaseCommands,
    IStringBaseCommands
{
    /// <summary>
    /// Execute an arbitrary command against the server; this is primarily intended for executing modules,
    /// but may also be used to provide access to new features that lack a direct API.
    /// </summary>
    /// <param name="command">The command to run.</param>
    /// <param name="args">The arguments to pass for the command.</param>
    /// <returns>A dynamic representation of the command's result.</returns>
    /// <exception cref="InvalidCastException">Thrown if an argument is not a supported type.</exception>
    Task<ValkeyResult> ExecuteAsync(string command, params object[] args);

    /// <summary>
    /// Execute an arbitrary command against the server; this is primarily intended for executing modules,
    /// but may also be used to provide access to new features that lack a direct API.
    /// </summary>
    /// <param name="command">The command to run.</param>
    /// <param name="args">The arguments to pass for the command.</param>
    /// <param name="flags">Command flags (currently not supported by GLIDE).</param>
    /// <returns>A dynamic representation of the command's result.</returns>
    /// <exception cref="NotImplementedException">Thrown if <paramref name="flags"/> is not <see cref="CommandFlags.None"/>.</exception>
    /// <exception cref="InvalidCastException">Thrown if an argument is not a supported type.</exception>
    Task<ValkeyResult> ExecuteAsync(string command, ICollection<object>? args, CommandFlags flags = CommandFlags.None);
}
