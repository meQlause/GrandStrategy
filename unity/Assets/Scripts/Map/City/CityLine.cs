using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal static class CityLine
    {
        public static Vector2 Side(Vector2 heading) => new Vector2(-heading.y, heading.x);

        public static Vector2 Turn(float angle) => new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));

        public static Vector2 HeadingAt(IReadOnlyList<Vector2> line, int index)
        {
            Vector2 before = line[Mathf.Max(index - 1, 0)];
            return (line[Mathf.Min(index + 1, line.Count - 1)] - before).normalized;
        }

        public static List<Vector2> Smooth(List<Vector2> line, int passes)
        {
            List<Vector2> current = line;
            for (int pass = 0; pass < passes && current.Count > 2; pass++)
            {
                var next = new List<Vector2>(current.Count) { current[0] };
                for (int index = 1; index < current.Count - 1; index++)
                {
                    next.Add((current[index - 1] + (current[index] * 2f) + current[index + 1]) * 0.25f);
                }

                next.Add(current[current.Count - 1]);
                current = next;
            }

            return current;
        }

        public static List<Vector2> Resample(List<Vector2> line, float step)
        {
            var result = new List<Vector2> { line[0] };
            float need = step;
            for (int index = 1; index < line.Count; index++)
            {
                Vector2 span = line[index] - line[index - 1];
                float length = span.magnitude;
                for (; need <= length; need += step)
                {
                    result.Add(line[index - 1] + (span * (need / length)));
                }

                need -= length;
            }

            Vector2 last = line[line.Count - 1];
            if ((result[result.Count - 1] - last).magnitude > step * 0.3f)
            {
                result.Add(last);
            }

            return result;
        }

        public static float LengthOf(IReadOnlyList<Vector2> line)
        {
            float length = 0f;
            for (int index = 1; index < line.Count; index++)
            {
                length += (line[index] - line[index - 1]).magnitude;
            }

            return length;
        }
    }
}
