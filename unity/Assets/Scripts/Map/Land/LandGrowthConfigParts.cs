using System;

namespace GS.Unity.Map
{
    [Serializable]
    public sealed class LandSpreadConfig
    {
        public int protectedFrom;
        public float harshCost;
        public float appealGain;
        public float roughness;
        public int roughCells = 1;
        public int builtFrom;
        public float builtDelay;
        public float maxCost;
        public int townSpacing;
        public float townGap;
        public float townFirst;
        public float townSpan;
        public float townJitter;
        public float[] cityDelays = Array.Empty<float>();
    }

    [Serializable]
    public sealed class LandShareConfig
    {
        public float urbanMax;
        public float gain;
        public float floorMax;
        public float floorFrom;
        public float floorTo;
        public float floorDensity = 1f;
        public float realMix;
        public float realWeightMax;
        public float coreShare;
        public float suburbBase;
        public float suburbGain;
        public float clearBase;
        public float clearGain;
        public float clearMax;
    }

    [Serializable]
    public sealed class LandLookConfig
    {
        public int stripCount = 1;
        public float minShift;
        public float blurCells;
        public float softCost;
        public float edgeNoise;
        public float noiseScale;
        public float suburbLow;
        public float suburbHigh;
        public float coreLift;
        public float ruinFade;
        public float parkShare;
        public float parkScale;
        public float cropGain;
    }

    [Serializable]
    public sealed class LandSurveyConfig
    {
        public float slopeFrom;
        public float slopeTo;
        public float snowFrom;
        public float snowTo;
        public float bareWeight;
        public float wetWeight;
        public float lakeFrom;
        public float coldFrom;
        public float coldTo;
        public float coldWeight;
        public float coastWeight;
        public float riverWeight;
        public float cropWeight;
    }
}
