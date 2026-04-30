using System.Threading;
using System.Threading.Tasks;
using Alec.Api;
using Booali.Network;
using Booali.Network.Api;

public class InitializeSocketOperation : IStartupOperation
{
    public string Name => "InitializeSocket";
    public bool Critical => true;
    public int MaxRetries => 2;

    public float Weight => throw new System.NotImplementedException();

    public async Task<OpResult> RunAsync(CancellationToken ct)
    {
        
        // Verify backend reachable (this is the real "network init")
        var settingsResp = await NetworkManager.instance.InitializeAsync(ct); // your Task bridge wrapper

      
        if (settingsResp)
        {
            return OpResult.Ok();
        }else
        {
            return OpResult.Fail($"Retryable");
        }
        
    }
}
