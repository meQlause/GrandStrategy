using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class ChoiceStrip
    {
        private const float Gap = 3f;

        private readonly Dictionary<string, Button> _buttons = new Dictionary<string, Button>();

        public ChoiceStrip(RectTransform column, IReadOnlyList<(string Id, string Name)> choices, Action<string> onPick)
        {
            RectTransform block = SectionKit.Block(column, "Strip", UiMetrics.IsWide ? 38f : 44f);
            for (int index = 0; index < choices.Count; index++)
            {
                string id = choices[index].Id;
                Button button = UiFactory.ActionButton(
                    block,
                    "Pick_" + id,
                    choices[index].Name,
                    () => onPick(id),
                    null,
                    null,
                    UiMetrics.Font(13f)
                );
                var slot = new Vector4(index / (float)choices.Count, 0f, (index + 1f) / choices.Count, 1f);
                float left = index == 0 ? 0f : Gap;
                float right = index == choices.Count - 1 ? 0f : -Gap;
                UiPlace.Set(button.GetComponent<RectTransform>(), slot, new Vector4(left, 3f, right, -1f));
                _buttons[id] = button;
            }
        }

        public void Show(string chosen, bool isOpen)
        {
            foreach (KeyValuePair<string, Button> item in _buttons)
            {
                item.Value.interactable = isOpen;
                UiFactory.SetButtonActive(item.Value, item.Key == chosen);
            }
        }
    }
}
