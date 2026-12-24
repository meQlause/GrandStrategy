using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class WreckField
    {
        private static readonly Vector4 Soot = new Vector4(0.24f, 0.225f, 0.215f, 0.42f);

        private readonly FrontScene _scene;
        private readonly WarTools _tools;
        private readonly List<Wreck> _wrecks = new List<Wreck>();

        public WreckField(FrontScene scene, WarTools tools)
        {
            _scene = scene;
            _tools = tools;
        }

        public bool HasRoom => _wrecks.Count < _tools.Config.force.wrecksMax;

        public void Add(BattleUnit unit)
        {
            _wrecks.Add(
                new Wreck
                {
                    Name = unit.Name,
                    Spot = unit.Spot,
                    Heading = unit.Heading,
                    Life = Random.Range(6f, 10f),
                    Tilt = Random.Range(-7f, 7f),
                }
            );
        }

        public void Step(WarView view)
        {
            float length = view.Unit;
            for (int index = _wrecks.Count - 1; index >= 0; index--)
            {
                Wreck wreck = _wrecks[index];
                wreck.Life -= view.Delta;
                _wrecks[index] = wreck;
                if (wreck.Life <= 0f)
                {
                    _wrecks.RemoveAt(index);
                    continue;
                }

                var pose = new UnitPose
                {
                    Position = _scene.Ground(wreck.Spot, 0f),
                    Heading = wreck.Heading,
                    Length = length * 0.95f * Mathf.Min(1f, wreck.Life / 1.5f) * view.Models,
                    Roll = wreck.Tilt,
                };
                _tools.Units.AddWreck(wreck.Name, _scene.Track.Holder.CountryId, pose);
                Burn(wreck, view);
            }
        }

        private void Burn(Wreck wreck, WarView view)
        {
            if (Random.value > view.Delta * 5f)
            {
                return;
            }

            float length = view.Unit;
            FxKind kind = Random.value < 0.35f ? FxKind.Fire : FxKind.Smoke;
            var rise = new Vector3(length * 0.1f, length * Random.Range(0.5f, 0.9f), 0f);
            var form = (Soot, new Vector3(1.9f, length * 0.14f, length * 0.75f));
            _tools.Effects.Drift(kind, _scene.Ground(wreck.Spot, length * 0.25f), rise, form);
        }

        private struct Wreck
        {
            public string Name;
            public Vector2 Spot;
            public Vector2 Heading;
            public float Life;
            public float Tilt;
        }
    }
}
