using Alec.Core;
using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json;
using Alec.Api;
using System;

namespace Booali.Network.Api
{
    public class APIHandler
    {

        private static bool _isInitialized = false;
        public static bool IsInitialized { get { return _isInitialized; } }

        public static bool Initialize(string baseUrl, string deviceUUID, string appVersion, MonoBehaviour mono)
        {
            if (IsInitialized)
            {
                APIListener.WebCoreInitialized?.Invoke();
                return true;
            }

            if (mono == null || string.IsNullOrWhiteSpace(baseUrl) ||
                string.IsNullOrWhiteSpace(deviceUUID) || string.IsNullOrWhiteSpace(appVersion))
            {
                APIListener.WebCoreInitializeFailed?.Invoke("Not valid arguments to initialize WebCore");
                return false;
            }

            AppConfig.OS_NAME = "android";
            AppConfig.OS_VERSION = "-1";
            AppConfig.APP_VERSION = appVersion;

            var headers = new Dictionary<string, string>
            {
                { "Accept", "application/json" },
                { "Content-Type", "application/json" },
                { "device-uuid", deviceUUID },
                { "language", Application.systemLanguage.ToString() },
                { "appVersion", appVersion },
                { "firebase-token", deviceUUID } // TODO: replace with real token when you have it
            };

            bool ok = WebCore.Initialize(mono, baseUrl, headers);
            if (!ok)
            {
                APIListener.WebCoreInitializeFailed?.Invoke("WebCore.Initialize failed (invalid baseUrl/headers/mono)");
                return false;
            }

            _isInitialized = true;
            APIListener.WebCoreInitialized?.Invoke();

            return true;
        }
        public static void GetSettings(Action<Response<SettingsModel>> onResponse)
        {
            GetSettings api = new GetSettings(onResponse);
            WebCore.Get<Response<SettingsModel>>(api);
        }

    }
}