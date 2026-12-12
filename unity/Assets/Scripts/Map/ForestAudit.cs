using System.Text;
using UnityEngine;

namespace GS.Unity.Map
{
    internal static class ForestAudit
    {
        public static string Run(PropGrounding grounding, KitConfig kit, ForestField field)
        {
            var planner = new ForestPlanner(kit.forest, new ForestGroups(kit.forest), field, grounding);
            var text = new StringBuilder();
            for (int level = 0; level < kit.forest.levels.Length; level++)
            {
                text.AppendLine(Level(planner, grounding, kit.forest, level));
            }

            return text.ToString();
        }

        private static string Level(ForestPlanner planner, PropGrounding grounding, ForestKitConfig config, int level)
        {
            float cell = config.tileKit * config.levels[level].scale;
            int cols = Mathf.CeilToInt(WorldMap25D.MapWidth / cell);
            int rows = Mathf.CeilToInt(WorldMap25D.MapHeight / cell);
            int accepted = 0;
            int centerInSea = 0;
            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < cols; col++)
                {
                    float centerX = (col + 0.5f) * cell - WorldMap25D.MapWidth * 0.5f;
                    float centerZ = (row + 0.5f) * cell - WorldMap25D.MapHeight * 0.5f;
                    if (planner.Accepts(centerX, centerZ, cell, out _))
                    {
                        accepted++;
                        centerInSea += grounding.IsLand(centerX, centerZ) ? 0 : 1;
                    }
                }
            }

            return "PLACEMENT_AUDIT forest_level="
                + level
                + " tile_world="
                + cell.ToString("F2")
                + " cells="
                + cols * rows
                + " accepted="
                + accepted
                + " centre_in_sea="
                + centerInSea;
        }
    }
}
