using System;
using System.Collections.Generic;
using GS.Core;
using GS.Data;
using GS.Economy;
using GS.War;
using Seeder = System.Action<System.Collections.Generic.IEnumerable<string>, double>;

namespace GS.Sim
{
    internal sealed class WarField
    {
        private IReadOnlyDictionary<string, Country>? _homes;

        public WarField(WarRules rules, TerritoryMap map, RelationBook relations, FinanceModel finance)
        {
            Rules = rules;
            Map = map;
            Relations = relations;
            Finance = finance;
            Damage = new ProvinceDamage(rules.Combat.Field.Damage);
            Winter = new NuclearWinter(rules.Combat.Field.Nuclear.Winter);
        }

        public WarRules Rules { get; }

        public TerritoryMap Map { get; }

        public RelationBook Relations { get; }

        public FinanceModel Finance { get; }

        public ProvinceDamage Damage { get; set; }

        public NuclearWinter Winter { get; set; }

        public FinanceModel Fallback { get; set; } = null!;

        public WarBook Book { get; set; } = new WarBook();

        public ProvinceFocusRules? Focus { get; set; }

        public Func<string, string?>? FocusReader { get; set; }

        public Seeder? SeparatismSeeder { get; set; }

        public ProvinceLife? Life { get; set; }

        public ResearchStep? Research { get; set; }

        public DiplomacyStep? Diplomacy { get; set; }

        public IReadOnlyDictionary<string, Country> Countries { get; set; } = new Dictionary<string, Country>();

        public IReadOnlyDictionary<string, Country> Homes
        {
            get => _homes ?? Countries;
            set => _homes = value;
        }

        public List<WarEvent> Events { get; } = new List<WarEvent>();

        public HashSet<string> Starved { get; } = new HashSet<string>();

        public Dictionary<string, double> DefenseAid { get; } = new Dictionary<string, double>();

        public Dictionary<string, double> AnnexBurden { get; } = new Dictionary<string, double>();

        public int Year { get; set; }

        public bool HadOccupation { get; set; }

        public string PopulationId { get; set; } = string.Empty;

        public IReadOnlyDictionary<string, double> Tech { get; set; } = new Dictionary<string, double>();

        public void TakeTallies(WarField source)
        {
            foreach (KeyValuePair<string, double> item in source.DefenseAid)
            {
                DefenseAid[item.Key] = item.Value;
            }

            foreach (KeyValuePair<string, double> item in source.AnnexBurden)
            {
                AnnexBurden[item.Key] = item.Value;
            }
        }

        public void SeedSeparatism(IEnumerable<string> provinceIds, double initial)
        {
            SeparatismSeeder?.Invoke(provinceIds, initial);
        }

        public void OnAnnexed(IEnumerable<string> provinceIds, string toId, double initial)
        {
            if (Life != null)
            {
                Life.OnAnnexed(provinceIds, toId, Year, initial);
                return;
            }

            SeparatismSeeder?.Invoke(provinceIds, initial);
        }

        public double DamageScale(string provinceId) =>
            Life == null ? 1.0 : ProvinceProfileEffects.DamageScale(Life, provinceId);

        public RecruitWeight RecruitWeightOf(string provinceId) =>
            Life == null
                ? new RecruitWeight(Map.Province(provinceId).PopulationShare, 1.0)
                : ProvinceProfileEffects.RecruitWeightOf(Life, provinceId, Map);

        public double QualityPowerFactor(string countryId, string quality) =>
            Life == null ? 1.0 : ProvinceProfileEffects.QualityPowerFactor(Life, countryId, Map, quality);

        public double DefenseAidOf(string countryId)
        {
            return DefenseAid.GetValueOrDefault(countryId, 0.0);
        }

        public void AddDefenseAid(string countryId, double amount)
        {
            DefenseAid[countryId] = DefenseAidOf(countryId) + amount;
        }

        public double TechOf(string countryId)
        {
            return Tech.GetValueOrDefault(countryId, 1.0);
        }

        public double AxisOf(string countryId, string branchId, string axis)
        {
            return Research?.Attribute(countryId, branchId, axis) ?? 0.0;
        }

        public int StepOf(string countryId, string lever)
        {
            FinanceModel source = Finance.Knows(countryId) ? Finance : Fallback;
            if (!source.Knows(countryId))
            {
                return 0;
            }

            return source.Policy(countryId).Steps.TryGetValue(lever, out int step) ? step : 0;
        }

        public QualityLevel Quality(string countryId)
        {
            return Rules.Tables.QualityAt(StepOf(countryId, MilitaryKeys.Quality));
        }
    }
}
