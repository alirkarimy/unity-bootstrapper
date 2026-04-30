using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BootstrapView : MonoBehaviour
{
    [SerializeField] private Slider loadingProgressBar;
    [SerializeField] private TextMeshProUGUI loadingText;
    [SerializeField] private TextMeshProUGUI versionText;



    [Header("UI (optional)")]
    [SerializeField] private CanvasGroup loadingGroup;
    [SerializeField] private CanvasGroup errorGroup;
    [SerializeField] private TMPro.TMP_Text statusText;
    [SerializeField] private TMPro.TMP_Text errorText;
    [SerializeField] private TMPro.TMP_Text progressText;
    [SerializeField] internal Button retryButton;

    float targetProgress = 0;

    public void SetLoadingProgress(float progress)
    {
        if (progress == 0) return;

        if (loadingProgressBar != null)
        {
            loadingProgressBar.value = progress;
        }
        if (loadingText != null)
        {
            progressText.text = $"Loading {Mathf.RoundToInt(progress * 100)} ...%";
        }
    }

    public float GetLoadingProgress()
    {
        return loadingProgressBar != null ? loadingProgressBar.value : 0f;
    }

    public void SetVersionText(string version)
    {
        if (string.IsNullOrEmpty(version)) return;

        versionText.text = $"Version {version}";

    }


    // ----- UI Helpers -----
    public void ShowLoadingUI(bool show) => SetGroup(loadingGroup, show);
    public void ShowErrorUI(bool show) => SetGroup(errorGroup, show);

    public static void SetGroup(CanvasGroup g, bool show)
    {
        if (!g) return;
        g.alpha = show ? 1f : 0f;
        g.interactable = show;
        g.blocksRaycasts = show;
    }

    public void SetStatus(string s)
    {
        if (statusText) statusText.text = s;
    }

    public void SetError(string s)
    {
        if (errorText) errorText.text = s;
    }

    public void SetProgress(float completed, float total)
    {
        targetProgress = Mathf.Clamp(completed, 0f, total)/total;
        if (progressText) progressText.text = $"{Mathf.Clamp(completed, 0, total)}/{total}";
    }

    public static string BuildFailureMessage(StartupRunResult result)
    {
        if (result.Failures.Count == 0) return "Unknown error.";
        var lines = new List<string>();
        lines.Add("Some startup steps failed:");
        foreach (var f in result.Failures)
            lines.Add($"- {f.Name} {(f.Critical ? "(critical)" : "")}\n  {f.Error}");
        return string.Join("\n", lines);
    }

    private void Update()
    {
        if(loadingProgressBar) 
            SetLoadingProgress(Mathf.Lerp(loadingProgressBar.value, targetProgress, Time.deltaTime));
    }
}
