using System;
using GS.Sim;
using GS.Unity.Map;
using GS.Unity.Sim;
using UnityEngine;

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
        private ScreenWindow _window;
        private PolicyPanelController _policy;
        private int _tab;

        public HudScreenCard(GameSession session, WorldMap25D map)
        {
            _session = session;
            _map = map;
        }

        public Action Closed { get; set; }

        public int Active { get; private set; } = -1;

        public bool IsOpen => _window.Root.gameObject.activeSelf;

        public void Build(Transform root, Action<string> showWhy, Action onApplied)
        {
            _window = new ScreenWindow(root);
            _window.Head.Why.onClick.AddListener(() => showWhy(_session.SelectedCountryId));
            _window.Head.Automation.onClick.AddListener(ToggleAutomation);
            _window.Head.Close.onClick.AddListener(Close);
            _window.Root.gameObject.AddComponent<WindowBackKey>().Pressed = Close;
            _policy = new PolicyPanelController(_session, _window, onApplied);
            _window.Root.gameObject.SetActive(false);
        }

        public void Open(int index)
        {
            _window.Root.gameObject.SetActive(true);
            if (Active != index)
            {
                Active = index;
                _tab = 0;
                _window.Head.Tabs.Rewind();
                _window.Rewind();
            }

            RefreshBody();
        }

        public void Close()
        {
            _policy.Discard();
            _window.Root.gameObject.SetActive(false);
            Active = -1;
            Closed?.Invoke();
        }

        public void RefreshBody()
        {
            if (Active < 0)
            {
                return;
            }

            RefreshHead();
            _window.Head.Tabs.Show(Active, _tab, PickTab);
            _policy.Show(Active, _tab);
        }

        private void RefreshHead()
        {
            string id = _session.SelectedCountryId;
            string name = _map.Table != null && _map.Table.TryById(id, out WorldCountryEntry entry) ? entry.name : id;
            string owner = id == _session.PlayerCountryId ? "Negara Anda" : "Negara Asing";
            string title = $"{ScreenCatalog.NameOf(Active)} - {name}";
            _window.Head.Show(Active, title, $"{id.ToUpperInvariant()} · {owner}");
            bool isAutomated =
                _session.Sim != null && _session.Sim.Player.IsAutomated(_session.PlayerCountryId, Domains[Active]);
            _window.Head.ShowAutomation(isAutomated);
        }

        private void PickTab(int tab)
        {
            _tab = tab;
            _window.Rewind();
            RefreshBody();
        }

        private void ToggleAutomation()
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
    }
}
