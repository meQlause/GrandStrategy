using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class SeaTownPainter
    {
        private const int KeyBase = 2000000;
        private const int ClumpSalt = 97;
        private const int PickSalt = 99;
        private const int BridgeSalt = 96;
        private const float RowStep = 0.866f;
        private const float LandReach = 0.07f;

        private readonly CityLayout _layout;
        private readonly CityJob _job;
        private readonly CitySeaConfig _config;
        private readonly ShapeBuilder _shapes;

        public SeaTownPainter(CityLayout layout, CityJob job, ShapeBuilder shapes)
        {
            _layout = layout;
            _job = job;
            _shapes = shapes;
            _config = layout.Plot.Config.sea;
        }

        public void Paint()
        {
            Rect window = _job.Window;
            float rise = _config.spacing * RowStep;
            var shown = new Dictionary<Vector2Int, Vector2>();
            for (int row = Mathf.FloorToInt(window.yMin / rise) - 1; row <= Mathf.CeilToInt(window.yMax / rise); row++)
            {
                int first = Mathf.FloorToInt(window.xMin / _config.spacing) - 1;
                for (int col = first; col <= Mathf.CeilToInt(window.xMax / _config.spacing); col++)
                {
                    var spot = new Vector2((col + (0.5f * (row & 1))) * _config.spacing, row * rise);
                    if (TryStage(spot, out CityScene scene))
                    {
                        shown[new Vector2Int(col, row)] = spot;
                        Raise(spot, scene);
                    }
                }
            }

            foreach (KeyValuePair<Vector2Int, Vector2> pair in shown)
            {
                Bridge(pair, shown);
            }
        }

        private bool TryStage(Vector2 spot, out CityScene scene)
        {
            scene = null;
            ICityGround ground = _layout.Plot.Ground;
            float coast = ground.CoastAt(spot);
            if (coast > -_config.near || coast < -_config.far || !_layout.Plot.Seam.IsOwn(spot))
            {
                return false;
            }

            Vector2 land = spot + (CitySlope.Inland(ground, spot, 0.03f) * (LandReach - coast));
            if (!_job.TryScene(ground.SeatAt(land), out scene) || scene.Stage < _config.stageFrom)
            {
                return false;
            }

            float inside = scene.Inside(ground.CostAt(land));
            float clump = CityHash.Noise(spot * _config.clumpScale, ClumpSalt);
            float want = ((scene.Stage - _config.stageFrom) * _config.stageGain) + (_config.edgeGain * inside);
            want += (coast + _config.near) * _config.depthCost;
            return scene.Level >= _config.levelFrom && inside > _config.insideFrom && clump < want;
        }

        private void Raise(Vector2 spot, CityScene scene)
        {
            if (!_job.Window.Contains(spot))
            {
                return;
            }

            int key = KeyBase + Mathf.RoundToInt(CityHash.At(spot, KeyBase) * KeyBase);
            _job.Mark(key, 1);
            var frame = new ShapeFrame
            {
                Role = "float",
                Stage = (int)scene.Stage,
                Pick = CityHash.At(spot, PickSalt),
                IsLite = _job.IsLite,
                Spot = spot,
                Axis = CityLine.Turn(Mathf.PI / 6f),
                Half = new Vector2(_config.size, _config.size) * _config.spacing,
                Low = -_config.height,
                Base = 0f,
                Height = _config.height,
                Palette = _job.PaletteOf(scene),
            };
            _shapes.Build(_job.Mesh, frame);
        }

        private void Bridge(KeyValuePair<Vector2Int, Vector2> pair, Dictionary<Vector2Int, Vector2> shown)
        {
            int odd = pair.Key.y & 1;
            var sides = new[] { new Vector2Int(1, 0), new Vector2Int(odd, 1), new Vector2Int(odd - 1, 1) };
            foreach (Vector2Int side in sides)
            {
                if (!shown.TryGetValue(pair.Key + side, out Vector2 other))
                {
                    continue;
                }

                Vector2 middle = (pair.Value + other) * 0.5f;
                bool isLaid = CityHash.At(middle, BridgeSalt) < _config.bridgeShare && _job.Window.Contains(middle);
                if (isLaid && _job.TryScene(SeatNear(middle), out CityScene scene))
                {
                    _job.Mesh.Stamp = 0f;
                    Color32 color = _job.PaletteOf(scene).Find("shell", 0f);
                    var deck = new DeckShape(_config.bridgeWidth, _config.height * 0.4f) { Top = color, Side = color };
                    deck.Lay(_job.Mesh, new[] { pair.Value, other }, index => _config.height * 0.3f);
                }
            }
        }

        private int SeatNear(Vector2 spot)
        {
            ICityGround ground = _layout.Plot.Ground;
            return ground.SeatAt(spot + (CitySlope.Inland(ground, spot, 0.03f) * (LandReach - ground.CoastAt(spot))));
        }
    }
}
