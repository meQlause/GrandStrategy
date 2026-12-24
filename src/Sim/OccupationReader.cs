using System.Collections.Generic;
using System.Linq;
using GS.Core;

namespace GS.Sim
{
    internal static class OccupationReader
    {
        public static IReadOnlyList<OccupationReading> Read(WarField field) =>
            field.Book.Postwar.All.Select(item => Read(field, item)).ToList();

        private static OccupationReading Read(WarField field, PostwarOccupation item) =>
            new OccupationReading(item.OccupierId, item.OccupiedId)
            {
                StartYear = item.StartYear,
                EndYear = item.EndYear,
                Resistance = item.Resistance,
                YearlyTribute = PostwarStep.Tribute(field, item),
                YearlyCost = PostwarStep.Cost(field, item),
            };
    }
}
