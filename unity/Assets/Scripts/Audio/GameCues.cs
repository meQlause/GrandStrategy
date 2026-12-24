using System;
using System.Collections.Generic;
using System.Linq;
using GS.Sim;
using GS.Unity.Sim;

namespace GS.Unity.Audio
{
    internal sealed class GameCues
    {
        private readonly GameSession _session;
        private readonly SoundBoard _board;
        private HashSet<string> _heardWars = new HashSet<string>();
        private readonly HashSet<string> _heardChoices = new HashSet<string>();
        private YearSnapshotEventArgs? _year;
        private string _date;
        private int _aiLevel = -1;
        private int _tiers = -1;

        public GameCues(GameSession session, SoundBoard board)
        {
            _session = session;
            _board = board;
            _date = session.YearText();
            _year = session.LatestYear;
        }

        public Dictionary<string, long> LastHeard { get; } = new Dictionary<string, long>();

        public void Read()
        {
            var cues = new List<string>();
            AddYear(cues);
            AddWars(cues);
            AddChoices(cues);
            Emit(cues.Where(cue => cue.Length > 0).Distinct().ToList());
        }

        private void AddYear(List<string> cues)
        {
            if (_date != _session.YearText())
            {
                _date = _session.YearText();
                cues.Add("waktu:tahun_baru");
            }

            YearSnapshotEventArgs? latest = _session.LatestYear;
            if (latest == null || latest == _year)
            {
                return;
            }

            _year = latest;
            cues.AddRange(YearCues.Read(latest, _session.PlayerCountryId, _board.Rules));
            int level = YearCues.AiLevel(latest, _session.PlayerCountryId);
            if (_aiLevel >= 0 && level > _aiLevel)
            {
                cues.Add("riset:naik_tingkat_ai");
            }

            _aiLevel = level;
            AddResearch(cues, latest);
        }

        private void AddResearch(List<string> cues, YearSnapshotEventArgs latest)
        {
            CountrySnapshot? own = latest.Countries.FirstOrDefault(snap => snap.CountryId == _session.PlayerCountryId);
            int tiers = own?.TechTiers.Values.Sum() ?? 0;
            if (_tiers >= 0 && tiers > _tiers)
            {
                cues.Add("riset:selesai");
            }

            _tiers = tiers;
        }

        private void AddWars(List<string> cues)
        {
            IEnumerable<WarEvent> closed = _year?.WarEvents ?? Enumerable.Empty<WarEvent>();
            var current = new HashSet<string>();
            var sameKind = closed.Concat(_session.Sim.PendingWarEvents()).GroupBy(Describe);
            foreach (IGrouping<string, WarEvent> group in sameKind)
            {
                foreach ((WarEvent entry, int index) in group.Select((entry, index) => (entry, index)))
                {
                    string key = group.Key + index;
                    current.Add(key);
                    if (!_heardWars.Contains(key))
                    {
                        cues.Add(WarCues.Name(entry, _session.PlayerCountryId));
                    }
                }
            }

            _heardWars = current;
        }

        private static string Describe(WarEvent entry) =>
            $"{entry.Year}:{entry.Kind}:{entry.CountryId}:{entry.OtherId}:{entry.ProvinceId}:";

        private void AddChoices(List<string> cues)
        {
            foreach (PendingChoice choice in _session.Sim.Choices.PendingEvents())
            {
                if (_heardChoices.Add(choice.InstanceId))
                {
                    cues.Add("event:" + choice.EventId);
                    cues.Add("pemberitahuan:peringatan");
                }
            }
        }

        private void Emit(List<string> cues)
        {
            foreach (string cue in cues)
            {
                LastHeard[cue] = _session.Sim.CurrentWeek;
            }

            string? moment = _board.Rules.moments.FirstOrDefault(cues.Contains);
            if (moment != null)
            {
                _board.Cue(moment);
            }

            var rest = cues.Where(cue => !_board.Rules.moments.Contains(cue));
            foreach (string cue in rest.Take(_board.Rules.effectsPerStep))
            {
                _board.Cue(cue);
            }
        }
    }
}
