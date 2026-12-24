using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class CrisisStandPart : CrisisPart
    {
        private const float SizeSpread = 0.2f;
        private const float HopShare = 0.17f;
        private const float SwayDegrees = 7f;
        private const float PadLift = 0.0006f;
        private const string ShoreLayout = "shore";
        private const float ShoreReach = 0.17f;

        public CrisisStandPart(CrisisPartConfig config, CrisisScene scene, CrisisTools tools)
            : base(config, scene, tools) { }

        private bool IsCrowd => Config.rate > 0f;

        public override void Reserve(CrisisLens lens, List<Vector3> pads)
        {
            if (Config.pad <= 0f || Presence <= 0f)
            {
                return;
            }

            int count = Mathf.RoundToInt(Mathf.Lerp(Config.least, Config.most, Scene.Case.Severity));
            for (int index = 0; index < count; index++)
            {
                Vector2 spot = SpotOf(index, count);
                pads.Add(new Vector3(spot.x, spot.y, Config.pad * lens.SquareHead));
            }
        }

        protected override void Step(CrisisLens lens)
        {
            float shown = Config.isLandmark ? lens.Landmarks : lens.People;
            float amount = Amount();
            int wanted = Mathf.CeilToInt(amount);
            if (shown <= 0f || wanted == 0)
            {
                return;
            }

            int count = IsCrowd ? Tools.Budget.Take(wanted) : wanted;
            int laid = Mathf.RoundToInt(Mathf.Lerp(Config.least, Config.most, Scene.Case.Severity));
            float least = Config.isLandmark ? Config.points * lens.UnitsPerPoint : 0f;
            float size = Mathf.Max(lens.Head * Config.size, least);
            for (int index = 0; index < count; index++)
            {
                float grown = Mathf.Clamp01(amount - index);
                Show(index, SpotOf(index, Mathf.Max(laid, count)), size * shown * grown, lens.Time);
            }
        }

        private Vector2 SpotOf(int index, int count)
        {
            Vector2 local = CrisisLayouts.Slot(Config, index, count, Scene.Seed) * Unit;
            return (Config.layout == "arc" ? Scene.Spot : Middle) + local;
        }

        private void Show(int index, Vector2 spot, float size, float time)
        {
            bool isShore = Config.layout == ShoreLayout;
            float coast = Tools.Places.CoastGap(spot);
            if ((Config.layout != "center" && coast <= 0f) || (isShore && coast > ShoreReach))
            {
                return;
            }

            Vector3 ground = Tools.Places.Ground(spot);
            if (Config.pad > 0f && Config.padModel.Length > 0)
            {
                var pad = new CrisisPose { Spot = ground + Vector3.up * PadLift, Yaw = Noise(index, 23) * 360f };
                pad.Size = Config.pad * Mathf.Min(Unit, size);
                Tools.Draw.Add(Config.padModel, pad);
            }

            if (Config.models.Length > 0)
            {
                Tools.Draw.Add(Model(index), PoseOf(index, ground, size, time), Side());
            }
        }

        private CrisisPose PoseOf(int index, Vector3 ground, float size, float time)
        {
            float phase = Noise(index, 11) * Mathf.PI * 2f;
            float hop = IsCrowd ? Mathf.Abs(Mathf.Sin(time * Config.rate * Mathf.PI + phase)) * HopShare * size : 0f;
            float own = size * (1f + (Noise(index, 13) - 0.5f) * SizeSpread);
            return new CrisisPose
            {
                Spot = ground + Vector3.up * (hop + PadLift * 4f),
                Hop = hop,
                Size = own,
                Yaw = YawOf(index, new Vector2(ground.x, ground.z)),
                Roll = IsCrowd ? Mathf.Sin(time * Config.rate + phase) * SwayDegrees : 0f,
                IsShaded = true,
            };
        }

        private float YawOf(int index, Vector2 spot)
        {
            float jitter = (Noise(index, 19) - 0.5f) * (Config.isFacing ? 40f : 360f);
            return Config.isFacing ? CrisisPose.YawFacing(Scene.Spot - spot) + jitter : FreeYaw(jitter);
        }

        private float FreeYaw(float jitter) => Config.layout == "rows" || Config.isLandmark ? jitter * 0.04f : jitter;
    }
}
