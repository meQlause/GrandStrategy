using System.Collections.Generic;
using GS.Core;
using GS.Economy;
using GS.Society;

namespace GS.Sim
{
    internal sealed class Readers
    {
        public Readers(ModelSet models, ActorStep actors, MarketStep market, MigrationReader migration)
        {
            Society = models.Society;
            Finance = models.Finance;
            Actors = actors;
            Market = market;
            Migration = migration;
            War = models.War;
            Focus = models.Focus;
            Research = models.Research;
            Climate = models.Climate.Read();
            Relations = models.Trade.Relations;
            Diplomacy = models.Diplomacy;
            Depletion = models.Depletion;
            Dollars = models.Dollars;
            PopulationId = models.Content.World.Population.PopulationStockId;
        }

        public ProvinceEconomy? Focus { get; }

        public SocietyModel Society { get; }

        public FinanceModel Finance { get; }

        public ActorStep Actors { get; }

        public MarketStep Market { get; }

        public MigrationReader Migration { get; }

        public WarStep War { get; }

        public ResearchStep? Research { get; }

        public ClimateReading Climate { get; }

        public RelationBook Relations { get; }

        public DiplomacyStep Diplomacy { get; }

        public DepletionStep Depletion { get; }

        public DollarDesk Dollars { get; }

        public string PopulationId { get; }

        public IReadOnlyList<EventRecord> Events { get; internal set; } = new List<EventRecord>();

        public IReadOnlyDictionary<string, PowerRanking> Rankings { get; internal set; } =
            new Dictionary<string, PowerRanking>();

        public IReadOnlyList<string> DominanceEvents { get; internal set; } = new List<string>();

        public IReadOnlyList<string> SecessionEvents { get; internal set; } = new List<string>();

        public IReadOnlyList<DiplomacyRecord> DiplomacyEvents { get; internal set; } = new List<DiplomacyRecord>();

        public Readers WithEvents(IReadOnlyList<EventRecord> events, IReadOnlyList<string> secessions)
        {
            Events = events;
            SecessionEvents = secessions;
            return this;
        }
    }
}
