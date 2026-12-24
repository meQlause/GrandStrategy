using System;
using UnityEngine;

namespace GS.Unity.Map
{
    [Serializable]
    public sealed class CivilCatalog
    {
        public const string Folder = "Models/CivilKit/";
        private const string OldFolder = "PropKit/";
        private static readonly string[] Enabled = { "civil", "hub", "energy", "industry", "network", "rural" };
        private static readonly string[] Held = { "part_", "energy_wind" };

        public float wear;
        public float dirt;
        public float macroVar;
        public float[] roughness = Array.Empty<float>();
        public float[] metallic = Array.Empty<float>();
        public string accent = "#FFFFFF";
        public CivilEntry[] models = Array.Empty<CivilEntry>();

        public static CivilCatalog Load()
        {
            var asset = Resources.Load<TextAsset>(Folder + "civil_kit");
            return asset != null ? JsonUtility.FromJson<CivilCatalog>(asset.text) : new CivilCatalog();
        }

        public CivilEntry Replacing(string oldModel)
        {
            string wanted = OldFolder + oldModel;
            return Array.Find(models, entry => entry.replaces == wanted && IsEnabled(entry));
        }

        public CivilEntry Named(string id)
        {
            return Array.Find(models, entry => entry.id == id);
        }

        private static bool IsEnabled(CivilEntry entry)
        {
            bool isHeld = Array.Exists(Held, prefix => entry.id.StartsWith(prefix, StringComparison.Ordinal));
            return !isHeld && Array.IndexOf(Enabled, entry.category) >= 0;
        }
    }

    [Serializable]
    public sealed class CivilEntry
    {
        public string id = string.Empty;
        public string category = string.Empty;
        public string replaces = string.Empty;
        public float length;
        public float yawOffset;
        public string[] parts = Array.Empty<string>();
        public string[] colors = Array.Empty<string>();
    }
}
