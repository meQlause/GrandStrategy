using System;
using System.Collections.Generic;

namespace GS.Shapes
{
    public sealed class ForgeBook
    {
        public const float LastAge = 6f;
        private const float AgeStep = 0.5f;

        private readonly Dictionary<string, NationDesign> _nations = new Dictionary<string, NationDesign>();
        private readonly ForgeRules _rules;

        internal ForgeBook(ForgeRules rules)
        {
            _rules = rules;
        }

        public IEnumerable<string> Models => _rules.Kinds.Keys;

        public static ForgeBook Load(string json) => new ForgeBook(ForgeRulesReader.Read(json));

        public int Budget(int detail) => _rules.Budgets[Math.Clamp(detail, 0, _rules.Budgets.Count - 1)];

        public ForgeKind? Kind(string model)
        {
            return _rules.Kinds.TryGetValue(model, out ForgeKind? kind) ? kind : null;
        }

        public float AgeOf(ForgeKind kind, Func<string, bool> knows, Func<string, int> tier)
        {
            ForgeKind asked = kind ?? throw new ArgumentNullException(nameof(kind));
            Func<string, int> reached = tier ?? throw new ArgumentNullException(nameof(tier));
            float age = _rules.Ladders[asked.Ladder].Read(knows, _rules.Reach);
            if (age < 0f)
            {
                age = 0f;
                foreach (KeyValuePair<string, IReadOnlyList<float>> item in _rules.Fallback)
                {
                    int step = Math.Clamp(reached(item.Key), 0, item.Value.Count - 1);
                    age = Math.Max(age, item.Value[step]);
                }
            }

            return MathF.Round(Math.Clamp(age, 0f, LastAge) / AgeStep) * AgeStep;
        }

        public NationDesign Nation(string countryId, Func<string, double>? stock)
        {
            string known = countryId ?? throw new ArgumentNullException(nameof(countryId));
            if (!_nations.TryGetValue(known, out NationDesign? nation))
            {
                nation = new NationDesign(known, SeedOf(known));
                nation.Facet = _rules.Facet(nation.Chance(1));
                _nations[known] = nation;
            }

            if (stock != null)
            {
                Teach(nation, stock);
            }

            return nation;
        }

        public ForgePaint Paint(NationDesign nation, ForgeKind kind, float age)
        {
            NationDesign owner = nation ?? throw new ArgumentNullException(nameof(nation));
            return ForgePainter.Paint(_rules, owner, kind ?? throw new ArgumentNullException(nameof(kind)), age);
        }

        private static int SeedOf(string text)
        {
            uint seed = 2166136261u;
            foreach (char letter in text)
            {
                seed = unchecked((seed ^ letter) * 16777619u);
            }

            return (int)(seed & 0xFFFF);
        }

        private void Teach(NationDesign nation, Func<string, double> stock)
        {
            foreach (ForgeTrait trait in _rules.Traits)
            {
                float rival = nation.Traits.TryGetValue(trait.Against, out float held) ? held : 0f;
                nation.Learn(trait.Name, Math.Max(0f, trait.Read(stock) - rival));
            }
        }
    }
}
