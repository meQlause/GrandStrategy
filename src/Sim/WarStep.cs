using System;
using System.Collections.Generic;
using System.Linq;
using GS.Actors;
using GS.Core;
using GS.Data;
using GS.Economy;
using GS.War;
using Reader = System.Func<string, string?>;
using Seeder = System.Action<System.Collections.Generic.IEnumerable<string>, double>;

namespace GS.Sim
{
    internal sealed class WarStep
    {
        private readonly WarField _field;

        public WarStep(WarRules rules, TerritoryMap map, RelationBook relations, FinanceModel finance)
        {
            _field = new WarField(rules, map, relations, finance) { Fallback = finance };
        }

        private WarStep(WarStep source, RelationBook relations, FinanceModel finance, IReadOnlyList<string>? activeIds)
        {
            WarField old = source._field;
            TerritoryMap map = old.Map.Clone();
            ProvinceDamage damage = activeIds == null ? old.Damage.Fork() : old.Damage.Fork(map.ProvincesOf(activeIds));
            _field = new WarField(old.Rules, map, relations, finance)
            {
                Book = old.Book.Clone(),
                Damage = damage,
                Winter = old.Winter.Fork(),
                Focus = old.Focus,
                FocusReader = old.FocusReader,
                Research = old.Research,
                Diplomacy = old.Diplomacy,
                PopulationId = old.PopulationId,
                Fallback = old.Fallback,
                Year = old.Year,
                HadOccupation = old.HadOccupation,
                Tech = old.Tech,
            };
            foreach (KeyValuePair<string, double> item in old.DefenseAid)
            {
                _field.DefenseAid[item.Key] = item.Value;
            }

            foreach (KeyValuePair<string, double> item in old.AnnexBurden)
            {
                _field.AnnexBurden[item.Key] = item.Value;
            }
        }

        public bool IsActive => _field.Rules.IsActive;

        public TerritoryMap Map => _field.Map;

        public WarBook Book => _field.Book;

        public WarRules Rules => _field.Rules;

        public ProvinceDamage Damage => _field.Damage;

        public double WinterSoot => _field.Winter.Soot;

        public WarStep Fork(RelationBook relations, FinanceModel finance) =>
            new WarStep(this, relations, finance, null);

        public WarStep Fork(RelationBook relations, FinanceModel finance, IReadOnlyList<string> activeIds) =>
            new WarStep(this, relations, finance, activeIds);

        public void Bind(IReadOnlyDictionary<string, Country> countries, string populationId)
        {
            _field.Countries = countries;
            _field.PopulationId = populationId;
        }

        public void SetYear(int year) => _field.Year = year;

        public void SetTech(IReadOnlyDictionary<string, double> tech) => _field.Tech = tech;

        public void SetResearch(ResearchStep? research) => _field.Research = research;

        public void SetDiplomacy(DiplomacyStep? diplomacy) => _field.Diplomacy = diplomacy;

        public Country? FindCountry(string countryId) => _field.Countries.GetValueOrDefault(countryId);

        public void SetProvinceFocus(ProvinceFocusRules rules, Reader? reader = null, Seeder? seeder = null)
        {
            _field.Focus = rules;
            _field.FocusReader = reader;
            _field.SeparatismSeeder = seeder;
        }

        public void SetProvinceLife(ProvinceLife? life) => _field.Life = life;

        public void Tick(TickInfo info, double weeks)
        {
            if (!IsActive)
            {
                return;
            }

            _field.Year = info.Year;
            if (_field.Book.Fronts.Count == 1)
            {
                Front front = _field.Book.Fronts[0];
                if (IsBoundFront(front, _field.Countries))
                {
                    FrontFight.Run(_field, front, weeks);
                }
            }
            else if (_field.Book.Fronts.Count > 1)
            {
                foreach (Front front in _field.Book.Fronts.Where(item => IsBoundFront(item, _field.Countries)).ToList())
                {
                    FrontFight.Run(_field, front, weeks);
                }
            }

            if (info.Fires(TickTier.Monthly))
            {
                WarMonthly.Run(_field);
            }
        }

        public void CloseYear()
        {
            if (!IsActive)
            {
                return;
            }

            _field.Winter.DecayYear();
            _field.Winter.Apply(_field.Countries.Values);
            AnnexPenalty.DecayYear(_field);
        }

        public void ClearAnnexBurden(string countryId) => AnnexPenalty.Clear(_field, countryId);

        public void Apply(WarMove move, string actorId, IReadOnlyList<ScoreTerm> motives)
        {
            WarResolution.Apply(_field, move ?? throw new ArgumentNullException(nameof(move)), actorId, motives);
        }

        public void Offer(WarMove move, string actorId)
        {
            _field.Book.Offer(new PeaceOffer(actorId, move.TargetId, move.Terms));
            _field.Events.Add(WarEvent.Offered(_field.Year, actorId, move));
        }

        public void OpenCivilWar(int year, string parentId, string rebelId)
        {
            _field.Year = year;
            _field.Book.Open(rebelId, parentId, year);
            _field.Events.Add(WarEvent.CivilWar(year, parentId, rebelId));
        }

        public IReadOnlyList<WarEvent> PeekEvents() => _field.Events.ToList();

        public IReadOnlyList<WarEvent> DrainEvents()
        {
            var events = PeekEvents();
            _field.Events.Clear();
            return events;
        }

        public double Territory(string countryId) => Sphere.Share(_field, countryId);

        public double DefenseAid(string countryId) => _field.DefenseAidOf(countryId);

        public int StepOf(string countryId, string lever) => _field.StepOf(countryId, lever);

        public bool IsWarZone(string countryId)
        {
            Front? front = _field.Book.FrontOf(countryId);
            if (front == null)
            {
                return false;
            }

            TerritoryMap map = _field.Map;
            string enemy = front.Other(countryId);
            return map.OwnedBy(countryId).Any(id => IsExposed(map, id, enemy));
        }

        public double Blockade(string countryId, ProvinceEconomy? focus) =>
            new NavalPressure(_field.Map, _field.Book, _field.Rules, _field.Countries).Read(countryId, focus);

        public CountryWar Read(string countryId) => WarReading.Read(_field, countryId);

        private static bool IsExposed(TerritoryMap map, string provinceId, string enemy) =>
            map.IsOccupied(provinceId)
            || map.Province(provinceId).NeighbourIds.Any(next => map.Controller(next) == enemy);

        private static bool IsBoundFront(Front front, IReadOnlyDictionary<string, Country> countries) =>
            countries.ContainsKey(front.SideA) && countries.ContainsKey(front.SideB);
    }
}
