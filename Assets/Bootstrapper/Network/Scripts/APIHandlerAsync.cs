using Alec.Core;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Booali.Network.Api
{
    public static class APIHandlerAsync
    {
        public static Task<Response<SettingsModel>> GetSettingsAsync(CancellationToken ct)
            => AsyncHelper.ToTask<Response<SettingsModel>>(cb => APIHandler.GetSettings(cb), ct);


    }
}
