using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class DirectionField
    {
        private const float Folds = 4f;

        private readonly ICityGround _ground;
        private readonly CityFieldConfig _config;
        private readonly Metro _metro;
        private readonly int _width;
        private Vector2[] _axes;

        public DirectionField(ICityGround ground, CityFieldConfig config, Metro metro, IReadOnlyList<CityStreet> roads)
        {
            _ground = ground;
            _config = config;
            _metro = metro;
            _width = Mathf.CeilToInt(metro.Bounds.width / config.cell) + 1;
            Vector3[] marks = RoadMarks(roads);
            _axes = new Vector2[_width * _width];
            for (int cell = 0; cell < _axes.Length; cell++)
            {
                _axes[cell] = AxisAt(cell, marks[cell]);
            }

            for (int pass = 0; pass < config.blur; pass++)
            {
                _axes = Blur();
            }
        }

        public Vector2 Along(Vector2 spot, Vector2 like)
        {
            Vector2 axis = Sample(spot);
            Vector2 main = CityLine.Turn(Mathf.Atan2(axis.y, axis.x) / Folds);
            Vector2 cross = CityLine.Side(main);
            float first = Vector2.Dot(main, like);
            float second = Vector2.Dot(cross, like);
            return Mathf.Abs(first) >= Mathf.Abs(second) ? main * Mathf.Sign(first) : cross * Mathf.Sign(second);
        }

        private Vector2 SpotOf(int cell)
        {
            return _metro.Bounds.min + (new Vector2(cell % _width, cell / _width) * _config.cell);
        }

        private Vector2 AxisAt(int cell, Vector3 road)
        {
            Vector2 spot = SpotOf(cell);
            float shore = Mathf.Max(0f, _ground.CoastAt(spot)) / _config.shoreReach;
            Vector2 rise = CitySlope.Rise(_ground, spot, _config.probe);
            float pull = _config.shoreWeight * Mathf.Exp(-shore);
            Vector2 axis = Fold(CitySlope.Inland(_ground, spot, _config.probe), pull);
            axis += Fold(rise, Mathf.Min(_config.slopeMax, rise.magnitude * _config.slopeWeight));
            axis += Fold(new Vector2(road.x, road.y), _config.roadWeight * Mathf.Exp(-road.z / _config.roadReach));
            foreach (CityCenter center in _metro.Centers)
            {
                Vector2 offset = spot - center.Spot;
                axis += Fold(offset, _config.centerWeight * Mathf.Exp(-offset.magnitude / _config.centerReach));
            }

            float away = (spot - _metro.Spot).magnitude / _config.gridReach;
            return axis + Fold(CityLine.Turn(_metro.GridAngle), _config.gridWeight * Mathf.Exp(-away));
        }

        private static Vector2 Fold(Vector2 heading, float weight)
        {
            float angle = Mathf.Atan2(heading.y, heading.x) * Folds;
            return CityLine.Turn(angle) * (heading.sqrMagnitude > 0f ? weight : 0f);
        }

        private Vector3[] RoadMarks(IReadOnlyList<CityStreet> roads)
        {
            var marks = new Vector3[_width * _width];
            for (int cell = 0; cell < marks.Length; cell++)
            {
                marks[cell] = new Vector3(1f, 0f, float.MaxValue);
            }

            int span = Mathf.CeilToInt(_config.roadReach * Folds / _config.cell);
            foreach (CityStreet road in roads)
            {
                for (int index = 0; index < road.Line.Count; index++)
                {
                    Stamp(marks, road.Line[index], CityLine.HeadingAt(road.Line, index), span);
                }
            }

            return marks;
        }

        private void Stamp(Vector3[] marks, Vector2 spot, Vector2 heading, int span)
        {
            Vector2 local = (spot - _metro.Bounds.min) / _config.cell;
            int middleX = Mathf.RoundToInt(local.x);
            int middleY = Mathf.RoundToInt(local.y);
            for (int row = Mathf.Max(0, middleY - span); row <= Mathf.Min(_width - 1, middleY + span); row++)
            {
                for (int col = Mathf.Max(0, middleX - span); col <= Mathf.Min(_width - 1, middleX + span); col++)
                {
                    int cell = (row * _width) + col;
                    float gap = (new Vector2(col, row) - local).magnitude * _config.cell;
                    marks[cell] = gap < marks[cell].z ? new Vector3(heading.x, heading.y, gap) : marks[cell];
                }
            }
        }

        private Vector2[] Blur()
        {
            var next = new Vector2[_axes.Length];
            for (int cell = 0; cell < next.Length; cell++)
            {
                Vector2 sum = Vector2.zero;
                for (int side = 0; side < 9; side++)
                {
                    int col = Mathf.Clamp((cell % _width) + (side % 3) - 1, 0, _width - 1);
                    int row = Mathf.Clamp((cell / _width) + (side / 3) - 1, 0, _width - 1);
                    sum += _axes[(row * _width) + col];
                }

                next[cell] = sum / 9f;
            }

            return next;
        }

        private Vector2 Sample(Vector2 spot)
        {
            Vector2 local = (spot - _metro.Bounds.min) / _config.cell;
            int col = Mathf.Clamp((int)local.x, 0, _width - 2);
            int row = Mathf.Clamp((int)local.y, 0, _width - 2);
            int cell = (row * _width) + col;
            float partX = Mathf.Clamp01(local.x - col);
            Vector2 low = Vector2.Lerp(_axes[cell], _axes[cell + 1], partX);
            Vector2 high = Vector2.Lerp(_axes[cell + _width], _axes[cell + _width + 1], partX);
            return Vector2.Lerp(low, high, Mathf.Clamp01(local.y - row));
        }
    }
}
