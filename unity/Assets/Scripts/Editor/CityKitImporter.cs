#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace GS.Unity.Editor
{
    public sealed class CityKitImporter : AssetPostprocessor
    {
        private const string CityFolder = "/Resources/Models/CityKit/";
        private const string PropFolder = "/Resources/Models/PropKit/";

        public override uint GetVersion()
        {
            return 3;
        }

        private void OnPreprocessModel()
        {
            if (!assetPath.Contains(CityFolder) && !assetPath.Contains(PropFolder))
            {
                return;
            }

            var importer = (ModelImporter)assetImporter;
            importer.materialImportMode = ModelImporterMaterialImportMode.None;
            importer.importAnimation = false;
            importer.animationType = ModelImporterAnimationType.None;
            importer.importBlendShapes = false;
            importer.importCameras = false;
            importer.importLights = false;
            importer.importVisibility = false;
            importer.isReadable = assetPath.Contains(PropFolder);
            importer.meshCompression = ModelImporterMeshCompression.Off;
            importer.importTangents = ModelImporterTangents.None;
            importer.indexFormat = ModelImporterIndexFormat.Auto;
            importer.addCollider = false;
            importer.generateSecondaryUV = false;
            importer.optimizeMeshPolygons = true;
            importer.optimizeMeshVertices = true;
        }
    }
}
#endif
