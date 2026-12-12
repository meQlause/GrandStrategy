using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json.Linq;
using IdSet = System.Collections.Generic.ISet<string>;

namespace GS.Data
{
    internal static class ProfileSectionLoader
    {
        private const string Owner = "province profile";

        public static ProfileHealthRules ReadHealth(JToken? section, IdSet stocks)
        {
            JToken token = section ?? throw new InvalidDataException(Owner + " needs 'health'");
            string stock = ContentCheck.Text(token, "stock", Owner);
            ContentCheck.Known(stocks, stock, Owner);
            return new ProfileHealthRules
            {
                StockId = stock,
                Half = ContentCheck.Positive(token, "half", Owner),
                Base = ContentCheck.Fraction(token, "base", Owner),
                Rate = ContentCheck.Rate(token, "rate", Owner),
                DamageWeight = ContentCheck.Fraction(token, "damageWeight", Owner),
                Initial = ReadDoubles(token["initial"], null),
                ProductivityWeight = ContentCheck.Number(token, "productivityWeight", Owner),
                ProductivityRef = ContentCheck.Fraction(token, "productivityRef", Owner),
                MinProductivity = ContentCheck.Fraction(token, "minProductivity", Owner),
            };
        }

        public static ProfileEducationRules ReadEducation(JToken? section, IdSet stocks, IdSet focuses, IdSet recipes)
        {
            JToken token = section ?? throw new InvalidDataException(Owner + " needs 'education'");
            string stock = ContentCheck.Text(token, "stock", Owner);
            string focus = ContentCheck.Text(token, "focus", Owner);
            ContentCheck.Known(stocks, stock, Owner);
            ContentCheck.Known(focuses, focus, Owner);
            return new ProfileEducationRules
            {
                StockId = stock,
                Half = ContentCheck.Positive(token, "half", Owner),
                Base = ContentCheck.Fraction(token, "base", Owner),
                Rate = ContentCheck.Rate(token, "rate", Owner),
                FocusId = focus,
                FocusBonus = ContentCheck.Rate(token, "focusBonus", Owner),
                DamagePenalty = ContentCheck.Rate(token, "damagePenalty", Owner),
                Initial = ReadDoubles(token["initial"], null),
                CampusBase = ContentCheck.Number(token, "campusBase", Owner),
                CampusScale = ContentCheck.Number(token, "campusScale", Owner),
                ProductionTargets = ReadDoubles(token["productionTargets"], recipes),
                ProductionRef = ContentCheck.Fraction(token, "productionRef", Owner),
            };
        }

        public static ProfileIncomeRules ReadIncome(JToken? section)
        {
            JToken token = section ?? throw new InvalidDataException(Owner + " needs 'income'");
            return new ProfileIncomeRules
            {
                Half = ContentCheck.Positive(token, "half", Owner),
                Rate = ContentCheck.Rate(token, "rate", Owner),
                HealthFloor = ContentCheck.Fraction(token, "healthFloor", Owner),
                IntegrationFloor = ContentCheck.Fraction(token, "integrationFloor", Owner),
                Initial = ReadDoubles(token["initial"], null),
                MigrationWeight = ContentCheck.Rate(token, "migrationWeight", Owner),
                SatisfactionWeight = ContentCheck.Rate(token, "satisfactionWeight", Owner),
            };
        }

        public static ProfileUrbanRules ReadUrbanization(JToken? section, IdSet focuses, IdSet recipes)
        {
            JToken token = section ?? throw new InvalidDataException(Owner + " needs 'urbanization'");
            string tradeFocus = ContentCheck.Text(token, "tradeFocus", Owner);
            ContentCheck.Known(focuses, tradeFocus, Owner);
            return new ProfileUrbanRules
            {
                Base = ContentCheck.Fraction(token, "base", Owner),
                Rate = ContentCheck.Rate(token, "rate", Owner),
                DensityScale = ContentCheck.Number(token, "densityScale", Owner),
                FocusBonuses = ReadDoubles(token["focusBonuses"], focuses),
                Initial = ReadDoubles(token["initial"], null),
                AgglomerationTargets = ReadDoubles(token["agglomerationTargets"], recipes),
                TradeFocus = tradeFocus,
                TradeBonus = ContentCheck.Number(token, "tradeBonus", Owner),
                ProductionRef = ContentCheck.Fraction(token, "productionRef", Owner),
                DamageScale = ContentCheck.Number(token, "damageScale", Owner),
            };
        }

        public static ProfileYouthRules ReadYouth(JToken? section)
        {
            JToken token = section ?? throw new InvalidDataException(Owner + " needs 'youth'");
            return new ProfileYouthRules
            {
                Base = ContentCheck.Fraction(token, "base", Owner),
                Rate = ContentCheck.Rate(token, "rate", Owner),
                EducationWeight = ContentCheck.Rate(token, "educationWeight", Owner),
                UrbanizationWeight = ContentCheck.Rate(token, "urbanizationWeight", Owner),
                MigrationBonus = ContentCheck.Rate(token, "migrationBonus", Owner),
                Initial = ReadDoubles(token["initial"], null),
            };
        }

        public static ProfileRecruitRules ReadRecruit(JToken? section)
        {
            JToken token = section ?? throw new InvalidDataException(Owner + " needs 'recruit'");
            return new ProfileRecruitRules
            {
                YouthMin = ContentCheck.Fraction(token, "youthMin", Owner),
                YouthScale = ContentCheck.Number(token, "youthScale", Owner),
                WealthThreshold = ContentCheck.Fraction(token, "wealthThreshold", Owner),
                WealthPenalty = ContentCheck.Rate(token, "wealthPenalty", Owner),
                IntegrationFloor = ContentCheck.Fraction(token, "integrationFloor", Owner),
                OutputMin = ContentCheck.Fraction(token, "outputMin", Owner),
                EliteName = ContentCheck.Text(token, "eliteName", Owner),
                EliteBase = ContentCheck.Number(token, "eliteBase", Owner),
                EliteEduScale = ContentCheck.Number(token, "eliteEduScale", Owner),
                MassBase = ContentCheck.Number(token, "massBase", Owner),
                MassEduScale = ContentCheck.Number(token, "massEduScale", Owner),
            };
        }

        public static Dictionary<string, double> ReadDoubles(JToken? section, IdSet? known)
        {
            var values = new Dictionary<string, double>();
            if (section == null)
            {
                return values;
            }

            foreach (JProperty property in section.Children<JProperty>())
            {
                if (known != null)
                {
                    ContentCheck.Known(known, property.Name, Owner);
                }

                values[property.Name] = property.Value.Value<double>();
            }

            return values;
        }
    }
}
