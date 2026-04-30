using Alec.Core;
using System.Threading;
using System.Threading.Tasks;

namespace Booali.Network.Api
{
    public static class APIHandlerAsync
    {
        public static Task<Response<SettingsModel>> GetSettingsAsync(CancellationToken ct)
            => AsyncHelper.ToTask<Response<SettingsModel>>(cb => APIHandler.GetSettings(cb), ct);


    }
}
