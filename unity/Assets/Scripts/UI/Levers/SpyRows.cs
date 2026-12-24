using GS.Core;
using UnityEngine;

namespace GS.Unity.UI
{
    internal static class SpyRows
    {
        public static void Add(RectTransform column, SectionContext context)
        {
            string target = context.Country != context.Player ? context.Country : context.Target;
            if (target == context.Player)
            {
                return;
            }

            SectionKit.Heading(column, "Operasi di " + context.NameOf(target));
            foreach (var operation in context.Sim.EspionageOperations)
            {
                string id = operation.OperationId;
                var move = new DiplomacyMove(DiplomacyMoveKind.RunEspionage, target, id);
                var odds = context.Sim.EspionageOdds(context.Player, target, id);
                string chance = odds == null ? string.Empty : $"Peluang {odds.SuccessChance:P0} · ";
                string line = chance + MoneyText.Cost(context, operation.MoneyCost);
                DiplomacyRows.Move(column, context, move, new ActionSpec(Icon(id), ChartData.Name(id), line));
            }
        }

        private static string Icon(string operationId)
        {
            if (operationId.Contains("sabot"))
            {
                return "sabotase";
            }

            return operationId.Contains("propaganda") ? "propaganda" : "intelijen";
        }
    }
}
