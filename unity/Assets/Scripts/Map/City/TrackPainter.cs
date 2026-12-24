using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class TrackPainter
    {
        private const float DryShore = CityHeights.DryShore;
        private const int LeastBridge = 4;
        private const float DeckDepth = 0.003f;
        private const float PylonHalf = 0.0013f;

        private readonly CityLayout _layout;
        private readonly CityJob _job;
        private readonly CityTrackConfig _config;
        private readonly ICityGround _ground;

        public TrackPainter(CityLayout layout, CityJob job)
        {
            _layout = layout;
            _job = job;
            _config = layout.Plot.Config.tracks;
            _ground = layout.Plot.Ground;
        }

        public void Paint()
        {
            _job.Mesh.Stamp = 0f;
            foreach (CityStreet road in _layout.Streets.Where(item => item.Kind == StreetKind.Trunk))
            {
                Vector2 middle = road.Line[road.Line.Count / 2];
                bool isAlive = CityRoads.IsAlive(road.Route, _ground, _job);
                if (!isAlive || !_job.TryScene(SeatOf(road, middle), out CityScene scene))
                {
                    continue;
                }

                CityPalette palette = _job.PaletteOf(scene);
                Bridges(road.Line, scene, palette);
                Rails(road.Line, scene, palette);
                if (scene.RailTier >= _config.maglevTier && scene.Stage >= _config.maglevStage)
                {
                    Maglev(road.Line, palette);
                }
            }
        }

        private int SeatOf(CityStreet road, Vector2 middle)
        {
            int seat = _ground.SeatAt(middle);
            return seat != 0 ? seat : _ground.SeatAt(road.Route.Start.Spot);
        }

        private void Bridges(List<Vector2> line, CityScene scene, CityPalette palette)
        {
            if (scene.Stage < _config.bridgeStage)
            {
                return;
            }

            foreach (List<Vector2> run in Runs(line, spot => _ground.CoastAt(spot) < DryShore, LeastBridge))
            {
                var deck = new DeckShape(_config.bridgeWidth, DeckDepth)
                {
                    Top = palette.Find("road", 0f),
                    Side = palette.Find("shell", 0f),
                };
                deck.Lay(_job.Mesh, run, index => CityHeights.Bridge(index, run.Count, _config));
                for (int index = LeastBridge; index < run.Count - LeastBridge; index += _config.bridgeEvery)
                {
                    Vector2 side = CityLine.Side(CityLine.HeadingAt(run, index)) * (_config.bridgeWidth * 0.5f);
                    Pylon(run[index] - side, new Vector2(-DryShore, _config.towerHeight), palette);
                    Pylon(run[index] + side, new Vector2(-DryShore, _config.towerHeight), palette);
                }
            }
        }

        private void Rails(List<Vector2> line, CityScene scene, CityPalette palette)
        {
            if (scene.RailTier < _config.railTier || _job.Detail == CityDetail.Skyline)
            {
                return;
            }

            var ribbon = new RibbonShape(_ground) { Offset = _config.railSide };
            foreach (List<Vector2> run in Runs(line, spot => _ground.CoastAt(spot) > DryShore, 2))
            {
                _job.Mesh.Skin = CitySkin.Plain;
                _job.Mesh.Color = palette.Find("railBed", 0f);
                ribbon.Width = _config.railWidth;
                ribbon.Lift = _config.lift;
                CityForms.Ribbon(_job.Mesh, run, ribbon);
                _job.Mesh.Color = palette.Find("rail", 0f);
                ribbon.Width = _config.railWidth * 0.3f;
                ribbon.Lift = _config.lift * 1.4f;
                CityForms.Ribbon(_job.Mesh, run, ribbon);
            }
        }

        private void Maglev(List<Vector2> line, CityPalette palette)
        {
            float[] heights = CityHeights.Maglev(line, _ground, _config);
            foreach (List<int> run in IndexRuns(line))
            {
                List<Vector2> spots = run.Select(index => line[index]).ToList();
                var deck = new DeckShape(_config.maglevWidth, DeckDepth)
                {
                    Offset = _config.maglevSide,
                    Top = palette.Find("shell", 0f),
                    Side = palette.Find("shellDark", 0f),
                };
                deck.Lay(_job.Mesh, spots, index => heights[run[index]]);
                for (int index = 1; index < run.Count - 1; index++)
                {
                    if (run[index] % _config.pylonEvery == 0)
                    {
                        Vector2 side = CityLine.Side(CityLine.HeadingAt(line, run[index])) * _config.maglevSide;
                        float ground = Mathf.Max(0f, _ground.HeightAt(line[run[index]]));
                        Pylon(line[run[index]] + side, new Vector2(ground - DryShore, heights[run[index]]), palette);
                    }
                }
            }
        }

        private void Pylon(Vector2 spot, Vector2 span, CityPalette palette)
        {
            Vector2[] outline = CityForms.Rect(spot, Vector2.right, new Vector2(PylonHalf, PylonHalf));
            _job.Mesh.Skin = CitySkin.Plain;
            _job.Mesh.Color = palette.Find("shellDark", 0f);
            CityForms.Extrude(_job.Mesh, outline, outline, span);
        }

        private List<List<int>> IndexRuns(List<Vector2> line)
        {
            var runs = new List<List<int>>();
            var run = new List<int>();
            for (int index = 0; index < line.Count; index++)
            {
                if (_job.Window.Contains(line[index]))
                {
                    run.AddRange(run.Count == 0 && index > 0 ? new[] { index - 1, index } : new[] { index });
                    continue;
                }

                runs.Add(run);
                run = new List<int>();
            }

            runs.Add(run);
            runs.RemoveAll(item => item.Count < 2);
            return runs;
        }

        private List<List<Vector2>> Runs(List<Vector2> line, System.Predicate<Vector2> isFit, int least)
        {
            var runs = new List<List<Vector2>>();
            var run = new List<Vector2>();
            foreach (Vector2 spot in line)
            {
                if (isFit(spot))
                {
                    run.Add(spot);
                    continue;
                }

                runs.Add(run);
                run = new List<Vector2>();
            }

            runs.Add(run);
            runs.RemoveAll(item => item.Count < least || !_job.Window.Contains(item[item.Count / 2]));
            return runs;
        }
    }
}
