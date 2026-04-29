using System.Threading;
using System.Threading.Tasks;

public static class TaskExtention
{
    public static async Task WithCancellation(this Task task, CancellationToken ct)
    {
        var tcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        using var reg = ct.Register(() => tcs.TrySetCanceled(ct));
        await Task.WhenAny(task, tcs.Task);
        ct.ThrowIfCancellationRequested();
        await task;
    }
}