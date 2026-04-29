using System.Threading;
using System.Threading.Tasks;
using Alec.Api;
using Booali.Network;
using Booali.Network.Api;

public class InitializeNetworkOperation : IStartupOperation
{
    public string Name => "InitializeNetwork";
    public bool Critical => true;
    public int MaxRetries => 2;

    public float Weight => throw new System.NotImplementedException();

    public async Task<OpResult> RunAsync(CancellationToken ct)
    {
        var status = await NetworkInitializer.InitializeAsync(ct);

        if (status != NetworkInitializeStatus.Initialized)
            return OpResult.Fail("WebCore configuration failed.");

        // Verify backend reachable (this is the real "network init")
        var settingsResp = await APIHandlerAsync.GetSettingsAsync(ct); // your Task bridge wrapper

        if (settingsResp == null)
            return OpResult.Fail("GetSettings returned null.");

        if (settingsResp.Status == ResponseStatus.SUCCEED)
        {
            return OpResult.Ok();
        }

        // Decide retryable vs not
        if (settingsResp.Status == ResponseStatus.INTERNET_ERROR ||
            settingsResp.Status == ResponseStatus.HTTP_ERROR ||
            settingsResp.Status == ResponseStatus.SERVER_ERROR ||
            settingsResp.Status == ResponseStatus.DataProcessingError)
        {
            return OpResult.Fail($"Retryable: {settingsResp.Status} | {settingsResp.Message}");
        }

        return OpResult.Fail($"Non-retryable: {settingsResp.Status} | {settingsResp.Message}");
    }
}
