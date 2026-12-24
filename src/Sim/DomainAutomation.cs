using System;
using System.Collections.Generic;
using System.Linq;
using GS.Actors;
using GS.Core;

namespace GS.Sim
{
    internal sealed class DomainAutomation : Forkable
    {
        private Dictionary<string, HashSet<AdvisorDomain>> _manual = new Dictionary<string, HashSet<AdvisorDomain>>();

        public static AdvisorDomain DomainOfTarget(string target)
        {
            if (IsTradeTarget(target))
            {
                return AdvisorDomain.Trade;
            }

            if (target == MilitaryKeys.Mobilization || target == MilitaryKeys.Quality)
            {
                return AdvisorDomain.Military;
            }

            if (target == ResearchKeys.Budget || target == AiKeys.ProgramLever)
            {
                return AdvisorDomain.Research;
            }

            return AdvisorDomain.Economy;
        }

        public void SetAutomated(string countryId, AdvisorDomain domain, bool enabled)
        {
            if (!_manual.TryGetValue(countryId, out HashSet<AdvisorDomain>? disabled))
            {
                disabled = new HashSet<AdvisorDomain>();
                _manual[countryId] = disabled;
            }

            if (enabled)
            {
                disabled.Remove(domain);
            }
            else
            {
                disabled.Add(domain);
            }
        }

        public bool IsAutomated(string countryId, AdvisorDomain domain)
        {
            return !_manual.TryGetValue(countryId, out HashSet<AdvisorDomain>? disabled) || !disabled.Contains(domain);
        }

        public bool AllowsCandidate(string countryId, Candidate candidate)
        {
            if (candidate.Label.Kind == CandidateKind.Keep)
            {
                return true;
            }

            if (candidate.Label.Kind == CandidateKind.Crisis)
            {
                return IsAutomated(countryId, AdvisorDomain.Economy);
            }

            return candidate.Edit.Changes.Keys.All(target => IsAutomated(countryId, DomainOfTarget(target)));
        }

        protected override void Rewire(ForkMap map)
        {
            _manual = map.CopyEach(_manual, map.Copy);
        }

        private static bool IsTradeTarget(string target)
        {
            return target.StartsWith(TradeKeys.Tariff, StringComparison.Ordinal)
                || target.StartsWith(TradeKeys.Reserve, StringComparison.Ordinal)
                || target.StartsWith(TradeKeys.Ban, StringComparison.Ordinal)
                || target.StartsWith(TradeKeys.Sanction, StringComparison.Ordinal);
        }
    }
}
