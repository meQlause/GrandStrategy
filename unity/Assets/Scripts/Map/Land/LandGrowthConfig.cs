using System;
using GS.Land;
using UnityEngine;

namespace GS.Unity.Map
{
    [Serializable]
    public sealed class LandGrowthConfig
    {
        public const string ResourcePath = "Map/land_growth";

        public LandSpreadConfig spread = new LandSpreadConfig();
        public LandShareConfig shares = new LandShareConfig();
        public LandLookConfig look = new LandLookConfig();
        public LandSurveyConfig survey = new LandSurveyConfig();

        public static LandGrowthConfig Load()
        {
            TextAsset asset = Resources.Load<TextAsset>(ResourcePath);
            return asset != null ? JsonUtility.FromJson<LandGrowthConfig>(asset.text) : null;
        }

        public SpreadRules SpreadRules()
        {
            return new SpreadRules
            {
                ProtectedFrom = spread.protectedFrom,
                HarshCost = spread.harshCost,
                AppealGain = spread.appealGain,
                Roughness = spread.roughness,
                RoughCells = spread.roughCells,
                BuiltFrom = spread.builtFrom,
                BuiltDelay = spread.builtDelay,
                MaxCost = spread.maxCost,
                TownSpacing = spread.townSpacing,
                TownGap = spread.townGap,
                TownFirst = spread.townFirst,
                TownSpan = spread.townSpan,
                TownJitter = spread.townJitter,
                CityDelays = Array.ConvertAll(spread.cityDelays, item => (double)item),
            };
        }

        public ShareRules ShareRules()
        {
            return new ShareRules
            {
                UrbanMax = shares.urbanMax,
                Gain = shares.gain,
                FloorMax = shares.floorMax,
                FloorFrom = shares.floorFrom,
                FloorTo = shares.floorTo,
                FloorDensity = shares.floorDensity,
                RealMix = shares.realMix,
                RealWeightMax = shares.realWeightMax,
                CoreShare = shares.coreShare,
                SuburbBase = shares.suburbBase,
                SuburbGain = shares.suburbGain,
                ClearBase = shares.clearBase,
                ClearGain = shares.clearGain,
                ClearMax = shares.clearMax,
            };
        }
    }
}
