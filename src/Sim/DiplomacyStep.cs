using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using Rankings = System.Collections.Generic.IReadOnlyDictionary<string, GS.Sim.PowerRanking>;

namespace GS.Sim
{
    internal sealed class DiplomacyStep
    {
        private readonly Dictionary<string, int> _propagandaExpires;
        private readonly Dictionary<string, double> _powerScores;
        private readonly List<DiplomacyRecord> _records = new List<DiplomacyRecord>();
        private readonly SeededRandom? _random;

        public DiplomacyStep(DiplomacyRules rules, long seed)
        {
            Rules = rules ?? DiplomacyRules.None;
            Book = new DiplomacyBook(Rules, seed);
            Book.Organizations.OrganizationDissolved += RecordDissolution;
            _random = SeededRandom.Split(seed, StableKey.Hash("diplomacy"));
            _propagandaExpires = new Dictionary<string, int>(StringComparer.Ordinal);
            _powerScores = new Dictionary<string, double>(StringComparer.Ordinal);
            Year = TickScheduler.StartYear;
        }

        private DiplomacyStep(DiplomacyStep source, DiplomacyBook book)
        {
            Rules = source.Rules;
            Book = book;
            _random = null;
            _propagandaExpires = new Dictionary<string, int>(source._propagandaExpires, StringComparer.Ordinal);
            _powerScores = new Dictionary<string, double>(source._powerScores, StringComparer.Ordinal);
            PlayerCountryId = source.PlayerCountryId;
            Year = source.Year;
            IsForecast = true;
        }

        public DiplomacyBook Book { get; private set; }
        public DiplomacyRules Rules { get; }
        public bool IsForecast { get; }
        public int Year { get; private set; }
        public string? PlayerCountryId { get; private set; }
        public IReadOnlyDictionary<string, double> LatestScores => _powerScores;

        public DiplomacyStep ForkForForecast(DiplomacyBook book) => new DiplomacyStep(this, book);

        public void SetPlayerCountry(string? countryId) => PlayerCountryId = countryId;

        public IReadOnlyList<PactOffer> PendingOffers(string countryId) =>
            Book.Offers.Where(item => item.TargetId == countryId).ToList();

        public void SetYear(int year) => Year = year;

        public void SetScores(Rankings rankings)
        {
            _powerScores.Clear();
            foreach (KeyValuePair<string, PowerRanking> entry in rankings)
            {
                _powerScores[entry.Key] = entry.Value.Score;
            }
        }

        public double ScoreOf(ModelSet models, string countryId) =>
            _powerScores.TryGetValue(countryId, out double cached)
                ? cached
                : DiplomacyMoveOps.FallbackScore(models, countryId);

        public double SovereigntyPenalty(string countryId) => DiplomacyWorldOps.SovereigntyPenalty(Book, countryId);

        public void ApplyMonthly(Country country, string moneyStockId) =>
            DiplomacyWorldOps.ApplyMonthly(Book, country, moneyStockId);

        public void CloseYear(int year, ModelSet models, Rankings rankings)
        {
            Year = year;
            if (!Rules.IsActive)
            {
                return;
            }

            DiplomacyWorldOps.CleanExtinct(this, models, _propagandaExpires);
            Book.ExpireOffers(year);
            DiplomacyWorldOps.ExpirePropaganda(year, models.ById, _propagandaExpires);
            Book.Organizations.DissolveSmall();

            models.LiveCountries().ForEach(country => DiplomacyWorldOps.SyncCountryModifiers(Book, country));
            SetScores(rankings);
        }

        public IReadOnlyList<DiplomacyRecord> FinishYear(int year, Rankings rankings, RelationBook relations)
        {
            if (year > TickScheduler.StartYear)
            {
                ApplyBalancing(year, rankings, relations);
            }

            return DrainRecords();
        }

        public void ApplyBalancing(int year, Rankings rankings, RelationBook relations)
        {
            Year = year;
            SetScores(rankings);
            DiplomacyWorldOps.ApplyBalancing(this, relations);
        }

        public void Apply(DiplomacyMove move, string actorId, ModelSet models)
        {
            if (IsForecast)
            {
                ApplyForecast(move, actorId, models);
                return;
            }

            ApplyLive(move, actorId, models);
        }

        public bool ApplyLive(DiplomacyMove move, string actorId, ModelSet models) =>
            move.Kind == DiplomacyMoveKind.RunEspionage
                ? EspionageOps.ApplyLive(this, move, actorId, models)
                : DiplomacyOps.Apply(this, move, actorId, models);

        public void ApplyForecast(DiplomacyMove move, string actorId, ModelSet models)
        {
            if (move.Kind == DiplomacyMoveKind.RunEspionage)
            {
                EspionageOps.ApplyForecast(this, move, actorId, models);
                return;
            }

            DiplomacyOps.Apply(this, move, actorId, models);
        }

        public bool RespondOffer(PactOffer offer, bool accept, int year)
        {
            if (!Book.RemoveOffer(offer.OfferId))
            {
                return false;
            }

            Book.MarkCooldown(offer.ProposerId, offer.TargetId, year);
            if (!accept)
            {
                var rejected = new DiplomacyRecord(year, offer.TargetId, offer.ProposerId, "tolak_tawaran");
                rejected.Detail = offer.Kind.ToString();
                Record(rejected);
                return true;
            }

            string kind = offer.Kind == PactKind.Alliance ? "aliansi" : "pakta_dagang";
            if (offer.Kind == PactKind.Alliance)
            {
                Book.AddAlliance(offer.ProposerId, offer.TargetId);
            }
            else
            {
                Book.AddTradePact(offer.ProposerId, offer.TargetId);
            }

            Record(new DiplomacyRecord(year, offer.ProposerId, offer.TargetId, kind) { Detail = offer.TargetId });
            return true;
        }

        public void ApplyPropaganda(Country target, int year, double magnitude)
        {
            _propagandaExpires[target.CountryId] = year + Rules.Espionage.PropagandaDurationYears;
            target.Modifiers.Put(new Modifier(DiplomacyKeys.PropagandaSource, SocietyKeys.Stability, 1.0, -magnitude));
        }

        public void HandleWarDeclaration(WarField field, string attackerId, string targetId) =>
            DiplomacyWorldOps.HandleBetrayal(this, field, attackerId, targetId);

        public double NextRoll() => _random?.NextDouble() ?? 0.5;

        public void Record(DiplomacyRecord entry)
        {
            if (!IsForecast)
            {
                _records.Add(entry);
            }
        }

        public IReadOnlyList<DiplomacyRecord> DrainRecords()
        {
            var drained = _records.ToList();
            _records.Clear();
            return drained;
        }

        public DiplomacySnapshot Read(string countryId) => DiplomacyMoveOps.ReadSnapshot(Book, countryId);

        private void RecordDissolution(object? sender, OrganizationDissolvedEventArgs args) =>
            Record(DiplomacyRecord.ForDissolution(Year, args));
    }
}
