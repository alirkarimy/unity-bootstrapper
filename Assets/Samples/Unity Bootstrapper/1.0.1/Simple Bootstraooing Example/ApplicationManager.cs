using Alec.App.AppBootstrap;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class ApplicationManager : MonoBehaviour
{

    private static bool _appRun = false;
    public static ApplicationManager Instance { get; private set; }

    [SerializeField] BootstrapViewController viewController;

    private void Awake()
    {
        if (!_appRun)
        {
            _appRun = true;
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Debug.Log($"{nameof(_appRun)} = {_appRun}");
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private async void Start()
    {
        var state = new AppState ();        

        var ops = new List<IStartupOperation>
        {
            new InitializeNetworkOperation(),
            new GetAppSettingsOperation(),
            new InitializeSocketOperation()
        };
        var bootstrap = new AppBootstrapper(state, ops, viewController);
        CancellationToken ct = new CancellationToken();

        await bootstrap.RunAsync(ct);

        if (!bootstrap.IsDone)
        {
            await bootstrap.UntilSuccess.WithCancellation(ct);
        }
    }
   




}
