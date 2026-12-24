using System.Collections.Generic;
using GS.Sim;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class WarDirector
    {
        private readonly WarReplay _replay;
        private readonly WorldMap25D _map;
        private readonly WarTools _tools;
        private readonly WarPaint _paint;
        private readonly FrontFieldBuilder _builder;
        private readonly ContourTracer _tracer = new ContourTracer();
        private readonly List<FrontActor> _actors = new List<FrontActor>();
        private readonly List<FrontActor> _ending = new List<FrontActor>();
        private readonly List<FrontTrack> _tracks = new List<FrontTrack>();
        private int _movedCount = -1;
        private bool _isDirty = true;

        public WarDirector(WarReplay replay, WorldMap25D map, WarTools tools)
        {
            _replay = replay;
            _map = map;
            _tools = tools;
            _paint = new WarPaint(tools.Grid, tools.Layout, map.Table);
            TerrainSurface surface = map.Surface;
            var reach = new ReachMap(tools.Grid, spot => surface.HeightAt(spot.x, spot.y), tools.Config.ground);
            _builder = new FrontFieldBuilder(tools.Grid, tools.Layout, reach, map.Land);
        }

        public IReadOnlyList<FrontActor> Actors => _actors;
        public IReadOnlyList<FrontActor> Ending => _ending;
        public bool HasGround => _paint.HasGround;

        public void Reset()
        {
            _actors.Clear();
            _ending.Clear();
            _isDirty = true;
        }

        public void Sync()
        {
            Retire();
            Enlist();
            foreach (FrontActor actor in _actors)
            {
                FrontTrack track = actor.Scene.Track;
                FrontReading reading = _replay.Current.Fronts[track.Key];
                _replay.Next.Fronts.TryGetValue(track.Key, out FrontReading ahead);
                bool isRebuilt = track.Follow(reading, ahead, _replay.Fraction, Captured(track.Key, reading));
                actor.Refresh(_tracer, isRebuilt);
                _isDirty |= isRebuilt;
            }

            _isDirty |= _movedCount != _replay.Current.Moved.Count;
            if (_isDirty)
            {
                Repaint();
            }
        }

        public void MarkDirty() => _isDirty = true;

        private void Retire()
        {
            for (int index = _actors.Count - 1; index >= 0; index--)
            {
                FrontActor actor = _actors[index];
                if (!_replay.Current.Fronts.ContainsKey(actor.Scene.Track.Key))
                {
                    actor.Scene.Track.IsOver = true;
                    _actors.RemoveAt(index);
                    _ending.Add(actor);
                    _isDirty = true;
                }
            }

            _ending.RemoveAll(actor => actor.IsGone);
        }

        private void Enlist()
        {
            if (_actors.Count == _replay.Current.Fronts.Count)
            {
                return;
            }

            foreach (KeyValuePair<string, FrontReading> item in _replay.Current.Fronts)
            {
                if (_actors.Exists(actor => actor.Scene.Track.Key == item.Key))
                {
                    continue;
                }

                var track = new FrontTrack(item.Key, item.Value, _builder);
                FrontForce sideA = item.Value.SideA;
                string player = _tools.PlayerId();
                bool isOwn = sideA.CountryId == player || item.Value.SideB.CountryId == player;
                _actors.Insert(isOwn ? 0 : _actors.Count, new FrontActor(track, _map, _tools));
                _isDirty = true;
            }
        }

        private float Captured(string key, FrontReading reading)
        {
            foreach (WarMoment moment in _replay.Upcoming)
            {
                if (moment.FrontKey == key && moment.Kind == WarMomentKind.Captured)
                {
                    return moment.ActorId == reading.SideA.CountryId ? 1f : -1f;
                }
            }

            return 0f;
        }

        private void Repaint()
        {
            _isDirty = false;
            _movedCount = _replay.Current.Moved.Count;
            _tracks.Clear();
            foreach (FrontActor actor in _actors)
            {
                _tracks.Add(actor.Scene.Track);
            }

            _paint.Repaint(_tracks, _replay.Current);
        }
    }
}
