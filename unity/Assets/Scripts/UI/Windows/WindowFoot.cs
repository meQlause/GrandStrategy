using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class WindowFoot
    {
        private readonly Text _message;

        public WindowFoot(RectTransform foot)
        {
            Root = foot.gameObject;
            _message = UiFactory.Label(foot, "Message", string.Empty, UiMetrics.Font(12.5f));
            UiPlace.Set(_message.rectTransform, new Vector4(0f, 0f, 1f, 1f), new Vector4(18f, 2f, -298f, -2f));
            Cancel = BuildButton(foot, "Batal", null, new Vector4(-290f, 2f, -178f, -2f));
            Apply = BuildButton(foot, "Terapkan", UiPalette.Accent, new Vector4(-170f, 2f, -18f, -2f));
        }

        public GameObject Root { get; }

        public Button Cancel { get; }

        public Button Apply { get; }

        public void Say(string message) => _message.text = message;

        private static Button BuildButton(RectTransform foot, string caption, Color? fill, Vector4 box)
        {
            Button button = UiFactory.ActionButton(foot, caption, caption, null, fill, null, UiMetrics.Font(14.5f));
            UiPlace.Set(button.GetComponent<RectTransform>(), new Vector4(1f, 0f, 1f, 1f), box);
            return button;
        }
    }
}
