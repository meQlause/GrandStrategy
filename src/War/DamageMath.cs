using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using Affected = GS.Core.SlotTable<string, bool>;
using Kinds = System.Collections.Generic.IReadOnlyList<GS.Core.DamageKind>;
using Losses = System.Collections.Generic.Dictionary<string, double>;
using Outputs = System.Collections.Generic.IReadOnlyCollection<string>;
using Sensitivity = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.War
{
    internal readonly struct LossScope
    {
        public LossScope(StockLedger damage, double share, Outputs? local)
        {
            Damage = damage;
            Share = share;
            Local = local;
        }

        public StockLedger Damage { get; }

        public double Share { get; }

        public Outputs? Local { get; }
    }

    internal static class DamageMath
    {
        public static double ProductionFactor(Kinds kinds, StockLedger ledger, string recipeId, Sensitivity sensitivity)
        {
            double loss = 0.0;
            foreach (DamageKind kind in kinds)
            {
                double impact = kind.Impacts.GetValueOrDefault(recipeId);
                double weight = sensitivity?.GetValueOrDefault(kind.StockId, 1.0) ?? 1.0;
                loss += ledger.Get(kind.StockId) * impact * weight;
            }

            return Math.Max(0.0, 1.0 - loss);
        }

        public static double NonRadiation(Kinds kinds, StockLedger ledger)
        {
            var repairable = kinds.Where(kind => kind.Rates.Repair > 0.0).ToList();
            return repairable.Count == 0 ? 0.0 : repairable.Average(kind => ledger.Get(kind.StockId));
        }

        public static void ApplyLosses(Country country, Losses losses, Affected affected, string source)
        {
            string id = country.CountryId;
            country.Modifiers.RemoveSource(source);
            affected.Remove(id);
            foreach (KeyValuePair<string, double> loss in losses.Where(item => item.Value > 0.0))
            {
                country.Modifiers.Put(source, loss.Key, Math.Max(0.0, 1.0 - loss.Value), 0.0);
                affected[id] = true;
            }
        }

        public static void AddLosses(Kinds kinds, LossScope scope, Losses losses)
        {
            foreach (DamageKind kind in kinds)
            {
                foreach (KeyValuePair<string, double> impact in kind.Impacts)
                {
                    if (scope.Local?.Contains(impact.Key) != true)
                    {
                        double added = scope.Damage.Get(kind.StockId) * scope.Share * impact.Value;
                        losses[impact.Key] = losses.GetValueOrDefault(impact.Key) + added;
                    }
                }
            }
        }
    }
}
