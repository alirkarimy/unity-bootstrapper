
using System.Threading;
using System.Threading.Tasks;
using Alec.Core;

public static class AsyncHelper
{
    public static Task<TResp> ToTask<TResp>(System.Action<System.Action<TResp>> register, CancellationToken ct)
        where TResp : IResponse
    {
        var tcs = new TaskCompletionSource<TResp>(TaskCreationOptions.RunContinuationsAsynchronously);

        register(resp => tcs.TrySetResult(resp));

        if (ct.CanBeCanceled)
            ct.Register(() => tcs.TrySetCanceled(ct));

        return tcs.Task;
    }
}
