#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

namespace GS.Unity.Editor
{
    public static class PropDetailBuilder
    {
        private const string KitDir = "Assets/Resources/Map/Kit";
        private const string SourceDir = "../art/citykit/detail";
        private const int AnisoLevel = 8;

        public static void EnsureFor(BuildTarget target)
        {
            string[] mods = Directory.GetFiles(SourceDir, "*_mod.png");
            string[] normals = Directory.GetFiles(SourceDir, "*_normal.png");
            System.Array.Sort(mods);
            System.Array.Sort(normals);
            if (mods.Length == 0 || mods.Length != normals.Length)
            {
                return;
            }

            TextureFormat format = HdBakeSettings.FormatFor(target);
            string stampPath = KitDir + "/prop_detail_stamp.txt";
            string stamp = format + "|" + Stamp(mods) + Stamp(normals);
            bool upToDate = File.Exists(stampPath) && File.ReadAllText(stampPath) == stamp;
            if (upToDate)
            {
                return;
            }

            Build(mods, false, format, KitDir + "/prop_detail_albedo.asset");
            Build(normals, true, format, KitDir + "/prop_detail_normal.asset");
            File.WriteAllText(stampPath, stamp);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static string Stamp(string[] files)
        {
            long total = 0;
            foreach (string file in files)
            {
                total += new FileInfo(file).Length + File.GetLastWriteTimeUtc(file).Ticks;
            }

            return total.ToString();
        }

        private static void Build(string[] files, bool isNormal, TextureFormat format, string path)
        {
            var probe = new Texture2D(2, 2);
            probe.LoadImage(File.ReadAllBytes(files[0]));
            int size = probe.width;
            Object.DestroyImmediate(probe);
            var array = new Texture2DArray(size, size, files.Length, format, true, true)
            {
                wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Trilinear,
                anisoLevel = AnisoLevel,
            };
            for (int slice = 0; slice < files.Length; slice++)
            {
                var texture = new Texture2D(2, 2, TextureFormat.RGBA32, true, true);
                texture.LoadImage(File.ReadAllBytes(files[slice]), false);
                EditorUtility.CompressTexture(texture, format, TextureCompressionQuality.Normal);
                for (int mip = 0; mip < texture.mipmapCount; mip++)
                {
                    Graphics.CopyTexture(texture, 0, mip, array, slice, mip);
                }

                Object.DestroyImmediate(texture);
            }

            Directory.CreateDirectory(KitDir);
            AssetDatabase.CreateAsset(array, path);
        }
    }
}
#endif
