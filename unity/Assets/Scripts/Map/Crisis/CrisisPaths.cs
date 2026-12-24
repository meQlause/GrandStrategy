using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class CrisisPaths
    {
        private const int MostPaths = 5;
        private const int FreePaths = 4;
        private const int FreeSteps = 9;
        private const int FreeSides = 16;
        private const int FreeSpots = 96;
        private const float WetCost = 8f;
        private const float SearchReach = 1.1f;
        private const float SideCost = 0.06f;
        private const float BlockWidth = 0.14f;
        private const float FullBlock = 0.11f;
        private const float EmptyCost = 0.6f;
        private const float TowerWeight = -0.02f;
        private const float RunSquares = 5.5f;
        private const float LeastTurn = 32f;
        private const float Wobble = 0.16f;
        private const int Smoothing = 2;

        private readonly CrisisPlaces _places;
        private readonly CityFind _find = new CityFind();
        private readonly CrisisTownPlanner _planner;
        private readonly Dictionary<Vector2Int, float> _blocks = new Dictionary<Vector2Int, float>();
        private readonly List<Vector2> _run = new List<Vector2>();

        public CrisisPaths(CrisisPlaces places)
        {
            _places = places;
            _planner = new CrisisTownPlanner(places);
        }

        public void Settle(CrisisScene scene, CityStreetFinder finder, IReadOnlyList<CrisisScene> others)
        {
            if (finder == null || !finder.TryFind(scene.Home, SearchReach, _find))
            {
                Roam(scene);
                scene.Town = scene.HasStreets ? scene.Town : _planner.Plan(scene, null);
                return;
            }

            scene.Spot = scene.HasStreets ? scene.Spot : BestCorner(scene, others);
            scene.HasStreets = true;
            scene.Lines.Clear();
            foreach (CityStreet street in _find.Streets)
            {
                Trace(scene, street);
            }

            scene.Town = _planner.Plan(scene, _find.Copy());
        }

        private void Roam(CrisisScene scene)
        {
            scene.Spot = scene.IsPlaced ? scene.Spot : FreeSpot(scene);
            scene.Lines.Clear();
            for (int index = 0; index < FreePaths; index++)
            {
                float angle = (index + PropHash.Unit(scene.Seed, index, 3) * 0.6f) * Mathf.PI * 2f / FreePaths;
                _run.Clear();
                for (int step = 0; step <= FreeSteps; step++)
                {
                    float bend = angle + Mathf.Sin(step * 0.9f + index) * Wobble;
                    float reach = scene.Square * Mathf.Lerp(1f, RunSquares, step / (float)FreeSteps);
                    Vector2 point = scene.Spot + CityLine.Turn(bend) * reach;
                    if (!_places.IsLand(point))
                    {
                        break;
                    }

                    _run.Add(point);
                }

                Keep(scene);
            }
        }

        private Vector2 BestCorner(CrisisScene scene, IReadOnlyList<CrisisScene> others)
        {
            Settled();
            Vector2 best = scene.Home;
            float lowest = float.MaxValue;
            foreach (CityStreet street in _find.Streets)
            {
                float side = street.Kind == StreetKind.Local ? SideCost : 0f;
                foreach (Vector2 point in street.Line)
                {
                    float cost = side + Vector2.Distance(point, scene.Home) * 1.5f;
                    cost += Crowding(point, scene, others) + Wetness(point, scene.Square) + Emptiness(point);
                    if (cost < lowest)
                    {
                        lowest = cost;
                        best = point;
                    }
                }
            }

            return best;
        }

        private void Settled()
        {
            _blocks.Clear();
            foreach (CityHouse house in _find.Houses)
            {
                Vector2Int block = BlockOf(house.Spot);
                _blocks.TryGetValue(block, out float weight);
                _blocks[block] = weight + (house.Use == LotUse.Tower ? TowerWeight : house.Half);
            }
        }

        private float Emptiness(Vector2 point)
        {
            _blocks.TryGetValue(BlockOf(point), out float weight);
            return (1f - Mathf.Clamp01(weight / FullBlock)) * EmptyCost;
        }

        private static Vector2Int BlockOf(Vector2 spot) =>
            new Vector2Int(Mathf.RoundToInt(spot.x / BlockWidth), Mathf.RoundToInt(spot.y / BlockWidth));

        private Vector2 FreeSpot(CrisisScene scene)
        {
            Vector2 best = scene.Home;
            float lowest = Wetness(best, scene.Square);
            for (int index = 0; index < FreeSpots; index++)
            {
                Vector2 way = CityLine.Turn(index * Mathf.PI * 2f / FreeSides);
                Vector2 point = scene.Home + way * (scene.Square * (1 + index / FreeSides) * 0.4f);
                float cost = Vector2.Distance(point, scene.Home) + Wetness(point, scene.Square);
                best = cost < lowest ? point : best;
                lowest = Mathf.Min(lowest, cost);
            }

            return best;
        }

        private float Wetness(Vector2 point, float square) =>
            Mathf.Max(0f, square * 1.05f - _places.CoastGap(point)) * WetCost;

        private static float Crowding(Vector2 point, CrisisScene scene, IReadOnlyList<CrisisScene> others)
        {
            float cost = 0f;
            foreach (CrisisScene other in others)
            {
                float need = other.Square + scene.Square * 1.6f;
                bool isClose = other != scene && other.IsPlaced && Vector2.Distance(other.Spot, point) < need;
                cost += isClose ? need * 4f : 0f;
            }

            return cost;
        }

        private void Trace(CrisisScene scene, CityStreet street)
        {
            int nearest = 0;
            for (int index = 1; index < street.Line.Count; index++)
            {
                float own = (street.Line[index] - scene.Spot).sqrMagnitude;
                nearest = own < (street.Line[nearest] - scene.Spot).sqrMagnitude ? index : nearest;
            }

            if (Vector2.Distance(street.Line[nearest], scene.Spot) < scene.Square * 1.3f)
            {
                Walk(scene, street.Line, nearest, 1);
                Walk(scene, street.Line, nearest, -1);
            }
        }

        private void Walk(CrisisScene scene, List<Vector2> line, int from, int way)
        {
            _run.Clear();
            float length = 0f;
            for (int index = from; index >= 0 && index < line.Count; index += way)
            {
                length += index != from ? Vector2.Distance(line[index], line[index - way]) : 0f;
                if (Vector2.Distance(line[index], scene.Spot) > scene.Square)
                {
                    _run.Add(line[index]);
                }

                if (length > scene.Square * RunSquares || !_places.IsLand(line[index]))
                {
                    break;
                }
            }

            Keep(scene);
        }

        private void Keep(CrisisScene scene)
        {
            if (_run.Count < 3 || scene.Lines.Count >= MostPaths || IsTaken(scene))
            {
                return;
            }

            var path = new WarLine();
            for (int index = _run.Count - 1; index >= 0; index--)
            {
                path.Add(_run[index]);
            }

            path.Finish(Smoothing);
            if (path.Length > scene.Square)
            {
                scene.Lines.Add(path);
            }
        }

        private bool IsTaken(CrisisScene scene)
        {
            Vector2 own = _run[0] - scene.Spot;
            foreach (WarLine line in scene.Lines)
            {
                if (Vector2.Angle(own, line.Last - scene.Spot) < LeastTurn)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
