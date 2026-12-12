using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class CityLink
    {
        private const float RollQuantum = 100f;
        private const float Epsilon = 0.0001f;

        private readonly List<Vector2> _seaRuns = new List<Vector2>();

        public CityLink(string countryId, Vector3 start, Vector3 end, float importance)
        {
            CountryId = countryId;
            Start = new Vector3(start.x, 0f, start.z);
            End = new Vector3(end.x, 0f, end.z);
            Length = Vector3.Distance(Start, End);
            Direction = (End - Start) / Mathf.Max(Length, 0.0001f);
            Importance = importance;
            Roll = PropHash.Unit(
                Mathf.RoundToInt(start.x * RollQuantum),
                Mathf.RoundToInt(start.z * RollQuantum),
                Mathf.RoundToInt(end.x * RollQuantum)
            );
        }

        public string CountryId { get; }
        public Vector3 Start { get; }
        public Vector3 End { get; }
        public float Length { get; }
        public Vector3 Direction { get; }
        public float Importance { get; }
        public float Roll { get; }
        public int Rank { get; set; }
        public bool IsAnalyzed { get; set; }
        public bool IsValid { get; set; }

        public void AddSeaRun(float first, float last)
        {
            _seaRuns.Add(new Vector2(first, last));
        }

        public bool InSea(float along)
        {
            foreach (Vector2 run in _seaRuns)
            {
                if (along >= run.x && along <= run.y)
                {
                    return true;
                }
            }

            return false;
        }

        public bool Clip(Rect box, out Vector2 range)
        {
            range = new Vector2(0f, Length);
            return ClipAxis(Start.x, Direction.x, new Vector2(box.xMin, box.xMax), ref range)
                && ClipAxis(Start.z, Direction.z, new Vector2(box.yMin, box.yMax), ref range);
        }

        private static bool ClipAxis(float origin, float step, Vector2 span, ref Vector2 range)
        {
            if (Mathf.Abs(step) < Epsilon)
            {
                return origin >= span.x && origin <= span.y;
            }

            float first = (span.x - origin) / step;
            float second = (span.y - origin) / step;
            range.x = Mathf.Max(range.x, Mathf.Min(first, second));
            range.y = Mathf.Min(range.y, Mathf.Max(first, second));
            return range.x <= range.y;
        }
    }
}
