using UnityEngine;

namespace GS.Unity.Map
{
    internal enum LotUse
    {
        None,
        Rubble,
        Garden,
        Park,
        House,
        Eco,
        Mid,
        Tower,
        Farm,
    }

    internal readonly struct LotPlan
    {
        private const int StageSpan = 16;

        public LotPlan(LotUse use, int stage, float height)
        {
            Use = use;
            Stage = stage;
            Height = height;
        }

        public LotUse Use { get; }
        public int Stage { get; }
        public float Height { get; }
        public int Sign => ((int)Use * StageSpan) + Stage;
    }

    internal sealed class LotDecider
    {
        private const int StageTop = 6;
        private const int EcoStage = 3;
        private const int GroveStage = 5;
        private const int FarmSalt = 23;
        private const float FarmShare = 0.14f;

        private readonly CityDensityConfig _config;

        public LotDecider(CityDensityConfig config)
        {
            _config = config;
        }

        public LotPlan Decide(CityLot lot, CityScene scene)
        {
            float inside = scene.Inside(lot.Cost);
            if (inside <= 0f)
            {
                return default;
            }

            int stage = StageOf(lot, scene, inside);
            if (lot.AgeRoll < scene.Ruin)
            {
                return new LotPlan(LotUse.Rubble, stage, 0f);
            }

            float park = _config.parkShare + (_config.parkStage * scene.Stage);
            if (lot.IsPark && lot.SizeRoll < park)
            {
                return new LotPlan(LotUse.Park, stage, 0f);
            }

            float dense = DenseOf(lot, scene, inside);
            return lot.IsBig ? Big(lot, scene, dense, stage) : Small(lot, inside, stage);
        }

        public bool IsRaised(GiantSite site, CityScene scene, CityGiantConfig config)
        {
            float inside = scene.Inside(site.Cost);
            float reach = scene.Stage + (config.centerGain * (inside - _config.stageCenterFrom)) - site.Age;
            return inside > config.insideFrom && scene.Ruin <= site.Age && reach > config.stageFrom;
        }

        private int StageOf(CityLot lot, CityScene scene, float inside)
        {
            float local = scene.Stage + (_config.stageCenter * (inside - _config.stageCenterFrom));
            local += (_config.stageNode * lot.Node) - (_config.stageJitter * lot.AgeRoll);
            return Mathf.Clamp(Mathf.FloorToInt(local), 0, StageTop);
        }

        private float DenseOf(CityLot lot, CityScene scene, float inside)
        {
            float level = _config.levelBase + (_config.levelGain * scene.Level);
            float edge = Mathf.Pow(inside, _config.edgePower) + (_config.centerGain * lot.Center * Mathf.Sqrt(inside));
            return (lot.Weight * level * edge) + (_config.nodeGain * lot.Node * inside * scene.Level);
        }

        private LotPlan Big(CityLot lot, CityScene scene, float dense, int stage)
        {
            if (dense > _config.towerFrom + (_config.towerSpan * lot.SizeRoll))
            {
                float size = Mathf.Lerp(_config.towerLow, _config.towerHigh, dense) * (0.72f + (0.6f * lot.LookRoll));
                float height = size * (1f + (_config.towerStage * Mathf.Max(0, stage - 1)));
                bool isFarm =
                    scene.FarmTier >= _config.farmTier
                    && stage > 1
                    && CityHash.At(lot.Spot, FarmSalt) < FarmShare;
                return new LotPlan(isFarm ? LotUse.Farm : LotUse.Tower, stage, height);
            }

            if (dense > _config.midFrom + (_config.midSpan * lot.SizeRoll))
            {
                float height = _config.midLow + (_config.midGain * dense) + (_config.houseHigh * lot.LookRoll);
                return new LotPlan(LotUse.Mid, stage, height);
            }

            bool isGrove = stage >= GroveStage && lot.SizeRoll > _config.groveFrom;
            LotUse calm = stage >= EcoStage ? LotUse.Eco : LotUse.House;
            return new LotPlan(isGrove ? LotUse.Park : calm, stage, HouseHeight(lot));
        }

        private LotPlan Small(CityLot lot, float inside, int stage)
        {
            float fill = _config.fillBase + (_config.fillGain * Mathf.Sqrt(inside));
            bool isGrove = stage >= GroveStage && lot.SizeRoll > _config.groveFrom;
            LotUse use = lot.SizeRoll > fill || isGrove ? LotUse.Garden : LotUse.House;
            return new LotPlan(use, stage, HouseHeight(lot));
        }

        private float HouseHeight(CityLot lot) => Mathf.Lerp(_config.houseLow, _config.houseHigh, lot.LookRoll);
    }
}
