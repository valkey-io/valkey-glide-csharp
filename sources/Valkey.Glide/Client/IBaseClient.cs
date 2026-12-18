// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using Valkey.Glide.Commands;

namespace Valkey.Glide;

// TODO #743: Inherit IBaseCommands instead of the per-group command interfaces.

/// <summary>
/// Interface for Valkey GLIDE client.
/// </summary>
public partial interface IBaseClient :
    IDisposable,
    IAsyncDisposable,
    IBitmapBaseCommands,
    IGenericBaseCommands,
    IGeospatialBaseCommands,
    IHashBaseCommands,
    IHyperLogLogBaseCommands,
    IListBaseCommands,
    IPubSubBaseCommands,
    IScriptingAndFunctionBaseCommands,
    ISetBaseCommands,
    ISortedSetBaseCommands,
    IStreamBaseCommands,
    IStringBaseCommands,
    ITransactionBaseCommands;
