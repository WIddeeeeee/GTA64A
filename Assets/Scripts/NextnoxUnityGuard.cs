using System;
using System.IO;
using UnityEngine;

/// <summary>
/// Stores consent locally and captures Unity exceptions once per session.
/// It never sends reports automatically; export/open is explicit and optional.
/// </summary>
public sealed class NextnoxUnityGuard : MonoBehaviour
{
    [SerializeField] private string appName = "GTA64A";
    [SerializeField] private string reportAddress = "Mason@nextnox.work.gd";

    private const string OneTimeKey = "nextnox_feedback_prompt_complete";

    public static NextnoxUnityGuard Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        Application.logMessageReceived -= CaptureUnityLog;
        Application.logMessageReceived += CaptureUnityLog;
    }

    private void OnDestroy()
    {
        Application.logMessageReceived -= CaptureUnityLog;
    }

    private void CaptureUnityLog(string condition, string stackTrace, LogType type)
    {
        if (type != LogType.Exception && type != LogType.Error)
            return;

        if (PlayerPrefs.GetInt(OneTimeKey, 0) == 1)
            return;

        PlayerPrefs.SetInt(OneTimeKey, 1);
        PlayerPrefs.Save();

        try
        {
            string dir = Path.Combine(Application.persistentDataPath, "NEXTNOX");
            Directory.CreateDirectory(dir);
            string reportPath = Path.Combine(dir, "crash-report.txt");

            File.WriteAllText(reportPath,
                "Copyright (c) 2026 NEXTNOX | BY SKIPGAMES\n" +
                "App: " + appName + "\n" +
                "Time: " + DateTime.UtcNow.ToString("u") + "\n" +
                "Platform: " + Application.platform + "\n" +
                "Unity: " + Application.unityVersion + "\n\n" +
                condition + "\n" + stackTrace);

            if (!Application.isBatchMode)
            {
                Application.OpenURL("mailto:" + reportAddress +
                    "?subject=" + Uri.EscapeDataString("[NEXTNOX] " + appName + " crash report") +
                    "&body=" + Uri.EscapeDataString("The crash report was saved locally at:\n" + reportPath +
                    "\n\nPlease attach this file only if you choose to send it."));
            }
        }
        catch (Exception exception)
        {
            Debug.LogWarning("NEXTNOX could not create the local crash report: " + exception.Message);
        }
    }

    [ContextMenu("Reset one-time feedback prompt")]
    public void ResetFeedbackPrompt()
    {
        PlayerPrefs.DeleteKey(OneTimeKey);
        PlayerPrefs.Save();
    }
}
