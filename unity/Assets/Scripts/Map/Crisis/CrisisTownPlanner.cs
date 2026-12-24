using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class CrisisTownPlanner
    {
        private const int MostStands = 900;
        private const float StandReach = 0.5f;
        private const float StandGap = 0.0055f;
        private const float LaneWidth = 0.0045f;
        private const float OpenGap = 0.011f;
        private const float GoldenAngle = 2.39996f;
        private const float WidePull = 0.7f;
        private const float RaggedShare = 0.35f;
        private const int ParkSide = 4;
        private const int QueueLength = 60;
        private const int CampSides = 14;
        private const int CampRings = 12;
        private const float CampStep = 0.07f;
        private const float CampSlack = 2.4f;
        private const float CrowdedCost = 0.05f;
        private const float RemoteCost = 3f;
        private const float WetCost = 40f;

        private readonly CrisisPlaces _places;
        private readonly List<(Vector2 Spot, float Cost)> _stands = new List<(Vector2 Spot, float Cost)>();
        private readonly HashSet<Vector2Int> _taken = new HashSet<Vector2Int>();

        public CrisisTownPlanner(CrisisPlaces places)
        {
            _places = places;
        }

        public CrisisTown Plan(CrisisScene scene, CityFind find)
        {
            var town = new CrisisTown(scene.Spot, find);
            _stands.Clear();
            _taken.Clear();
            if (find == null)
            {
                Spiral(town);
                return town;
            }

            foreach (CityStreet street in find.Streets)
            {
                Line(town, street, find.HalfOf(street));
            }

            foreach (CityHouse house in find.Houses)
            {
                Park(town, house);
            }

            _stands.Sort((first, second) => first.Cost.CompareTo(second.Cost));
            for (int index = 0; index < Mathf.Min(_stands.Count, MostStands); index++)
            {
                town.Stands.Add(_stands[index].Spot);
            }

            Queue(town, find);
            Camp(town, find, scene.CampSpan);
            return town;
        }

        private static void Spiral(CrisisTown town)
        {
            for (int index = 0; index < MostStands; index++)
            {
                float reach = OpenGap * Mathf.Sqrt(index + 0.5f) * 0.6f;
                town.Stands.Add(town.Heart + CityLine.Turn(index * GoldenAngle) * reach);
            }
        }

        private void Line(CrisisTown town, CityStreet street, float half)
        {
            int lanes = Mathf.Max(1, Mathf.RoundToInt(half * 2f / LaneWidth));
            float pull = street.Kind == StreetKind.Local ? 1f : WidePull;
            for (int index = 0; index < street.Line.Count; index++)
            {
                if ((street.Line[index] - town.Heart).sqrMagnitude > StandReach * StandReach)
                {
                    continue;
                }

                Vector2 heading = CityLine.HeadingAt(street.Line, index);
                for (int lane = 0; lane < lanes; lane++)
                {
                    float across = (lane - (lanes - 1) * 0.5f) * LaneWidth;
                    float along = (PropHash.Unit(index, lane, 3) - 0.5f) * StandGap;
                    Stand(town, street.Line[index] + CityLine.Side(heading) * across + heading * along, pull);
                }
            }
        }

        private void Park(CrisisTown town, CityHouse house)
        {
            bool isNear = (house.Spot - town.Heart).sqrMagnitude < StandReach * StandReach;
            for (int cell = 0; isNear && house.Use == LotUse.Park && cell < ParkSide * ParkSide; cell++)
            {
                float along = (cell % ParkSide + 0.5f) / ParkSide * 2f - 1f;
                float across = (cell / ParkSide + 0.5f) / ParkSide * 2f - 1f;
                Vector2 local = house.Axis * along + CityLine.Side(house.Axis) * across;
                Stand(town, house.Spot + local * house.Half, WidePull);
            }
        }

        private void Stand(CrisisTown town, Vector2 spot, float pull)
        {
            var cell = new Vector2Int(Mathf.RoundToInt(spot.x / StandGap), Mathf.RoundToInt(spot.y / StandGap));
            if (_places.IsDry(spot) && _taken.Add(cell))
            {
                float ragged = 1f + (PropHash.Unit(cell.x, cell.y, 5) - 0.5f) * RaggedShare;
                _stands.Add((spot, Vector2.Distance(spot, town.Heart) * pull * ragged));
            }
        }

        private static void Queue(CrisisTown town, CityFind find)
        {
            CityStreet nearest = null;
            int from = 0;
            float shortest = float.MaxValue;
            foreach (CityStreet street in find.Streets)
            {
                for (int index = 0; index < street.Line.Count; index++)
                {
                    float gap = (street.Line[index] - town.Heart).sqrMagnitude;
                    bool isBetter = gap < shortest && street.Line.Count > QueueLength / 3;
                    nearest = isBetter ? street : nearest;
                    from = isBetter ? index : from;
                    shortest = isBetter ? gap : shortest;
                }
            }

            for (int step = 0; nearest != null && step < QueueLength; step++)
            {
                int index = from + step < nearest.Line.Count ? from + step : from - 1 - (from + step - nearest.Line.Count);
                if (index >= 0)
                {
                    Vector2 heading = CityLine.HeadingAt(nearest.Line, index);
                    town.Queue.Add(new TownPost(nearest.Line[index], heading, find.HalfOf(nearest)));
                }
            }
        }

        private void Camp(CrisisTown town, CityFind find, float span)
        {
            float lowest = float.MaxValue;
            for (int index = 0; span > 0f && index < CampSides * CampRings; index++)
            {
                float reach = span + (index / CampSides + 1) * CampStep;
                Vector2 way = CityLine.Turn(index * Mathf.PI * 2f / CampSides);
                Vector2 spot = town.Heart + way * reach;
                float cost = reach + Mathf.Max(0f, span * 1.3f - _places.CoastGap(spot)) * WetCost;
                cost += cost < lowest ? Streets(find, spot, span) : 0f;
                if (cost < lowest)
                {
                    lowest = cost;
                    town.Camp = spot;
                    town.CampAxis = CityLine.Side(way);
                }
            }
        }

        private static float Streets(CityFind find, Vector2 spot, float span)
        {
            float shortest = float.MaxValue;
            int crowded = 0;
            foreach (CityStreet street in find.Streets)
            {
                for (int index = 0; index < street.Line.Count; index += 2)
                {
                    float gap = (street.Line[index] - spot).sqrMagnitude;
                    shortest = Mathf.Min(shortest, gap);
                    crowded += gap < span * span ? 1 : 0;
                }
            }

            return crowded * CrowdedCost + Mathf.Max(0f, Mathf.Sqrt(shortest) - span * CampSlack) * RemoteCost;
        }
    }
}
