using System;
using UnityEngine;

namespace GS.Unity.Map
{
    [Serializable]
    public sealed class WarStageConfig
    {
        private const string ResourcePath = "Map/war_stage";

        public WarReplayConfig replay = new WarReplayConfig();
        public WarGroundConfig ground = new WarGroundConfig();
        public WarScaleConfig scale = new WarScaleConfig();
        public WarArrowConfig arrow = new WarArrowConfig();
        public WarForceConfig force = new WarForceConfig();
        public WarFxConfig effects = new WarFxConfig();
        public WarFormationSlot[] attackers = Array.Empty<WarFormationSlot>();
        public WarFormationSlot[] defenders = Array.Empty<WarFormationSlot>();
        public UnitEraConfig navalPaint = new UnitEraConfig();
        public WarSoundConfig[] sounds = Array.Empty<WarSoundConfig>();

        public static WarStageConfig Load()
        {
            var asset = Resources.Load<TextAsset>(ResourcePath);
            return asset != null ? JsonUtility.FromJson<WarStageConfig>(asset.text) : new WarStageConfig();
        }
    }
}
