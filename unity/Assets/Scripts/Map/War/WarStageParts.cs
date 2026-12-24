using System;
using UnityEngine;

namespace GS.Unity.Map
{
    [Serializable]
    public sealed class WarReplayConfig
    {
        public float weekSeconds = 1.8f;
        public float monthSeconds = 3.4f;
        public float yearSeconds = 8f;
        public float shortFrom = 8f;
        public float holdLong = 3f;
        public float holdShort = 1.3f;

        public float Seconds(float weeks)
        {
            float month = Mathf.Lerp(weekSeconds, monthSeconds, (weeks - 1f) / 3f);
            return weeks <= 4f ? month : Mathf.Lerp(monthSeconds, yearSeconds, (weeks - 4f) / 48f);
        }
    }

    [Serializable]
    public sealed class WarGroundConfig
    {
        public float climbCost = 2.4f;
        public float noiseCost = 0.45f;
        public float noisePerUnit = 1.7f;
        public float costMin = 0.35f;
        public float costMax = 5f;
        public float hatchPoints = 22f;
        public float hatchSpeed = 0.12f;
        public float occupiedFill = 0.58f;
        public float settledFill = 0.62f;
        public float glow = 1f;
        public float scorch = 0.8f;
        public float sweepSeconds = 2.1f;
    }

    [Serializable]
    public sealed class WarScaleConfig
    {
        public float pointsMin = 380f;
        public float pointsMax = 820f;
        public float pointsDefault = 720f;
        public float unitPointsNear = 52f;
        public float unitPointsFar = 36f;
        public float unitMin = 0.06f;
        public float unitMax = 0.3f;
        public float modelsFadeFrom = 9.5f;
        public float modelsFadeTo = 12.5f;
        public float arrowsFadeFrom = 2.7f;
        public float arrowsFadeTo = 4.4f;
        public float teethUntil = 26f;
        public float pingFrom = 14f;
        public int liveFrontsMobile = 2;
        public int liveFrontsDesktop = 4;
    }

    [Serializable]
    public sealed class WarArrowConfig
    {
        public float widthBase = 0.5f;
        public float widthTroops = 0.9f;
        public float widthMinPoints = 7f;
        public float widthMaxPoints = 34f;
        public float lengthUnits = 9f;
        public float lengthMinPoints = 60f;
        public float liftUnits = 0.34f;
        public float farReach = 14f;
        public float stagingMin = 0.45f;
        public float stagingIdeal = 1.6f;
    }

    [Serializable]
    public sealed class WarForceConfig
    {
        public float troopsPerTruck = 4f;
        public int trucksMin = 3;
        public int trucksMax = 9;
        public float fleetPerShip = 9f;
        public int shipsMax = 3;
        public float sortieSeconds = 46f;
        public float sortieMin = 0.9f;
        public float sortieMax = 4f;
        public float helicopterFrom = 5f;
        public float missileStep = 1.1f;
        public float missileShare = 0.04f;
        public int missilesMax = 4;
        public int craftMax = 7;
        public int wrecksMax = 12;
    }

    [Serializable]
    public sealed class WarFxConfig
    {
        public int particlesMobile = 700;
        public int particlesDesktop = 1400;
        public float density = 1f;
    }

    [Serializable]
    public sealed class WarFormationSlot
    {
        public string unit = string.Empty;
        public float side;
        public float ahead;
        public float size = 1f;
        public string weapon = "gun";
    }

    [Serializable]
    public sealed class WarSoundConfig
    {
        public string id = string.Empty;
        public string[] clips = Array.Empty<string>();
        public float volume = 0.7f;
        public float gap = 0.3f;
        public bool isLoop;
        public bool isFlat;
    }
}
