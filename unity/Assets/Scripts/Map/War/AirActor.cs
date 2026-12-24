using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class AirActor
    {
        private const int BombCount = 4;
        private const float BombShare = 0.27f;

        private static readonly Vector4 Vapor = new Vector4(0.95f, 0.97f, 1f, 0.34f);

        private readonly FrontScene _scene;
        private readonly WarTools _tools;
        private readonly GunFire _guns;
        private readonly RouteActor _routes;
        private readonly List<Sortie> _sorties = new List<Sortie>();
        private float _timer = 2f;

        public AirActor(FrontScene scene, WarTools tools, GunFire guns, RouteActor routes)
        {
            _scene = scene;
            _tools = tools;
            _guns = guns;
            _routes = routes;
        }

        public void Step(WarView view)
        {
            float attack = _scene.Track.Amount(force => force.Aircraft, true);
            float defend = _scene.Track.Amount(force => force.Aircraft, false);
            Launch(attack, defend, view);
            for (int index = _sorties.Count - 1; index >= 0; index--)
            {
                Sortie sortie = _sorties[index];
                sortie.Step(view.Delta, Mathf.Max(1.5f, view.Unit * 9f));
                if (sortie.IsDone)
                {
                    _sorties.RemoveAt(index);
                    continue;
                }

                Fly(sortie, view);
            }

            if (attack > _tools.Config.force.helicopterFrom && _scene.GroupCount > 0 && !_scene.Track.IsOver)
            {
                Hover(_scene.Groups[_scene.GroupCount / 2], view);
            }
        }

        private void Launch(float attack, float defend, WarView view)
        {
            _timer -= view.Delta * (view.IsMoving ? 1f : 0.45f);
            float total = attack + defend;
            if (_timer > 0f || total < 0.5f || _scene.GroupCount == 0 || _scene.Track.IsOver)
            {
                return;
            }

            WarForceConfig force = _tools.Config.force;
            float pause = Mathf.Clamp(force.sortieSeconds / total, force.sortieMin, force.sortieMax);
            _timer = pause * Random.Range(0.7f, 1.3f);
            UnitGroup group = _scene.Groups[Random.Range(0, _scene.GroupCount)];
            bool isAttack = Random.value < attack / total;
            float side = isAttack ? 1f : -1f;
            Vector2 target = group.Local(0f, view.Unit * 1.8f * side) + Random.insideUnitCircle * view.Unit;
            string country = (isAttack ? _scene.Track.Pusher : _scene.Track.Holder).CountryId;
            Vector2 start = isAttack && !_routes.IsFar
                ? _routes.Staging - group.Normal * view.Unit
                : _tools.Cities.Staging(country, group.Spot, _tools.Config.arrow);
            _sorties.Add(Sortie.Plan((start, target), isAttack, view.Unit));
            _tools.Sounds.Play("jet");
        }

        private void Fly(Sortie sortie, WarView view)
        {
            float length = view.Unit;
            float height = length * 2.1f + 0.05f;
            string country = (sortie.IsAttack ? _scene.Track.Pusher : _scene.Track.Holder).CountryId;
            var side = new Vector2(sortie.Heading.y, -sortie.Heading.x);
            for (int wing = 0; wing < 2; wing++)
            {
                Vector2 spot = sortie.Spot + (side - sortie.Heading) * (wing * length * 1.1f);
                var pose = new UnitPose
                {
                    Position = _scene.Ground(spot, height),
                    Heading = sortie.Heading,
                    Length = length * 1.35f * sortie.Presence * view.Models,
                    Roll = sortie.Roll,
                    Altitude = height,
                    IsFree = true,
                };
                _tools.Units.Add(sortie.Unit, country, pose);
                if (Random.value < view.Traffic * 30f)
                {
                    Vector3 tail = pose.Position - Flat(sortie.Heading) * (length * 0.7f);
                    _tools.Effects.Emit(FxKind.Smoke, tail, Vapor, new Vector3(1.1f, length * 0.05f, length * 0.2f));
                }
            }

            if (sortie.Share > BombShare && sortie.Bombs < BombCount)
            {
                sortie.Bombs++;
                Vector2 spot = sortie.Spot + sortie.Heading * (length * (0.6f + sortie.Bombs * 0.55f));
                _guns.Plan(spot, 0.28f + sortie.Bombs * 0.09f, length * 0.72f);
            }
        }

        private void Hover(UnitGroup group, WarView view)
        {
            float length = view.Unit;
            for (int index = 0; index < 2 && group.IsReady; index++)
            {
                float angle = view.Time * 0.35f + index * 3.1f;
                Vector2 spot = group.Local(Mathf.Sin(angle) * length * 2.1f, -length * (1.5f + index * 0.7f));
                float height = length * (1.15f + 0.08f * Mathf.Sin(view.Time * 2f + index));
                var pose = new UnitPose
                {
                    Position = _scene.Ground(spot, height),
                    Heading = (group.Normal + group.Side * (Mathf.Cos(angle) * 0.3f)).normalized,
                    Length = length * 1.1f * group.Presence * view.Models,
                    Pitch = -7f,
                    Altitude = height,
                    IsFree = true,
                };
                _tools.Units.Add("heli_attack", _scene.Track.Pusher.CountryId, pose);
                if (Random.value < view.Delta * 0.7f * _scene.Heat)
                {
                    Salvo(group, pose, length);
                }
            }
        }

        private void Salvo(UnitGroup group, UnitPose pose, float length)
        {
            Vector2 aim = group.Local(Random.Range(-1f, 1f) * length, length * Random.Range(1f, 2.6f));
            for (int shot = 0; shot < 3; shot++)
            {
                Vector2 spot = aim + Random.insideUnitCircle * (length * 0.4f);
                _tools.Effects.Tracer(pose.Position, _scene.Ground(spot, 0f), 0.3f + shot * 0.06f, length * 0.03f);
                _guns.Plan(spot, 0.3f + shot * 0.06f, length * 0.3f);
            }
        }

        private static Vector3 Flat(Vector2 way) => new Vector3(way.x, 0f, way.y);
    }
}
