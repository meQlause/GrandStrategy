using System;
using System.Collections.Generic;
using System.Linq;
using GS.Sim;
using GS.Unity.Map;
using UnityEngine;

namespace GS.Unity.UI
{
    internal sealed class MapLabels : MonoBehaviour
    {
        private const int CityLimit = 5;
        private const float CityGap = 0.012f;

        private readonly List<MapTag> _tags = new List<MapTag>();
        private SectionContext _context;
        private Camera _camera;
        private RectTransform _root;
        private YearSnapshotEventArgs _shownYear;

        public static MapLabels Build(Transform root, SectionContext context)
        {
            RectTransform layer = SectionKit.Area(root, "MapLabels", new Vector4(0f, 0f, 1f, 1f), Vector4.zero);
            layer.SetAsFirstSibling();
            MapLabels labels = layer.gameObject.AddComponent<MapLabels>();
            labels._context = context;
            labels._root = layer;
            return labels;
        }

        public void Refresh(Action openArmy)
        {
            if (_shownYear != null && _shownYear == _context.Session.LatestYear)
            {
                return;
            }

            _shownYear = _context.Session.LatestYear;
            HudUi.Clear(_root);
            _tags.Clear();
            if (_context.Sim == null || !_context.Map.Table.TryById(_context.Player, out WorldCountryEntry home))
            {
                return;
            }

            _tags.Add(MapTagArt.Country(_root, home.name, Locate(home.uvX, home.uvY)));
            var cities = WorldCityTable
                .Load()
                .Where(city => city.countryId == _context.Player)
                .OrderByDescending(city => city.capital)
                .ThenByDescending(city => city.tier)
                .Aggregate(new List<WorldCityEntry>(), Spread)
                .Take(CityLimit);
            foreach (WorldCityEntry city in cities)
            {
                _tags.Add(MapTagArt.City(_root, city, Locate(city.uvX, city.uvY)));
            }

            AddForces(home, openArmy);
        }

        private static List<WorldCityEntry> Spread(List<WorldCityEntry> kept, WorldCityEntry city)
        {
            var spot = new Vector2(city.uvX, city.uvY);
            if (kept.All(other => Vector2.Distance(spot, new Vector2(other.uvX, other.uvY)) > CityGap))
            {
                kept.Add(city);
            }

            return kept;
        }

        private void AddForces(WorldCountryEntry home, Action openArmy)
        {
            var stocks = _context.Session.ReadCountry(_context.Player)?.Stocks;
            if (stocks == null)
            {
                return;
            }

            Vector3 middle = Locate(home.uvX, home.uvY);
            Force(("darat", stocks.GetValueOrDefault("pasukan")), (middle, new Vector2(-60f, 45f)), openArmy);
            Force(("pesawat", stocks.GetValueOrDefault("pesawat")), (middle, new Vector2(95f, -20f)), openArmy);
            Force(("armada", stocks.GetValueOrDefault("armada")), (middle, new Vector2(-105f, -62f)), openArmy);
        }

        private void Force((string Icon, double Count) force, (Vector3 World, Vector2 Shift) place, Action open)
        {
            if (force.Count < 0.5)
            {
                return;
            }

            MapTag tag = MapTagArt.Unit(_root, force, open);
            tag.World = place.World;
            tag.Shift = place.Shift * UiMetrics.Scale;
            _tags.Add(tag);
        }

        private Vector3 Locate(float uvX, float uvY) => _context.Map.UvToWorld(uvX, uvY);

        private void LateUpdate()
        {
            _camera = _camera != null ? _camera : Camera.main;
            if (_camera == null)
            {
                return;
            }

            float scale = _root.lossyScale.x;
            foreach (MapTag tag in _tags)
            {
                Vector3 screen = _camera.WorldToScreenPoint(tag.World);
                tag.Rect.gameObject.SetActive(screen.z > 0f);
                tag.Rect.position = new Vector3(screen.x + (tag.Shift.x * scale), screen.y + (tag.Shift.y * scale), 0f);
            }
        }
    }
}
