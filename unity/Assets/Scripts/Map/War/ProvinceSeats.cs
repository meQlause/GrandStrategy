using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class ProvinceSeats
    {
        private readonly Vector2[] _centers;
        private readonly List<Vector2>[] _pulls;
        private readonly List<int>[] _links;
        private readonly int[] _seats;

        private ProvinceSeats(Vector2[] centers, List<Vector2>[] pulls, List<int>[] links)
        {
            _centers = centers;
            _pulls = pulls;
            _links = links;
            _seats = new int[centers.Length];
            for (int index = 0; index < _seats.Length; index++)
            {
                _seats[index] = index;
            }
        }

        public static int[] Assign(Vector2[] centers, List<Vector2>[] pulls, List<int>[] links)
        {
            var seats = new ProvinceSeats(centers, pulls, links);
            bool isBetter = true;
            for (int round = 0; isBetter && round < centers.Length * centers.Length; round++)
            {
                isBetter = seats.Improve();
            }

            return seats._seats;
        }

        private bool Improve()
        {
            float current = Cost();
            for (int first = 0; first < _seats.Length; first++)
            {
                for (int second = first + 1; second < _seats.Length; second++)
                {
                    Swap(first, second);
                    if (Cost() < current - 0.0001f)
                    {
                        return true;
                    }

                    Swap(first, second);
                }
            }

            return false;
        }

        private void Swap(int first, int second)
        {
            (_seats[first], _seats[second]) = (_seats[second], _seats[first]);
        }

        private float Cost()
        {
            float cost = 0f;
            for (int index = 0; index < _seats.Length; index++)
            {
                Vector2 center = _centers[_seats[index]];
                foreach (Vector2 pull in _pulls[index])
                {
                    cost += Vector2.Distance(center, pull);
                }

                foreach (int link in _links[index])
                {
                    cost += Vector2.Distance(center, _centers[_seats[link]]) * 0.5f;
                }
            }

            return cost;
        }
    }
}
