// CI build script for any Unity project (copied into Assets/Editor/CI/ by the workflow).
// CI.Build.iOS: exports an Xcode project to build/iOS (CI_SIMULATOR=1: a Simulator-SDK project instead).
// CI.Build.iOSBoth: the phone project to build/iOS, then the Simulator project to build/iOS-sim, in ONE editor
//   session: no second editor start, license or import, and shaders and IL2CPP are reused from the first pass.
// CI.Build.Compile: only compiles the scripts (fast check), then quits.
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace CI
{
    public static class Build
    {
        static string[] Scenes()
        {
            var enabled = EditorBuildSettings.scenes.Where(s => s.enabled && File.Exists(s.path)).Select(s => s.path).ToArray();
            if (enabled.Length > 0) return enabled;
            // Recovered projects sometimes lose the scene list: fall back to every scene, main/menu first.
            var all = AssetDatabase.FindAssets("t:Scene", new[] { "Assets" }).Select(AssetDatabase.GUIDToAssetPath).ToList();
            all.Sort((a, b) => Rank(a).CompareTo(Rank(b)));
            Debug.Log("CI: no enabled scenes in build settings, using " + all.Count + " scenes found in Assets");
            return all.ToArray();
        }

        static int Rank(string p)
        {
            var n = Path.GetFileNameWithoutExtension(p).ToLowerInvariant();
            return n.Contains("loading") || n.Contains("boot") || n.Contains("splash") ? 0 : n.Contains("main") || n.Contains("menu") ? 1 : 2;
        }

        // project-specific setup that runs before every build (ci/urp/UrpSetup.cs, if present)
        static void PreBuild()
        {
            var t = System.Type.GetType("CI.UrpSetup, Assembly-CSharp-Editor");
            if (t != null) t.GetMethod("Run").Invoke(null, null);
        }

        public static void iOS()
        {
            PreBuild();
            var ok = Export(System.Environment.GetEnvironmentVariable("CI_SIMULATOR") == "1", "build/iOS");
            EditorApplication.Exit(ok ? 0 : 1);
        }

        public static void iOSBoth()
        {
            PreBuild();
            var ok = Export(false, "build/iOS");
            if (ok) ok = Export(true, "build/iOS-sim");
            EditorApplication.Exit(ok ? 0 : 1);
        }

        static bool Export(bool simulator, string path)
        {
            var bundle = System.Environment.GetEnvironmentVariable("CI_BUNDLE_ID");
            if (!string.IsNullOrEmpty(bundle)) PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.iOS, bundle);
            PlayerSettings.iOS.targetOSVersionString = "15.0";
            // IL2CPP "Faster (smaller) builds": shares generic code, so the C++ conversion and
            // the Xcode compile take much less time (property exists from 2021.2; set it by name)
            var cg = typeof(EditorUserBuildSettings).GetProperty("il2CppCodeGeneration");
            if (cg != null) { cg.SetValue(null, System.Enum.Parse(cg.PropertyType, "OptimizeSize")); Debug.Log("CI: IL2CPP code generation OptimizeSize"); }
            PlayerSettings.iOS.appleEnableAutomaticSigning = false;
            PlayerSettings.iOS.sdkVersion = iOSSdkVersion.DeviceSDK;
            if (simulator)
            {
                // for the iPhone Simulator lab run: a separate export, not usable on a phone
                PlayerSettings.iOS.sdkVersion = iOSSdkVersion.SimulatorSDK;
                var arch = typeof(PlayerSettings.iOS).GetProperty("simulatorSdkArchitecture");
                if (arch != null)   // newer Unity: build for both Intel and Apple-chip simulators
                    arch.SetValue(null, System.Enum.Parse(arch.PropertyType, "Universal"));
                Debug.Log("CI: Simulator SDK export" + (arch != null ? " (universal)" : ""));
            }
            var scenes = Scenes();
            Debug.Log("CI: building iOS (" + (simulator ? "Simulator" : "phone") + ") to " + path + " with scenes: " + string.Join(", ", scenes));
            var t0 = System.DateTime.Now;
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = path,
                target = BuildTarget.iOS,
                options = BuildOptions.None,
            });
            foreach (var step in report.steps)
                foreach (var m in step.messages)
                    if (m.type == LogType.Error || m.type == LogType.Exception)
                        Debug.Log("CI BUILD ERROR [" + step.name + "]: " + m.content);
            Debug.Log("CI BUILD RESULT: " + report.summary.result + " errors=" + report.summary.totalErrors
                      + " (" + (simulator ? "Simulator" : "phone") + ", " + (int)(System.DateTime.Now - t0).TotalSeconds + " s)");
            return report.summary.result == BuildResult.Succeeded;
        }

        public static void Compile()
        {
            if (!EditorUtility.scriptCompilationFailed) PreBuild();
            // Opening the project in batch mode already compiled every script; report and quit.
            var failed = EditorUtility.scriptCompilationFailed;
            Debug.Log("CI COMPILE RESULT: " + (failed ? "FAILED" : "OK"));
            EditorApplication.Exit(failed ? 1 : 0);
        }
    }
}
