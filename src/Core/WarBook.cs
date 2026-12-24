using System;
using System.Collections.Generic;
using System.Linq;
using Pair = System.ValueTuple<string, string>;

namespace GS.Core
{
    public sealed class WarBook : Forkable
    {
        private List<Front> _fronts = new List<Front>();
        private List<PeaceOffer> _offers = new List<PeaceOffer>();
        private Dictionary<Pair, int> _truces = new Dictionary<Pair, int>();
        private SlotTable<Pair, int> _victories = new SlotTable<Pair, int>();
        private Dictionary<Pair, int> _defeats = new Dictionary<Pair, int>();

        public PostwarBook Postwar { get; private set; } = new PostwarBook();

        public IReadOnlyList<Front> Fronts => _fronts;

        public IReadOnlyList<PeaceOffer> Offers => _offers;

        public WarBook Clone()
        {
            var copy = new WarBook { Postwar = Postwar.Clone(), _victories = _victories.Packed() };
            copy._fronts.AddRange(_fronts.Select(front => front.Clone()));
            copy._offers.AddRange(_offers);
            foreach (KeyValuePair<Pair, int> truce in _truces)
            {
                copy._truces[truce.Key] = truce.Value;
            }

            foreach (KeyValuePair<Pair, int> defeat in _defeats)
            {
                copy._defeats[defeat.Key] = defeat.Value;
            }

            return copy;
        }

        public void MarkVictory(string winnerId, string loserId, int untilYear)
        {
            MarkTruce(winnerId, loserId, untilYear);
            _victories.Remove((loserId, winnerId));
            _victories[(winnerId, loserId)] = untilYear;
            _defeats[(winnerId, loserId)] = DefeatsBy(winnerId, loserId) + 1;
        }

        public void EndInfluence(string winnerId, string loserId) => _victories.Remove((winnerId, loserId));

        public int DefeatsBy(string winnerId, string loserId)
        {
            return _defeats.TryGetValue((winnerId, loserId), out int count) ? count : 0;
        }

        public IEnumerable<string> BeatenBy(string winnerId, int year)
        {
            return _victories
                .Where(item => item.Key.Item1 == winnerId && year < item.Value)
                .Select(item => item.Key.Item2);
        }

        public void MarkTruce(string firstId, string secondId, int untilYear)
        {
            if (firstId == secondId)
            {
                return;
            }

            Pair key = DiplomacyBookOps.Key(firstId, secondId);
            int current = _truces.TryGetValue(key, out int existing) ? existing : 0;
            _truces[key] = Math.Max(current, untilYear);
        }

        public bool HasTruce(string firstId, string secondId, int year)
        {
            return firstId != secondId
                && _truces.TryGetValue(DiplomacyBookOps.Key(firstId, secondId), out int untilYear)
                && year < untilYear;
        }

        public Front? FrontOf(string countryId)
        {
            for (int index = 0; index < _fronts.Count; index++)
            {
                if (_fronts[index].Involves(countryId))
                {
                    return _fronts[index];
                }
            }

            return null;
        }

        public Front? FrontBetween(string firstId, string secondId) =>
            _fronts.Find(front => front.Involves(firstId) && front.Other(firstId) == secondId);

        public IReadOnlyList<Front> FrontsOf(string countryId) =>
            _fronts.Where(front => front.Involves(countryId)).ToList();

        public int CountFronts(string countryId) => _fronts.Count(front => front.Involves(countryId));

        public bool IsAtWar(string countryId)
        {
            return FrontOf(countryId) != null;
        }

        public Front Open(string aggressorId, string targetId, int year)
        {
            var front = new Front(aggressorId, targetId, year);
            _fronts.Add(front);
            return front;
        }

        public void Close(Front front)
        {
            _fronts.Remove(front);
            _offers.RemoveAll(offer => front.Involves(offer.ProposerId) && front.Involves(offer.TargetId));
        }

        public void Offer(PeaceOffer offer)
        {
            _offers.RemoveAll(old => old.ProposerId == offer.ProposerId && old.TargetId == offer.TargetId);
            _offers.Add(offer);
        }

        public void Withdraw(PeaceOffer offer)
        {
            _offers.Remove(offer);
        }

        protected internal override void Rewire(ForkMap map)
        {
            _fronts = map.Copy(_fronts, list => list.ConvertAll(item => map.Fork(item)));
            _offers = map.Copy(_offers, list => list.ToList());
            _truces = map.Copy(_truces);
            _victories = map.Copy(_victories);
            _defeats = map.Copy(_defeats);
            Postwar = map.Fork(Postwar);
        }
    }
}
