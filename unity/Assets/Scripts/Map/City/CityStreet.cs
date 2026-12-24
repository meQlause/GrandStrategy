using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal enum StreetKind
    {
        Local,
        Main,
        Trunk,
    }

    internal sealed class CityStreet
    {
        public CityStreet(List<Vector2> line, StreetKind kind)
        {
            Line = line;
            Kind = kind;
        }

        public List<Vector2> Line { get; }
        public StreetKind Kind { get; }
        public CityRoute Route { get; set; }
        public float[] Costs { get; private set; }
        public float Birth { get; private set; }

        public void Measure(ICityGround ground)
        {
            Costs = new float[Line.Count];
            Birth = float.MaxValue;
            for (int index = 0; index < Line.Count; index++)
            {
                Costs[index] = ground.CostAt(Line[index]);
                Birth = Mathf.Min(Birth, Costs[index]);
            }
        }
    }
}
