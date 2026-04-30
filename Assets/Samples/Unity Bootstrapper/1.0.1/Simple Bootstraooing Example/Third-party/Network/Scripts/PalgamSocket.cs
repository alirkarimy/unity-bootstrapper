using Best.SocketIO;
using Newtonsoft.Json;
using System;
using UnityEngine;

public class PalgamSocket 
{
    // Start is called before the first frame update
    private static PalgamSocket _instance;
    public bool InitializedEvents;
    public event Action OnDisconnect;
    public event Action OnConnect;
    public event Action OnError;
    public event Action OnReconnect;

    public static PalgamSocket Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = new PalgamSocket();
            }

            return _instance;
        }
    }
    public static Action<int> OnAccessBlockedError;
    public bool IsConnected => manager.Socket.IsOpen;
    public States SocketState => manager.State;

    public PalgamSocket()
    {

        var url = NetworkManager.instance.CurrentServerUrl;

        var uri = new Uri($"{url}v1/socket/");
        SocketOptions options = new SocketOptions();

        options.ReconnectionAttempts = 3;
        manager = new SocketManager(uri, options);
    }

    public string socketID => manager.Socket.Id;
    public SocketManager manager;
    public SocketManager socketManager => manager;


    public void InitSocket()
    {

        manager.Socket.Off();
        manager.Socket.On(SocketIOEventTypes.Connect, () =>
        {
            Debug.Log($"[Socket]->[<color=yellow>Connected : {manager.Socket.Id}</color>]");

            OnConnect?.Invoke();
        });
        manager.Socket.On(SocketIOEventTypes.Disconnect, () =>
        {
            Debug.Log($"[Socket]->[Disconnect]");
            OnDisconnect?.Invoke();
        });
        manager.Socket.On<PalgamSocketException>("errors", (r) =>
        {

            if (r != null)
            {
                if (r.code == 403)
                {
                    var palgamException = JsonConvert.SerializeObject(r);
                    Debug.Log($"[Socket]->[<color=yellow>Socket Access Blocked :{palgamException}</color>]");

                    OnAccessBlockedError?.Invoke(r.code);

                }
            }


        });
        manager.Socket.On<Error>(SocketIOEventTypes.Error, (error) =>
        {
            OnError?.Invoke();
            Debug.Log($"[Socket]->[Error Called!] {error}");

        });
        manager.Socket.On("reconnect", () =>
        {
            Debug.Log($"[Socket]->[reconnect]");

            OnReconnect?.Invoke();
        });
        manager.Socket.On("reconnecting", () => Debug.Log($"[Socket]->[reconnecting]"));
       
    }

    public void Connect()
    {

        manager.Open();
    }

    public void Disconnect()
    {
        manager.Close();
    }

    [Serializable]
    public class PalgamSocketException
    {

        public string @event;
        public object tag;
        public int code;
        public string status;
        public string message;
        public string error;
        public object data;
    }

    [Serializable]
    public class PalgamServerTime
    {

        public bool ack;
        public string error;
        public string data;
        public PalgamServerTime() { }
        public PalgamServerTime(bool ack, string error, string data)
        {
            this.ack = ack;
            this.error = error;
            this.data = data;
        }

        public long ToUnixTimeMilliseconds()
        {

            return DateTimeOffset.Parse(data).ToUnixTimeMilliseconds();

        }

    }
}
