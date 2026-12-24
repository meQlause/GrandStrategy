using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class WindowFoot
    {
        private readonly Text _message;
        private readonly Text _note;
        private readonly FootEffects _effects;

        public WindowFoot(RectTransform foot)
        {
            Root = foot.gameObject;
            UiFrame.AddFootGloss(foot);
            UiFrame.AddRule(foot, new Vector4(0f, 1f, 1f, 1f), new Vector4(6f, -1f, -6f, 0f), UiPalette.Line);
            _message = BuildLine(foot, 15f, new Vector4(15f, 24f, -195f, -3f));
            _message.font = UiFactory.FontOf(UiFontRole.Strong);
            _note = BuildLine(foot, 12f, new Vector4(15f, 8f, -195f, -26f));
            _note.color = UiPalette.Muted;
            Cancel = BuildButton(foot, "Batal", null, new Vector4(-185f, 8f, -125f, -2f));
            Apply = BuildButton(foot, "Terapkan", UiPalette.Accent, new Vector4(-117f, 8f, -12f, -2f));
            _effects = new FootEffects(foot);
        }

        public GameObject Root { get; }

        public Button Cancel { get; }

        public Button Apply { get; }

        public void Effects(string[] values) => _effects.Show(values);

        public void Say(string message, string note)
        {
            _effects.Show(System.Array.Empty<string>());
            _message.text = message;
            _note.text = note;
            float bottom = note.Length > 0 ? 24f : 8f;
            UiPlace.Set(_message.rectTransform, new Vector4(0f, 0f, 1f, 1f), new Vector4(15f, bottom, -195f, -3f));
        }

        private static Text BuildLine(RectTransform foot, float size, Vector4 box)
        {
            Text line = UiFactory.Label(foot, "Line", string.Empty, UiMetrics.Font(size));
            UiPlace.Set(line.rectTransform, new Vector4(0f, 0f, 1f, 1f), box);
            line.verticalOverflow = VerticalWrapMode.Overflow;
            return line;
        }

        private static Button BuildButton(RectTransform foot, string caption, Color? fill, Vector4 box)
        {
            Button button = UiFactory.ActionButton(foot, caption, caption, null, fill, null, UiMetrics.Font(14.5f));
            UiPlace.Set(button.GetComponent<RectTransform>(), new Vector4(1f, 0f, 1f, 1f), box);
            return button;
        }
    }
}
