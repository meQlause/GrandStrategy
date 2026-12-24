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
        private const float LotPad = 0.001f;
        private const float StiffShare = 0.2f;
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

            Resize(lens);
            int count = Mathf.RoundToInt(Mathf.Lerp(Config.least, Config.most, Scene.Case.Severity));
            for (int index = 0; index < count && TrySlot(index, count, out CrisisSlot slot); index++)
            {
                float wide = IsBuilt ? LotPad : Config.pad * lens.SquareHead;
                pads.Add(new Vector3(slot.Spot.x, slot.Spot.y, wide));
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
            for (int index = 0; index < count && TrySlot(index, Mathf.Max(laid, count), out CrisisSlot slot); index++)
            {
                float grown = shown * Mathf.Clamp01(amount - index);
                Show(index, slot, (IsBuilt ? slot.Half * 2f * Config.size : size) * grown, lens.Time);
            }
        }

        private void Show(int index, CrisisSlot slot, float size, float time)
        {
            bool isShore = Config.layout == ShoreLayout;
            float coast = Tools.Places.CoastGap(slot.Spot);
            bool isWet = Config.layout != "center" && coast <= 0f;
            if (Config.models.Length > 0 && !isWet && (!isShore || coast <= ShoreReach))
            {
                Tools.Draw.Add(Model(index), PoseOf(index, slot, size, time), Side());
            }
        }

        private CrisisPose PoseOf(int index, CrisisSlot slot, float size, float time)
        {
            Vector3 ground = Tools.Places.Ground(slot.Spot);
            float phase = Noise(index, 11) * Mathf.PI * 2f;
            float hop = IsCrowd ? Mathf.Abs(Mathf.Sin(time * Config.rate * Mathf.PI + phase)) * HopShare * size : 0f;
            float own = size * (1f + (Noise(index, 13) - 0.5f) * SizeSpread);
            return new CrisisPose
            {
                Spot = ground + Vector3.up * (hop + PadLift * 4f),
                Hop = hop,
                Size = own,
                Yaw = YawOf(index, slot.Heading),
                Roll = IsCrowd ? Mathf.Sin(time * Config.rate + phase) * SwayDegrees : 0f,
                IsShaded = true,
            };
        }

        private float YawOf(int index, Vector2 heading)
        {
            float jitter = (Noise(index, 19) - 0.5f) * (Config.isFacing ? 40f : 360f);
            switch (Config.layout)
            {
                case "cordon":
                    return CrisisPose.YawFacing(heading) + jitter * StiffShare;
                case "houses":
                case "rows":
                    return CrisisPose.YawAlong(heading) + jitter * StiffShare * StiffShare;
                default:
                    float free = Config.isLandmark ? jitter * StiffShare * StiffShare : jitter;
                    return Config.isFacing ? CrisisPose.YawFacing(heading) + jitter : free;
            }
        }
    }
}
