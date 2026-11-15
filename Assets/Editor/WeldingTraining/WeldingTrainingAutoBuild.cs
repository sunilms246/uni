using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace WeldingTraining.EditorTools
{
    /// <summary>
    /// Mirrors the auto-build progress into a plain text file under Temp/ so the
    /// result can be inspected from outside the editor without the Console window.
    /// </summary>
    public static class WeldingTrainingBuildLog
    {
        public static string Path =>
            System.IO.Path.Combine(Application.dataPath, "..", "Temp", "welding_build_log.txt");

        public static void Record(string message)
        {
            try
            {
                string line = System.DateTime.Now.ToString("HH:mm:ss.fff") + "  " + message;
                Debug.Log("[WeldingTraining] " + message);
                System.IO.File.AppendAllText(Path, line + System.Environment.NewLine);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[WeldingTraining] Could not write build log: " + ex.Message);
            }
        }

        public static void Clear()
        {
            try { if (System.IO.File.Exists(Path)) System.IO.File.Delete(Path); }
            catch { /* ignore */ }
        }
    }

    /// <summary>
    /// <summary>
    /// Runs the worker + gas cylinder build once per editor session, automatically,
    /// right after the scripts finish compiling. Removes the need to click the
    /// Tools > Welding Training menu items by hand.
    ///
    /// Re-arm or re-run at any time with:
    ///   Tools > Welding Training > Re-run Build Now
    ///   Tools > Welding Training > Arm Auto-Build (runs again on next domain reload)
    /// </summary>
    [InitializeOnLoad]
    public static class WeldingTrainingAutoBuild
    {
        const string SessionKey = "WeldingTraining.AutoBuild.Handled.v4";
        const string LogPrefix = "[WeldingTraining] ";

        static WeldingTrainingAutoBuild()
        {
            EditorApplication.delayCall += TryAutoRun;
        }

        static void TryAutoRun()
        {
            if (SessionState.GetBool(SessionKey, false))
            {
                return; // already handled in this editor session
            }

            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                // Assets still settling; come back next tick.
                EditorApplication.delayCall += TryAutoRun;
                return;
            }

            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogWarning(LogPrefix + "Auto-build skipped: editor is entering play mode. Use Tools > Welding Training > Re-run Build Now.");
                return;
            }

            // Mark handled up front so a throw can never cause a retry loop.
            SessionState.SetBool(SessionKey, true);

            // The X Bot FBX was moved into Assets/Characters/ by hand, so make sure the
            // database has imported it before we try to instantiate it.
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

            Run(false);
        }

        /// <summary>Shared build body. Safe to run repeatedly: each step is idempotent.</summary>
        static void Run(bool isManual)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogWarning(LogPrefix + "Build skipped: the editor is in (or entering) Play mode. Exit Play mode and try again.");
                return;
            }

            Scene scene = SceneManager.GetActiveScene();
            if (!scene.IsValid() || !scene.isLoaded)
            {
                Debug.LogError(LogPrefix + "No scene is open. Open SampleScene and use Tools > Welding Training > Re-run Build Now.");
                return;
            }

            if (scene.name != "SampleScene")
            {
                Debug.LogWarning(LogPrefix + $"Active scene is '{scene.name}', not 'SampleScene'. Nothing changed.");
                return;
            }

            try
            {
                WeldingTrainingBuildLog.Clear();
                WeldingTrainingBuildLog.Record("--- build starting (scene=" + scene.name + ") ---");

                XBotWorkerSetup.Apply();
                WeldingTrainingBuildLog.Record("XBotWorkerSetup.Apply returned.");

                GasCylinderBuilder.Build();
                WeldingTrainingBuildLog.Record("GasCylinderBuilder.Build returned.");

                FirstPersonCameraSetup.Apply();
                WeldingTrainingBuildLog.Record("FirstPersonCameraSetup.Apply returned.");

                FireExtinguisherBuilder.Build();
                WeldingTrainingBuildLog.Record("FireExtinguisherBuilder.Build returned.");

                FireEmergencyBuilder.Build();
                WeldingTrainingBuildLog.Record("FireEmergencyBuilder.Build returned.");

                ElectricMCBBoxBuilder.Build();
                WeldingTrainingBuildLog.Record("ElectricMCBBoxBuilder.Build returned.");

                VoiceHUDSetup.Build();
                WeldingTrainingBuildLog.Record("VoiceHUDSetup.Build returned.");

                GasLeakSetup.Build();
                WeldingTrainingBuildLog.Record("GasLeakSetup.Build returned.");

                ScenarioProgressionSetup.Build();
                WeldingTrainingBuildLog.Record("ScenarioProgressionSetup.Build returned.");

                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                WeldingTrainingBuildLog.Record("Build finished and SampleScene saved." + (isManual ? " (manual)" : " (auto)"));
            }
            catch (Exception ex)
            {
                WeldingTrainingBuildLog.Record("BUILD FAILED: " + ex);
                Debug.LogError(LogPrefix + "Build failed: " + ex);
            }
        }

        [MenuItem("Tools/Welding Training/Re-run Build Now", false, 20)]
        public static void ReRunNow()
        {
            SessionState.SetBool(SessionKey, true);
            Run(true);
        }

        [MenuItem("Tools/Welding Training/Arm Auto-Build (next reload)", false, 21)]
        public static void ArmAutoBuild()
        {
            SessionState.SetBool(SessionKey, false);
            Debug.Log(LogPrefix + "Auto-build armed. It will run on the next script compile / domain reload.");
        }

        // ------------------------------------------------------------ fire emergency test helpers

        [MenuItem("Tools/Welding Training/Trigger Fire Emergency", false, 40)]
        public static void TriggerFireEmergency()
        {
            if (!EditorApplication.isPlaying)
            {
                Debug.LogWarning(LogPrefix + "Enter Play mode first: the fire only runs at runtime.");
                return;
            }

            var system = UnityEngine.Object.FindAnyObjectByType<WeldingTraining.FireEmergencySystem>();
            if (system == null)
            {
                Debug.LogWarning(LogPrefix + "No FireEmergencySystem found in the scene. Run Re-run Build Now.");
                return;
            }

            system.TriggerEmergency();
            Debug.Log(LogPrefix + "Fire emergency triggered.");
        }

        [MenuItem("Tools/Welding Training/Reset Fire Emergency", false, 41)]
        public static void ResetFireEmergency()
        {
            var system = UnityEngine.Object.FindAnyObjectByType<WeldingTraining.FireEmergencySystem>();
            if (system == null) return;
            system.ResetEmergency();
            Debug.Log(LogPrefix + "Fire emergency reset.");
        }

        [MenuItem("Tools/Welding Training/Trigger Gas Leak", false, 42)]
        public static void TriggerGasLeak()
        {
            if (!EditorApplication.isPlaying)
            {
                Debug.LogWarning(LogPrefix + "Enter Play mode first: the gas leak scenario runs at runtime.");
                return;
            }

            var scenario = UnityEngine.Object.FindAnyObjectByType<WeldingTraining.GasLeakScenario>();
            if (scenario == null)
            {
                Debug.LogWarning(LogPrefix + "No GasLeakScenario found in the scene.");
                return;
            }

            scenario.TriggerGasLeak();
            Debug.Log(LogPrefix + "Gas leak triggered.");
        }

        [MenuItem("Tools/Welding Training/Reset Gas Leak", false, 43)]
        public static void ResetGasLeak()
        {
            var scenario = UnityEngine.Object.FindAnyObjectByType<WeldingTraining.GasLeakScenario>();
            if (scenario == null) return;
            scenario.ResetScenario();
            Debug.Log(LogPrefix + "Gas leak reset.");
        }

        /// <summary>
        /// Watches for animation FBX files appearing in the Mixamo clip folder and configures
        /// their import settings (Humanoid, avatar, loop, no root motion), then refreshes
        /// PlayerAnimator so the new clips are picked up without any manual steps.
        /// </summary>
        [InitializeOnLoad]
        internal static class AnimationImportWatcher
        {
            const string Folder = "Assets/Characters/Animations";
            static readonly System.Collections.Generic.HashSet<string> Configured = new System.Collections.Generic.HashSet<string>();
            static bool _subscribed;

            static AnimationImportWatcher()
            {
                // Delay so the asset database has settled before the first scan.
                EditorApplication.delayCall += Subscribe;
            }

            static void Subscribe()
            {
                if (_subscribed) return;
                _subscribed = true;

                EditorApplication.projectChanged += OnProjectChanged;
                Scan();
            }

            static void OnProjectChanged()
            {
                Scan();
            }

            static void Scan()
            {
                if (EditorApplication.isCompiling || EditorApplication.isUpdating) return;
                if (EditorApplication.isPlayingOrWillChangePlaymode) return;
                if (!UnityEditor.AssetDatabase.IsValidFolder(Folder)) return;

                foreach (string guid in UnityEditor.AssetDatabase.FindAssets("t:Model", new[] { Folder }))
                {
                    string path = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
                    if (Configured.Contains(path)) continue;
                    Configured.Add(path);
                }

                // Only rebuild when something new actually showed up.
                if (MixamoAnimationImporter.ConfigureAll() == 0) return;

                UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
                WeldingTrainingBuildLog.Record("Animation import watcher configured new clip(s) and refreshed PlayerAnimator.");
            }
        }
    }
}
