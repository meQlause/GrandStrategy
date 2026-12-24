using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class NaturePainter
    {
        private const int CoverSalt = 4;
        private const int SizeSalt = 5;
        private const int ColorSalt = 6;
        private const float CityEdge = -0.02f;
        private const float Sink = 0.001f;
        private const float Tall = 1.75f;
        private const float LoneSize = 0.75f;

        private readonly ICityGround _ground;
        private readonly CityNatureConfig _config;
        private readonly NatureGround _nature;
        private readonly CityJob _job;

        public NaturePainter(ICityGround ground, CityNatureConfig config, NatureGround nature, CityJob job)
        {
            _ground = ground;
            _config = config;
            _nature = nature;
            _job = job;
        }

        public void Paint()
        {
            _job.Mesh.Stamp = 0f;
            _job.Mesh.Skin = CitySkin.Plain;
            float step = _job.IsLite ? _config.treeStepLite : _config.treeStepFull;
            Rect window = _job.Window;
            for (int row = Mathf.FloorToInt(window.yMin / step); row < Mathf.FloorToInt(window.yMax / step); row++)
            {
                for (int col = Mathf.FloorToInt(window.xMin / step); col < Mathf.FloorToInt(window.xMax / step); col++)
                {
                    var offset = new Vector2(CityHash.Unit(col, row, 1), CityHash.Unit(col, row, 2));
                    Vector2 spot = (new Vector2(col, row) + offset) * step;
                    Grow(spot, CityHash.Unit(col, row, 3));
                }
            }
        }

        private void Grow(Vector2 spot, float roll)
        {
            if (_ground.CoastAt(spot) < _config.shore || !_job.TryScene(_ground.SeatAt(spot), out CityScene scene))
            {
                return;
            }

            float cover = CoverAt(spot, scene);
            bool isOpen = roll < cover && scene.Inside(_ground.CostAt(spot)) < CityEdge && !_nature.IsRoad(spot);
            if (!isOpen || CitySlope.SteepAt(_ground, spot) > _config.steepMax || _job.IsKept(spot, 0f))
            {
                return;
            }

            float size = Mathf.Lerp(_config.treeLow, _config.treeHigh, CityHash.At(spot, SizeSalt));
            size *= cover < _config.coverFrom * 0.5f ? LoneSize : 1f;
            Color32 color = _job.PaletteOf(scene).Find("wood", CityHash.At(spot, ColorSalt));
            Vector3 root = CityMesh.Raise(spot, Mathf.Max(0f, _ground.HeightAt(spot)) - Sink);
            if (_job.IsLite)
            {
                CityForms.Cone(_job.Mesh, root, new Vector2(size, size * Tall) * 1.25f, color);
                return;
            }

            CityForms.Tree(_job.Mesh, root, new Vector2(size, size * Tall), color);
        }

        private float CoverAt(Vector2 spot, CityScene scene)
        {
            Vector2 cover = _ground.CoverAt(spot);
            float wood = cover.x * (1f - _nature.ClearAt(spot, scene));
            wood += (CityHash.Noise(spot * _config.noiseScale, CoverSalt) - 0.5f) * _config.coverNoise;
            float lone = _config.loneShare + (_config.loneCrop * Mathf.Min(1f, cover.x + cover.y));
            return Mathf.Max(CityHash.Rise(_config.coverFrom, _config.coverTo, wood), lone);
        }
    }
}
