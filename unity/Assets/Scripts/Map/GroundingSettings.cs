using System;
using UnityEngine;

namespace GS.Unity.Map
{
    [Serializable]
    public sealed class GroundingSettings
    {
        public float MinCoastDistance = 0.02f;
        public float CitySearchRadius = 0.8f;
        public float CityClearance = 0.28f;
        public int SearchRings = 6;
        public int SearchSamplesPerRing = 16;
    }
}
