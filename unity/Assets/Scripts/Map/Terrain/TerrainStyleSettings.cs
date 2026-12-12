using System;

namespace GS.Unity.Map
{
    [Serializable]
    public sealed class TerrainStyleSettings
    {
        public StyleBiomeColors biome;
        public StyleFieldSettings fields;
        public StyleForestSettings forest;
        public StyleVillageSettings village;
        public StyleShadeSettings shade;
        public StyleUrbanSettings urban;
        public string rock;
        public string river;
        public float rockAmount;
        public float rockSlopeFrom;
        public float rockSlopeTo;
        public float tintMix;
        public float patchVariation;
        public float patchNoiseScale;
        public float fadeFromPixels;
        public float fadeToPixels;
    }
}
