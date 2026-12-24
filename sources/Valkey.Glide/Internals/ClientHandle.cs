// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using System.Runtime.InteropServices;

namespace Valkey.Glide.Internals;

/// <summary>
/// Owns the native client created by <c>create_client</c>.
/// Native calls that take this handle hold a reference on it for the duration of the call, so a
/// call on a closed handle throws <see cref="ObjectDisposedException"/> instead of passing a freed
/// pointer to native code, and <see cref="SafeHandle.Dispose()"/> during a call defers
/// <c>close_client</c> until that call returns.
/// </summary>
internal sealed class ClientHandle : SafeHandle
{
    public ClientHandle() : base(IntPtr.Zero, ownsHandle: true) { }

    public ClientHandle(IntPtr client) : this()
    {
        SetHandle(client);
    }

    /// <inheritdoc/>
    public override bool IsInvalid => handle == IntPtr.Zero;

    /// <inheritdoc/>
    protected override bool ReleaseHandle()
    {
        FFI.CloseClientFfi(handle);
        return true;
    }
}
