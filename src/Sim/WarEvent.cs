using System.Collections.Generic;
using GS.Actors;
using GS.Core;

namespace GS.Sim
{
    public sealed class WarEvent
    {
        private WarEvent(WarEventKind kind, int year, string countryId, string otherId)
        {
            Kind = kind;
            Year = year;
            CountryId = countryId;
            OtherId = otherId;
        }

        public WarEventKind Kind { get; }

        public int Year { get; }

        public string CountryId { get; }

        public string OtherId { get; }

        public string ProvinceId { get; private set; } = string.Empty;

        public bool IsStarved { get; private set; }

        public PeaceTerms Terms { get; private set; }

        public double Score { get; private set; }

        public IReadOnlyList<string> Provinces { get; private set; } = new List<string>();

        public IReadOnlyList<ScoreTerm> Motives { get; private set; } = new List<ScoreTerm>();

        internal static WarEvent Declared(int year, WarMove move, string actorId, IReadOnlyList<ScoreTerm> motives)
        {
            return new WarEvent(WarEventKind.Declared, year, actorId, move.TargetId) { Motives = motives };
        }

        internal static WarEvent Captured(int year, string byId, string fromId, string provinceId)
        {
            return new WarEvent(WarEventKind.Captured, year, byId, fromId) { ProvinceId = provinceId };
        }

        internal static WarEvent Starved(int year, string countryId, string otherId)
        {
            return new WarEvent(WarEventKind.FrontStarved, year, countryId, otherId);
        }

        internal static WarEvent Offered(int year, string proposerId, WarMove move)
        {
            return new WarEvent(WarEventKind.Offered, year, proposerId, move.TargetId) { Terms = move.Terms };
        }

        internal static WarEvent Peace(int year, WarMove move, string actorId, double score)
        {
            return new WarEvent(WarEventKind.Peace, year, actorId, move.TargetId) { Terms = move.Terms, Score = score };
        }

        internal static WarEvent Occupied(int year, PostwarOccupation item)
        {
            return new WarEvent(WarEventKind.OccupationStarted, year, item.OccupierId, item.OccupiedId);
        }

        internal static WarEvent Freed(int year, PostwarOccupation item)
        {
            return new WarEvent(WarEventKind.OccupationEnded, year, item.OccupierId, item.OccupiedId)
            {
                Score = item.Resistance,
            };
        }

        internal static WarEvent Conquest(int year, string winnerId, string defeatedId)
        {
            return new WarEvent(WarEventKind.Conquest, year, winnerId, defeatedId);
        }

        internal static WarEvent AidSent(int year, string donorId, string recipientId)
        {
            return new WarEvent(WarEventKind.AidSent, year, donorId, recipientId);
        }

        internal static WarEvent ProxySent(int year, string donorId, string recipientId)
        {
            return new WarEvent(WarEventKind.ProxySent, year, donorId, recipientId);
        }

        internal static WarEvent CivilWar(int year, string parentId, string rebelId)
        {
            return new WarEvent(WarEventKind.CivilWar, year, parentId, rebelId);
        }

        internal static WarEvent NuclearThreat(int year, string actorId, string targetId)
        {
            return new WarEvent(WarEventKind.NuclearThreat, year, actorId, targetId);
        }

        internal static WarEvent NuclearTactical(int year, string actorId, string targetId, string provinceId)
        {
            return new WarEvent(WarEventKind.NuclearTactical, year, actorId, targetId) { ProvinceId = provinceId };
        }

        internal static WarEvent NuclearStrategic(int year, string actorId, string targetId, string provinceId)
        {
            return new WarEvent(WarEventKind.NuclearStrategic, year, actorId, targetId) { ProvinceId = provinceId };
        }

        internal static WarEvent SecondStrike(int year, string actorId, string targetId, string provinceId)
        {
            return new WarEvent(WarEventKind.SecondStrike, year, actorId, targetId) { ProvinceId = provinceId };
        }

        internal WarEvent WithGround(IReadOnlyList<string> provinces, bool isStarved)
        {
            Provinces = provinces;
            IsStarved = isStarved;
            return this;
        }
    }
}
