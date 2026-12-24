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
        private LeverPanel _policy;
        private int _tab;

        public HudScreenCard(GameSession session, WorldMap25D map)
        {
            _session = session;
            _map = map;
        }

        public Action Closed { get; set; }

        public int Active { get; private set; } = -1;

        public bool IsOpen => _window.Root.gameObject.activeSelf;

        public bool IsDragged => _window.Frame.IsDragged;

        public int Order => _window.Root.GetSiblingIndex();

        public void Build(Transform root, SectionContext context, HudScreensSetup setup)
        {
            _window = new ScreenWindow(root);
            _window.Head.Why.onClick.AddListener(() => setup.ShowWhy(_session.SelectedCountryId));
            _window.Head.Automation.onClick.AddListener(ToggleAutomation);
            _window.Head.Close.onClick.AddListener(Close);
            _window.Frame.Close = Close;
            _policy = new LeverPanel(context, _window, setup.Applied);
            _window.Root.gameObject.SetActive(false);
        }

        public void Settle(float offset)
        {
            WindowPlace.Main(_window.Root);
            _window.Root.anchoredPosition += new Vector2(UiMetrics.Units(offset), -UiMetrics.Units(offset));
        }

        public bool IsAt(float offset)
        {
            Vector2 now = _window.Root.anchoredPosition;
            _window.Root.anchoredPosition = now;
            float left = UiMetrics.Units(offset + 12f);
            float low = now.x - (_window.Root.rect.width * _window.Root.pivot.x);
            return UiMetrics.IsWide && Mathf.Abs(low - left) < UiMetrics.Units(5f);
        }

        public void Open(int index)
        {
            _window.Root.gameObject.SetActive(true);
            _window.Root.SetAsLastSibling();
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
            if (!IsOpen)
            {
                return;
            }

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
            bool isForeign = id != _session.PlayerCountryId;
            string screen = ScreenCatalog.NameOf(Active);
            _window.Head.Show(Active, isForeign ? $"{screen} · {name}" : screen, isForeign);
            bool isAutomated =
                _session.Sim != null && _session.Sim.Player.IsAutomated(_session.PlayerCountryId, Domains[Active]);
            _window.Head.ShowAutomation(isAutomated);
        }

        public void PickTab(int tab)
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
            _session.Order(world => Automate(world, (playerId, Domains[Active]), !isOn));
            RefreshBody();
        }

        private static bool Automate(Simulation world, (string Country, AdvisorDomain Domain) desk, bool isOn)
        {
            world.Player.SetAutomation(desk.Country, desk.Domain, isOn);
            return true;
        }
    }
}
