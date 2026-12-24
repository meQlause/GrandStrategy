using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using Countries = System.Collections.Generic.IReadOnlyDictionary<string, GS.Core.Country>;
using Outputs = System.Collections.Generic.IReadOnlyCollection<string>;
using Provinces = System.Collections.Generic.IEnumerable<string>;
using Sensitivity = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.War
{
    public sealed partial class ProvinceDamage : Forkable
    {
        private const string ModifierSource = "province_damage";
        private readonly IReadOnlyList<DamageKind> _kinds;
        private SlotTable<string, StockLedger> _damage = new SlotTable<string, StockLedger>();
        private SlotTable<string, bool> _affected = new SlotTable<string, bool>();

        public ProvinceDamage(IReadOnlyList<DamageKind> kinds)
        {
            _kinds = kinds;
        }

        public bool IsEmpty => _damage.Count == 0;

        public ProvinceDamage Fork() => Fork(_damage.Keys);

        public ProvinceDamage Fork(IEnumerable<string> activeProvinces)
        {
            Provinces active = activeProvinces ?? throw new ArgumentNullException(nameof(activeProvinces));
            var copy = new ProvinceDamage(_kinds);
            if (_damage.Count == 0 && _affected.Count == 0)
            {
                return copy;
            }

            foreach (string id in active)
            {
                if (_damage.TryGetValue(id, out StockLedger? ledger))
                {
                    copy._damage[id] = ledger.Clone();
                }
            }

            copy._affected = _affected.Packed();
            return copy;
        }

        public double Read(string provinceId, string stockId) =>
            _damage.TryGetValue(provinceId, out StockLedger? ledger) ? ledger.Get(stockId) : 0.0;

        public double ProductionFactor(string provinceId, string recipeId, Sensitivity sensitivity)
        {
            if (_damage.Count == 0 || !_damage.TryGetValue(provinceId, out StockLedger? ledger))
            {
                return 1.0;
            }

            return DamageMath.ProductionFactor(_kinds, ledger, recipeId, sensitivity);
        }

        public double Health(string provinceId)
        {
            if (_damage.Count == 0 || !_damage.TryGetValue(provinceId, out StockLedger? ledger))
            {
                return 1.0;
            }

            return Math.Max(0.0, 1.0 - _kinds.Average(kind => ledger.Get(kind.StockId)));
        }

        public double NonRadiation(string provinceId)
        {
            return _damage.TryGetValue(provinceId, out StockLedger? ledger)
                ? DamageMath.NonRadiation(_kinds, ledger)
                : 0.0;
        }

        public double MaxNonRadiation(TerritoryMap map, string countryId)
        {
            TerritoryMap world = map ?? throw new ArgumentNullException(nameof(map));
            return world.HeldBy(countryId).Select(NonRadiation).DefaultIfEmpty(0.0).Max();
        }

        public void Repair(string provinceId, Country country)
        {
            Country holder = country ?? throw new ArgumentNullException(nameof(country));
            Repair(provinceId, holder.Ledger, holder.Modifiers.Resolve(MilitaryKeys.Reconstruction, 1.0));
        }

        public void Repair(string provinceId, StockLedger national, double speed = 1.0)
        {
            StockLedger ledger = national ?? throw new ArgumentNullException(nameof(national));
            if (_damage.TryGetValue(provinceId, out StockLedger? damage))
            {
                Rebuild(damage, ledger, new Allocation(), speed);
                Prune(provinceId);
            }
        }

        public void Capture(string provinceId) => Capture(provinceId, 1.0);

        public void Capture(string provinceId, double scale)
        {
            double factor = Math.Max(0.0, scale);
            foreach (DamageKind kind in _kinds)
            {
                Inflict(provinceId, kind.StockId, kind.Rates.Capture * factor);
            }
        }

        public void Inflict(string provinceId, string stockId, double fraction)
        {
            if (fraction <= 0.0)
            {
                return;
            }

            if (!_damage.TryGetValue(provinceId, out StockLedger? ledger))
            {
                ledger = new StockLedger();
                _damage[provinceId] = ledger;
            }

            double remaining = 1.0 - ledger.Get(stockId);
            ledger.Add(stockId, remaining * Math.Min(1.0, fraction));
        }

        public void Month(TerritoryMap map, Countries countries, IReadOnlyCollection<string>? localRecipes = null)
        {
            if (_damage.Count == 0 && _affected.Count == 0)
            {
                return;
            }

            TerritoryMap world = map ?? throw new ArgumentNullException(nameof(map));
            Countries live = countries ?? throw new ArgumentNullException(nameof(countries));
            var controllers = _damage.Keys.ToLookup(world.Controller);
            foreach (string id in _affected.Keys.Union(controllers.Select(group => group.Key)).ToList())
            {
                if (live.TryGetValue(id, out Country? country))
                {
                    Update(world, country, controllers[id], localRecipes);
                }
            }
        }

        private void Update(TerritoryMap map, Country country, Provinces provinces, Outputs? localRecipes)
        {
            var losses = new Dictionary<string, double>();
            var workers = new Allocation();
            string id = country.CountryId;
            double controlled = map.Share(id);
            double speed = country.Modifiers.Resolve(MilitaryKeys.Reconstruction, 1.0);
            bool hasDamage = false;
            foreach (string province in provinces)
            {
                double share = controlled > 0.0 ? map.Province(province).ResourceShare / controlled : 0.0;
                StockLedger damage = _damage[province];
                Rebuild(damage, country.Ledger, workers, speed);
                DamageMath.AddLosses(_kinds, new LossScope(damage, share, localRecipes), losses);
                Prune(province);
                hasDamage |= NonRadiation(province) > 0.0;
            }

            if (!hasDamage)
            {
                country.Modifiers.RemoveSource(MilitaryKeys.AidSource);
            }

            DamageMath.ApplyLosses(country, losses, _affected, ModifierSource);
        }

        private void Prune(string provinceId)
        {
            if (_kinds.All(kind => Read(provinceId, kind.StockId) == 0.0))
            {
                _damage.Remove(provinceId);
            }
        }

        private void Rebuild(StockLedger damage, StockLedger national, Allocation workers, double speed)
        {
            double factor = Math.Max(0.0, speed);
            foreach (DamageKind kind in _kinds)
            {
                string id = kind.StockId;
                damage.Remove(id, damage.Get(id) * kind.Rates.Decay);
                double capacity = Math.Min(damage.Get(id), kind.Rates.Repair * factor);
                if (capacity > 0.0)
                {
                    damage.Remove(id, RecipeRunner.Run(kind.Reconstruction, national, capacity, workers).Rate);
                }
            }
        }
    }
}
