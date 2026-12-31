// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

namespace Valkey.Glide.UnitTests;

public class MessageTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task LateCompletion_IsIgnored(bool lateSuccess)
    {
        // Dispose cancels a pending message, then the native answer for it arrives.
        Message message = new MessageContainer(null!).GetMessageForCall();
        TaskCanceledException canceled = new();
        message.SetException(canceled);
        if (lateSuccess)
        {
            message.SetResult(IntPtr.Zero);
        }
        else
        {
            message.SetException(new InvalidOperationException());
        }

        Assert.Same(canceled, await Assert.ThrowsAsync<TaskCanceledException>(async () => await message));
    }
}
