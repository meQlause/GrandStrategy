using System.Collections.Generic;
using GS.Unity.Map;
using UnityEngine;

namespace GS.Unity.Audio
{
    internal sealed class MapAmbience
    {
        private readonly WorldMap25D _map;
        private readonly MapCamera25D _camera;
        private readonly SoundRules _rules;
        private readonly List<Vector3> _cities = new List<Vector3>();

        public MapAmbience(WorldMap25D map, MapCamera25D camera, SoundRules rules)
        {
            _map = map;
            _camera = camera;
            _rules = rules;
            foreach (WorldCityEntry city in WorldCityTable.Load())
            {
                _cities.Add(map.UvToWorld(city.uvX, city.uvY));
            }
        }

        public string Read(bool isAtWar)
        {
            if (_camera.Zoom > _rules.farZoom)
            {
                return "peta:zoom_jauh";
            }

            if (isAtWar)
            {
                return "peta:zoom_front";
            }

            Vector3 focus = _camera.Target;
            if (_map.Land.CoastDistance(focus.x, focus.z) < 0f)
            {
                return "peta:zoom_laut";
            }

            return IsNearCity(focus) ? "peta:zoom_kota" : "peta:zoom_hutan";
        }

        private bool IsNearCity(Vector3 focus)
        {
            float reach = _rules.cityRadius * _rules.cityRadius;
            foreach (Vector3 city in _cities)
            {
                float east = city.x - focus.x;
                float north = city.z - focus.z;
                if ((east * east) + (north * north) < reach)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
