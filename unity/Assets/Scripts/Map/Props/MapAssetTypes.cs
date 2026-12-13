using System;

namespace GS.Unity.Map
{
    [Serializable]
    public sealed class MapCondition
    {
        public string source = string.Empty;
        public string key = string.Empty;
        public float min = -1e30f;
        public float max = 1e30f;
    }

    [Serializable]
    public sealed class MapAmount
    {
        public string source = string.Empty;
        public string key = string.Empty;
        public float full = 1f;
        public float low;
        public float high = 1f;
        public bool isLog;
    }

    [Serializable]
    public sealed class MapVehicle
    {
        public string model = string.Empty;
        public string unit = string.Empty;
        public float speed;
        public float perLength;
        public int count = 1;
        public float scale = 1f;
        public float lateral;
        public float altitude;
        public MapCondition[] requires = Array.Empty<MapCondition>();
    }

    [Serializable]
    public sealed class MapNetwork
    {
        public string id = string.Empty;
        public string model = string.Empty;
        public string bridgeModel = string.Empty;
        public float lateral;
        public float widthBoost = 1f;
        public float segmentLength = 0.1f;
        public MapCondition[] requires = Array.Empty<MapCondition>();
        public MapAmount links = new MapAmount();
        public MapVehicle[] vehicles = Array.Empty<MapVehicle>();
    }

    [Serializable]
    public sealed class MapCrane
    {
        public string model = string.Empty;
        public int count;
        public float span;
        public float offsetZ;
        public float speed;
    }

    [Serializable]
    public sealed class MapSite
    {
        public string id = string.Empty;
        public string kind = string.Empty;
        public string model = string.Empty;
        public string unit = string.Empty;
        public string rotor = string.Empty;
        public string plume = string.Empty;
        public string role = string.Empty;
        public float sizeLow = 1f;
        public float sizeHigh = 1f;
        public int cluster = 1;
        public int minCityTier = 1;
        public float ringMin = 1f;
        public float ringMax = 2f;
        public float footprint = 0.1f;
        public float decal;
        public float scale = 1f;
        public float quay;
        public float padRelief;
        public float minHeight = -1e30f;
        public float cropMin;
        public float zoneMin;
        public float zoneMax = 1f;
        public float chimneyTop = 0.85f;
        public MapCondition[] requires = Array.Empty<MapCondition>();
        public MapAmount amount = new MapAmount();
        public MapCrane crane = new MapCrane();
        public MapVehicle[] units = Array.Empty<MapVehicle>();
    }
}
