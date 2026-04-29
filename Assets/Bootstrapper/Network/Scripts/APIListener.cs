using System;
using Alec.Api;
using Alec.Core;
namespace Booali.Network.Api
{
    public class APIListener
    {
      
        /// <summary>
        /// Occures when WebCore initializations input params receive correctly
        /// </summary>
        public static Action WebCoreInitialized;
        public static Action<string> WebCoreInitializeFailed;


        public static Action<SettingsModel> OnSettingsReceived;
        public static Action<ResponseStatus, string> OnSettingsFailed;

    }
}
