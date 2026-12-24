using System.Collections.Generic;
using System.Linq;
using GS.Sim;
using GS.Unity.Sim;

namespace GS.Unity.Audio
{
    internal sealed class GameMood
    {
        private readonly GameSession _session;
        private readonly SoundRules _rules;
        private readonly Dictionary<string, long> _heard;

        public GameMood(GameSession session, SoundRules rules, Dictionary<string, long> heard)
        {
            _session = session;
            _rules = rules;
            _heard = heard;
        }

        public string Read(bool isEconomyOpen)
        {
            CountryWar war = _session.Sim.ReadWarNow(_session.PlayerCountryId);
            if (war.AtWar)
            {
                return war.Territory < _rules.losingTerritory ? "suasana:perang_terdesak" : "suasana:perang";
            }

            if (IsRecent("WarEventKind.Conquest (pemain kalah)") || IsRecent("WarEventKind.CivilWar"))
            {
                return "suasana:duka";
            }

            return Calm(isEconomyOpen);
        }

        private string Calm(bool isEconomyOpen)
        {
            EventMood? recent = _rules.eventMoods.FirstOrDefault(item => IsRecent("event:" + item.@event));
            if (recent != null)
            {
                return recent.mood;
            }

            double growth = Growth();
            double inflation = _session.ReadCountry(_session.PlayerCountryId)?.Inflation ?? 0.0;
            if (inflation > _rules.crisisInflation || growth < _rules.crisisGrowth)
            {
                return "suasana:ekonomi_krisis";
            }

            if (isEconomyOpen || growth > _rules.boomGrowth)
            {
                return "suasana:ekonomi_tumbuh";
            }

            return int.Parse(_session.YearText()) >= _rules.eraYear ? "suasana:era_depan" : "suasana:damai";
        }

        private bool IsRecent(string cue) =>
            _heard.TryGetValue(cue, out long week) && _session.Sim.CurrentWeek - week < _rules.eventMoodWeeks;

        private double Growth()
        {
            if (!_session.Sim.Dollars.IsActive)
            {
                return 0.0;
            }

            var growth = _session.Sim.Dollars.Growth(_session.PlayerCountryId);
            return growth.Factors.Count > 0 ? growth.Rate : 0.0;
        }
    }
}
