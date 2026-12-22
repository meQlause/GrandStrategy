using GS.Core;
using Kinds = GS.Economy.OutputBreakdownKinds;

namespace GS.Economy
{
    internal static class OutputBreakdown
    {
        public static void Record(FlowBooks books, RecipeRun run, double unit, double quality)
        {
            string id = run.RecipeId;
            Put(books, Kinds.Key(Kinds.Base, id), run.Baseline * unit);
            Put(books, Kinds.Key(Kinds.Modifier, id), (run.Requested - run.Baseline) * unit);
            string limit = run.LimitingStockId ?? id;
            Put(books, Kinds.Key(Kinds.Shortage, limit), (run.Rate - run.Requested) * unit);
            Put(books, Kinds.Key(Kinds.Quality, id), run.Rate * unit * (quality - 1.0));
        }

        private static void Put(FlowBooks books, string key, double amount)
        {
            if (amount == 0.0)
            {
                return;
            }

            books.OutputParts[key] = (books.OutputParts.TryGetValue(key, out double total) ? total : 0.0) + amount;
        }
    }
}
