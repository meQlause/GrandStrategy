using GS.Sim;
using UnityEngine;

namespace GS.Unity.UI
{
    internal static class CrisisRows
    {
        public static void Add(RectTransform column, SectionContext context)
        {
            SectionKit.Heading(column, "Krisis utang");
            var options = context.Sim.Choices.CrisisOptions(context.Player);
            if (options.Count == 0)
            {
                ActionRow.Add(
                    column,
                    new ActionSpec("peringatan", "Pilihan krisis", "Lima jalan keluar") { Lock = "Tidak sedang krisis" }
                );
                return;
            }

            foreach (CrisisChoiceOption option in options)
            {
                string id = option.OptionId;
                var spec = new ActionSpec("peringatan", ChartData.Name(id), "Jalan keluar dari krisis utang")
                {
                    Cost = option.Cost.ToString("0.0#", ChartFormat.Culture) + " MP",
                    Run = () =>
                    {
                        context.Sim.Choices.ChooseCrisis(context.Player, id);
                        context.Refresh();
                    },
                };
                ActionRow.Add(column, spec);
            }
        }
    }
}
