using System;

namespace GS.Unity.Map
{
    [Serializable]
    public sealed class CityDensityConfig
    {
        public float[] tierWeight = Array.Empty<float>();
        public float levelBase;
        public float levelGain;
        public float edgePower = 1f;
        public float centerGain;
        public float centerReach = 1f;
        public float nodeGain;
        public float nodeScale;
        public float nodeFrom;
        public float towerFrom;
        public float towerSpan;
        public float midFrom;
        public float midSpan;
        public float stageCenter;
        public float stageCenterFrom;
        public float groveFrom = 1f;
        public float stageJitter;
        public float stageNode;
        public float parkShare;
        public float parkStage;
        public float fillBase;
        public float fillGain;
        public float gardenFrom;
        public float gardenEdge;
        public float houseLow;
        public float houseHigh;
        public float midLow;
        public float midGain;
        public float towerLow;
        public float towerHigh;
        public float towerStage;
        public int farmTier;
    }

    [Serializable]
    public sealed class CityShoreConfig
    {
        public float level;
        public float sample = 0.009f;
        public int smooth;
        public float insideFrom;
        public float inland;
        public float width;
        public float height;
        public float seaGain;
        public float seaLevelFrom;
        public int treeEvery = 3;
    }

    [Serializable]
    public sealed class CitySeaConfig
    {
        public float spacing = 0.04f;
        public float near;
        public float far;
        public float stageFrom;
        public float levelFrom;
        public float insideFrom;
        public float stageGain;
        public float edgeGain;
        public float depthCost;
        public float clumpScale;
        public float size;
        public float height;
        public float bridgeShare;
        public float bridgeWidth;
    }

    [Serializable]
    public sealed class CityTrackConfig
    {
        public float bridgeStage;
        public float bridgeHeight;
        public float bridgeWidth;
        public int bridgeEvery = 8;
        public float towerHeight;
        public float railWidth;
        public float railSide;
        public int railTier;
        public int maglevTier;
        public float maglevStage;
        public float maglevHeight;
        public float maglevWidth;
        public float maglevSide;
        public int pylonEvery = 6;
        public float lift;
    }

    [Serializable]
    public sealed class CityNatureConfig
    {
        public float chunk = 1f;
        public float treeStepFull;
        public float treeStepLite;
        public float treeLow;
        public float treeHigh;
        public float coverFrom;
        public float coverTo;
        public float coverNoise;
        public float noiseScale;
        public float loneShare;
        public float loneCrop;
        public float steepMax;
        public float shore;
        public float roadGap;
        public float regrow;
        public float regrowFrom;
        public float regrowTo;
        public int regrowTier;
        public float villageStep;
        public float villageSteep;
        public float villageBase;
        public float laneStep;
        public float laneWidth;
        public float laneBend;
        public int laneMax;
        public float villageFill;
        public float villageHalf;
        public float villageLag;
    }

    [Serializable]
    public sealed class CityViewConfig
    {
        public float zoomMax;
        public float fullDistance;
        public float liteDistance;
        public float fullDistanceMobile;
        public float liteDistanceMobile;
        public int maxTriangles;
        public int maxTrianglesMobile;
        public int layouts = 32;
        public int workers = 2;
        public int workersMobile = 1;
        public int uploads = 1;
        public float growSeconds = 1f;
        public float restSeconds = 1.5f;
        public float sceneSlack = 0.01f;
        public float groundFade = 0.6f;
        public string farmBranch = string.Empty;
        public string railBranch = string.Empty;
        public CityTrafficConfig[] traffic = Array.Empty<CityTrafficConfig>();
        public float reachScale;
        public float windowSize = 0.0036f;
        public string[] replaced = Array.Empty<string>();
    }

    [Serializable]
    public sealed class CityTrafficConfig
    {
        public string model = string.Empty;
        public string track = string.Empty;
        public float length;
        public float speed;
        public float perLength;
        public float lateral;
        public int tierFrom;
        public int tierTo;
        public float stageFrom;
        public float lift;
    }
}
