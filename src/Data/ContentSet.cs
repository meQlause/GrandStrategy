using GS.Core;
using GS.Research;
using Countries = System.Collections.Generic.IReadOnlyList<GS.Core.Country>;
using Recipes = System.Collections.Generic.IReadOnlyList<GS.Core.Recipe>;
using Stocks = System.Collections.Generic.IReadOnlyList<GS.Data.StockDefinition>;

namespace GS.Data
{
    public sealed class ContentSet
    {
        public ContentSet(Stocks stocks, Recipes recipes, Countries countries, WorldRules world)
        {
            Stocks = stocks;
            Recipes = recipes;
            Countries = countries;
            World = world;
        }

        public ResearchCatalog? Research { get; internal set; }

        public ProvinceFocusRules? ProvinceFocus { get; internal set; }

        public RankingRules? Rankings { get; internal set; }

        public ClimateRules Climate { get; internal set; } = ClimateRules.None;

        public AiRules AiRules { get; internal set; } = AiRules.None;

        public DiplomacyRules Diplomacy { get; internal set; } = DiplomacyRules.None;

        public IdentityRules Identity { get; internal set; } = IdentityRules.None;

        public DollarRules Dollars { get; internal set; } = DollarRules.None;

        public GrowthRules Growth { get; internal set; } = GrowthRules.None;

        public ProvinceLandRules ProvinceLand { get; internal set; } = ProvinceLandRules.None;

        public CollapseRules? Collapse { get; internal set; }

        public Stocks Stocks { get; }

        public Recipes Recipes { get; }

        public Countries Countries { get; }

        public WorldRules World { get; }

        public ContentSet WithWorld(WorldRules world)
        {
            return new ContentSet(Stocks, Recipes, Countries, world)
            {
                Research = Research,
                ProvinceFocus = ProvinceFocus,
                Rankings = Rankings,
                Climate = Climate,
                AiRules = AiRules,
                Diplomacy = Diplomacy,
                Identity = Identity,
                Dollars = Dollars,
                Growth = Growth,
                ProvinceLand = ProvinceLand,
                Collapse = Collapse,
            };
        }
    }
}
