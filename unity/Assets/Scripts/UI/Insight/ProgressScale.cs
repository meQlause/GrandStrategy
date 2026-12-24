using System;
using System.Collections.Generic;
using System.Linq;
using GS.Sim;
using GS.Unity.Sim;

namespace GS.Unity.UI
{
    internal static class ProgressScale
    {
        private const double EducationPart = 0.3;
        private const double IncomePart = 0.3;
        private const double OtherPart = 0.2;

        private static ProgressRules Rules => InsightRules.Current.progress;

        public static IReadOnlyList<ProgressClass> Classes => Rules.classes;

        public static double Wealth(ProvinceCard card)
        {
            if (!Rules.usesDollarIncome || card.IncomePerPerson <= 0.0)
            {
                return card.Profile.Income;
            }

            double span = Math.Log(Rules.incomeHigh / Rules.incomeLow);
            return Clamp(Math.Log(card.IncomePerPerson / Rules.incomeLow) / span);
        }

        public static double Level(ProvinceCard card)
        {
            ProvinceProfileReading profile = card.Profile;
            if (!Rules.usesDollarIncome || card.IncomePerPerson <= 0.0)
            {
                return (EducationPart * profile.Education)
                    + (IncomePart * profile.Income)
                    + (OtherPart * (profile.Health + profile.Urbanization));
            }

            return Clamp(
                (Rules.incomeWeight * Wealth(card))
                    + (Rules.educationWeight * profile.Education)
                    + (Rules.healthWeight * profile.Health)
            );
        }

        public static double Of(InsightBook book, string countryId)
        {
            var cards = book.ProvincesOf(countryId).Select(book.Province).Where(card => card != null).ToList();
            double people = cards.Sum(card => card.People);
            return people > 0.0 ? cards.Sum(card => card.People * Level(card)) / people : 0.0;
        }

        public static int ClassOf(double level)
        {
            int found = 0;
            for (int index = 0; index < Classes.Count; index++)
            {
                found = level >= Classes[index].min ? index : found;
            }

            return found;
        }

        private static double Clamp(double value) => Math.Min(1.0, Math.Max(0.0, value));
    }
}
