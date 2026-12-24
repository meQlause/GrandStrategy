using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class ShorePainter
    {
        private const float Below = 0.006f;
        private const float InlandProbe = 0.01f;
        private const float InlandReach = 0.05f;
        private const float SeatReach = 0.03f;
        private const float TreeInset = 0.0105f;

        private readonly CityLayout _layout;
        private readonly CityJob _job;
        private readonly CityShoreConfig _config;
        private readonly ICityGround _ground;

        public ShorePainter(CityLayout layout, CityJob job)
        {
            _layout = layout;
            _job = job;
            _config = layout.Plot.Config.shore;
            _ground = layout.Plot.Ground;
        }

        public void Paint()
        {
            _job.Mesh.Stamp = 0f;
            foreach (ShoreLine shore in _layout.Shores)
            {
                var run = new List<Vector2>();
                float top = 0f;
                foreach (Vector2 spot in shore.Line)
                {
                    Vector2 inland = CitySlope.Inland(_ground, spot, InlandProbe);
                    if (_job.Window.Contains(spot) && TryHeight(spot, inland, out float height))
                    {
                        top = run.Count == 0 ? height : top;
                        run.Add(spot + (inland * _config.inland));
                        continue;
                    }

                    Build(run, top);
                    run.Clear();
                }

                Build(run, top);
            }
        }

        private bool TryHeight(Vector2 spot, Vector2 inland, out float height)
        {
            height = 0f;
            Vector2 land = spot + (inland * SeatReach);
            if (!_layout.Plot.Seam.IsOwn(spot) || !_job.TryScene(_ground.SeatAt(land), out CityScene scene))
            {
                return false;
            }

            height = _config.height + (scene.Level > _config.seaLevelFrom ? _config.seaGain * scene.SeaLevel : 0f);
            float cost = _ground.CostAt(spot + (inland * InlandReach));
            return scene.Inside(cost) > _config.insideFrom && !_job.IsKept(spot, 0f);
        }

        private void Build(List<Vector2> run, float top)
        {
            if (run.Count < 3 || !_job.TryScene(SeatNear(run[run.Count / 2]), out CityScene scene))
            {
                return;
            }

            CityPalette palette = _job.PaletteOf(scene);
            var deck = new DeckShape(_config.width, top + Below)
            {
                Top = palette.Find("curb", 0f),
                Side = palette.Find("wallStone", 0f),
            };
            deck.Lay(_job.Mesh, run, index => top);
            for (int index = 2; index < run.Count - 2 && !_job.IsLite; index += _config.treeEvery)
            {
                Vector2 spot = run[index] + (CitySlope.Inland(_ground, run[index], InlandProbe) * TreeInset);
                Color32 color = palette.Find("tree", 0f);
                CityForms.Tree(_job.Mesh, CityMesh.Raise(spot, 0f), new Vector2(0.0036f, 0.0072f), color);
            }
        }

        private int SeatNear(Vector2 spot)
        {
            return _ground.SeatAt(spot + (CitySlope.Inland(_ground, spot, InlandProbe) * SeatReach));
        }
    }
}
