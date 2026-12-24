using System;
using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal abstract class CrisisPart
    {
        private const float WindowFade = 0.1f;
        private const float EndFade = 0.12f;

        private readonly bool _isChosen;
        private readonly CrisisSlots _slots;

        protected CrisisPart(CrisisPartConfig config, CrisisScene scene, CrisisTools tools)
        {
            Config = config;
            Scene = scene;
            Tools = tools;
            _isChosen = config.choices.Length == 0;
            _slots = new CrisisSlots(config, scene);
        }

        protected CrisisPartConfig Config { get; }
        protected CrisisScene Scene { get; }
        protected CrisisTools Tools { get; }

        protected Vector2 Middle
        {
            get
            {
                Vector2 heart = Config.site == "camp" ? Scene.Town.Camp : Scene.Spot;
                return heart + CityLine.Turn(Config.angle * Mathf.Deg2Rad) * (Config.offset * Unit);
            }
        }

        protected float Unit { get; private set; }

        protected bool IsBuilt => _slots.IsBuilt;

        protected float Presence
        {
            get
            {
                bool isAsked = _isChosen || Array.IndexOf(Config.choices, Scene.Case.ChoiceId) >= 0;
                float opened = Mathf.Clamp01((Scene.Progress - Config.from) / WindowFade + 1f);
                float closed = Config.until >= 1f ? 1f : Mathf.Clamp01((Config.until - Scene.Progress) / WindowFade);
                return isAsked ? opened * closed * Mathf.Clamp01(Scene.Power / EndFade) : 0f;
            }
        }

        public static CrisisPart Create(CrisisPartConfig config, CrisisScene scene, CrisisTools tools)
        {
            switch (config.kind)
            {
                case "move":
                    return new CrisisMovePart(config, scene, tools);
                case "fume":
                    return new CrisisFumePart(config, scene, tools);
                case "zone":
                    return new CrisisZonePart(config, scene, tools);
                case "storm":
                    return new CrisisStormPart(config, scene, tools);
                case "fight":
                    return new CrisisFightPart(config, scene, tools);
                case "fleet":
                    return new CrisisFleetPart(config, scene, tools);
                case "peak":
                    return new CrisisPeakPart(config, scene, tools);
                case "trek":
                    return new CrisisTrekPart(config, scene, tools);
                default:
                    return new CrisisStandPart(config, scene, tools);
            }
        }

        public void Update(CrisisLens lens)
        {
            Resize(lens);
            Step(lens);
        }

        public virtual void Reserve(CrisisLens lens, List<Vector3> pads) { }

        protected abstract void Step(CrisisLens lens);

        protected virtual float SpanOf() => Unit;

        protected void Resize(CrisisLens lens)
        {
            Unit = lens.SquareHead;
            _slots.Unit = Unit;
            _slots.Span = SpanOf();
        }

        protected bool TrySlot(int index, int count, out CrisisSlot slot) => _slots.TryFind(index, count, out slot);

        protected float Amount() => Mathf.Lerp(Config.least, Config.most, Scene.Power) * Presence;

        protected string Model(int index) =>
            Config.models[(int)(PropHash.Unit(Scene.Seed, index, 17) * Config.models.Length) % Config.models.Length];

        protected Color? Side()
        {
            switch (Config.side)
            {
                case "own":
                    return Tools.Places.ColorOf(Scene.Case.CountryId);
                case "foe":
                    return Scene.Case.OtherId.Length > 0 ? Tools.Places.ColorOf(Scene.Case.OtherId) : (Color?)null;
                default:
                    return null;
            }
        }

        protected float Noise(int index, int salt) => PropHash.Unit(Scene.Seed, index, salt);
    }
}
