using Alec.Api;
using Alec.Core;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Booali.Network.Api
{
    public class GetSettings : IGetRequest<Response<SettingsModel>>
    {
        public string Route => "/public/settings";

        public string ApiVersion => "1";

        public Dictionary<string, string> Params { get; set; } = default;
        public Action<Response<SettingsModel>> onResponse { get; set; }

        public GetSettings(Action<Response<SettingsModel>> onResponse)
        {
            this.onResponse = onResponse;
        }

        public void OnResponse(Response<SettingsModel> result)
        {
            if (result.Status == ResponseStatus.SUCCEED)
            {
                APIListener.OnSettingsReceived?.Invoke(result.Body);
            }
            else
            {
                APIListener.OnSettingsFailed?.Invoke(result.Status, result.Message);
            }
            onResponse?.Invoke(result);

        }
    }

    [Serializable]
    public class SettingsModel
    {
        public Games[] games;
        public SettingsModel() { }
        public SettingsModel(Dictionary<string, object> setttings) 
        {
            this.games = JsonConvert.DeserializeObject<SettingsModel>(JsonConvert.SerializeObject(setttings, Formatting.Indented)).games;
        }
        public SettingsModel(string json)
        {
            this.games = JsonUtility.FromJson<SettingsModel>(json).games;
        }
    }

    [Serializable]
    public class Games
    {
        public string id;
        public string key;
        public bool isActive;
        public GameEnvirounment[] gameEnvs;
        public GameType[] gameTypes;
    }

    [Serializable]
    public class GameEnvirounment
    {
        public string id;
        public string gameId;
        public string key;
        public bool isActive;
    }

    [Serializable]
    public class GameType
    {
        public string id;
        public string gameId;
        public string key;
        public bool isActive;
        public GameTypeTable[] gameTypeTables;
    }

    [Serializable]
    public class GameTypeTable
    {
        public string id;
        public string gameId;
        public string gameTypeId;
        public string gameEnvId;
        public string key;
        public int fee;
        public bool isActive;
        public GameEnvirounment gameEnv;
    }
}

