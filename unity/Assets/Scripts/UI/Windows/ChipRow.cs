using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal static class ChipRow
    {
        public static void Add(RectTransform column, IReadOnlyList<string> names, int chosen, Action<int> onPick)
        {
            RectTransform block = SectionKit.Block(column, "Chips", 44f);
            HudUi.Row(block.gameObject, UiMetrics.Units(4f), 0).childForceExpandHeight = false;
            for (int index = 0; index < names.Count; index++)
            {
                int picked = index;
                Button chip = UiFactory.ActionButton(
                    block,
                    "Chip_" + index,
                    names[index],
                    () => onPick(picked),
                    null,
                    null,
                    UiMetrics.Font(13f)
                );
                UiFactory.SetButtonActive(chip, index == chosen);
                float width = chip.GetComponentInChildren<Text>().preferredWidth + UiMetrics.Units(24f);
                HudUi.Size(chip.gameObject, width, UiMetrics.Units(40f));
            }
        }
    }
}
