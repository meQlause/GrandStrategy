using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Research;
using LeaderTiers = System.Collections.Generic.Dictionary<string, int>;

namespace GS.Sim
{
    internal sealed partial class ResearchStep
    {
        public TechBoard? Board { get; }

        public void SetPlayer(string? countryId)
        {
            if (Tech != null)
            {
                Tech.PlayerId = countryId;
            }
        }

        public TechSet Techs(string countryId) =>
            Tech == null ? TechSet.Empty : TechSet.From(Tech.Engine.Tree, _states[countryId].Tech!);

        private void Inherit(ResearchState state, ResearchState parent, double fraction)
        {
            if (Tech == null)
            {
                _catalog.Inherit(state, parent, fraction);
                return;
            }

            Tech.Inherit(state, parent, fraction);
        }

        private LeaderTiers OpenMonth(IReadOnlyList<Country> countries)
        {
            if (Tech == null)
            {
                return Leaders(countries);
            }

            Tech.OpenMonth(countries.Select(item => _states[item.CountryId].Tech!).ToList());
            return _leaders;
        }

        private void Discover(Country country, ResearchState state, ResearchInput input, LeaderTiers leaders)
        {
            if (Tech != null)
            {
                TechStep step = Tech.Step(country, state, _catalog.Tuning.Knowledge(input));
                Report(country.CountryId, state, (step.Found > 0, step.IsBreakthrough));
                return;
            }

            int previous = state.UnlockedTiers;
            _catalog.Step(state, input, leaders);
            if (state.UnlockedTiers > previous)
            {
                bool heavy = country.Capacities.GetValueOrDefault("amunisi") > 12.0;
                ResearchVariantChooser.ChooseMissing(state, _catalog, 0.5, heavy);
                Report(country.CountryId, state, (true, true));
            }
        }

        private void Report(string countryId, ResearchState state, (bool HasFound, bool IsBreakthrough) news)
        {
            if (news.IsBreakthrough)
            {
                _breakthroughs.Add(countryId);
            }

            if (news.HasFound)
            {
                SetPower(countryId, _catalog.Power(state));
            }
        }

        private Dictionary<string, int> Leaders(IReadOnlyList<Country> countries)
        {
            for (int index = 0; index < _catalog.Branches.Count; index++)
            {
                ResearchBranch branch = _catalog.Branches[index];
                _leaders[branch.BranchId] = HighestTier(branch, countries);
            }

            return _leaders;
        }

        private int HighestTier(ResearchBranch branch, IReadOnlyList<Country> countries)
        {
            int highest = 0;
            for (int index = 0; index < countries.Count; index++)
            {
                int tier = branch.Tier(_states[countries[index].CountryId]);
                highest = index == 0 ? tier : Math.Max(highest, tier);
            }

            return highest;
        }
    }
}
