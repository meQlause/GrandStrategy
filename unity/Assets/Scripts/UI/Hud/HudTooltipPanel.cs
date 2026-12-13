using System.Text;
using GS.Sim;
using GS.Unity.Sim;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class HudTooltipPanel
    {
        private static readonly string[] Topics =
        {
            "stabilitas",
            "kepercayaan",
            "defisit",
            "kualitas_sipil",
            "cadangan",
            "iklim",
        };
        private static readonly string[] Labels = { "Stab", "Utang", "Defisit", "Mutu", "SDA", "Iklim" };

        private readonly GameSession _session;
        private GameObject _panel;
        private Text _body;
        private string _country = "idn";

        public HudTooltipPanel(GameSession session)
        {
            _session = session;
        }

        public bool IsOpen => _panel.activeSelf;

        public void Build(Transform root)
        {
            RectTransform tip = UiFactory.BorderedPanel(root, "Tooltip", UiFactory.PaperPanel);
            HudUi.Anchor(tip, 0.04f, 0.24f, 0.53f, 0.86f);
            RectTransform tabs = UiFactory.Panel(tip, "TopicTabs", UiFactory.PaperDark);
            HudUi.Anchor(tabs, 0.02f, 0.86f, 0.98f, 0.98f);
            HudUi.Row(tabs.gameObject, 4f, 4).childForceExpandWidth = true;
            for (int index = 0; index < Topics.Length; index++)
            {
                string topic = Topics[index];
                UiFactory.ActionButton(
                    tabs,
                    "Top_" + topic,
                    Labels[index],
                    () => ShowTopic(_country, topic),
                    null,
                    null,
                    15
                );
            }

            _body = UiFactory.Label(tip, "Text", string.Empty, 18, TextAnchor.UpperLeft);
            HudUi.Anchor(_body.rectTransform, 0.03f, 0.16f, 0.97f, 0.84f);
            Button ok = UiFactory.CloseButton(tip, "CloseTip", "Tutup", Hide, UiFactory.AccentGold);
            HudUi.Anchor(ok.GetComponent<RectTransform>(), 0.32f, 0.03f, 0.68f, 0.14f);
            _panel = tip.gameObject;
            _panel.SetActive(false);
        }

        public void ShowTopic(string countryId, string topic)
        {
            _country = countryId;
            CauseReport report = _session.Explain(countryId, topic);
            var text = new StringBuilder();
            text.AppendLine($"MENGAPA? ({countryId.ToUpperInvariant()} - {topic})");
            if (report == null)
            {
                text.AppendLine("Data sebab tidak tersedia.");
            }
            else
            {
                text.AppendLine($"Nilai: {report.Value:F3}");
                foreach (CauseFactor factor in report.Factors)
                {
                    text.AppendLine($" - {factor.Label}: {factor.Impact:+0.000;-0.000;0.000}");
                }
            }

            ShowText(text.ToString());
        }

        public void ShowText(string text)
        {
            _body.text = text;
            _panel.SetActive(true);
        }

        public void Hide()
        {
            _panel.SetActive(false);
        }
    }
}
