using System;
using UnityEngine;

namespace GS.Unity.Map
{
    [Serializable]
    public sealed class UnitStyleConfig
    {
        private const string ResourcePath = "Map/unit_style";

        public UnitLodConfig lod = new UnitLodConfig();
        public UnitImportConfig import = new UnitImportConfig();
        public UnitEraConfig[] eras = Array.Empty<UnitEraConfig>();
        public UnitRimConfig rim = new UnitRimConfig();
        public UnitShadowConfig shadow = new UnitShadowConfig();
        public UnitTokenConfig token = new UnitTokenConfig();
        public UnitModelConfig[] models = Array.Empty<UnitModelConfig>();
        public string dust = "#000000";
        public float teamPrimary;
        public float teamTint;
        public float aoStrength;
        public float edgeHighlight;
        public float wear;
        public float dirt;

        public static UnitStyleConfig Load()
        {
            var asset = Resources.Load<TextAsset>(ResourcePath);
            return JsonUtility.FromJson<UnitStyleConfig>(asset.text);
        }
    }
}
