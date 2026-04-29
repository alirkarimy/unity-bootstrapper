using Booali.Network.Api;
using System.Threading;
using System.Threading.Tasks;

public class GetAppSettingsOperation : IStartupOperation
{
    public string Name => "GetAppSettings";
    public bool Critical => true;
    public int MaxRetries => 2;

    public float Weight => throw new System.NotImplementedException();

    public async Task<OpResult> RunAsync(CancellationToken ct)
    {
        var resp = await APIHandlerAsync.GetSettingsAsync(ct);

        if (resp.IsSuccess())
        {
            return OpResult.Ok();
        }

        if (resp.IsRetryable())
            return OpResult.Fail(resp.Describe()); // runner will retry

        // non-retryable error
        return OpResult.Fail("Non-retryable: " + resp.Describe());
    }
}
