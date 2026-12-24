using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class MissileActor
    {
        private static readonly Vector4 Flame = new Vector4(1f, 0.75f, 0.4f, 1.4f);
        private static readonly Vector4 Trail = new Vector4(0.93f, 0.92f, 0.9f, 0.55f);

        private readonly FrontScene _scene;
        private readonly WarTools _tools;
        private readonly List<Shot> _shots = new List<Shot>();
        private readonly float[] _stock = new float[2];
        private readonly float[] _spent = new float[2];
        private int _count;

        public MissileActor(FrontScene scene, WarTools tools)
        {
            _scene = scene;
            _tools = tools;
        }

        public void Step(WarView view)
        {
            Watch(0, view);
            Watch(1, view);
            for (int index = _shots.Count - 1; index >= 0; index--)
            {
                Shot shot = _shots[index];
                shot.Share += view.Delta / shot.Seconds;
                _shots[index] = shot;
                if (shot.Share >= 1f)
                {
                    _shots.RemoveAt(index);
                    _tools.Effects.Explosion(shot.Until, view.Unit * 0.95f);
                    _tools.Sounds.Play("strike");
                    continue;
                }

                Fly(shot, view);
            }
        }

        private void Watch(int side, WarView view)
        {
            WarForceConfig force = _tools.Config.force;
            float now = _scene.Track.Amount(item => item.Missiles, side == 0);
            _spent[side] += view.IsMoving ? Mathf.Max(0f, _stock[side] - now) : 0f;
            _stock[side] = now;
            float step = Mathf.Max(force.missileStep, now * force.missileShare);
            if (_spent[side] > step && _shots.Count < force.missilesMax)
            {
                _spent[side] = 0f;
                Launch(side == 0, view.Unit);
            }
        }

        private void Launch(bool isAttack, float length)
        {
            string from = (isAttack ? _scene.Track.Pusher : _scene.Track.Holder).CountryId;
            string until = (isAttack ? _scene.Track.Holder : _scene.Track.Pusher).CountryId;
            Vector2 center = _scene.HasCenter ? _scene.Center : _scene.Track.Field.Entry;
            Vector2 start = _tools.Cities.Staging(from, center, _tools.Config.arrow);
            Vector2 end = _tools.Cities.Target(until, center, ++_count);
            float gap = Vector2.Distance(start, end);
            var shot = new Shot
            {
                From = _scene.Ground(start + Random.insideUnitCircle * 0.15f, 0f),
                Until = _scene.Ground(end + Random.insideUnitCircle * 0.18f, 0f),
                Seconds = Mathf.Clamp(gap * 0.75f, 1.2f, 2.6f),
                Height = Mathf.Min(gap * 0.42f, 6f),
            };
            _shots.Add(shot);
            _tools.Effects.Explosion(shot.From, length * 0.5f);
            _tools.Sounds.Play("launch");
        }

        private void Fly(Shot shot, WarView view)
        {
            float length = view.Unit;
            Vector3 head = shot.Point(shot.Share);
            Vector3 tail = shot.Point(Mathf.Max(0f, shot.Share - 0.03f));
            _tools.Effects.Emit(FxKind.Flash, head, Flame, new Vector3(0.08f, length * 0.22f, length * 0.2f));
            for (int index = 0; index < 2; index++)
            {
                Vector3 spot = Vector3.Lerp(tail, head, Random.value);
                _tools.Effects.Emit(FxKind.Smoke, spot, Trail, new Vector3(1.8f, length * 0.07f, length * 0.27f));
            }
        }

        private struct Shot
        {
            public Vector3 From;
            public Vector3 Until;
            public float Seconds;
            public float Height;
            public float Share;

            public Vector3 Point(float share) =>
                Vector3.Lerp(From, Until, share) + Vector3.up * (4f * Height * share * (1f - share) + 0.03f);
        }
    }
}
