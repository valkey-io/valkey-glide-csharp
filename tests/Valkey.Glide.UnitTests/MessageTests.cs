// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

namespace Valkey.Glide.UnitTests;

public class MessageTests
{
    [Fact]
    public async Task LateCompletion_IsIgnored()
    {
        // Dispose cancels a pending message, then the native answer for it arrives.
        Message message = new MessageContainer(null!).GetMessageForCall();
        TaskCanceledException canceled = new();
        message.SetException(canceled);
        message.SetResult(IntPtr.Zero);

        Assert.Same(canceled, await Assert.ThrowsAsync<TaskCanceledException>(async () => await message));
    }
}
