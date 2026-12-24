using System;

namespace GS.Unity.Map
{
    [Serializable]
    public sealed class CityMetroConfig
    {
        public float joinDistance;
        public float radius;
        public float snapReach;
        public float snapStep = 0.05f;
        public float snapShore;
        public float snapSteep;
        public float cityLink;
        public float townLink;
        public float linkRatio;
        public float seaLimit;
        public float seam;
        public float warp;
        public float warpScale;
        public float tierPull;
    }

    [Serializable]
    public sealed class CityRouteConfig
    {
        public float cell = 0.05f;
        public float margin;
        public float slope;
        public float steep;
        public float sea;
        public float rough;
        public float roughScale;
        public float shore;
        public int smooth;
        public float sample = 0.012f;
        public float merge;
    }

    [Serializable]
    public sealed class CityFieldConfig
    {
        public float cell = 0.04f;
        public float probe = 0.03f;
        public float shoreWeight;
        public float shoreReach;
        public float slopeWeight;
        public float slopeMax;
        public float roadWeight;
        public float roadReach;
        public float centerWeight;
        public float centerReach;
        public float gridWeight;
        public float gridReach;
        public int blur;
    }

    [Serializable]
    public sealed class CityStreetConfig
    {
        public float shore;
        public float steepLocal;
        public float steepMain;
        public float step = 0.008f;
        public int maxLocal;
        public int maxMain;
        public float mainGap;
        public float localGapNear;
        public float localGapFar;
        public float gapReach = 1f;
        public float pocketStep = 0.2f;
        public float startGap;
        public float stopGap;
        public float minLength;
        public float parallel;
        public float[] widths = Array.Empty<float>();
        public float reachMax;
    }

    [Serializable]
    public sealed class CityLotConfig
    {
        public float occupancy = 0.00125f;
        public float roadPad;
        public float setback;
        public float gap;
        public float slide;
        public float bigHalf;
        public float smallHalf;
        public float bigSpan;
        public float smallSpan;
        public float shore;
        public float infillStep = 0.0065f;
        public float infillNear;
        public float infillFar;
        public float infillDelay;
        public float parkScale;
        public float parkFrom;
    }

    [Serializable]
    public sealed class CityGiantConfig
    {
        public float sizeLow;
        public float sizeHigh;
        public float reachMax;
        public float span;
        public float spacing;
        public float spacingJitter;
        public int max;
        public float stageFrom;
        public float centerGain;
        public float jitter;
        public float insideFrom;
        public float height;
        public float riseFrom;
        public float riseGain;
        public int trees;
    }
}
