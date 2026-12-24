using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class CrisisZonePart : CrisisPart
    {
        private const float BareMark = -1f;
        private const float FloodMark = -2f;
        private const float TideMark = -3f;
        private const float AshShade = 0.72f;

        public CrisisZonePart(CrisisPartConfig config, CrisisScene scene, CrisisTools tools)
            : base(config, scene, tools) { }

        protected override void Step(CrisisLens lens)
        {
            float radius = Config.radius * ScaleOf();
            float power = Presence * Config.size * (Config.tone == "bare" ? lens.Landmarks : Scene.Power);
            Tools.Zones.Add(new Vector4(Middle.x, Middle.y, radius, Mark()), Tone(power));
        }

        private float ScaleOf()
        {
            switch (Config.layout)
            {
                case "city":
                    return Unit;
                case "world":
                    return 1f;
                default:
                    return Scene.Reach;
            }
        }

        private float Mark()
        {
            switch (Config.tone)
            {
                case "bare":
                case "mud":
                case "ash":
                    return BareMark;
                case "flood":
                    return FloodMark;
                case "tide":
                    return TideMark;
                default:
                    return Scene.Country;
            }
        }

        private Vector4 Tone(float power)
        {
            switch (Config.tone)
            {
                case "mud":
                    return new Vector4(power, power, 0f, 0f);
                case "ash":
                    return new Vector4(power, AshShade, 0f, 0f);
                case "night":
                    return new Vector4(0f, power, 0f, 0f);
                case "pale":
                    return new Vector4(0f, 0f, power, 0f);
                case "scorch":
                    return new Vector4(0f, 0f, 0f, power);
                default:
                    return new Vector4(power, 0f, 0f, 0f);
            }
        }
    }
}
