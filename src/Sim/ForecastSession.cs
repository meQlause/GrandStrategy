using System.Collections.Generic;
using GS.Actors;
using GS.Core;
using GS.Society;

namespace GS.Sim
{
    internal sealed class ForecastSession
    {
        public ForecastSession(CountryRun run, MarketStep market, Country country, ModelSet models)
        {
            Run = run;
            Market = market;
            Country = country;
            Models = models;
            Single = new[] { country };
        }

        public CountryRun Run { get; }

        public MarketStep Market { get; }

        public Country Country { get; }

        public ModelSet Models { get; }

        public Country[] Single { get; }

        public Outlook Read(bool isNow)
        {
            string id = Country.CountryId;
            SocietyReading society = isNow ? Models.Society.ReadNow(id) : Models.Society.Read(id);
            IReadOnlyList<AssetValue> assets = Models.Content.World.Politics.Actors.Scoring.Forecast.Assets;
            var inputs = new MetricInputs(Models, id, isNow);
            var metrics = OutlookReader.Metrics(Country, inputs, assets);
            metrics[HudMetricIds.Output] = inputs.Finance.Output;
            metrics[HudMetricIds.Budget] = -inputs.Finance.Deficit;
            return new Outlook(society.Satisfaction, metrics, metrics);
        }

        public void SettleMonth()
        {
            Market.Settle(Single);
            Models.Depletion.AdvanceMonth(Single);
            Models.Focus?.AdvanceMonth(Single);
        }

        public void Advance(TickInfo info)
        {
            Run.Advance(info);
            if (info.Fires(TickTier.Monthly))
            {
                StepResearch();
                double weeks = (double)TickScheduler.WeeksPerYear / TickScheduler.MonthsPerYear;
                Models.War.Tick(info, weeks);
                Models.Arrears.Month(Models, Country, null);
            }
        }

        private void StepResearch()
        {
            if (Models.Research != null)
            {
                Models.Research.Month(Single, Models.Finance, Models.Content.AiRules);
                if (Models.War.Book.Fronts.Count > 0)
                {
                    Models.War.SetTech(Models.Research.Powers());
                }
            }
        }
    }
}
