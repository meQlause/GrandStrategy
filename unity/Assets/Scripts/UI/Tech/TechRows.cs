using System;
using System.Collections.Generic;
using System.Linq;
using GS.Research;
using GS.Sim;
using UnityEngine;

namespace GS.Unity.UI
{
    internal static class TechRows
    {
        private const int Shown = 4;

        public static void Add(RectTransform column, SectionContext context)
        {
            SectionKit.Heading(column, "Pohon riset");
            string main = string.Join(", ", Main(context));
            string line = main.Length > 0 ? "Diutamakan: " + main : "Semua cabang dibagi rata";
            ActionRow.Add(column, new ActionSpec("riset", "Buka pohon riset", line) { Run = context.OpenTech });
            foreach (int index in Running(context.Sim.Tech, context.Player).Take(Shown))
            {
                string name = context.Sim.Tech.Tree.Nodes[index].Name;
                double share = context.Sim.Tech.Progress(context.Player, index);
                BarRows.Share(column, new BarValue(name, share, (float)share) { Unit = ChartUnit.Percent });
            }
        }

        public static IEnumerable<int> Running(TechBoard board, string player)
        {
            TechState state = board.State(player);
            return Enumerable
                .Range(0, board.Tree.Branches.Count)
                .Where(branch => state.Target(branch) >= 0)
                .OrderByDescending(branch => state.FocusOf(branch))
                .ThenBy(branch => Left(board, player, state.Target(branch)))
                .Select(state.Target);
        }

        private static double Left(TechBoard board, string player, int index) =>
            Math.Round(board.YearsLeft(player, index), 1);

        private static IEnumerable<string> Main(SectionContext context)
        {
            TechBoard board = context.Sim.Tech;
            TechState state = board.State(context.Player);
            return board
                .Tree.Branches.Where((_, branch) => state.FocusOf(branch) == TechFocus.Main)
                .Select(branch => branch.ShortName);
        }
    }
}
