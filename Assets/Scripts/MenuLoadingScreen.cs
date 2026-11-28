using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Automatic animated loading screen for Menu scene transitions.
/// Add to the Menu object and assign the TMP text and optional slider.</summary>
public sealed class MenuLoadingScreen : MonoBehaviour
{
    [Header("Scene and UI")]
    [SerializeField] private string targetScene = "MainScene";
    [SerializeField] private CanvasGroup loadingPanel;
    [SerializeField] private Slider progressSlider;
    [SerializeField] private TextMeshProUGUI progressText;
    [SerializeField] private TextMeshProUGUI loadingTitle;
    [SerializeField] private float minimumDisplayTime = 1.25f;

    private static readonly string[] Tips =
    {
        "Follow the road. The city does not wait.",
        "Save IP details before opening peer-to-peer play.",
        "Explore quietly — every shortcut has a story.",
        "BY SKIPGAMES — GTA64A"
    };

    private AsyncOperation operation;
    private bool loading;

    private void Start()
    {
        if (loadingPanel != null)
        {
            loadingPanel.alpha = 0f;
            loadingPanel.gameObject.SetActive(false);
        }
    }

    public void OnStartClick()
    {
        if (!loading)
            StartCoroutine(BeginLoading());
    }

    private System.Collections.IEnumerator BeginLoading()
    {
        loading = true;

        if (loadingPanel != null)
        {
            loadingPanel.gameObject.SetActive(true);
            loadingPanel.blocksRaycasts = true;
        }

        if (loadingTitle != null)
            loadingTitle.text = "GTA64A";

        if (progressText != null)
        {
            progressText.text = "Loading city  •  0%";
            progressText.color = Color.white;
        }

        float started = Time.unscaledTime;
        operation = SceneManager.LoadSceneAsync(targetScene);
        if (operation == null)
        {
            Debug.LogError("Could not load scene '" + targetScene + "'. Check the Build Settings scene list.");
            loading = false;
            yield break;
        }

        operation.allowSceneActivation = false;

        if (loadingPanel != null)
        {
            for (float t = 0f; t < 0.25f; t += Time.unscaledDeltaTime)
            {
                loadingPanel.alpha = Mathf.Clamp01(t / 0.25f);
                yield return null;
            }
            loadingPanel.alpha = 1f;
        }

        while (operation.progress < 0.9f)
        {
            UpdateLoadingUI(operation.progress);
            yield return null;
        }

        while (Time.unscaledTime - started < minimumDisplayTime)
        {
            UpdateLoadingUI(0.9f + (Time.unscaledTime - started - 0.25f) * 0.03f);
            yield return null;
        }

        UpdateLoadingUI(1f);

        if (loadingPanel != null)
        {
            for (float t = 0f; t < 0.20f; t += Time.unscaledDeltaTime)
            {
                loadingPanel.alpha = 1f - Mathf.Clamp01(t / 0.20f);
                yield return null;
            }
        }

        operation.allowSceneActivation = true;
    }

    private void UpdateLoadingUI(float normalized)
    {
        float value = Mathf.Clamp01(normalized);
        int percent = Mathf.RoundToInt(value * 100f);

        if (progressSlider != null)
            progressSlider.value = value;

        if (progressText != null)
        {
            string tip = Tips[percent % Tips.Length];
            progressText.text = $"Loading city  •  {percent}%\n{tip}";
        }
    }
}
