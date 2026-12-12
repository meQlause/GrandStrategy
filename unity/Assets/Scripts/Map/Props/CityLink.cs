using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class CityLink
    {
        private readonly List<Vector2> _seaRuns = new List<Vector2>();

        public CityLink(string countryId, Vector3 start, Vector3 end, float importance)
        {
            CountryId = countryId;
            Start = new Vector3(start.x, 0f, start.z);
            End = new Vector3(end.x, 0f, end.z);
            Length = Vector3.Distance(Start, End);
            Direction = (End - Start) / Mathf.Max(Length, 0.0001f);
            Importance = importance;
        }

        public string CountryId { get; }
        public Vector3 Start { get; }
        public Vector3 End { get; }
        public float Length { get; }
        public Vector3 Direction { get; }
        public float Importance { get; }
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

        public float DistanceTo(Vector3 point)
        {
            float along = Mathf.Clamp(Vector3.Dot(point - Start, Direction), 0f, Length);
            Vector3 nearest = Start + Direction * along;
            float deltaX = point.x - nearest.x;
            float deltaZ = point.z - nearest.z;
            return Mathf.Sqrt(deltaX * deltaX + deltaZ * deltaZ);
        }
    }
}
