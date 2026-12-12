using System;

namespace GS.Unity.Map
{
    [Serializable]
    public sealed class MapCameraConfig
    {
        public float minDistance = 3.2f;
        public float maxDistance = 130f;
        public float panNear = 0.014f;
        public float panFar = 0.22f;
        public float nearLimit = 1.6f;
        public float farLimit = 20f;
        public float pitchNear = 58f;
        public float pitchFar = 82f;
        public float pinchGain = 0.8f;
        public float scrollStep = 0.12f;
        public float zoomRate = 10f;
        public float edgeMargin = 0f;
        public float cullMargin = 1.5f;
        public int fitIterations = 24;
    }

    [Serializable]
    public sealed class MapSiteDecal
    {
        public float red = 0.6f;
        public float green = 0.58f;
        public float blue = 0.54f;
        public float strength = 0.4f;
        public float softness = 0.4f;
        public float edgeNoise = 0.35f;
        public float noiseScale = 8f;
        public float squareness = 6f;
        public float lift = 0.003f;
        public float padInner = 0.6f;
        public float shoreFade = 0.015f;
    }

    [Serializable]
    public sealed class MapLevel
    {
        public float maxZoom;
        public float scale = 1f;
        public float radius;
        public float moverScale = 1f;
        public float plumeScale = 1f;
    }

    [Serializable]
    public sealed class MapScaleConfig
    {
        public float network = 1f;
        public float vehicle = 1f;
        public float unit = 1f;
        public float ship = 1f;
        public float aircraft = 1f;
        public float plume = 1f;
    }

    [Serializable]
    public sealed class MapProfile
    {
        public string name = string.Empty;
        public int maxSegments;
        public int maxMovers;
        public int maxSites;
        public int maxPlumes;
        public int maxTriangles;
        public float radiusScale = 1f;
    }

    [Serializable]
    public sealed class MapPlumeStyle
    {
        public string id = string.Empty;
        public float red = 0.8f;
        public float green = 0.8f;
        public float blue = 0.8f;
        public float rise;
        public float opacity = 0.3f;
        public float grow = 1f;
        public float size;
        public float life;
        public int puffs;
        public float spread;
    }

    [Serializable]
    public sealed class MapAirConfig
    {
        public float altitude;
        public float speed;
        public float perCity;
        public MapAmount traffic = new MapAmount();
        public float range;
        public float scale = 1f;
        public string[] models = Array.Empty<string>();
        public MapCondition[] requires = Array.Empty<MapCondition>();
    }

    [Serializable]
    public sealed class MapShipConfig
    {
        public string[] models = Array.Empty<string>();
        public float speed;
        public float laneMin;
        public float laneMax;
        public float perPort;
        public float scale = 1f;
        public float seaStep;
        public MapCondition[] requires = Array.Empty<MapCondition>();
    }

    [Serializable]
    public sealed class MapAnimConfig
    {
        public float rotorSpin;
        public float propSnapKit;
        public float coastReach;
        public float coastInset;
        public float waterLift;
        public float bridgeLift;
        public float sampleStep;
        public float bridgeMax;
        public float endGrace;
        public float refreshMove = 0.5f;
        public int placeTries = 10;
        public float focusRadius = 15f;
        public float segmentClearance = 0.02f;
        public float neighbourReach = 6f;
        public float vehicleSpan = 1f;
        public float quayTolerance = 0.35f;
        public float gradientStep = 0.05f;
        public float shipClearance = 0.12f;
    }
}
