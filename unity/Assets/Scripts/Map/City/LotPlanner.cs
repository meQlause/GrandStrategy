using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class LotPlanner
    {
        private const int ParkSalt = 54;
        private const int NodeSalt = 61;
        private const int Rays = 16;

        private readonly CityPlot _plot;
        private readonly CityLotConfig _config;
        private readonly CityDensityConfig _density;
        private readonly DirectionField _field;
        private readonly LotGrid _grid;
        private readonly List<CityLot> _lots = new List<CityLot>();

        public LotPlanner(CityPlot plot, DirectionField field, IReadOnlyList<CityStreet> streets)
        {
            _plot = plot;
            _field = field;
            _config = plot.Config.lots;
            _density = plot.Config.density;
            _grid = new LotGrid(plot.Metro.Bounds, _config.occupancy);
            foreach (CityStreet street in streets)
            {
                _grid.PaveStreet(street, HalfOf(street) + _config.roadPad);
            }

            List<CityStreet> open = streets.Where(item => item.Birth < plot.Config.streets.reachMax).ToList();
            foreach (CityStreet street in open.OrderByDescending(item => item.Kind).ThenBy(item => item.Birth))
            {
                Front(street, true);
            }

            foreach (CityStreet street in open.OrderBy(item => item.Birth))
            {
                Front(street, false);
            }

            Infill();
        }

        public List<CityLot> Lots => _lots;

        private float HalfOf(CityStreet street) => _plot.Config.streets.widths[(int)street.Kind] * 0.5f;

        private void Front(CityStreet street, bool isBig)
        {
            float half = isBig ? _config.bigHalf : _config.smallHalf;
            float total = CityLine.LengthOf(street.Line);
            for (int side = -1; side <= 1; side += 2)
            {
                var walk = new LineWalk(street.Line);
                float along = half;
                while (along < total - half)
                {
                    walk.MoveTo(along);
                    Vector2 outward = CityLine.Side(walk.Heading) * side;
                    Vector2 spot = walk.Spot + (outward * (HalfOf(street) + _config.setback + half));
                    bool isTaken = TryAdd(new CityLot(spot, walk.Heading * -side, half, isBig), 0f);
                    along += isTaken ? (half * 2f) + _config.gap : _config.slide;
                }
            }
        }

        private void Infill()
        {
            Rect bounds = _plot.Metro.Bounds;
            int count = Mathf.FloorToInt(bounds.width / _config.infillStep);
            for (int cell = 0; cell < count * count; cell++)
            {
                var slot = new Vector2((cell % count) + 0.5f, (cell / count) + 0.5f);
                Vector2 spot = bounds.min + (slot * _config.infillStep);
                if (!_grid.IsFree(spot) || !IsNearStreet(spot))
                {
                    continue;
                }

                Vector2 axis = _field.Along(spot, Vector2.right);
                if (!TryAdd(new CityLot(spot, axis, _config.bigHalf, true), _config.infillDelay))
                {
                    TryAdd(new CityLot(spot, axis, _config.smallHalf, false), _config.infillDelay);
                }
            }
        }

        private bool IsNearStreet(Vector2 spot)
        {
            for (int ray = 0; ray < Rays; ray++)
            {
                float reach = ray % 2 == 0 ? _config.infillNear : _config.infillFar;
                if (_grid.IsStreet(spot + (CityLine.Turn(ray * 2f * Mathf.PI / Rays) * reach)))
                {
                    return true;
                }
            }

            return false;
        }

        private bool TryAdd(CityLot lot, float delay)
        {
            if (!_grid.IsFree(lot.Spot) || !IsLevel(lot) || !_grid.TryTake(lot))
            {
                return false;
            }

            ICityGround ground = _plot.Ground;
            CityCenter center = _plot.Metro.Nearest(lot.Spot);
            float away = (center.Spot - lot.Spot).magnitude / _density.centerReach;
            lot.Cost = ground.CostAt(lot.Spot) + delay;
            lot.Seat = ground.SeatAt(lot.Spot);
            lot.Weight = _density.tierWeight[Mathf.Min(center.Tier, _density.tierWeight.Length - 1)];
            lot.Center = Mathf.Exp(-away * away);
            float node = CityHash.Noise(lot.Spot * _density.nodeScale, NodeSalt);
            lot.Node = CityHash.Rise(_density.nodeFrom, 1f, node);
            lot.IsPark = lot.IsBig && CityHash.Noise(lot.Spot * _config.parkScale, ParkSalt) > _config.parkFrom;
            _lots.Add(lot);
            return true;
        }

        private bool IsLevel(CityLot lot)
        {
            lot.Low = float.MaxValue;
            lot.High = 0f;
            for (int corner = 0; corner < 4; corner++)
            {
                Vector2 spot = lot.Corner(corner);
                if (_plot.Ground.CoastAt(spot) < _config.shore)
                {
                    return false;
                }

                float height = Mathf.Max(0f, _plot.Ground.HeightAt(spot));
                lot.Low = Mathf.Min(lot.Low, height);
                lot.High = Mathf.Max(lot.High, height);
            }

            return lot.High - lot.Low < (lot.IsBig ? _config.bigSpan : _config.smallSpan)
                && _plot.Seam.IsInside(lot.Spot);
        }
    }

    internal sealed class LineWalk
    {
        private readonly List<Vector2> _line;
        private int _index = 1;
        private float _passed;

        public LineWalk(List<Vector2> line)
        {
            _line = line;
        }

        public Vector2 Spot { get; private set; }
        public Vector2 Heading { get; private set; }

        public void MoveTo(float along)
        {
            Vector2 span = _line[_index] - _line[_index - 1];
            while (_index < _line.Count - 1 && _passed + span.magnitude < along)
            {
                _passed += span.magnitude;
                _index++;
                span = _line[_index] - _line[_index - 1];
            }

            Heading = span.normalized;
            Spot = _line[_index - 1] + (Heading * (along - _passed));
        }
    }
}
