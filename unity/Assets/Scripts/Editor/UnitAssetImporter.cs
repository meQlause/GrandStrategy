#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace GS.Unity.Editor
{
    public sealed class UnitAssetImporter : AssetPostprocessor
    {
        private const string UnitFolder = "/Resources/Models/Units/";

        public override uint GetVersion()
        {
            return 1;
        }

        private void OnPreprocessModel()
        {
            if (!assetPath.Contains(UnitFolder))
            {
                return;
            }

            var importer = (ModelImporter)assetImporter;
            importer.materialImportMode = ModelImporterMaterialImportMode.None;
            importer.importTangents = ModelImporterTangents.CalculateMikk;
            importer.importNormals = ModelImporterNormals.Import;
            importer.isReadable = true;
            importer.importBlendShapes = false;
            importer.importCameras = false;
            importer.importLights = false;
            importer.meshCompression = ModelImporterMeshCompression.Off;
        }

        private void OnPreprocessTexture()
        {
            if (!assetPath.Contains(UnitFolder))
            {
                return;
            }

            var importer = (TextureImporter)assetImporter;
            bool isLookup = assetPath.EndsWith("_matid.png") || assetPath.EndsWith("token_mbt.png");
            importer.sRGBTexture = false;
            importer.maxTextureSize = 1024;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.mipmapEnabled = !assetPath.EndsWith("_matid.png");
            importer.filterMode = assetPath.EndsWith("_matid.png") ? FilterMode.Point : FilterMode.Trilinear;
            importer.anisoLevel = 4;
            importer.textureCompression = isLookup
                ? TextureImporterCompression.Uncompressed
                : TextureImporterCompression.Compressed;
            importer.alphaSource = TextureImporterAlphaSource.FromInput;
        }
    }
}
#endif
