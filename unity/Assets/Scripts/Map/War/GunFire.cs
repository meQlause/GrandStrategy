using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class GunFire
    {
        private const float ShellTime = 0.85f;
        private const float RoundTime = 0.17f;

        private readonly FrontScene _scene;
        private readonly WarTools _tools;
        private readonly WreckField _wrecks;
        private readonly List<Hit> _hits = new List<Hit>();

        public GunFire(FrontScene scene, WarTools tools, WreckField wrecks)
        {
            _scene = scene;
            _tools = tools;
            _wrecks = wrecks;
        }

        public void Step(WarView view)
        {
            for (int index = _hits.Count - 1; index >= 0; index--)
            {
                Hit hit = _hits[index];
                hit.Delay -= view.Delta;
                _hits[index] = hit;
                if (hit.Delay <= 0f)
                {
                    _hits.RemoveAt(index);
                    Land(hit, view);
                }
            }
        }

        public void Plan(Vector2 spot, float delay, float size) =>
            _hits.Add(new Hit { Spot = spot, Delay = delay, Size = size });

        public void Exchange(UnitGroup group, WarView view)
        {
            group.GunTimer -= view.Delta * _scene.Heat;
            if (group.Presence < 0.5f || group.GunTimer > 0f)
            {
                return;
            }

            group.GunTimer = Random.Range(0.12f, 0.54f);
            bool isAttack = Random.value < 0.58f;
            BattleUnit shooter = Pick(isAttack ? group.Attackers : group.Defenders);
            BattleUnit target = Pick(isAttack ? group.Defenders : group.Attackers);
            if (shooter != null && target != null)
            {
                Fire(shooter, target, isAttack, view.Unit);
            }
        }

        public void Barrage(Vector3 from, Vector2 toward, float length, string sound)
        {
            Vector2 way = (toward - new Vector2(from.x, from.z)).normalized;
            _tools.Effects.Muzzle(from, new Vector3(way.x, 0f, way.y), length * 1.1f);
            _tools.Sounds.Play(sound);
            Plan(toward + Random.insideUnitCircle * (length * 1.2f), ShellTime, length * Random.Range(0.5f, 0.8f));
        }

        private void Fire(BattleUnit shooter, BattleUnit target, bool isAttack, float length)
        {
            Vector2 aim = target.Spot + Random.insideUnitCircle * (length * 0.45f);
            Vector2 way = (aim - shooter.Spot).normalized;
            var heading = new Vector3(way.x, 0f, way.y);
            Vector3 muzzle = _scene.Ground(shooter.Spot, length * 0.24f) + heading * (length * 0.5f);
            Vector3 end = _scene.Ground(aim, length * 0.12f);
            if (shooter.Weapon == "rifle")
            {
                _tools.Effects.Tracer(muzzle, end, RoundTime, length * 0.014f);
                _tools.Effects.Tracer(muzzle + heading * (length * 0.3f), end, RoundTime * 1.5f, length * 0.014f);
                return;
            }

            bool isShell = shooter.Weapon == "shell";
            shooter.Recoil = 1f;
            _tools.Effects.Muzzle(muzzle, heading, length * (isShell ? 1.1f : 0.8f));
            if (!isShell)
            {
                _tools.Effects.Tracer(muzzle, end, RoundTime, length * 0.022f);
            }

            _tools.Sounds.Play(isShell ? "artillery" : "tank");
            var hit = new Hit { Spot = aim, Target = target, LossRate = isAttack ? 0.16f : 0.1f };
            hit.Delay = isShell ? ShellTime : RoundTime;
            hit.Size = length * (isShell ? Random.Range(0.55f, 0.85f) : Random.Range(0.3f, 0.52f));
            _hits.Add(hit);
        }

        private void Land(Hit hit, WarView view)
        {
            if (!_scene.IsLand(hit.Spot))
            {
                _tools.Effects.Splash(_scene.Ground(hit.Spot, 0f), hit.Size);
                return;
            }

            _tools.Effects.Explosion(_scene.Ground(hit.Spot, 0f), hit.Size);
            _tools.Sounds.Play("blast");
            BattleUnit target = hit.Target;
            bool canBurn = target != null && target.IsAlive && target.Weapon != "rifle";
            if (canBurn && view.IsMoving && _wrecks.HasRoom && Random.value < hit.LossRate)
            {
                _wrecks.Add(target);
                _tools.Effects.Explosion(_scene.Ground(target.Spot, 0f), view.Unit * 0.85f);
                target.IsAlive = false;
            }
        }

        private static BattleUnit Pick(BattleUnit[] units)
        {
            int first = Random.Range(0, units.Length);
            for (int step = 0; step < units.Length; step++)
            {
                BattleUnit unit = units[(first + step) % units.Length];
                if (unit != null && unit.IsAlive && unit.Size > 0.5f)
                {
                    return unit;
                }
            }

            return null;
        }

        private struct Hit
        {
            public Vector2 Spot;
            public float Delay;
            public float Size;
            public BattleUnit Target;
            public float LossRate;
        }
    }
}
