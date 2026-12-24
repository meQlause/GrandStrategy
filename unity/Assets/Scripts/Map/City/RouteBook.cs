using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class RouteBook
    {
        private const int SeaChecks = 20;

        private readonly ICityGround _ground;
        private readonly CityFormConfig _config;
        private readonly List<CityRoute> _routes = new List<CityRoute>();

        public RouteBook(ICityGround ground, CityFormConfig config, MetroPlan metros)
        {
            _ground = ground;
            _config = config;
            List<Metro> cities = metros.List.Where(item => item.Tier > 0).ToList();
            Link(cities, metro => cities, config.metro.cityLink);
            Link(metros.List, metro => metros.Around(metro.Spot), config.metro.townLink);
        }

        public IEnumerable<CityRoute> Near(Rect window)
        {
            return _routes.Where(route => route.Bounds.Overlaps(window));
        }

        public List<Vector2> LineOf(CityRoute route)
        {
            lock (route)
            {
                route.Line ??= new RouteFinder(_ground, _config.route).Find(route.Start.Spot, route.End.Spot);
                return route.Line;
            }
        }

        private void Link(IReadOnlyList<Metro> members, Func<Metro, IEnumerable<Metro>> around, float reach)
        {
            foreach (Metro metro in members)
            {
                List<Metro> near = around(metro).Where(item => Gap(item, metro) < reach).ToList();
                foreach (Metro other in near)
                {
                    bool isTown = metro.Tier == 0 || other.Tier == 0;
                    bool isKind = reach == _config.metro.cityLink || isTown;
                    if (other.Index > metro.Index && isKind && IsShort(metro, other, near) && !IsSea(metro, other))
                    {
                        _routes.Add(new CityRoute(metro, other, _config.route.margin));
                    }
                }
            }
        }

        private bool IsShort(Metro metro, Metro other, List<Metro> near)
        {
            float gap = Gap(metro, other) * _config.metro.linkRatio;
            bool isLong = near.Any(item =>
                item != other && item != metro && Gap(item, metro) < gap && Gap(item, other) < gap
            );
            return !isLong;
        }

        private bool IsSea(Metro metro, Metro other)
        {
            for (int check = 1; check < SeaChecks; check++)
            {
                Vector2 spot = Vector2.Lerp(metro.Spot, other.Spot, check / (float)SeaChecks);
                if (_ground.CoastAt(spot) < -_config.metro.seaLimit)
                {
                    return true;
                }
            }

            return false;
        }

        private static float Gap(Metro first, Metro second) => (first.Spot - second.Spot).magnitude;
    }

    internal sealed class CityRoute
    {
        public CityRoute(Metro start, Metro end, float margin)
        {
            Start = start;
            End = end;
            var pad = new Vector2(margin, margin);
            Vector2 low = Vector2.Min(start.Spot, end.Spot) - pad;
            Bounds = new Rect(low, Vector2.Max(start.Spot, end.Spot) + pad - low);
        }

        public Metro Start { get; }
        public Metro End { get; }
        public Rect Bounds { get; }
        public List<Vector2> Line { get; set; }
    }
}
