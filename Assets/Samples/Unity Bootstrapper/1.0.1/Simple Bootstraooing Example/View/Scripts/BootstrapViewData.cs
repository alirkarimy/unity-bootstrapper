using Booali.Network.Config;
using System;
using UnityEngine;

[CreateAssetMenu(fileName = "SplashDataSO", menuName = "Palgam/Pages/SplashData", order = 0)]
public class BootstrapViewData: ScriptableObject
{
    [SerializeField]
    private NetworkConfigSO networkConfigSO;
    public string AppVersion => networkConfigSO != null ? networkConfigSO.APP_VERSION : "1.0.0";

    public BootstrapViewData Load()
    {
        throw new NotImplementedException();
    }


}
