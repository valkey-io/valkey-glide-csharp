// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using System.Runtime.InteropServices;

namespace Valkey.Glide.Internals;

/// <summary>
/// Safe handle for the Rust client.
/// </summary>
/// <seealso href="https://learn.microsoft.com/en-us/dotnet/api/system.runtime.interopservices.safehandle?view=net-11.0"/>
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
