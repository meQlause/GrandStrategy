using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class StreetGrower
    {
        private const float SideDelay = 0.01f;
        private const float PocketDelay = 0.05f;
        private const int LoopTail = 30;

        private readonly ICityGround _ground;
        private readonly CityStreetConfig _config;
        private readonly DirectionField _field;
        private readonly CitySeam _seam;
        private readonly List<CityStreet> _streets;
        private readonly StreetIndex _index;

        public StreetGrower(CityPlot plot, DirectionField field, IEnumerable<CityStreet> roads)
        {
            _ground = plot.Ground;
            _config = plot.Config.streets;
            _seam = plot.Seam;
            _field = field;
            _index = new StreetIndex(_config.parallel);
            _streets = roads.ToList();
            _streets.ForEach(_index.Add);
            Grow(StreetKind.Main, plot.Metro);
            Grow(StreetKind.Local, plot.Metro);
        }

        public List<CityStreet> Streets => _streets;

        private void Grow(StreetKind kind, Metro metro)
        {
            var seeds = new CityQueue<StreetSeed>();
            foreach (CityCenter center in metro.Centers)
            {
                seeds.Push(new StreetSeed(center.Spot, _field.Along(center.Spot, Vector2.right)), 0f);
            }

            Scatter(metro.Bounds, kind, seeds);
            foreach (CityStreet street in _streets)
            {
                Sow(street, kind, seeds);
            }

            while (seeds.TryPop(out StreetSeed seed, out _))
            {
                Vector2 heading = _field.Along(seed.Spot, seed.Heading);
                float gap = GapAt(seed.Spot, kind);
                if (!IsOpen(seed.Spot, kind) || _index.IsClose(seed.Spot, heading, gap * _config.startGap, kind))
                {
                    continue;
                }

                List<Vector2> line = Trace(seed.Spot, -heading, kind);
                line.Reverse();
                line.Add(seed.Spot);
                line.AddRange(Trace(seed.Spot, heading, kind));
                if (CityLine.LengthOf(line) >= gap * _config.minLength)
                {
                    Accept(new CityStreet(CityLine.Smooth(line, 2), kind), seeds);
                }
            }
        }

        private void Scatter(Rect bounds, StreetKind kind, CityQueue<StreetSeed> seeds)
        {
            float step = _config.pocketStep;
            for (int cell = 0; kind == StreetKind.Main && cell * step < bounds.width * bounds.height / step; cell++)
            {
                int wide = Mathf.CeilToInt(bounds.width / step);
                Vector2 spot = bounds.min + (new Vector2(cell % wide, cell / wide) * step);
                seeds.Push(new StreetSeed(spot, Vector2.right), _ground.CostAt(spot) + PocketDelay);
            }
        }

        private void Accept(CityStreet street, CityQueue<StreetSeed> seeds)
        {
            _streets.Add(street);
            _index.Add(street);
            Sow(street, street.Kind, seeds);
        }

        private void Sow(CityStreet street, StreetKind kind, CityQueue<StreetSeed> seeds)
        {
            float walked = 0f;
            float next = 0f;
            for (int index = 1; index < street.Line.Count; index++)
            {
                Vector2 spot = street.Line[index];
                Vector2 span = spot - street.Line[index - 1];
                walked += span.magnitude;
                float cost = _ground.CostAt(spot);
                if (walked < next || cost > _config.reachMax)
                {
                    continue;
                }

                float gap = GapAt(spot, kind);
                next = walked + (gap * 0.5f);
                Vector2 heading = span.normalized;
                Vector2 side = CityLine.Side(heading);
                seeds.Push(new StreetSeed(spot, side), cost);
                seeds.Push(new StreetSeed(spot - (side * gap), heading), cost + SideDelay);
                seeds.Push(new StreetSeed(spot + (side * gap), heading), cost + SideDelay);
            }
        }

        private List<Vector2> Trace(Vector2 start, Vector2 heading, StreetKind kind)
        {
            var line = new List<Vector2>();
            Vector2 spot = start;
            int most = kind == StreetKind.Local ? _config.maxLocal : _config.maxMain;
            for (int count = 0; count < most; count++)
            {
                heading = _field.Along(spot + (heading * (_config.step * 0.5f)), heading);
                spot += heading * _config.step;
                bool isLoop = line.Count > LoopTail && (line[line.Count - LoopTail] - spot).magnitude < StreetIndexGap;
                float stop = GapAt(spot, kind) * _config.stopGap;
                if (isLoop || !IsOpen(spot, kind) || _index.IsClose(spot, heading, stop, kind))
                {
                    break;
                }

                line.Add(spot);
            }

            return line;
        }

        private float StreetIndexGap => _config.localGapNear;

        private float GapAt(Vector2 spot, StreetKind kind)
        {
            if (kind != StreetKind.Local)
            {
                return _config.mainGap;
            }

            float part = Mathf.Clamp01(_ground.CostAt(spot) / _config.gapReach);
            return Mathf.Lerp(_config.localGapNear, _config.localGapFar, part);
        }

        private bool IsOpen(Vector2 spot, StreetKind kind)
        {
            float steep = kind == StreetKind.Local ? _config.steepLocal : _config.steepMain;
            return _ground.CoastAt(spot) > _config.shore
                && _ground.CostAt(spot) < _config.reachMax
                && _seam.IsInside(spot)
                && CitySlope.SteepAt(_ground, spot) < steep;
        }

        private readonly struct StreetSeed
        {
            public StreetSeed(Vector2 spot, Vector2 heading)
            {
                Spot = spot;
                Heading = heading;
            }

            public Vector2 Spot { get; }
            public Vector2 Heading { get; }
        }
    }
}
