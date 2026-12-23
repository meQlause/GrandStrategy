#if UNITY_EDITOR
using System.IO;
using GS.Unity.Map;
using UnityEditor;
using UnityEngine;

namespace GS.Unity.Editor
{
    public sealed class UnitAssetImporter : AssetPostprocessor
    {
        private const string UnitFolder = "/Resources/Models/Units/";
        private const string CivilFolder = "/Resources/Models/CivilKit/";
        private const string StylePath = "Assets/Resources/Map/unit_style.json";
        private const string AndroidPlatform = "Android";
        private const string LodMarker = "_lod";
        private const int AstcLarge = 8;

        public override uint GetVersion()
        {
            return 4;
        }

        private static UnitImportConfig Settings()
        {
            return JsonUtility.FromJson<UnitStyleConfig>(File.ReadAllText(StylePath)).import;
        }

        private bool IsKitAsset()
        {
            return assetPath.Contains(UnitFolder) || assetPath.Contains(CivilFolder);
        }

        private void OnPreprocessModel()
        {
            if (!IsKitAsset())
            {
                return;
            }

            var importer = (ModelImporter)assetImporter;
            importer.materialImportMode = ModelImporterMaterialImportMode.None;
            importer.importTangents = assetPath.Contains(CivilFolder)
                ? ModelImporterTangents.Import
                : ModelImporterTangents.CalculateMikk;
            importer.importNormals = ModelImporterNormals.Import;
            importer.isReadable = true;
            importer.importBlendShapes = false;
            importer.importCameras = false;
            importer.importLights = false;
            importer.meshCompression = (ModelImporterMeshCompression)Settings().meshCompression;
        }

        private void OnPreprocessTexture()
        {
            if (!IsKitAsset())
            {
                return;
            }

            UnitImportConfig settings = Settings();
            var importer = (TextureImporter)assetImporter;
            bool isMatId = assetPath.EndsWith("_matid.png");
            bool isToken = assetPath.EndsWith("token_mbt.png");
            importer.sRGBTexture = false;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.mipmapEnabled = !isMatId && !isToken;
            importer.filterMode = isMatId ? FilterMode.Point : FilterMode.Trilinear;
            importer.anisoLevel = settings.anisoLevel;
            importer.alphaSource = TextureImporterAlphaSource.FromInput;
            importer.textureCompression = isToken
                ? TextureImporterCompression.Uncompressed
                : TextureImporterCompression.Compressed;
            importer.maxTextureSize = isToken ? 1024 : LodSize(settings);
            importer.SetPlatformTextureSettings(PlatformSettings(importer, settings, isMatId, isToken));
        }

        private int LodSize(UnitImportConfig settings)
        {
            int marker = assetPath.LastIndexOf(LodMarker) + LodMarker.Length;
            int lod = assetPath[marker] - '0';
            return settings.maxTextureSize[Mathf.Clamp(lod, 0, settings.maxTextureSize.Length - 1)];
        }

        private TextureImporterPlatformSettings PlatformSettings(
            TextureImporter importer,
            UnitImportConfig settings,
            bool isMatId,
            bool isToken
        )
        {
            TextureImporterPlatformSettings platform = importer.GetPlatformTextureSettings(AndroidPlatform);
            platform.overridden = true;
            platform.maxTextureSize = importer.maxTextureSize;
            platform.format = Format(settings, isMatId, isToken);
            platform.textureCompression =
                isMatId || isToken ? TextureImporterCompression.Uncompressed : TextureImporterCompression.Compressed;
            return platform;
        }

        private static TextureImporterFormat Format(UnitImportConfig settings, bool isMatId, bool isToken)
        {
            if (isMatId)
            {
                return TextureImporterFormat.R8;
            }

            if (isToken)
            {
                return TextureImporterFormat.RGBA32;
            }

            return settings.astcBlock == AstcLarge ? TextureImporterFormat.ASTC_8x8 : TextureImporterFormat.ASTC_6x6;
        }
    }
}
#endif
