using System;
using System.Collections.Generic;
using System.Linq;
using Pair = System.ValueTuple<string, string>;

namespace GS.Core
{
    public sealed class WarBook
    {
        private readonly List<Front> _fronts = new List<Front>();
        private readonly List<PeaceOffer> _offers = new List<PeaceOffer>();
        private readonly Dictionary<Pair, int> _truces = new Dictionary<Pair, int>();

        public IReadOnlyList<Front> Fronts => _fronts;

        public IReadOnlyList<PeaceOffer> Offers => _offers;

        public WarBook Clone()
        {
            var copy = new WarBook();
            copy._fronts.AddRange(_fronts.Select(front => front.Clone()));
            copy._offers.AddRange(_offers);
            foreach (KeyValuePair<Pair, int> truce in _truces)
            {
                copy._truces[truce.Key] = truce.Value;
            }

            return copy;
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
            return _fronts.FirstOrDefault(front => front.Involves(countryId));
        }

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
            _offers.RemoveAll(offer => front.Involves(offer.ProposerId));
        }

        public void Offer(PeaceOffer offer)
        {
            _offers.RemoveAll(old => old.ProposerId == offer.ProposerId);
            _offers.Add(offer);
        }

        public void Withdraw(PeaceOffer offer)
        {
            _offers.Remove(offer);
        }
    }
}
