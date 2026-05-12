using System;
using System.IO;
using DinoFrontierRanch.Runtime;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace DinoFrontierRanch.Editor
{
    [InitializeOnLoad]
    public static class DinoRanchVerificationCapture
    {
        private const double TimeoutSeconds = 90d;
        private const string AwaitingCaptureKey = "DinoFrontierRanch.VerificationCapture.Pending";
        private const string ScreenshotPathKey = "DinoFrontierRanch.VerificationCapture.Path";

        private static bool awaitingCapture;
        private static string screenshotPath = string.Empty;
        private static double startedAt;

        static DinoRanchVerificationCapture()
        {
            RestorePendingCapture();
        }

        public static void CaptureBatchVerificationScreenshot()
        {
            if (awaitingCapture)
            {
                Debug.LogWarning("Dino Ranch verification capture is already running.");
                return;
            }

            screenshotPath = ResolveScreenshotPath();
            string directory = Path.GetDirectoryName(screenshotPath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            if (File.Exists(screenshotPath))
            {
                File.Delete(screenshotPath);
            }

            awaitingCapture = true;
            startedAt = EditorApplication.timeSinceStartup;
            PersistPendingCapture();
            AttachHooks();

            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EditorApplication.isPlaying = true;
            Debug.Log("Starting Dino Ranch verification capture. Output: " + screenshotPath);
        }

        private static void HandlePlayModeChanged(PlayModeStateChange state)
        {
            if (!awaitingCapture)
            {
                return;
            }

            if (state == PlayModeStateChange.EnteredPlayMode)
            {
                if (UnityEngine.Object.FindAnyObjectByType<DinoRanchPrototype>() == null)
                {
                    GameObject bootstrap = new GameObject("DinoRanchPrototype");
                    bootstrap.AddComponent<DinoRanchPrototype>();
                }

                Debug.Log("Entered play mode for Dino Ranch verification capture.");
            }
            else if (state == PlayModeStateChange.ExitingPlayMode && !HasScreenshotFile())
            {
                FailAndExit("Play mode exited before the verification screenshot was created.");
            }
        }

        private static void PollCaptureFile()
        {
            if (!awaitingCapture)
            {
                return;
            }

            if (HasScreenshotFile())
            {
                Debug.Log("Dino Ranch verification screenshot captured: " + screenshotPath);
                FinishAndExit(0);
                return;
            }

            if (EditorApplication.timeSinceStartup - startedAt > TimeoutSeconds)
            {
                FailAndExit("Timed out while waiting for Dino Ranch verification screenshot output.");
            }
        }

        private static bool HasScreenshotFile()
        {
            if (string.IsNullOrEmpty(screenshotPath) || !File.Exists(screenshotPath))
            {
                return false;
            }

            FileInfo info = new FileInfo(screenshotPath);
            return info.Exists && info.Length > 0;
        }

        private static void FinishAndExit(int code)
        {
            awaitingCapture = false;
            ClearPendingCapture();
            DetachHooks();

            if (EditorApplication.isPlaying)
            {
                EditorApplication.isPlaying = false;
            }

            if (Application.isBatchMode)
            {
                EditorApplication.Exit(code);
            }
        }

        private static void FailAndExit(string message)
        {
            Debug.LogError(message);
            FinishAndExit(1);
        }

        private static string ResolveScreenshotPath()
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int index = 0; index < args.Length; index += 1)
            {
                if (args[index] == "-dinoRanchScreenshotPath" && index + 1 < args.Length)
                {
                    return Path.GetFullPath(args[index + 1]);
                }
            }

            return Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Verification", "dino-ranch-ui.png"));
        }

        private static void RestorePendingCapture()
        {
            if (!SessionState.GetBool(AwaitingCaptureKey, false))
            {
                return;
            }

            awaitingCapture = true;
            screenshotPath = SessionState.GetString(ScreenshotPathKey, string.Empty);
            startedAt = EditorApplication.timeSinceStartup;
            AttachHooks();
        }

        private static void PersistPendingCapture()
        {
            SessionState.SetBool(AwaitingCaptureKey, awaitingCapture);
            SessionState.SetString(ScreenshotPathKey, screenshotPath ?? string.Empty);
        }

        private static void ClearPendingCapture()
        {
            SessionState.EraseBool(AwaitingCaptureKey);
            SessionState.EraseString(ScreenshotPathKey);
        }

        private static void AttachHooks()
        {
            EditorApplication.playModeStateChanged -= HandlePlayModeChanged;
            EditorApplication.playModeStateChanged += HandlePlayModeChanged;
            EditorApplication.update -= PollCaptureFile;
            EditorApplication.update += PollCaptureFile;
        }

        private static void DetachHooks()
        {
            EditorApplication.playModeStateChanged -= HandlePlayModeChanged;
            EditorApplication.update -= PollCaptureFile;
        }
    }
}
