using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class TrunkPlanner
    {
        private const int LeastPoints = 4;

        private readonly CityPlot _plot;
        private readonly float _merge;
        private readonly List<CityStreet> _roads = new List<CityStreet>();

        public TrunkPlanner(CityPlot plot, RouteBook routes)
        {
            _plot = plot;
            _merge = plot.Config.route.merge;
            foreach (CityRoute route in routes.Near(plot.Metro.Bounds).OrderBy(BirthOf))
            {
                Lay(route, routes.LineOf(route));
            }
        }

        public IReadOnlyList<CityStreet> Roads => _roads;

        public static float BirthOf(CityRoute route)
        {
            return route.Start.Tier > 0 && route.End.Tier > 0 ? 0f : Mathf.Max(route.Start.Index, route.End.Index);
        }

        private void Lay(CityRoute route, List<Vector2> line)
        {
            var found = new List<CityStreet>();
            var run = new List<Vector2>();
            for (int index = 0; index < line.Count; index++)
            {
                Vector2 spot = line[index];
                bool isOwn = _plot.Seam.IsOwn(spot);
                bool isShared = isOwn && TrySnap(spot, out _);
                if (isOwn && !isShared)
                {
                    AddLead(run, line, index);
                    run.Add(spot);
                    continue;
                }

                if (run.Count > 0)
                {
                    run.Add(isShared && TrySnap(spot, out Vector2 joint) ? joint : spot);
                }

                Close(found, run, route);
                run = new List<Vector2>();
            }

            Close(found, run, route);
            _roads.AddRange(found);
        }

        private void AddLead(List<Vector2> run, List<Vector2> line, int index)
        {
            if (run.Count == 0 && index > 0)
            {
                run.Add(TrySnap(line[index - 1], out Vector2 joint) ? joint : line[index - 1]);
            }
        }

        private void Close(List<CityStreet> found, List<Vector2> run, CityRoute route)
        {
            if (run.Count >= LeastPoints)
            {
                found.Add(new CityStreet(run, StreetKind.Trunk) { Route = route });
            }
        }

        private bool TrySnap(Vector2 spot, out Vector2 joint)
        {
            joint = spot;
            float best = _merge * _merge;
            foreach (CityStreet road in _roads)
            {
                foreach (Vector2 mark in road.Line)
                {
                    if ((mark - spot).sqrMagnitude < best)
                    {
                        best = (mark - spot).sqrMagnitude;
                        joint = mark;
                    }
                }
            }

            return joint != spot || best < _merge * _merge;
        }
    }
}
