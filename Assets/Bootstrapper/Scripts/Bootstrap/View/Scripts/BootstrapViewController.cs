using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public partial class BootstrapViewController :MonoBehaviour
{
    [SerializeField] private BootstrapViewData model;
    [SerializeField] private BootstrapView view;


    protected  void Start()
    {
        if (model != null)
        {
            view.SetVersionText(model.AppVersion);
        }
    }

    // ----- UI Helpers -----
    public void ShowLoadingUI(bool show) => view?.ShowLoadingUI(show);
    public void ShowErrorUI(bool show) => view?.ShowErrorUI(show);
    public void SetStatus(string s) => view?.SetStatus(s);
    public void SetError(string s) => view?.SetError(s);
    public void SetProgress(int completed, int total) => view?.SetProgress(completed, total);
    public void LoadMainMenu()
    {
        StartCoroutine(LoadMainMenuRoutine());
    }
    private IEnumerator LoadMainMenuRoutine()
    {

        while (view.GetLoadingProgress() < 0.9f)
        {
            yield return null;
        }

        // Optional: small delay for UX polish
        yield return new WaitForSeconds(0.2f);
        
        SceneManager.LoadSceneAsync("MainMenu");

    }

    internal void SetRetryButtonOnClick(UnityAction retryFailed)
    {
        if (!view) return;
        if (!view.retryButton) return;

        view.retryButton.onClick.AddListener(retryFailed);
    }
}
