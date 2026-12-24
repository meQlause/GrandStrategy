using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Data;
using GS.Economy;

namespace GS.Sim
{
    internal sealed class CollapseStep
    {
        private readonly ModelSet _models;
        private readonly CollapseRules? _rules;
        private readonly Uprising _uprising;
        private readonly Dictionary<string, CollapseState> _states = new Dictionary<string, CollapseState>();
        private readonly List<string> _lines = new List<string>();

        public CollapseStep(ModelSet models, Breakaway breakaway)
        {
            _models = models;
            _rules = models.War.IsActive ? models.Content.Collapse : null;
            _uprising = new Uprising(models, breakaway);
        }

        public bool IsCollapsing(string countryId) => StageOf(countryId) >= CollapseStage.RestlessRegions;

        public CollapseReading Read(string countryId)
        {
            CollapseState state = _states.GetValueOrDefault(countryId) ?? new CollapseState(countryId);
            return _rules == null || !_models.ById.ContainsKey(countryId)
                ? new CollapseReading(countryId)
                : CollapseReader.Read(_models, state, _uprising.AtRisk(countryId));
        }

        public IReadOnlyList<CollapseReading> Restless() =>
            _states
                .Values.Where(item => item.Stage != CollapseStage.Calm && _models.ById.ContainsKey(item.CountryId))
                .Select(item => Read(item.CountryId))
                .ToList();

        public void Tick(TickInfo info)
        {
            if (info.Fires(TickTier.Monthly))
            {
                Month(info.Year);
            }
        }

        public void Month(int year)
        {
            if (_rules == null)
            {
                return;
            }

            foreach (Country country in _models.LiveCountries())
            {
                PayStress stress = _models.Arrears.Month(_models, country, FightOf(country.CountryId));
                if (_models.Arrears.Level(country.CountryId) > 0.0)
                {
                    Advance(country, Track(country.CountryId, stress), year);
                }
            }

            foreach (CollapseState state in _states.Values.Where(HasLostWar))
            {
                Fall(state, year);
            }
        }

        public List<string> Drain()
        {
            var lines = _lines.ToList();
            _lines.Clear();
            return lines;
        }

        private static string Line(int year, string countryId, string text) =>
            FormattableString.Invariant($"{year} keruntuhan: {countryId} {text}");

        private CollapseStage StageOf(string countryId) =>
            _states.TryGetValue(countryId, out CollapseState? state) ? state.Stage : CollapseStage.Calm;

        private bool HasLostWar(CollapseState state) => state.Rebels.Count > 0 && !_models.IsLive(state.CountryId);

        private CapitalFight? FightOf(string countryId) => _states.GetValueOrDefault(countryId)?.Fight;

        private CollapseState Track(string countryId, PayStress stress)
        {
            if (!_states.TryGetValue(countryId, out CollapseState? state))
            {
                state = new CollapseState(countryId);
                _states[countryId] = state;
            }

            state.Stress = stress;
            return state;
        }

        private void Advance(Country country, CollapseState state, int year)
        {
            if (IsFighting(country, state, year))
            {
                return;
            }

            CollapseStage before = state.Stage;
            double arrears = _models.Arrears.Level(state.CountryId);
            state.Stage = StageRule.Next(before, arrears, CanBreak(country, state, year), _rules!);
            Announce(state, before, year);
            state.WarnedMonths = state.Stage == CollapseStage.Breaking ? state.WarnedMonths + 1 : 0;
            if (state.WarnedMonths > _rules!.Revolt.WarningMonths && IsFree(state.CountryId))
            {
                _lines.Add(Line(year, state.CountryId, "perang dalam negeri pecah"));
                _lines.AddRange(_uprising.Start(country, state, year));
                state.Stage = CollapseStage.InternalWar;
                state.WarnedMonths = 0;
            }
        }

        private bool IsFighting(Country country, CollapseState state, int year)
        {
            if (state.Stage != CollapseStage.InternalWar)
            {
                return false;
            }

            if (state.Fight != null)
            {
                Besiege(country, state, year);
                return state.Stage == CollapseStage.InternalWar;
            }

            Recognition.Answer(_models.War, state, _rules!.Revolt, year);
            if (state.Rebels.Any(id => _models.War.Book.FrontBetween(state.CountryId, id) != null))
            {
                return true;
            }

            Settle(state, year, "perang dalam negeri berakhir");
            return false;
        }

        private void Besiege(Country country, CollapseState state, int year)
        {
            CapitalFight fight = state.Fight!;
            fight.Month(_models.War, country);
            if (fight.IsCrushed)
            {
                Settle(state, year, "pemberontakan di ibu kota padam");
            }
            else if (fight.IsLost)
            {
                fight.Dissolve(country, _models.War.Rules);
                Settle(state, year, "pemerintah jatuh karena bangkrut");
                state.FallenYear = year;
                NewOrder.Install(_models, country);
            }
        }

        private void Settle(CollapseState state, int year, string text)
        {
            state.Fight = null;
            state.Rebels.Clear();
            state.Stage = CollapseStage.Calm;
            state.QuietUntil = year + _rules!.Revolt.CooldownYears;
            _lines.Add(Line(year, state.CountryId, text));
        }

        private void Fall(CollapseState state, int year)
        {
            Settle(state, year, "negara runtuh karena bangkrut");
            state.Stage = CollapseStage.Fallen;
            state.FallenYear = year;
        }

        private bool CanBreak(Country country, CollapseState state, int year)
        {
            RevoltRules rules = _rules!.Revolt;
            return year >= state.QuietUntil
                && _models.Society.Read(country.CountryId).Stability < rules.MaxStability
                && _models.War.HoldOf(country, rules.TroopsPerPerson) < 1.0;
        }

        private bool IsFree(string countryId) =>
            !_models.War.Book.IsAtWar(countryId) && !_models.War.Book.Postwar.IsOccupied(countryId);

        private void Announce(CollapseState state, CollapseStage before, int year)
        {
            if (state.Stage > before && state.Stage > CollapseStage.UnpaidArmy)
            {
                bool isBreaking = state.Stage == CollapseStage.Breaking;
                _lines.Add(Line(year, state.CountryId, isBreaking ? "di ambang pecah" : "daerah bergolak"));
            }
        }
    }
}
