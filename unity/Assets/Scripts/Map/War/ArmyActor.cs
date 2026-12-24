using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class ArmyActor
    {
        private const float Spread = 1.02f;

        private static readonly Vector4 Dust = new Vector4(0.62f, 0.54f, 0.4f, 0.4f);

        private readonly FrontScene _scene;
        private readonly WarTools _tools;
        private readonly WreckField _wrecks;
        private readonly GunFire _guns;

        public ArmyActor(FrontScene scene, WarTools tools)
        {
            _scene = scene;
            _tools = tools;
            _wrecks = new WreckField(scene, tools);
            _guns = new GunFire(scene, tools, _wrecks);
        }

        public GunFire Guns => _guns;

        public void Step(WarView view)
        {
            float attack = _scene.Track.Amount(force => force.Troops, true);
            float defend = _scene.Track.Amount(force => force.Troops, false);
            float share = attack / Mathf.Max(attack + defend, 0.001f);
            int attackers = Mathf.RoundToInt(Mathf.Clamp(2f + share * 4f, 2f, 5f) * 1.8f) + 1;
            int defenders = Mathf.RoundToInt(Mathf.Clamp(2f + (1f - share) * 4f, 2f, 5f)) + 2;
            foreach (UnitGroup group in _scene.Groups)
            {
                if (group.Presence > 0.03f && group.IsReady)
                {
                    Line(group, true, attackers, view);
                    Line(group, false, defenders, view);
                    _guns.Exchange(group, view);
                }
            }

            _guns.Step(view);
            _wrecks.Step(view);
        }

        private void Line(UnitGroup group, bool isAttack, int count, WarView view)
        {
            WarFormationSlot[] slots = isAttack ? _tools.Config.attackers : _tools.Config.defenders;
            BattleUnit[] units = isAttack ? group.Attackers : group.Defenders;
            string country = isAttack ? _scene.Track.Pusher.CountryId : _scene.Track.Holder.CountryId;
            for (int index = 0; index < slots.Length && index < units.Length; index++)
            {
                BattleUnit unit = units[index];
                if (index >= count || !FindPlace(group, slots[index], view.Unit, out Vector2 place))
                {
                    if (unit != null)
                    {
                        unit.IsAlive = false;
                    }

                    continue;
                }

                unit = Join(units, index, slots[index], place);
                Move(unit, place, group.Normal * (isAttack ? 1f : -1f), view);
                Show(unit, country, slots[index].size * group.Presence, view);
            }
        }

        private bool FindPlace(UnitGroup group, WarFormationSlot slot, float unit, out Vector2 place)
        {
            for (float share = 1f; share > 0f; share -= 0.35f)
            {
                place = group.Local(slot.side * unit * Spread * share, slot.ahead * unit * Spread);
                if (_scene.IsLand(place))
                {
                    return true;
                }
            }

            place = group.Spot;
            return false;
        }

        private static BattleUnit Join(BattleUnit[] units, int index, WarFormationSlot slot, Vector2 place)
        {
            BattleUnit unit = units[index] ??= new BattleUnit { Seed = Random.value * 9f };
            if (!unit.IsAlive)
            {
                unit.IsAlive = true;
                unit.Spot = place;
                unit.Heading = Vector2.zero;
                unit.Size = 0f;
            }

            unit.Name = slot.unit;
            unit.Weapon = slot.weapon;
            return unit;
        }

        private void Move(BattleUnit unit, Vector2 place, Vector2 facing, WarView view)
        {
            float length = view.Unit;
            var idle = new Vector2(Mathf.Sin(view.Time * 0.5f + unit.Seed), Mathf.Cos(view.Time * 0.37f + unit.Seed));
            Vector2 gap = place + idle * (length * 0.1f) - unit.Spot;
            float distance = gap.magnitude;
            if (distance > length * 14f)
            {
                unit.Spot = place;
                unit.Size = 0f;
                return;
            }

            float speed = Mathf.Clamp(distance * 1.7f, 0f, length * 5f);
            unit.Spot += distance > 0f ? gap / distance * Mathf.Min(distance, speed * view.Delta) : Vector2.zero;
            unit.Speed = Mathf.Lerp(unit.Speed, speed, WarView.Damp(5f, view.Delta));
            bool isDriving = unit.Speed > length * 0.55f;
            unit.Heading = Turn(unit.Heading, isDriving ? gap : facing, WarView.Damp(4f, view.Delta));
            unit.Size = Mathf.Min(1f, unit.Size + view.Delta * 2.5f);
            unit.Recoil *= Mathf.Exp(-9f * view.Delta);
            if (unit.Speed > length * 0.5f && Random.value < view.Traffic * 9f)
            {
                var form = (Dust, new Vector3(1.1f, length * 0.12f, length * 0.5f));
                Vector3 spot = _scene.Ground(unit.Spot, length * 0.06f);
                _tools.Effects.Drift(FxKind.Dust, spot, Vector3.up * (length * 0.12f), form);
            }
        }

        private void Show(BattleUnit unit, string country, float size, WarView view)
        {
            Vector2 kick = unit.Heading * (unit.Recoil * view.Unit * 0.13f);
            var pose = new UnitPose
            {
                Position = _scene.Ground(unit.Spot - kick, 0f),
                Heading = unit.Heading,
                Length = view.Unit * size * unit.Size * view.Models,
                Pitch = unit.Recoil * 3f,
            };
            _tools.Units.Add(unit.Name, country, pose);
        }

        internal static Vector2 Turn(Vector2 from, Vector2 toward, float share)
        {
            if (from.sqrMagnitude < 0.0001f || toward.sqrMagnitude < 0.0000001f)
            {
                return toward.sqrMagnitude > 0f ? toward.normalized : Vector2.up;
            }

            float angle = Vector2.SignedAngle(from, toward) * share * Mathf.Deg2Rad;
            float cosine = Mathf.Cos(angle);
            float sine = Mathf.Sin(angle);
            return new Vector2(from.x * cosine - from.y * sine, from.x * sine + from.y * cosine).normalized;
        }
    }
}
