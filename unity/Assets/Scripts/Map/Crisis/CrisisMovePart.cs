using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class CrisisMovePart : CrisisPart
    {
        private const float LaneGap = 0.42f;
        private const float DriveLane = 0.62f;
        private const float StepHop = 0.08f;
        private const float StepRate = 3.2f;
        private const float Clumps = 0.34f;
        private const float EndShare = 0.12f;
        private const float RoadLift = 0.0034f;

        public CrisisMovePart(CrisisPartConfig config, CrisisScene scene, CrisisTools tools)
            : base(config, scene, tools) { }

        private bool IsDriving => Config.layout == "drive";

        protected override void Step(CrisisLens lens)
        {
            float amount = Amount();
            int lines = Scene.Lines.Count;
            if (lens.People <= 0f || amount <= 0f || lines == 0)
            {
                return;
            }

            int wanted = Mathf.CeilToInt(amount);
            int count = IsDriving ? wanted : Tools.Budget.Take(wanted);
            for (int index = 0; index < count; index++)
            {
                WarLine line = Scene.Lines[index % lines];
                float grown = Mathf.Clamp01(amount - index) * lens.People;
                if (IsDriving)
                {
                    Drive(line, index, lens, grown);
                }
                else
                {
                    Walk(line, index, lens, grown);
                }
            }
        }

        private void Walk(WarLine line, int index, CrisisLens lens, float grown)
        {
            int lanes = Mathf.Max(1, Mathf.RoundToInt(Config.arc));
            float spacing = line.Length / Mathf.Max(1f, Mathf.Ceil(Config.most / (float)Scene.Lines.Count / lanes));
            int own = index / Scene.Lines.Count;
            float place = own / lanes * spacing + Noise(index, 31) * spacing * Clumps;
            float share = Mathf.Repeat(place + lens.Time * Mathf.Abs(Config.speed) * Unit, line.Length) / line.Length;
            float along = Config.speed < 0f ? 1f - share : share;
            Vector2 heading = line.Heading(along * line.Length, Unit) * (Config.speed < 0f ? -1f : 1f);
            float lane = (own % lanes - (lanes - 1) * 0.5f) * LaneGap + (Noise(index, 37) - 0.5f) * 0.2f;
            Vector2 spot = line.Point(along * line.Length) + CityLine.Side(heading) * (lane * lens.Head);
            float hop = Mathf.Abs(Mathf.Sin(lens.Time * StepRate * Mathf.PI + index)) * StepHop * lens.Head;
            float ends = Mathf.Clamp01(Mathf.Min(share, 1f - share) / EndShare);
            var pose = new CrisisPose
            {
                Spot = Tools.Places.Ground(spot, RoadLift + hop),
                Hop = hop,
                Size = lens.Head * Config.size * grown * ends,
                Yaw = CrisisPose.YawFacing(heading) + (Noise(index, 41) - 0.5f) * 30f,
                Roll = Mathf.Sin(lens.Time * StepRate * Mathf.PI + index) * 4f,
                IsShaded = true,
            };
            Tools.Draw.Add(Model(index), pose, Side());
        }

        private void Drive(WarLine line, int index, CrisisLens lens, float grown)
        {
            float cycle = lens.Time * Config.speed * Unit / line.Length + Noise(index, 43) * 2f;
            float share = Mathf.PingPong(cycle, 1f);
            float way = Mathf.Repeat(cycle, 2f) < 1f ? 1f : -1f;
            Vector2 heading = line.Heading(share * line.Length, Unit) * way;
            Vector2 lane = CityLine.Side(heading) * (-DriveLane * 0.5f * lens.Head);
            float ends = Mathf.Clamp01(Mathf.Min(share, 1f - share) / EndShare * 2f);
            var pose = new CrisisPose
            {
                Spot = Tools.Places.Ground(line.Point(share * line.Length) + lane, RoadLift),
                Size = lens.Head * Config.size * grown * ends,
                Yaw = CrisisPose.YawAlong(heading),
                IsShaded = true,
            };
            Tools.Draw.Add(Model(index), pose, Side());
        }
    }
}
