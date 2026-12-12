using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using GS.Actors;
using GS.Core;
using GS.Data;
using GS.Economy;
using GS.Sim;
using GS.Society;

namespace GS.Tests.Sim
{
    internal static class AiChainFixture
    {
        public static double RunResearch(double compute, double educated)
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            Country ardenia = content.Countries.Single(item => item.CountryId == "ardenia");
            ardenia.Ledger.Remove("pendidikan", ardenia.Ledger.Get("pendidikan"));
            ardenia.Ledger.Add("pendidikan", educated);
            ardenia.Ledger.Add("komputasi", compute);
            var step = new ResearchStep(content.Research!, content.Countries.Select(item => item.CountryId), 1);
            step.Month(content.Countries, null, content.AiRules);
            return step.Knowledge("ardenia");
        }

        public static ModelSet PrepareAutomationStress(string countryId, double direction, double extraWorkers)
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            ModelSet models = CreateModels(WithDirection(content, countryId, direction));
            Country country = models.ById[countryId];
            models.Finance.Relieve(countryId, new DebtRelief(1.0, 0.0));
            var tax = new Dictionary<string, int> { [FiscalPolicy.IncomeTax] = 3, [FiscalPolicy.ConsumptionTax] = 2 };
            models.Finance.Adopt(countryId, models.Finance.Policy(countryId).With(tax));
            for (int year = 0; year < 8; year++)
            {
                for (int month = 0; month < 12; month++)
                {
                    RunMonth(country, models);
                }

                models.Society.Step(country);
                models.Finance.CloseYear(country);
            }

            if (extraWorkers > 0.0)
            {
                country.Ledger.Add("pekerja", country.Ledger.Get("pekerja") * extraWorkers);
                country.Ledger.Add("komputasi", 400.0);
                double agiKnowledge = content.Research!.Branch("kecerdasan_buatan")!.Tiers[3].Threshold + 50.0;
                models.Research!.State(countryId).AddKnowledge("kecerdasan_buatan", agiKnowledge);
            }

            return models;
        }

        public static (Verdict Verdict, string Note) DecideUbi(ModelSet models, string countryId)
        {
            Country country = models.ById[countryId];
            ActorRules rules = models.Content.World.Politics.Actors;
            IReadOnlyDictionary<string, int> steps = models.Finance.Policy(countryId).Steps;
            var stance = new Stance(models.Society.Read(countryId).Direction, 1.0);
            var list = CandidateBuilder.Build(rules.Policy, steps, false, stance).Where(IsKeepOrUbiOrTax).ToList();
            var leaders = new LeaderStep(rules.Leaders, new SeededRandom(1));
            var start = new TermStart(2000, 1, new Dictionary<string, double>());
            var gov = new Government(rules.Capital, leaders.Install(country, start));
            var partners = new HashSet<string>(models.Countries.Select(item => item.CountryId));
            var plan = new ForecastPlan(new StreamKey(1, 2000, 0), 4, partners);
            var forecaster = new CountryForecaster(models, country, gov.Queue, plan);
            var standing = new Standing(models.Society.Read(countryId).Power, gov.Leader, 2000, 1.0);
            var context = new DecisionContext(list, standing, forecaster, gov.Capital);
            Verdict verdict = new ForecastDecider(rules.Scoring, rules.Policy.Packages).Decide(context);
            IReadOnlyList<Outlook> outs = forecaster.Forecast(list);
            var scorer = new CandidateScorer(rules.Scoring, context);
            string note = string.Join("|", list.Select((item, idx) => ScoreNote(item, scorer, outs[0], outs[idx])));
            return (verdict, note);
        }

        public static void RunMonth(Country country, ModelSet models)
        {
            WorldRules world = models.Content.World;
            var population = new PopulationStep(world.Population, models.Finance, models.Society, world.Politics.War);
            models.Runner.Run(TickTier.Monthly, country, population, models.Focus);
        }

        public static ModelSet CreateModels(ContentSet content)
        {
            WorldRules world = content.World;
            var finance = new FinanceModel(world.Economy.Finance, content.Recipes, world.Population);
            var society = new SocietyModel(world.Politics.Society, world.Population.PopulationStockId);
            var models = new ModelSet(content, society, finance, new TierRunner(content));
            var ids = content.Countries.Select(item => item.CountryId);
            models.Research = content.Research == null ? null : new ResearchStep(content.Research, ids, 1);
            return models;
        }

        public static List<string> Trace(long seed, int years)
        {
            var simulation = new Simulation(ContentLoader.Load(DataDirectory.Find()), seed);
            var lines = new List<string>();
            simulation.YearCompleted += (_, args) => lines.Add(string.Join(";", args.Countries.Select(FormatCountry)));
            simulation.Run(years);
            return lines;
        }

        private static ContentSet WithDirection(ContentSet content, string countryId, double direction)
        {
            SocietySetup society = content.World.Politics.Society;
            var profiles = new Dictionary<string, SocialProfile>(society.Profiles);
            SocialProfile old = profiles[countryId];
            profiles[countryId] = new SocialProfile(direction, old.Stability, old.Shares);
            WorldRules world = content.World;
            var nextSociety = new SocietySetup(society.Rules, profiles);
            var politics = new PoliticsSetup(nextSociety, world.Politics.Actors, world.Politics.War);
            return content.WithWorld(new WorldRules(world.Weather, world.Population, world.Economy, politics));
        }

        private static string ScoreNote(Candidate item, CandidateScorer scorer, Outlook keep, Outlook next)
        {
            double total = scorer.Score(item, keep, next).Total;
            string score = total.ToString("F4", CultureInfo.InvariantCulture);
            string sat = next.Satisfaction["pekerja"].ToString("F3", CultureInfo.InvariantCulture);
            return $"{item.Label.Subject}={score}(P={sat})";
        }

        private static bool IsKeepOrUbiOrTax(Candidate item)
        {
            if (item.Label.Kind == CandidateKind.Keep)
            {
                return true;
            }

            bool isUbi = item.Edit.Changes.ContainsKey(AiKeys.UbiLever);
            bool isIncome = item.Edit.Changes.ContainsKey(FiscalPolicy.IncomeTax);
            return isUbi || isIncome || item.Edit.Changes.ContainsKey(FiscalPolicy.ConsumptionTax);
        }

        private static string FormatCountry(CountrySnapshot item)
        {
            string lvl = item.AiState.AiLevel.ToString(CultureInfo.InvariantCulture);
            string auto = item.AiState.AutomationLevel.ToString("F4", CultureInfo.InvariantCulture);
            string chip = item.Stocks["cip"].ToString("F2", CultureInfo.InvariantCulture);
            string comp = item.Stocks["komputasi"].ToString("F2", CultureInfo.InvariantCulture);
            return $"{item.CountryId}:{lvl}:{auto}:{item.AiState.ProgramLevel}:{item.AiState.UbiLevel}:{chip}:{comp}";
        }
    }
}
