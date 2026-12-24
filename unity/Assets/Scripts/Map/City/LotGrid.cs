using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class LotGrid
    {
        private const byte Street = 1;
        private const byte Lot = 2;
        private const float Density = 0.8f;

        private readonly byte[] _cells;
        private readonly Vector2 _corner;
        private readonly float _cell;
        private readonly int _width;

        public LotGrid(Rect bounds, float cell)
        {
            _corner = bounds.min;
            _cell = cell;
            _width = Mathf.CeilToInt(bounds.width / cell);
            _cells = new byte[_width * _width];
        }

        public void PaveStreet(CityStreet street, float half)
        {
            for (int index = 1; index < street.Line.Count; index++)
            {
                Vector2 start = street.Line[index - 1];
                Vector2 span = street.Line[index] - start;
                int count = (int)(span.magnitude / (_cell * Density)) + 1;
                for (int part = 0; part <= count; part++)
                {
                    PaveDisc(start + (span * (part / (float)count)), half, Street);
                }
            }
        }

        public bool IsStreet(Vector2 spot) => At(spot) == Street;

        public bool IsFree(Vector2 spot) => At(spot) == 0;

        public bool TryTake(CityLot lot)
        {
            if (!Visit(lot, false))
            {
                return false;
            }

            Visit(lot, true);
            return true;
        }

        private bool Visit(CityLot lot, bool isWrite)
        {
            Vector2 side = CityLine.Side(lot.Axis);
            int count = Mathf.CeilToInt(2f * lot.Half / (_cell * Density));
            for (int cell = 0; cell < (count + 1) * (count + 1); cell++)
            {
                float along = (2f * (cell % (count + 1)) / count) - 1f;
                float across = (2f * (cell / (count + 1)) / count) - 1f;
                Vector2 spot = lot.Spot + (((lot.Axis * along) + (side * across)) * lot.Half);
                if (isWrite)
                {
                    _cells[IndexOf(spot)] = Lot;
                }
                else if (At(spot) != 0)
                {
                    return false;
                }
            }

            return true;
        }

        private void PaveDisc(Vector2 spot, float radius, byte value)
        {
            Vector2 local = (spot - _corner) / _cell;
            float reach = radius / _cell;
            for (int row = (int)(local.y - reach); row <= (int)(local.y + reach); row++)
            {
                for (int col = (int)(local.x - reach); col <= (int)(local.x + reach); col++)
                {
                    bool isInside = col >= 0 && row >= 0 && col < _width && row < _width;
                    if (isInside && (new Vector2(col + 0.5f, row + 0.5f) - local).sqrMagnitude <= reach * reach)
                    {
                        _cells[(row * _width) + col] = value;
                    }
                }
            }
        }

        private byte At(Vector2 spot)
        {
            int index = IndexOf(spot);
            return index < 0 ? Street : _cells[index];
        }

        private int IndexOf(Vector2 spot)
        {
            int col = Mathf.FloorToInt((spot.x - _corner.x) / _cell);
            int row = Mathf.FloorToInt((spot.y - _corner.y) / _cell);
            return col < 0 || row < 0 || col >= _width || row >= _width ? -1 : (row * _width) + col;
        }
    }
}
