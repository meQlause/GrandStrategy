using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class CityStreetFinder
    {
        private readonly CityChunkPlan _plan;
        private readonly CityWorks _works;
        private readonly CityScene[] _scenes;
        private readonly HashSet<Metro> _metros = new HashSet<Metro>();

        public CityStreetFinder(CityChunkPlan plan, CityWorks works, CityScene[] scenes)
        {
            _plan = plan;
            _works = works;
            _scenes = scenes;
        }

        public bool TryFind(Vector2 spot, float reach, CityFind found)
        {
            found.Clear();
            _metros.Clear();
            foreach (CityChunk chunk in _plan.Shown)
            {
                Metro metro = chunk.Metro;
                bool isAsked = metro != null && metro.Bounds.Contains(spot) && _metros.Add(metro);
                if (isAsked && _works.TryLayout(metro, out CityLayout layout))
                {
                    Collect(layout, spot, reach, found);
                }
            }

            return found.Streets.Count > 0;
        }

        private void Collect(CityLayout layout, Vector2 spot, float reach, CityFind found)
        {
            found.Widths = layout.Plot.Config.streets.widths;
            foreach (CityStreet street in layout.Streets)
            {
                if (IsNear(street, spot, reach) && IsBuilt(layout, street))
                {
                    found.Streets.Add(street);
                }
            }

            var decider = new LotDecider(layout.Plot.Config.density);
            foreach (CityLot lot in layout.Lots)
            {
                CityScene scene = (lot.Spot - spot).sqrMagnitude < reach * reach ? SceneOf(lot.Seat) : null;
                LotUse use = scene != null ? decider.Decide(lot, scene).Use : LotUse.None;
                if (use != LotUse.None)
                {
                    found.Houses.Add(new CityHouse(lot, use));
                }
            }
        }

        private static bool IsNear(CityStreet street, Vector2 spot, float reach)
        {
            foreach (Vector2 point in street.Line)
            {
                if ((point - spot).sqrMagnitude < reach * reach)
                {
                    return true;
                }
            }

            return false;
        }

        private bool IsBuilt(CityLayout layout, CityStreet street)
        {
            CityScene scene = SceneOf(layout.Plot.Ground.SeatAt(street.Line[street.Line.Count / 2]));
            return scene != null && scene.Inside(street.Birth) > 0f;
        }

        private CityScene SceneOf(int seat) => seat > 0 && seat < _scenes.Length ? _scenes[seat] : null;
    }
}
