using UnityEngine;

namespace GS.Unity.Map
{
    internal static class CrisisLayouts
    {
        private const float GoldenAngle = 2.39996f;

        public static Vector2 Slot(CrisisPartConfig config, int index, int count, int seed)
        {
            float share = (index + 0.5f) / Mathf.Max(count, 1);
            switch (config.layout)
            {
                case "arc":
                    float angle = config.angle + (share - 0.5f) * config.arc;
                    return CityLine.Turn(angle * Mathf.Deg2Rad) * config.radius;
                case "rows":
                    return Row(config, index, count);
                case "scatter":
                case "shore":
                    return Around(index, seed) * Mathf.Lerp(config.inner, config.radius, PropHash.Unit(seed, index, 5));
                case "center":
                    return Vector2.zero;
                default:
                    return Disc(config, index, seed);
            }
        }

        private static Vector2 Disc(CrisisPartConfig config, int index, int seed)
        {
            float most = Mathf.Max(config.most, 1);
            float inner = config.inner * config.inner;
            float area = Mathf.Lerp(inner, config.radius * config.radius, (index + 0.5f) / most);
            float angle = index * GoldenAngle + PropHash.Unit(seed, index, 9) * 0.5f;
            return CityLine.Turn(angle) * Mathf.Sqrt(area);
        }

        private static Vector2 Around(int index, int seed)
        {
            float turn = (index * 0.618034f + PropHash.Unit(seed, index, 7) * 0.2f) % 1f;
            return CityLine.Turn(turn * Mathf.PI * 2f);
        }

        private static Vector2 Row(CrisisPartConfig config, int index, int count)
        {
            int across = Mathf.Max(1, Mathf.CeilToInt(Mathf.Sqrt(Mathf.Max(config.most, 1))));
            float step = config.radius * 2f / across;
            int rows = (Mathf.Max(count, 1) + across - 1) / across;
            float left = (index % across - (across - 1) * 0.5f) * step;
            float deep = (index / across - (rows - 1) * 0.5f) * step;
            return new Vector2(left, deep);
        }
    }
}
