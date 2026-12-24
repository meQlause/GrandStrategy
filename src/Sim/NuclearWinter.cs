using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;

namespace GS.Sim
{
    internal sealed class NuclearWinter : Forkable
    {
        private const double SootFloor = 1e-6;
        private readonly NuclearWinterRules _rules;
        private bool _hasActive;

        public NuclearWinter(NuclearWinterRules rules, double soot = 0.0)
        {
            _rules = rules;
            Soot = soot;
        }

        public double Soot { get; private set; }

        public NuclearWinter Fork()
        {
            return new NuclearWinter(_rules, Soot);
        }

        public void AddSoot(double amount)
        {
            if (amount > 0.0)
            {
                Soot += amount;
            }
        }

        public double FarmMultiplier()
        {
            if (Soot <= 0.0 || !_rules.IsActive)
            {
                return 1.0;
            }

            double severity = Soot / (_rules.HalfSoot + Soot);
            return Math.Max(0.0, 1.0 - (_rules.MaxFarmPenalty * severity));
        }

        public void Apply(IEnumerable<Country> countries)
        {
            double factor = FarmMultiplier();
            if (factor >= 1.0 && !_hasActive)
            {
                return;
            }

            _hasActive = factor < 1.0;
            foreach (ModifierSet modifiers in countries.Select(country => country.Modifiers))
            {
                modifiers.RemoveSource(MilitaryKeys.NuclearWinterSource);
                if (factor < 1.0)
                {
                    var modifier = new Modifier(MilitaryKeys.NuclearWinterSource, _rules.RecipeId, factor, 0.0);
                    modifiers.Put(modifier);
                }
            }
        }

        public void DecayYear()
        {
            if (Soot <= 0.0 || !_rules.IsActive)
            {
                return;
            }

            Soot = Math.Max(0.0, Soot * (1.0 - _rules.DecayPerYear));
            if (Soot < SootFloor)
            {
                Soot = 0.0;
            }
        }
    }
}
