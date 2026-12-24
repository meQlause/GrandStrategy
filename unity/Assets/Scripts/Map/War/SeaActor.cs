using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class SeaActor
    {
        private const float LandingScale = 0.68f;
        private const float SearchReach = 2.4f;

        private static readonly (string Unit, float Back, float Side, float Size)[] Fleet =
        {
            ("amphibious_ship", 0f, 0f, 2.5f),
            ("amphibious_ship", -1.9f, 0.55f, 2.5f),
            ("destroyer", 0.9f, 1.5f, 2.2f),
            ("frigate", 0.4f, -1.5f, 2f),
            ("frigate", -2.6f, -1.1f, 2f),
        };

        private readonly FrontScene _scene;
        private readonly WarTools _tools;
        private readonly GunFire _guns;
        private readonly RouteActor _routes;
        private readonly LandingCraft _craft;
        private readonly Dictionary<int, WarShip> _ships = new Dictionary<int, WarShip>();
        private float _advance;
        private float _search;
        private readonly Vector2[] _stations = new Vector2[4];
        private readonly bool[] _hasStation = new bool[4];

        public SeaActor(FrontScene scene, WarTools tools, GunFire guns, RouteActor routes)
        {
            _scene = scene;
            _tools = tools;
            _guns = guns;
            _routes = routes;
            _craft = new LandingCraft(tools);
        }

        public void Restart()
        {
            _advance = 0f;
            _ships.Clear();
            _craft.Clear();
        }

        public void Step(WarView view)
        {
            float attack = _scene.Track.Amount(force => force.Fleet, true);
            float defend = _scene.Track.Amount(force => force.Fleet, false);
            if (_scene.Track.Field.IsLanding)
            {
                if (_routes.HasSeaLane)
                {
                    Invade(attack, defend, view);
                }

                return;
            }

            Flank(attack, defend, view);
        }

        private void Invade(float attack, float defend, WarView view)
        {
            _advance = Mathf.Min(1f, _advance + view.Delta * (view.IsMoving ? 0.16f : 0.05f));
            WarLine lane = _routes.SeaLane;
            float place = lane.Length * Mathf.Lerp(0.06f, 0.72f, _advance);
            int count = 2 + Mathf.Clamp(Mathf.RoundToInt(attack / 3f), 1, 3);
            string country = _scene.Track.Pusher.CountryId;
            for (int index = 0; index < count; index++)
            {
                (string unit, float back, float side, float size) = Fleet[index];
                float spot = Mathf.Clamp(place + back * view.Unit, 0f, lane.Length);
                Vector2 heading = lane.Heading(spot, view.Unit);
                Vector2 goal = lane.Point(spot) + new Vector2(heading.y, -heading.x) * (side * view.Unit);
                WarShip ship = Ship(index, unit, size);
                ship.Sail(goal, heading, view);
                ship.Show((_tools, _tools.Sea), country, LandingScale, view);
                if (index > 1 && _advance > 0.8f && !_scene.Track.IsStalled)
                {
                    Shoot(ship, _scene.HasCenter ? _scene.Center : _scene.Track.Field.Entry, 2.2f, view);
                }
            }

            Defend(defend, view);
            bool isLanding = _advance >= 0.9f && !_scene.Track.IsStalled && !_scene.Track.IsOver;
            _craft.Step((Ship(0, Fleet[0].Unit, Fleet[0].Size), _scene.Track.Field.Entry), country, isLanding, view);
        }

        private void Defend(float defend, WarView view)
        {
            WarLine lane = _routes.SeaLane;
            Vector2 heading = lane.Heading(lane.Length, view.Unit);
            var side = new Vector2(heading.y, -heading.x);
            int count = Mathf.Clamp(Mathf.RoundToInt(defend / 3f), 0, 3);
            for (int index = 0; index < count; index++)
            {
                Vector2 goal = lane.Last + side * (view.Unit * (4.5f + index * 2.4f));
                WarShip ship = Ship(20 + index, "frigate", 1.9f);
                ship.Sail(goal + side * (Mathf.Sin(view.Time * 0.2f + index) * view.Unit * 0.3f), -side, view);
                ship.Show((_tools, _tools.Sea), _scene.Track.Holder.CountryId, LandingScale, view);
                if (_advance > 0.8f)
                {
                    Shoot(ship, Ship(0, Fleet[0].Unit, Fleet[0].Size).Spot, 3.6f, view);
                }
            }
        }

        private void Flank(float attack, float defend, WarView view)
        {
            if (_scene.Lines.Count == 0)
            {
                return;
            }

            _search -= view.Delta;
            if (_search <= 0f)
            {
                _search = 1.2f;
                Search(view);
            }

            float each = _tools.Config.force.fleetPerShip;
            int most = _tools.Config.force.shipsMax;
            int pushers = attack < 0.5f ? 0 : Mathf.Clamp(Mathf.RoundToInt(attack / each), 1, most);
            int holders = defend < 0.5f ? 0 : Mathf.Clamp(Mathf.RoundToInt(defend / each), 1, most);
            for (int station = 0; station < _stations.Length; station++)
            {
                bool isPusher = station % 2 == 0;
                if (_hasStation[station])
                {
                    Patrol(station, isPusher, isPusher ? pushers : holders, view);
                }
            }
        }

        private void Search(WarView view)
        {
            WarLine line = _scene.Lines[0];
            for (int station = 0; station < _stations.Length; station++)
            {
                float place = station < 2 ? 0f : line.Length;
                Vector2 normal = _scene.NormalAt(line, place);
                Vector2 bias = station % 2 == 0 ? -normal : normal;
                Vector2 from = line.Point(place) + bias * (view.Unit * 2f);
                _hasStation[station] = _tools.Sea.Near(from, bias, SearchReach, out _stations[station]);
            }
        }

        private void Patrol(int station, bool isPusher, int count, WarView view)
        {
            string country = (isPusher ? _scene.Track.Pusher : _scene.Track.Holder).CountryId;
            Vector2 toward = (_scene.Center - _stations[station]).normalized;
            var side = new Vector2(toward.y, -toward.x);
            for (int index = 0; index < count; index++)
            {
                Vector2 goal = _stations[station] - toward * (view.Unit * 1.1f * index) + side * (view.Unit * index);
                WarShip ship = Ship(40 + station * 4 + index, index % 2 == 0 ? "destroyer" : "frigate", 2.1f);
                ship.Sail(goal, side, view);
                ship.Show((_tools, _tools.Sea), country, 1f, view);
                Vector2 aim = Vector2.Lerp(_scene.Center, _stations[station], 0.35f);
                Shoot(ship, aim, isPusher ? 2.6f : 3.4f, view);
            }
        }

        private void Shoot(WarShip ship, Vector2 aim, float seconds, WarView view)
        {
            if (!_scene.Track.IsOver && ship.IsLoaded(view.Delta * _scene.Heat, seconds))
            {
                var from = new Vector3(ship.Spot.x, view.Unit * 0.32f, ship.Spot.y);
                _guns.Barrage(from, aim, view.Unit, "naval");
            }
        }

        private WarShip Ship(int slot, string unit, float size)
        {
            if (!_ships.TryGetValue(slot, out WarShip ship))
            {
                ship = new WarShip(unit, size);
                _ships[slot] = ship;
            }

            return ship;
        }
    }
}
