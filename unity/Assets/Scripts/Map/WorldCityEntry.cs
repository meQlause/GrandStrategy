using System;

namespace GS.Unity.Map
{
    [Serializable]
    public sealed class WorldCityEntry
    {
        public string name;
        public string countryId;
        public float uvX;
        public float uvY;
        public int tier;
        public bool capital;
    }
}
