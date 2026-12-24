using GS.Sim;
using UnityEngine;

namespace GS.Unity.UI
{
    internal static class DirectionRows
    {
        public static void Add(RectTransform column, SectionContext context)
        {
            var choices = context.Sim.ResearchDirections(context.Player);
            SectionKit.Heading(column, "Arah rancangan");
            if (choices.Count == 0)
            {
                SectionKit.Note(column, "Terbuka setelah satu cabang riset naik tingkat.");
            }

            foreach (DirectionChoice choice in choices)
            {
                SectionKit.Note(column, $"{ChartData.Name(choice.BranchId)} tingkat {choice.Tier}");
                foreach (string direction in choice.Directions)
                {
                    Row(column, context, choice, direction);
                }
            }
        }

        private static void Row(RectTransform column, SectionContext context, DirectionChoice choice, string direction)
        {
            bool isChosen = choice.Chosen == direction;
            string line = isChosen ? "Sedang dipakai" : "Pilih rancangan ini";
            var spec = new ActionSpec("riset", ChartData.Name(direction), line);
            if (!isChosen)
            {
                (string branch, int tier) = (choice.BranchId, choice.Tier);
                spec.Run = () =>
                    context.Order(world => world.ChooseResearchDirection(context.Player, branch, tier, direction));
            }

            ActionRow.Add(column, spec);
        }
    }
}
