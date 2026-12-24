using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace GS.Unity.UI
{
    internal sealed class HudScreens
    {
        private const float Offset = 26f;

        private readonly Transform _root;
        private readonly HudScreensSetup _setup;
        private readonly List<HudScreenCard> _cards = new List<HudScreenCard>();
        private SectionContext _context;

        public HudScreens(Transform root, HudScreensSetup setup)
        {
            _root = root;
            _setup = setup;
            _context = new SectionContext(setup.Session, setup.Map, RefreshBody)
            {
                OpenProvince = id => setup.OpenProvince?.Invoke(id),
                OpenGrowth = () => setup.OpenGrowth?.Invoke(),
                OpenLegacy = () => setup.OpenLegacy?.Invoke(),
                OpenTech = () => setup.OpenTech?.Invoke(),
            };
            _cards.Add(Create());
        }

        public bool IsOpen => _cards.Any(card => card.IsOpen);

        public int Active => Front?.Active ?? -1;

        private HudScreenCard Front => _cards.Where(card => card.IsOpen).OrderBy(card => card.Order).LastOrDefault();

        public void Open(int index)
        {
            HudScreenCard card =
                _cards.FirstOrDefault(item => item.IsOpen && item.Active == index)
                ?? _cards.FirstOrDefault(item => item.IsOpen && !item.IsDragged)
                ?? _cards.FirstOrDefault(item => !item.IsOpen)
                ?? Create();
            if (!card.IsOpen)
            {
                card.Settle(FreeStep() * Offset);
            }

            card.Open(index);
            _setup.Changed?.Invoke(index);
        }

        public void PickTab(int tab) => Front?.PickTab(tab);

        public void CloseFront() => Front?.Close();

        public void Close()
        {
            foreach (HudScreenCard card in _cards.Where(item => item.IsOpen).ToList())
            {
                card.Close();
            }
        }

        public void RefreshBody()
        {
            foreach (HudScreenCard card in _cards.Where(item => item.IsOpen))
            {
                card.RefreshBody();
            }
        }

        private int FreeStep()
        {
            int step = 0;
            while (_cards.Any(card => card.IsOpen && card.IsAt(step * Offset)))
            {
                step++;
            }

            return step;
        }

        private HudScreenCard Create()
        {
            var card = new HudScreenCard(_setup.Session, _setup.Map) { Closed = OnClosed };
            card.Build(_root, _context, _setup);
            return card;
        }

        private void OnClosed()
        {
            if (!IsOpen)
            {
                _context.Draft.Discard();
                _context.Forget();
            }

            _setup.Changed?.Invoke(Active);
        }
    }
}
