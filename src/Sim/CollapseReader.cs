using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Data;

namespace GS.Sim
{
    internal static class CollapseReader
    {
        public static CollapseReading Read(ModelSet models, CollapseState state, IReadOnlyList<string> atRisk)
        {
            RevoltRules rules = models.Content.Collapse!.Revolt;
            string id = state.CountryId;
            bool isWarned = state.Stage == CollapseStage.Breaking;
            return new CollapseReading(id)
            {
                Stage = state.Stage,
                Arrears = models.Arrears.Level(id),
                Stress = state.Stress,
                Stability = models.Society.Read(id).Stability,
                StabilityLimit = rules.MaxStability,
                Hold = models.War.HoldOf(models.ById[id], rules.TroopsPerPerson),
                MonthsLeft = isWarned ? Math.Max(0, rules.WarningMonths + 1 - state.WarnedMonths) : 0,
                AtRisk = atRisk,
                Rebels = state.Rebels.ToList(),
                IsCapitalFight = state.Fight != null || HasLostCapital(state),
                CapitalTilt = state.Fight?.Tilt ?? 0.0,
                RebelTroops = RebelTroops(models, state),
                FallenYear = state.FallenYear,
            };
        }

        private static bool HasLostCapital(CollapseState state) =>
            state.FallenYear > 0 && state.Stage != CollapseStage.Fallen && state.Rebels.Count == 0;

        private static double RebelTroops(ModelSet models, CollapseState state)
        {
            WarRules rules = models.War.Rules;
            double field = state.Rebels.Sum(id => models.ById[id].Ledger.Get(rules.Stocks.TroopsId));
            return field + (state.Fight?.Troops(rules) ?? 0.0);
        }
    }
}
