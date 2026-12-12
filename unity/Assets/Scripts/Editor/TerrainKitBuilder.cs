#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;
using GS.Unity.Map;

namespace GS.Unity.Editor
{
    public static class TerrainKitBuilder
    {
        private const string KitDir = "Assets/Resources/Map/Kit";
        private const int VariantCount = 3;
        private const int AnisoLevel = 8;

        public static void EnsureFor(BuildTarget target)
        {
            TextureFormat format = HdBakeSettings.FormatFor(target);
            string stampPath = KitDir + "/kit_stamp.txt";
            TerrainMaterialDef[] defs = TerrainHdSettings.Load().materials;
            string ids = string.Join(",", System.Array.ConvertAll(defs, d => d.id));
            string stamp = format + "|" + HdBakeSettings.KitSourceStamp() + "|" + ids;
            bool upToDate =
                File.Exists(stampPath)
                && File.ReadAllText(stampPath) == stamp
                && File.Exists(KitDir + "/kit_albedo.asset")
                && File.Exists(KitDir + "/kit_normal.asset");
            if (upToDate)
            {
                return;
            }

            Directory.CreateDirectory(KitDir);
            Build(defs, "albedo_height", false, format, KitDir + "/kit_albedo.asset");
            Build(defs, "normal", true, format, KitDir + "/kit_normal.asset");
            File.WriteAllText(stampPath, stamp);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static void Build(
            TerrainMaterialDef[] defs,
            string suffix,
            bool linear,
            TextureFormat format,
            string path
        )
        {
            string folder = Path.Combine(HdBakeSettings.PackDir, "kit");
            int size = ReadSize(Path.Combine(folder, $"{defs[0].id}_v0_{suffix}.png"));
            var array = new Texture2DArray(size, size, defs.Length * VariantCount, format, true, linear)
            {
                wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Trilinear,
                anisoLevel = AnisoLevel,
            };
            for (int m = 0; m < defs.Length; m++)
            {
                for (int v = 0; v < VariantCount; v++)
                {
                    string file = Path.Combine(folder, $"{defs[m].id}_v{v}_{suffix}.png");
                    CopySlice(file, linear, format, array, m * VariantCount + v);
                }
            }

            AssetDatabase.CreateAsset(array, path);
        }

        private static void CopySlice(string file, bool linear, TextureFormat format, Texture2DArray array, int slice)
        {
            var texture = new Texture2D(2, 2, TextureFormat.RGBA32, true, linear);
            texture.LoadImage(File.ReadAllBytes(file), false);
            EditorUtility.CompressTexture(texture, format, TextureCompressionQuality.Normal);
            for (int mip = 0; mip < texture.mipmapCount; mip++)
            {
                Graphics.CopyTexture(texture, 0, mip, array, slice, mip);
            }

            Object.DestroyImmediate(texture);
        }

        private static int ReadSize(string file)
        {
            var probe = new Texture2D(2, 2);
            probe.LoadImage(File.ReadAllBytes(file));
            int size = probe.width;
            Object.DestroyImmediate(probe);
            return size;
        }
    }
}
#endif
