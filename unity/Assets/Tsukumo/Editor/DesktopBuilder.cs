using System.IO;
using Tsukumo.Characters;
using Tsukumo.Desktop;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Tsukumo.Editor
{
    // Builds a scene that has a DesktopCompanion camera into a Windows app.
    public static class DesktopBuilder
    {
        // Ignored by git: a build contains whatever models the scene uses.
        public const string OutputRoot = "Builds";

        [MenuItem("Tsukumo/Build desktop app from open scene")]
        public static void BuildOpenScene()
        {
            if (Object.FindObjectOfType<DesktopCompanion>() == null)
            {
                EditorUtility.DisplayDialog("Tsukumo",
                    "Add a Desktop Companion component to the camera of this scene first.", "OK");
                return;
            }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var scene = EditorSceneManager.GetActiveScene();
            string exe = OutputRoot + "/" + scene.name + "/Tsukumo.exe";
            bool loadsCharacters = Object.FindObjectOfType<CharacterLoader>() != null;
            if (!Build(scene.path, exe)) return;
            if (loadsCharacters) CopyCharacters(Path.GetDirectoryName(exe));
            EditorUtility.RevealInFinder(exe);
        }

        public static bool Build(string scenePath, string exePath)
        {
            ApplyPlayerSettings();
            Directory.CreateDirectory(Path.GetDirectoryName(exePath));
            BuildReport report = BuildPipeline.BuildPlayer(new[] { scenePath }, exePath,
                BuildTarget.StandaloneWindows64, BuildOptions.None);
            bool ok = report.summary.result == BuildResult.Succeeded;
            if (ok) Debug.Log("Built " + Path.GetFullPath(exePath));
            else Debug.LogError("Build failed: " + report.summary.result);
            return ok;
        }

        // The app reads characters from a folder beside it, so they can be changed
        // without building again. The notice has to travel with the models.
        public static void CopyCharacters(string appFolder)
        {
            string target = Path.Combine(appFolder, "characters");
            if (Directory.Exists(target)) FileUtil.DeleteFileOrDirectory(target);
            Directory.CreateDirectory(target);
            string source = CharacterLoader.CharactersFolder;
            foreach (string folder in Directory.GetDirectories(source))
                if (File.Exists(Path.Combine(folder, CharacterLoader.CharacterFileName)))
                    FileUtil.CopyFileOrDirectory(folder, Path.Combine(target, Path.GetFileName(folder)));
            string notice = Path.Combine(source, "NOTICE.md");
            if (File.Exists(notice)) FileUtil.CopyFileOrDirectory(notice, Path.Combine(target, "NOTICE.md"));
        }

        // What a see-through window needs from the player.
        public static void ApplyPlayerSettings()
        {
            PlayerSettings.useFlipModelSwapchain = false; // flip model drops the window's alpha
            PlayerSettings.preserveFramebufferAlpha = true;
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.defaultIsNativeResolution = false;
            PlayerSettings.defaultScreenWidth = 317;
            PlayerSettings.defaultScreenHeight = 529;
            PlayerSettings.resizableWindow = false;
            PlayerSettings.allowFullscreenSwitch = false;
            PlayerSettings.runInBackground = true;
            PlayerSettings.forceSingleInstance = true;
            AssetDatabase.SaveAssets();
        }
    }
}
