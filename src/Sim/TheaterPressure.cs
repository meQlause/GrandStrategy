using System;
using System.Collections.Generic;
using GS.Core;
using GS.War;
using Border = System.Collections.Generic.IReadOnlyList<string>;
using Borders = System.ValueTuple<
    System.Collections.Generic.IReadOnlyList<string>,
    System.Collections.Generic.IReadOnlyList<string>
>;

namespace GS.Sim
{
    internal static class TheaterPressure
    {
        public static double Resolve(WarField field, Front front, Borders borders, double weeks)
        {
            double support = 0.0;
            foreach (TheaterRule rule in field.Rules.Combat.Field.Theaters)
            {
                double capacityA = Commit(field.Countries[front.SideA], field.Rules, rule, weeks);
                double capacityB =
                    Commit(field.Countries[front.SideB], field.Rules, rule, weeks)
                    + AllySupport.TheaterCapacity(field, front, rule, weeks);
                support += ResolveTheater(field, front, borders, new TheaterClash(rule, capacityA, capacityB, weeks));
            }

            return support;
        }

        private static double ResolveTheater(WarField field, Front front, Borders borders, TheaterClash clash)
        {
            double total = clash.CapacityA + clash.CapacityB;
            if (total <= 0.0)
            {
                return 0.0;
            }

            double lead = (clash.CapacityA - clash.CapacityB) / total;
            if (lead == 0.0)
            {
                return 0.0;
            }

            double factor = Defend(field, front, clash, lead > 0.0);
            double effectiveLead = lead * factor;
            Border border = lead > 0.0 ? borders.Item2 : borders.Item1;
            string? target = FrontLine.Target(field.Map, field.Rules.Combat.Battle, border);
            Damage(field.Damage, clash.Rule, target, Math.Abs(effectiveLead) * clash.Weeks);
            return effectiveLead * clash.Rule.Support;
        }

        private static double Defend(WarField field, Front front, TheaterClash clash, bool isSideALeading)
        {
            if (!clash.Rule.Defense.IsActive)
            {
                return 1.0;
            }

            Country attacker = field.Countries[isSideALeading ? front.SideA : front.SideB];
            Country defender = field.Countries[isSideALeading ? front.SideB : front.SideA];
            return Intercept(field.Rules, clash, attacker, defender);
        }

        private static double Intercept(WarRules rules, TheaterClash clash, Country attacker, Country defender)
        {
            TheaterDefense defense = clash.Rule.Defense;
            double stock = defender.Ledger.Get(defense.StockId);
            double ready = stock * Supply.Ratio(defender.Ledger, rules, stock * clash.Weeks);
            if (ready <= 0.0)
            {
                return 1.0;
            }

            double attackerAir = Math.Max(clash.CapacityA, clash.CapacityB);
            double effectiveDefense = ready * defense.Intercept * TechScale.Read(defender, TechTargets.Intercept);
            if (effectiveDefense <= 0.0)
            {
                return 1.0;
            }

            double screen = effectiveDefense / (effectiveDefense + attackerAir);
            double exposed = attackerAir / TechScale.Read(attacker, TechTargets.Air);
            defender.Ledger.Remove(defense.StockId, ready * PeriodFraction(defense.Cost, clash.Weeks));
            attacker.Ledger.Remove(
                clash.Rule.StockId,
                exposed * PeriodFraction(defense.Attrition * screen, clash.Weeks)
            );
            return 1.0 - screen;
        }

        private static double Commit(Country country, WarRules rules, TheaterRule profile, double weeks)
        {
            StockLedger ledger = country.Ledger;
            double stock = ledger.Get(profile.StockId);
            double ready = stock * Supply.Ratio(ledger, rules, stock * weeks);
            ledger.Remove(profile.StockId, ready * PeriodFraction(profile.Cost, weeks));
            return ready * TechScale.Read(country, TechTargets.Air);
        }

        private static void Damage(ProvinceDamage damage, TheaterRule rule, string? target, double pressure)
        {
            if (target == null || pressure == 0.0)
            {
                return;
            }

            foreach (KeyValuePair<string, double> impact in rule.Damage)
            {
                damage.Inflict(target, impact.Key, PeriodFraction(impact.Value, pressure));
            }
        }

        private static double PeriodFraction(double fraction, double periods)
        {
            return 1.0 - Math.Pow(1.0 - fraction, periods);
        }

        private readonly struct TheaterClash
        {
            public TheaterClash(TheaterRule rule, double capacityA, double capacityB, double weeks)
            {
                Rule = rule;
                CapacityA = capacityA;
                CapacityB = capacityB;
                Weeks = weeks;
            }

            public TheaterRule Rule { get; }

            public double CapacityA { get; }

            public double CapacityB { get; }

            public double Weeks { get; }
        }
    }
}
