#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace GS.Unity.Editor
{
    public static class RenderPipelineSetup
    {
        private const string SettingsDir = "Assets/Settings";
        private const string RendererPath = SettingsDir + "/GS_Renderer.asset";
        private const string PipelinePath = SettingsDir + "/GS_Pipeline.asset";
        private const string ProfilePath = SettingsDir + "/GS_PostProcess.asset";
        private const int MsaaSamples = 4;
        private const float PostContrast = 6f;
        private const float PostSaturation = 10f;
        private const float PostExposure = 0f;

        public static void Apply()
        {
            Directory.CreateDirectory(SettingsDir);
            UniversalRenderPipelineAsset pipeline = EnsurePipeline();
            GraphicsSettings.defaultRenderPipeline = pipeline;
            AssignToQualityLevels(pipeline);
            PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(
                BuildTarget.Android,
                new[]
                {
                    UnityEngine.Rendering.GraphicsDeviceType.Vulkan,
                    UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3,
                }
            );
        }

        public static VolumeProfile EnsureProfile()
        {
            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(ProfilePath);
            if (profile != null)
            {
                return profile;
            }

            profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, ProfilePath);
            ColorAdjustments adjustments = profile.Add<ColorAdjustments>(true);
            adjustments.postExposure.Override(PostExposure);
            adjustments.contrast.Override(PostContrast);
            adjustments.saturation.Override(PostSaturation);
            EditorUtility.SetDirty(profile);
            AssetDatabase.SaveAssets();
            return profile;
        }

        private static UniversalRenderPipelineAsset EnsurePipeline()
        {
            var existing = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(PipelinePath);
            if (existing != null)
            {
                ConfigurePipeline(existing);
                return existing;
            }

            var renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
            AssetDatabase.CreateAsset(renderer, RendererPath);
            UniversalRenderPipelineAsset pipeline = UniversalRenderPipelineAsset.Create(renderer);
            AssetDatabase.CreateAsset(pipeline, PipelinePath);
            ConfigurePipeline(pipeline);
            return pipeline;
        }

        private static void ConfigurePipeline(UniversalRenderPipelineAsset pipeline)
        {
            pipeline.supportsHDR = false;
            pipeline.msaaSampleCount = MsaaSamples;
            pipeline.renderScale = 1f;
            pipeline.useSRPBatcher = true;
            pipeline.supportsCameraDepthTexture = false;
            pipeline.supportsCameraOpaqueTexture = false;
            var serialized = new SerializedObject(pipeline);
            SetBool(serialized, "m_MainLightShadowsSupported", false);
            SetBool(serialized, "m_AdditionalLightShadowsSupported", false);
            SetBool(serialized, "m_SupportsTerrainHoles", false);
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(pipeline);
            AssetDatabase.SaveAssets();
        }

        private static void SetBool(SerializedObject serialized, string propertyName, bool value)
        {
            SerializedProperty property = serialized.FindProperty(propertyName);
            if (property != null)
            {
                property.boolValue = value;
            }
        }

        private static void AssignToQualityLevels(RenderPipelineAsset pipeline)
        {
            int original = QualitySettings.GetQualityLevel();
            for (int level = 0; level < QualitySettings.names.Length; level++)
            {
                QualitySettings.SetQualityLevel(level, false);
                QualitySettings.renderPipeline = pipeline;
                QualitySettings.anisotropicFiltering = AnisotropicFiltering.Enable;
            }

            QualitySettings.SetQualityLevel(original, false);
        }
    }
}
#endif
