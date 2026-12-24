using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class VillagePainter
    {
        private const int SpotSalt = 101;
        private const int KeepSalt = 103;
        private const int SizeSalt = 107;
        private const int LaneSalt = 110;
        private const int LengthSalt = 120;
        private const int BendSalt = 130;
        private const int HomeSalt = 104;
        private const float Edge = 0.1f;
        private const float CityGap = -0.08f;
        private const float ShoreGap = 0.05f;
        private const float LaneLift = 0.0012f;
        private const float HomeGap = 0.0098f;
        private const float HomeSide = 0.0082f;
        private const float HomeBase = 0.0015f;
        private const float HomeSink = 0.004f;
        private const float HomeHeight = 0.0045f;
        private const int StageTop = 3;

        private readonly ICityGround _ground;
        private readonly CityNatureConfig _config;
        private readonly NatureGround _nature;
        private readonly CityJob _job;
        private readonly ShapeBuilder _shapes;
        private readonly List<Vector2> _taken = new List<Vector2>();

        public VillagePainter(ICityGround ground, CityFormConfig config, NatureGround nature, CityJob job)
        {
            _ground = ground;
            _config = config.nature;
            _nature = nature;
            _job = job;
            _shapes = new ShapeBuilder(config.shapes);
        }

        public void Paint()
        {
            _job.Mesh.Stamp = 0f;
            float step = _config.villageStep;
            Rect window = _job.Window;
            for (int row = Mathf.FloorToInt(window.yMin / step); row <= Mathf.FloorToInt(window.yMax / step); row++)
            {
                for (int col = Mathf.FloorToInt(window.xMin / step); col <= Mathf.FloorToInt(window.xMax / step); col++)
                {
                    var roll = new Vector2(CityHash.Unit(col, row, SpotSalt), CityHash.Unit(col, row, SpotSalt + 1));
                    var offset = new Vector2(Edge, Edge) + (roll * (1f - (2f * Edge)));
                    Vector2 spot = (new Vector2(col, row) + offset) * step;
                    if (window.Contains(spot) && TryFarm(spot, out CityScene scene, out float farm))
                    {
                        Settle(spot, scene, farm);
                    }
                }
            }
        }

        private bool TryFarm(Vector2 spot, out CityScene scene, out float farm)
        {
            farm = 0f;
            bool isLand = _job.TryScene(_ground.SeatAt(spot), out scene) && _ground.CoastAt(spot) > ShoreGap;
            if (!isLand || scene.Inside(_ground.CostAt(spot)) > CityGap || _nature.IsRoad(spot))
            {
                return false;
            }

            Vector2 cover = _ground.CoverAt(spot);
            float clear = _nature.ClearAt(spot, scene);
            farm = Mathf.Min(1f, (cover.y * 1.4f) + (cover.x * clear));
            float open = (_config.villageBase + ((1f - _config.villageBase) * farm)) * (1f - (cover.x * (1f - clear)));
            bool isCalm = CitySlope.SteepAt(_ground, spot) < _config.villageSteep && !_job.IsKept(spot, HomeGap);
            return isCalm && CityHash.At(spot, KeepSalt) < open * (1f - scene.Ruin);
        }

        private void Settle(Vector2 spot, CityScene scene, float farm)
        {
            _taken.Clear();
            float size = 0.35f + (0.9f * CityHash.At(spot, SizeSalt) * farm);
            int lanes = 2 + (int)(CityHash.At(spot, SizeSalt + 1) * 2.4f);
            float turn = CityHash.At(spot, SizeSalt + 2) * Mathf.PI;
            for (int index = 0; index < lanes; index++)
            {
                float angle = turn + (index * 2f * Mathf.PI / lanes);
                List<Vector2> lane = Walk(spot, angle + CityHash.At(spot, LaneSalt + index) - 0.5f, size, index);
                if (lane.Count > 2)
                {
                    _job.Mesh.Skin = CitySkin.Plain;
                    _job.Mesh.Color = _job.PaletteOf(scene).Find("path", 0f);
                    var ribbon = new RibbonShape(_ground) { Width = _config.laneWidth, Lift = LaneLift };
                    CityForms.Ribbon(_job.Mesh, lane, ribbon);
                    Line(lane, scene);
                }
            }
        }

        private List<Vector2> Walk(Vector2 spot, float angle, float size, int index)
        {
            var lane = new List<Vector2> { spot };
            int steps = 4 + (2 * (int)(CityHash.At(spot, LengthSalt + index) * _config.laneMax * size));
            Vector2 now = spot;
            for (int step = 0; step < steps; step++)
            {
                angle += (CityHash.At(now, BendSalt) - 0.5f) * _config.laneBend;
                now += CityLine.Turn(angle) * _config.laneStep;
                if (_ground.CoastAt(now) < _config.shore || CitySlope.SteepAt(_ground, now) > _config.villageSteep)
                {
                    break;
                }

                lane.Add(now);
            }

            return lane;
        }

        private void Line(List<Vector2> lane, CityScene scene)
        {
            for (int index = 1; index < lane.Count; index++)
            {
                Vector2 heading = CityLine.HeadingAt(lane, index);
                Put(lane[index] + (CityLine.Side(heading) * HomeSide), heading, scene);
                Put(lane[index] - (CityLine.Side(heading) * HomeSide), heading, scene);
            }
        }

        private void Put(Vector2 spot, Vector2 heading, CityScene scene)
        {
            float roll = CityHash.At(spot, HomeSalt);
            if (roll > _config.villageFill || _taken.Exists(item => (item - spot).sqrMagnitude < HomeGap * HomeGap))
            {
                return;
            }

            _taken.Add(spot);
            float height = Mathf.Max(0f, _ground.HeightAt(spot));
            var frame = new ShapeFrame
            {
                Role = "house",
                Stage = Mathf.Clamp(Mathf.FloorToInt(scene.Stage - _config.villageLag - roll), 0, StageTop),
                Pick = CityHash.At(spot, HomeSalt + 1),
                IsLite = _job.IsLite,
                Spot = spot,
                Axis = heading,
                Half = new Vector2(_config.villageHalf, _config.villageHalf * 0.82f),
                Low = height - HomeSink,
                Base = height + HomeBase,
                Height = HomeHeight,
                Palette = _job.PaletteOf(scene),
            };
            _job.Mesh.Base = height;
            _shapes.Build(_job.Mesh, frame);
        }
    }
}
