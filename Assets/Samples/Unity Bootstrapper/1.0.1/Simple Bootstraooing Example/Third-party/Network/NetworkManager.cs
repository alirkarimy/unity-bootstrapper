using Booali.Network.Config;
using System;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

public class NetworkManager : MonoBehaviour
{

    public static NetworkManager instance;
    [SerializeField] NetworkConfigSO configSO;

    public string CurrentServerUrl => configSO.BASE_URL;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;

            PalgamSocket.Instance.OnConnect += Instance_OnConnect;
            PalgamSocket.Instance.OnDisconnect += Instance_OnDisconnect;
            //PalgamAPI.CheckAuthAPI.OnSuccess += CheckAuthAPI_OnSuccess;
            //PalgamAPI.CheckAuthAPI.OnError += CheckAuthAPI_OnError;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public async Task<bool> InitializeAsync(CancellationToken ct)
    {
        try
        {
            Debug.Log($"[Network Manager]->[<color=yellow> network manager InitializeAsync</color>]");
            
            PalgamSocket.Instance.InitSocket();

            var tcs = new TaskCompletionSource<bool>();

            void OnConnected()
            {
                tcs.TrySetResult(true);
                Debug.Log($"[Network Manager]->[<color=yellow> Socket Connected</color>]");
            }

            void OnError()
            {
                tcs.TrySetException(new Exception());
                Debug.Log($"[Network Manager]->[<color=yellow> Socket Error</color>]");
            }

            PalgamSocket.Instance.OnConnect += OnConnected;
            PalgamSocket.Instance.OnError += OnError;

            using (ct.Register(() => tcs.TrySetCanceled()))
            {
                PalgamSocket.Instance.Connect();
                Debug.Log($"[Network Manager]->[<color=yellow> Connecting to Socket </color>]");

                await tcs.Task; // waits until connected or cancelled
            }
            PalgamSocket.Instance.OnError -= OnError;

            return true;
        }
        catch (TaskCanceledException)
        {
            return false;

        }
        catch (Exception ex)
        {
            return false;

        }
    }

    private void Instance_OnConnect()
    {

    }

    private async void Instance_OnDisconnect()
    {
        // Debug.Log("Socket Disconnected! [I Disabled reconnecting loop, we hope it will reconnect automatically.]");
        // var userid = PlayerPrefs.GetString(RdUserPrefKeys.USER_ID, "");
        /*  while (!PalgamSocket.Instance.IsConnected && !string.IsNullOrEmpty(userid))
          {
              await UniTask.Delay(1000);
              Debug.Log("Reconnecting!");
              PalgamSocket.Instance.Connect();
          }*/
    }

    private void OnDestroy()
    {
        PalgamSocket.Instance.OnConnect -= Instance_OnConnect;
        PalgamSocket.Instance.OnDisconnect -= Instance_OnDisconnect;
        //PalgamAPI.getProfileAPI.OnSuccess -= CheckAuthAPI_OnSuccess;
        //PalgamAPI.getProfileAPI.OnError -= CheckAuthAPI_OnError;
    }
}
