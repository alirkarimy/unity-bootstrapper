using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public interface IBootstrapView
{
    void ShowLoadingUI(bool show);
    void ShowErrorUI(bool show) ;
    void SetStatus(string s) ;
    void SetError(string s);
    void SetProgress(int completed, int total);

    string BuildFailureMessage(StartupRunResult result);
    void LoadMainMenu();
    void SetRetryButtonOnClick(UnityAction retryFailed);
}
