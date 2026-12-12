#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace GS.Unity.Editor
{
    public static class HdBakeSettings
    {
        private const string DefaultPackDir = @"C:\Users\Ardial\GrandStrategy_data\unity_pack";
        private const string PackEnvironment = "GS_PACK_DIR";
        private const string LevelEnvironment = "GS_BUNDLE_MAX_LEVEL";

        public static string PackDir => Environment.GetEnvironmentVariable(PackEnvironment) ?? DefaultPackDir;

        public static TextureFormat FormatFor(BuildTarget target)
        {
            return target == BuildTarget.Android ? TextureFormat.ASTC_6x6 : TextureFormat.DXT5;
        }

        public static TextureCompressionQuality QualityFor(TextureFormat format)
        {
            return format == TextureFormat.ASTC_6x6 ? TextureCompressionQuality.Fast : TextureCompressionQuality.Normal;
        }

        public static int BundledMaxLevel(int fromSettings)
        {
            string text = Environment.GetEnvironmentVariable(LevelEnvironment);
            return int.TryParse(text, out int level) ? level : fromSettings;
        }

        public static string KitSourceStamp()
        {
            string manifest = Path.Combine(PackDir, "kit", "terrain_kit_manifest.json");
            return File.Exists(manifest) ? File.GetLastWriteTimeUtc(manifest).Ticks.ToString() : "none";
        }
    }
}
#endif
