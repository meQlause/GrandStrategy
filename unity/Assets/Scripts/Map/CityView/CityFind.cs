using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class CityFind
    {
        public List<CityStreet> Streets { get; } = new List<CityStreet>();
        public List<CityHouse> Houses { get; } = new List<CityHouse>();
        public float[] Widths { get; set; }

        public CityFind Copy()
        {
            var copy = new CityFind { Widths = Widths };
            copy.Streets.AddRange(Streets);
            copy.Houses.AddRange(Houses);
            return copy;
        }

        public void Clear()
        {
            Streets.Clear();
            Houses.Clear();
        }

        public float HalfOf(CityStreet street) => Widths[(int)street.Kind] * 0.5f;
    }

    internal readonly struct CityHouse
    {
        public CityHouse(CityLot lot, LotUse use)
        {
            Spot = lot.Spot;
            Axis = lot.Axis;
            Half = lot.Half;
            Roll = lot.AgeRoll;
            Use = use;
        }

        public Vector2 Spot { get; }
        public Vector2 Axis { get; }
        public float Half { get; }
        public float Roll { get; }
        public LotUse Use { get; }
    }
}
