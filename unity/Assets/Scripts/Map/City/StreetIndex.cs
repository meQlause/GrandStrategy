using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class StreetIndex
    {
        private const float Cell = 0.03f;

        private readonly Dictionary<Vector2Int, List<Mark>> _marks = new Dictionary<Vector2Int, List<Mark>>();
        private readonly float _parallel;

        public StreetIndex(float parallel)
        {
            _parallel = parallel;
        }

        public void Add(CityStreet street)
        {
            for (int index = 0; index < street.Line.Count; index++)
            {
                Vector2 spot = street.Line[index];
                Vector2Int key = KeyOf(spot);
                if (!_marks.TryGetValue(key, out List<Mark> list))
                {
                    list = new List<Mark>();
                    _marks[key] = list;
                }

                list.Add(new Mark(spot, CityLine.HeadingAt(street.Line, index), street.Kind));
            }
        }

        public bool IsClose(Vector2 spot, Vector2 heading, float reach, StreetKind least)
        {
            int span = Mathf.CeilToInt(reach / Cell);
            Vector2Int middle = KeyOf(spot);
            for (int row = -span; row <= span; row++)
            {
                for (int col = -span; col <= span; col++)
                {
                    if (
                        _marks.TryGetValue(middle + new Vector2Int(col, row), out List<Mark> list)
                        && HasParallel(list, new Mark(spot, heading, least), reach)
                    )
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private bool HasParallel(List<Mark> list, Mark probe, float reach)
        {
            foreach (Mark mark in list)
            {
                if (
                    mark.Kind >= probe.Kind
                    && (mark.Spot - probe.Spot).sqrMagnitude < reach * reach
                    && Mathf.Abs(Vector2.Dot(mark.Heading, probe.Heading)) > _parallel
                )
                {
                    return true;
                }
            }

            return false;
        }

        private static Vector2Int KeyOf(Vector2 spot)
        {
            return new Vector2Int(Mathf.FloorToInt(spot.x / Cell), Mathf.FloorToInt(spot.y / Cell));
        }

        private readonly struct Mark
        {
            public Mark(Vector2 spot, Vector2 heading, StreetKind kind)
            {
                Spot = spot;
                Heading = heading;
                Kind = kind;
            }

            public Vector2 Spot { get; }
            public Vector2 Heading { get; }
            public StreetKind Kind { get; }
        }
    }
}
