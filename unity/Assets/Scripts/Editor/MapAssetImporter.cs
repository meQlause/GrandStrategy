#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace GS.Unity.Editor
{
    public sealed class MapAssetImporter : AssetPostprocessor
    {
        public override uint GetVersion()
        {
            return 7;
        }

        private void ConfigureHdBase(TextureImporter importer)
        {
            importer.maxTextureSize = 4096;
            importer.sRGBTexture = assetPath.EndsWith("L0_2.png");
            importer.mipmapEnabled = true;
            importer.anisoLevel = 8;
            importer.filterMode = FilterMode.Trilinear;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
            var android = new TextureImporterPlatformSettings
            {
                name = "Android",
                overridden = true,
                maxTextureSize = 4096,
                format = TextureImporterFormat.ASTC_6x6,
            };
            importer.SetPlatformTextureSettings(android);
        }

        private static void ConfigureCoastSdf(TextureImporter importer)
        {
            importer.maxTextureSize = 4096;
            importer.mipmapEnabled = false;
            importer.sRGBTexture = false;
            importer.isReadable = true;
            importer.filterMode = FilterMode.Bilinear;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            TextureImporterPlatformSettings settings = importer.GetDefaultPlatformTextureSettings();
            settings.format = TextureImporterFormat.R8;
            importer.SetPlatformTextureSettings(settings);
            settings.name = "Android";
            settings.overridden = true;
            importer.SetPlatformTextureSettings(settings);
        }

        private void OnPreprocessTexture()
        {
            var importer = (TextureImporter)assetImporter;
            if (assetPath.EndsWith("world_z0_id.png"))
            {
                importer.isReadable = true;
                importer.filterMode = FilterMode.Point;
                importer.mipmapEnabled = false;
                importer.sRGBTexture = false;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.npotScale = TextureImporterNPOTScale.None;
            }
            else if (assetPath.EndsWith("world_z0_albedo.png"))
            {
                importer.maxTextureSize = 4096;
                importer.sRGBTexture = true;
                importer.mipmapEnabled = true;
                importer.anisoLevel = 16;
                importer.filterMode = FilterMode.Trilinear;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
            }
            else if (assetPath.EndsWith("world_hd_depth.png"))
            {
                importer.maxTextureSize = 2048;
                importer.mipmapEnabled = false;
                importer.sRGBTexture = false;
                importer.filterMode = FilterMode.Bilinear;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
            }
            else if (assetPath.EndsWith("world_z0_night_lights.png"))
            {
                importer.maxTextureSize = 2048;
                importer.mipmapEnabled = false;
                importer.sRGBTexture = false;
                importer.filterMode = FilterMode.Bilinear;
            }
            else if (assetPath.EndsWith("world_coast_sdf.png"))
            {
                ConfigureCoastSdf(importer);
            }
            else if (assetPath.EndsWith("water_normal.png") || assetPath.EndsWith("water_foam_noise.png"))
            {
                importer.maxTextureSize = 512;
                importer.mipmapEnabled = true;
                importer.sRGBTexture = false;
                importer.filterMode = FilterMode.Trilinear;
                importer.wrapMode = TextureWrapMode.Repeat;
            }
            else if (assetPath.Contains("/Resources/Map/hd/") && assetPath.EndsWith(".png"))
            {
                ConfigureHdBase(importer);
            }
            else if (assetPath.EndsWith("world_climate.png"))
            {
                importer.mipmapEnabled = false;
                importer.sRGBTexture = false;
                importer.filterMode = FilterMode.Bilinear;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
            }
            else if (assetPath.Contains("/Resources/UI/") && assetPath.EndsWith(".png"))
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.filterMode = FilterMode.Bilinear;
            }
        }
    }
}
#endif
