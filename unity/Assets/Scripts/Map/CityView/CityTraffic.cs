using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class CityTraffic
    {
        private const float RoadLift = 0.0032f;
        private const int LeastPoints = 8;

        private readonly PlanContext _context;
        private readonly CityFormConfig _config;

        public CityTraffic(PlanContext context, CityFormConfig config)
        {
            _context = context;
            _config = config;
        }

        private List<PropMover> Movers => _context.Registry.Traffic;

        public void Refresh(IEnumerable<CityChunk> chunks, CityWorks works, CityJob job)
        {
            Movers.Clear();
            foreach (Metro metro in chunks.Where(IsClose).Select(chunk => chunk.Metro).Distinct())
            {
                if (!works.TryLayout(metro, out CityLayout layout))
                {
                    continue;
                }

                foreach (CityStreet road in layout.Streets.Where(item => item.Kind == StreetKind.Trunk))
                {
                    if (road.Line.Count > LeastPoints && CityRoads.IsAlive(road.Route, layout.Plot.Ground, job))
                    {
                        Fill(road, layout.Plot.Ground, job);
                    }
                }
            }
        }

        private static bool IsClose(CityChunk chunk) => chunk.Metro != null && chunk.Shown != CityDetail.Skyline;

        private void Fill(CityStreet road, ICityGround ground, CityJob job)
        {
            Vector2 middle = road.Line[road.Line.Count / 2];
            if (!job.TryScene(ground.SeatAt(middle), out CityScene scene))
            {
                return;
            }

            float length = CityLine.LengthOf(road.Line);
            foreach (CityTrafficConfig item in _config.view.traffic)
            {
                bool isAsked = item.track == "road" || IsOpen(item, scene);
                PropMesh mesh = isAsked ? _context.Meshes.GetAt(item.model, scene.Stage) : null;
                if (mesh == null)
                {
                    continue;
                }

                Vector3[] path = PathOf(road.Line, item, ground);
                int count = Mathf.Max(1, Mathf.RoundToInt(length * item.perLength));
                for (int index = 0; index < count && Movers.Count < _context.Profile.maxMovers; index++)
                {
                    Movers.Add(Build(item, mesh, path, CityHash.At(road.Line[0], index)));
                }
            }
        }

        private bool IsOpen(CityTrafficConfig item, CityScene scene)
        {
            if (item.lift > 0f)
            {
                return scene.Stage >= item.stageFrom;
            }

            bool isBuilt = item.track != "maglev" || scene.Stage >= _config.tracks.maglevStage;
            return isBuilt && scene.RailTier >= item.tierFrom && scene.RailTier <= item.tierTo;
        }

        private Vector3[] PathOf(List<Vector2> line, CityTrafficConfig item, ICityGround ground)
        {
            CityTrackConfig tracks = _config.tracks;
            bool isMaglev = item.track == "maglev";
            float side =
                isMaglev ? tracks.maglevSide
                : item.track == "rail" ? tracks.railSide
                : 0f;
            float[] heights = isMaglev
                ? CityHeights.Maglev(line, ground, tracks)
                : CityHeights.Road(line, ground, tracks);
            var path = new Vector3[line.Count];
            for (int index = 0; index < path.Length; index++)
            {
                Vector2 spot = line[index] + (CityLine.Side(CityLine.HeadingAt(line, index)) * side);
                path[index] = CityMesh.Raise(spot, heights[index] + RoadLift + item.lift);
            }

            return path;
        }

        private static PropMover Build(CityTrafficConfig item, PropMesh mesh, Vector3[] path, float phase)
        {
            float size = Mathf.Max(mesh.Bounds.size.x, mesh.Bounds.size.z, 0.0001f);
            return new PropMover
            {
                Mesh = mesh,
                Path = path,
                From = path[0],
                End = path[path.Length - 1],
                Speed = item.speed,
                Phase = phase * 2f,
                Scale = item.length / size,
                Lateral = item.lateral,
                IsFree = true,
            };
        }
    }
}
