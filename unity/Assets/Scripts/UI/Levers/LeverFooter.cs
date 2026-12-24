using GS.Sim;
using UnityEngine;

namespace GS.Unity.UI
{
    internal static class LeverFooter
    {
        public static void Show(WindowFoot foot, SectionContext context)
        {
            var staged = context.Draft.Staged;
            if (staged.Count == 0)
            {
                foot.Say("Belum ada ubahan", "Tekan takik tuas untuk mencoba");
                foot.Apply.interactable = false;
                return;
            }

            PolicyPreview preview = context.Sim.Player.PreviewPolicy(context.Player, staged);
            string cost = preview.TotalCost.ToString("0.0", ChartFormat.Culture);
            foot.Say($"{preview.ChangedCount} ubahan, {cost} MP", Note(context, preview));
            foot.Apply.interactable = preview.CanAfford && preview.ChangedCount > 0;
            if (UiMetrics.IsWide && preview.CanAfford)
            {
                foot.Say($"{preview.ChangedCount} ubahan, {cost} MP", "Berlaku bertahap");
                foot.Effects(LeverEffects.Read(context, context.Draft.Staged));
            }
        }

        private static string Note(SectionContext context, PolicyPreview preview)
        {
            if (!preview.CanAfford)
            {
                double missing = preview.TotalCost - preview.AvailableCapital;
                return $"Modal politik kurang {missing.ToString("0.0", ChartFormat.Culture)} MP";
            }

            string[] effects = LeverEffects.Read(context, context.Draft.Staged);
            return $"Stabilitas {effects[0]}  Kepuasan {effects[1]}  Kepercayaan {effects[2]}  Utang {effects[3]}";
        }
    }
}
