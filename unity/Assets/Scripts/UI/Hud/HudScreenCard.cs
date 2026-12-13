using System;
using GS.Sim;
using GS.Unity.Map;
using GS.Unity.Sim;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class HudScreenCard
    {
        private static readonly AdvisorDomain[] Domains =
        {
            AdvisorDomain.Economy,
            AdvisorDomain.Trade,
            AdvisorDomain.Military,
            AdvisorDomain.Research,
            AdvisorDomain.Diplomacy,
        };

        private readonly GameSession _session;
        private readonly WorldMap25D _map;
        private GameObject _panel;
        private Text _title;
        private Text _sub;
        private Text _autoText;
        private PolicyPanelController _policy;

        public HudScreenCard(GameSession session, WorldMap25D map)
        {
            _session = session;
            _map = map;
        }

        public Action Closed { get; set; }

        public int Active { get; private set; } = -1;

        public bool IsOpen => _panel.activeSelf;

        public void Build(Transform root, Action<string> showWhy, Action onApplied)
        {
            RectTransform panel = UiFactory.BorderedPanel(root, "ScreenCard", UiFactory.PaperPanel);
            HudUi.Anchor(panel, 0.55f, 0.115f, 0.996f, 0.9f);
            _panel = panel.gameObject;
            BuildHeader(panel, showWhy);
            RectTransform tabs = UiFactory.Panel(panel, "TabsBar", new Color(0f, 0f, 0f, 0.05f));
            HudUi.Anchor(tabs, 0.02f, 0.805f, 0.98f, 0.88f);
            HudUi.Row(tabs.gameObject, 6f, 2).childForceExpandWidth = true;
            RectTransform content = UiFactory.ScrollBox(
                panel,
                "ScrollArea",
                new Color(0f, 0f, 0f, 0.03f),
                out ScrollRect scroll
            );
            HudUi.Anchor(scroll.GetComponent<RectTransform>(), 0.02f, 0.145f, 0.98f, 0.795f);
            RectTransform footer = UiFactory.Panel(panel, "Footer", UiFactory.PaperDark);
            HudUi.Anchor(footer, 0f, 0f, 1f, 0.135f);
            Text preview = UiFactory.Label(footer, "Preview", string.Empty, 15, TextAnchor.MiddleLeft);
            HudUi.Anchor(preview.rectTransform, 0.03f, 0.08f, 0.67f, 0.92f);
            Button apply = UiFactory.ActionButton(
                footer,
                "Apply",
                "Terapkan",
                null,
                UiFactory.AccentGold,
                UiFactory.TextOnDark,
                20
            );
            HudUi.Anchor(apply.GetComponent<RectTransform>(), 0.69f, 0.1f, 0.97f, 0.9f);
            _policy = new PolicyPanelController(_session, tabs, content, preview, apply, onApplied);
            _panel.SetActive(false);
        }

        public void Open(int index)
        {
            Active = index;
            _panel.SetActive(true);
            RefreshBody();
        }

        public void Close()
        {
            _panel.SetActive(false);
            Active = -1;
            Closed?.Invoke();
        }

        public void ToggleAutomation()
        {
            if (Active < 0 || _session.Sim == null)
            {
                return;
            }

            string playerId = _session.PlayerCountryId;
            bool isOn = _session.Sim.Player.IsAutomated(playerId, Domains[Active]);
            _session.Sim.Player.SetAutomation(playerId, Domains[Active], !isOn);
            RefreshBody();
        }

        public void RefreshBody()
        {
            if (Active < 0)
            {
                return;
            }

            string id = _session.SelectedCountryId;
            string name = _map.Table != null && _map.Table.TryById(id, out WorldCountryEntry entry) ? entry.name : id;
            _title.text = $"{HudBottomBar.NameOf(Active)} - {name}";
            _sub.text =
                $"{id.ToUpperInvariant()} · {(id == _session.PlayerCountryId ? "Negara Anda" : "Negara Asing")}";
            bool isAuto =
                _session.Sim != null && _session.Sim.Player.IsAutomated(_session.PlayerCountryId, Domains[Active]);
            _autoText.text = isAuto ? "Auto: ON" : "Auto: OFF";
            _policy?.ShowScreen(Active);
        }

        private void BuildHeader(Transform panel, Action<string> showWhy)
        {
            RectTransform header = UiFactory.Panel(panel, "Header", UiFactory.PaperDark);
            HudUi.Anchor(header, 0f, 0.89f, 1f, 1f);
            _title = UiFactory.Label(header, "Title", "Negara", 22, TextAnchor.MiddleLeft);
            HudUi.Anchor(_title.rectTransform, 0.03f, 0.42f, 0.54f, 0.96f);
            _sub = UiFactory.Label(header, "Sub", string.Empty, 14, TextAnchor.MiddleLeft, UiFactory.TextMuted);
            HudUi.Anchor(_sub.rectTransform, 0.03f, 0.04f, 0.54f, 0.44f);
            Button auto = UiFactory.ActionButton(header, "Auto", "Auto: OFF", ToggleAutomation, null, null, 15);
            HudUi.Anchor(auto.GetComponent<RectTransform>(), 0.55f, 0.16f, 0.76f, 0.84f);
            _autoText = auto.GetComponentInChildren<Text>();
            Button why = UiFactory.ActionButton(
                header,
                "Why",
                "?",
                () => showWhy(_session.SelectedCountryId),
                null,
                null,
                18
            );
            HudUi.Anchor(why.GetComponent<RectTransform>(), 0.775f, 0.16f, 0.865f, 0.84f);
            Button close = UiFactory.CloseButton(
                header,
                "Close",
                "X",
                Close,
                UiFactory.AccentGold,
                UiFactory.TextOnDark,
                18
            );
            HudUi.Anchor(close.GetComponent<RectTransform>(), 0.88f, 0.16f, 0.975f, 0.84f);
        }
    }
}
