// Editor step of the HDRP -> URP move (copied into Assets/Editor/CI/ by the workflow;
// ci/urp/convert.py has already rewritten materials, volumes and lights).
// Creates the URP pipeline asset, makes every quality level use it, and goes through
// each scene: post-processing on for every camera, fog and ambient from fog.json.
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace CI
{
    public static class UrpSetup
    {
        const string Dir = "Assets/URP";

        [System.Serializable] class FogEntry { public string scene; public float light_scale; public float fog_density; public float[] fog_color; public float[] sky_top; public float[] sky_middle; public float[] sky_bottom; }

        public static void Run()
        {
            Directory.CreateDirectory(Dir);
            var asset = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(Dir + "/URP.asset");
            if (asset == null)
            {
                var renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
                AssetDatabase.CreateAsset(renderer, Dir + "/URP_Renderer.asset");
                asset = UniversalRenderPipelineAsset.Create(renderer);
                AssetDatabase.CreateAsset(asset, Dir + "/URP.asset");
            }
            asset.supportsHDR = true;
            asset.shadowDistance = 40f;
            asset.renderScale = 1f;
            asset.msaaSampleCount = 2;
            asset.maxAdditionalLightsCount = 8;
            // Fewer shader variants to compile: switch off URP features this game never used in HDRP
            // either way on a phone (URP strips the variants of features that are off).
            var so = new SerializedObject(asset);
            void SetB(string n, bool v) { var p = so.FindProperty(n); if (p != null) p.boolValue = v; else Debug.Log("CI URP: no field " + n); }
            SetB("m_AdditionalLightShadowsSupported", false);
            SetB("m_SoftShadowsSupported", true);
            SetB("m_SupportsLightLayers", false);
            SetB("m_ReflectionProbeBlending", false);
            SetB("m_ReflectionProbeBoxProjection", false);
            SetB("m_SupportsLightCookies", false);
            SetB("m_UseFastSRGBLinearConversion", false);
            SetB("m_ConservativeEnclosingSphere", true);
            var strip = so.FindProperty("m_ShaderVariantLogLevel"); if (strip != null) strip.intValue = 1;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(asset);
            GraphicsSettings.renderPipelineAsset = asset;
            var names = QualitySettings.names;
            for (int i = 0; i < names.Length; i++)
            {
                QualitySettings.SetQualityLevel(i, false);
                QualitySettings.renderPipeline = asset;
            }
            AssetDatabase.SaveAssets();
            Debug.Log("CI URP: pipeline asset set for " + names.Length + " quality levels");

            // fog.json is written by convert.py: { "Assets/SCENES/x.unity": {...}, ... }
            var fogText = File.Exists("Assets/Editor/CI/fog.json") ? File.ReadAllText("Assets/Editor/CI/fog.json") : "{}";
            foreach (var sc in EditorBuildSettings.scenes.Select(s => s.path).Concat(AssetDatabase.FindAssets("t:Scene", new[] { "Assets" }).Select(AssetDatabase.GUIDToAssetPath)).Distinct())
            {
                if (!File.Exists(sc)) continue;
                var scene = EditorSceneManager.OpenScene(sc, OpenSceneMode.Single);
                int cams = 0;
                foreach (var cam in Object.FindObjectsOfType<Camera>(true))
                {
                    var d = cam.GetComponent<UniversalAdditionalCameraData>() ?? cam.gameObject.AddComponent<UniversalAdditionalCameraData>();
                    d.renderPostProcessing = true;
                    d.antialiasing = AntialiasingMode.FastApproximateAntialiasing;
                    if (cam.clearFlags == CameraClearFlags.Skybox && RenderSettings.skybox == null)
                    {
                        cam.clearFlags = CameraClearFlags.SolidColor;
                        cam.backgroundColor = Color.black;
                    }
                    cams++;
                }
                var e = FindEntry(fogText, sc);
                if (e != null && e.fog_density > 0)
                {
                    RenderSettings.fog = true;
                    RenderSettings.fogMode = FogMode.ExponentialSquared;
                    RenderSettings.fogDensity = e.fog_density;
                    if (e.fog_color != null && e.fog_color.Length >= 3) RenderSettings.fogColor = new Color(e.fog_color[0], e.fog_color[1], e.fog_color[2]);
                }
                if (e != null && e.sky_top != null && e.sky_top.Length >= 3)
                {
                    RenderSettings.ambientMode = AmbientMode.Trilight;
                    RenderSettings.ambientSkyColor = new Color(e.sky_top[0], e.sky_top[1], e.sky_top[2]);
                    if (e.sky_middle != null) RenderSettings.ambientEquatorColor = new Color(e.sky_middle[0], e.sky_middle[1], e.sky_middle[2]);
                    if (e.sky_bottom != null) RenderSettings.ambientGroundColor = new Color(e.sky_bottom[0], e.sky_bottom[1], e.sky_bottom[2]);
                }
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                Debug.Log("CI URP: " + sc + ": " + cams + " cameras" + (e != null ? ", fog " + e.fog_density : ""));
            }
        }

        static FogEntry FindEntry(string json, string scene)
        {
            // tiny lookup without a JSON library: cut out the object that follows the scene path
            int i = json.IndexOf("\"" + scene + "\"");
            if (i < 0) return null;
            int a = json.IndexOf('{', i), depth = 0, b = a;
            for (; b < json.Length; b++) { if (json[b] == '{') depth++; else if (json[b] == '}' && --depth == 0) break; }
            return JsonUtility.FromJson<FogEntry>(json.Substring(a, b - a + 1));
        }
    }
}
