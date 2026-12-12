#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using GS.Unity.Map;

namespace GS.Unity.Editor
{
    public static class HdTileBaker
    {
        private const string StreamingDir = "Assets/StreamingAssets/hd";

        public static void BakeExternalWindows()
        {
            BakeExternal(BuildTarget.StandaloneWindows64);
            EditorApplication.Exit(0);
        }

        public static void BakeExternalAndroid()
        {
            BakeExternal(BuildTarget.Android);
            EditorApplication.Exit(0);
        }

        public static void BakeExternal(BuildTarget target)
        {
            TextureFormat format = HdBakeSettings.FormatFor(target);
            TerrainHdSettings settings = TerrainHdSettings.Load();
            string bakedRoot = Path.Combine(HdBakeSettings.PackDir, "baked", HdTileFormat.FolderFor(format));
            int bundled = HdBakeSettings.BundledMaxLevel(settings.bundledMaxLevel);
            for (int level = bundled + 1; level <= settings.maxLevel; level++)
            {
                if (Directory.Exists(Path.Combine(HdBakeSettings.PackDir, "tiles", $"L{level}")))
                {
                    BakeLevel(level, format, bakedRoot);
                }
            }

            File.WriteAllText(
                Path.Combine(bakedRoot, "index.json"),
                JsonUtility.ToJson(new IndexFile { keys = ScanKeys(bakedRoot, bundled).ToArray() })
            );
        }

        private static List<int> ScanKeys(string bakedRoot, int bundled)
        {
            var keys = new List<int>();
            foreach (string file in Directory.GetFiles(bakedRoot, "*.bin", SearchOption.AllDirectories))
            {
                int level = int.Parse(Path.GetFileName(Path.GetDirectoryName(file)).Substring(1));
                string[] parts = Path.GetFileNameWithoutExtension(file).Split('_');
                if (level > bundled)
                {
                    keys.Add(HdTileFormat.Key(level, int.Parse(parts[0]), int.Parse(parts[1])));
                }
            }

            return keys;
        }

        public static void EnsureFor(BuildTarget target)
        {
            TextureFormat format = HdBakeSettings.FormatFor(target);
            int maxLevel = HdBakeSettings.BundledMaxLevel(TerrainHdSettings.Load().bundledMaxLevel);
            string folder = HdTileFormat.FolderFor(format);
            string bakedRoot = Path.Combine(HdBakeSettings.PackDir, "baked", folder);
            var keys = new List<int>();
            for (int level = 1; level <= maxLevel; level++)
            {
                keys.AddRange(BakeLevel(level, format, bakedRoot));
            }

            Publish(bakedRoot, folder, keys);
        }

        private static List<int> BakeLevel(int level, TextureFormat format, string bakedRoot)
        {
            var keys = new List<int>();
            string source = Path.Combine(HdBakeSettings.PackDir, "tiles", $"L{level}");
            string target = Path.Combine(bakedRoot, $"L{level}");
            Directory.CreateDirectory(target);
            foreach (string file in Directory.GetFiles(source, "*_0.png"))
            {
                string[] parts = Path.GetFileNameWithoutExtension(file).Split('_');
                int tileU = int.Parse(parts[0]);
                int tileV = int.Parse(parts[1]);
                string output = Path.Combine(target, $"{tileU}_{tileV}.bin");
                if (!File.Exists(output))
                {
                    File.WriteAllBytes(output, BakeTile(source, tileU, tileV, format));
                }

                keys.Add(HdTileFormat.Key(level, tileU, tileV));
            }

            return keys;
        }

        private static byte[] BakeTile(string source, int tileU, int tileV, TextureFormat format)
        {
            using var stream = new MemoryStream();
            stream.Write(BitConverter.GetBytes(HdTileFormat.TilePixels), 0, HdTileFormat.HeaderBytes);
            for (int plane = 0; plane < HdTileFormat.PlaneCount; plane++)
            {
                bool linear = plane != HdTileFormat.ShadePlane;
                var texture = new Texture2D(2, 2, TextureFormat.RGBA32, true, linear);
                texture.LoadImage(File.ReadAllBytes(Path.Combine(source, $"{tileU}_{tileV}_{plane}.png")), false);
                EditorUtility.CompressTexture(texture, format, HdBakeSettings.QualityFor(format));
                byte[] raw = texture.GetRawTextureData();
                stream.Write(raw, 0, raw.Length);
                UnityEngine.Object.DestroyImmediate(texture);
            }

            return stream.ToArray();
        }

        private static void Publish(string bakedRoot, string folder, List<int> keys)
        {
            string target = Path.Combine(StreamingDir, folder);
            if (Directory.Exists(StreamingDir))
            {
                Directory.Delete(StreamingDir, true);
            }

            foreach (int key in keys)
            {
                int level = key / 4096;
                int rest = key % 4096;
                string name = $"{rest / 64}_{rest % 64}.bin";
                Directory.CreateDirectory(Path.Combine(target, $"L{level}"));
                File.Copy(Path.Combine(bakedRoot, $"L{level}", name), Path.Combine(target, $"L{level}", name));
            }

            File.WriteAllText(
                Path.Combine(target, "index.json"),
                JsonUtility.ToJson(new IndexFile { keys = keys.ToArray() })
            );
            AssetDatabase.Refresh();
        }

        [Serializable]
        private sealed class IndexFile
        {
            public int[] keys;
        }
    }
}
#endif
