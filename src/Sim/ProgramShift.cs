using System;
using System.Collections.Generic;
using GS.Core;
using Steps = System.Collections.Generic.IReadOnlyDictionary<string, int>;

namespace GS.Sim
{
    internal static class ProgramShift
    {
        private const double Tiny = 1e-12;

        public static void Apply(Country country, ModelSet models)
        {
            IReadOnlyList<ProgramPackage> packages = models.Finance.Rules.Programs.Packages;
            if (packages.Count == 0)
            {
                return;
            }

            FiscalPolicy policy = models.Finance.Policy(country.CountryId);
            for (int index = 0; index < packages.Count; index++)
            {
                ProgramPackage package = packages[index];
                int start = Step(policy.StartSteps, package.Target);
                IReadOnlyList<ProgramEffect> effects = package.Between(start, Step(policy.Steps, package.Target));
                for (int item = 0; item < effects.Count; item++)
                {
                    Put(country.Modifiers, package.Source, effects[item]);
                }
            }
        }

        public static double Factor(ModelSet models, string countryId, string target)
        {
            FiscalPolicy policy = models.Finance.Policy(countryId);
            double factor = 1.0;
            foreach (ProgramPackage package in models.Finance.Rules.Programs.Packages)
            {
                int start = Step(policy.StartSteps, package.Target);
                foreach (ProgramEffect effect in package.Between(start, Step(policy.Steps, package.Target)))
                {
                    factor *= effect.Target == target ? effect.Multiplier : 1.0;
                }
            }

            return factor;
        }

        private static int Step(Steps steps, string target) => steps.TryGetValue(target, out int found) ? found : 0;

        private static void Put(ModifierSet modifiers, string source, ProgramEffect effect)
        {
            Modifier? held = modifiers.Find(source, effect.Target);
            bool isNeutral = Math.Abs(effect.Multiplier - 1.0) <= Tiny && Math.Abs(effect.Addend) <= Tiny;
            if (held == null && isNeutral)
            {
                return;
            }

            if (effect.Years <= 0.0)
            {
                modifiers.Put(source, effect.Target, effect.Multiplier, effect.Addend);
                return;
            }

            double pace = effect.Span / (effect.Years * TickScheduler.MonthsPerYear);
            double multiplier = Toward(held?.Multiplier ?? 1.0, effect.Multiplier, pace);
            double addend = Toward(held?.Addend ?? 0.0, effect.Addend, pace);
            modifiers.Put(source, effect.Target, multiplier, addend);
        }

        private static double Toward(double current, double goal, double pace) =>
            current + Math.Clamp(goal - current, -pace, pace);
    }
}
