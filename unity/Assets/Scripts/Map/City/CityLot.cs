using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class CityLot
    {
        private const int SizeSalt = 51;
        private const int AgeSalt = 52;
        private const int LookSalt = 53;

        public CityLot(Vector2 spot, Vector2 axis, float half, bool isBig)
        {
            Spot = spot;
            Axis = axis;
            Half = half;
            IsBig = isBig;
            SizeRoll = CityHash.At(spot, SizeSalt);
            AgeRoll = CityHash.At(spot, AgeSalt);
            LookRoll = CityHash.At(spot, LookSalt);
        }

        public Vector2 Spot { get; }
        public Vector2 Axis { get; }
        public float Half { get; }
        public bool IsBig { get; }
        public float SizeRoll { get; }
        public float AgeRoll { get; }
        public float LookRoll { get; }
        public float Cost { get; set; }
        public int Seat { get; set; }
        public float Weight { get; set; }
        public float Center { get; set; }
        public float Node { get; set; }
        public bool IsPark { get; set; }
        public float Low { get; set; }
        public float High { get; set; }

        public Vector2 Corner(int index)
        {
            float along = index == 0 || index == 3 ? -Half : Half;
            float across = index < 2 ? -Half : Half;
            return Spot + (Axis * along) + (CityLine.Side(Axis) * across);
        }
    }
}
