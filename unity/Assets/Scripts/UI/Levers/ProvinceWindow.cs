using GS.Sim;
using GS.Unity.Sim;
using UnityEngine;

namespace GS.Unity.UI
{
    internal sealed class ProvinceWindow
    {
        private readonly SectionContext _context;
        private readonly SheetWindow _window;
        private ProvinceView _view;
        private string _province = string.Empty;
        private string _built = string.Empty;

        public ProvinceWindow(Transform parent, SectionContext context)
        {
            _context = context;
            _window = new SheetWindow(parent, true);
        }

        public bool IsOpen => _window.IsOpen;

        public void Open(string provinceId)
        {
            _province = provinceId;
            _window.Open("provinsi", ProvinceNames.Label(provinceId));
            _window.Rewind();
            Refresh();
        }

        public void Hide() => _window.Hide();

        public void Refresh()
        {
            InsightBook book = _context.Session.Insight;
            ProvinceCard card = IsOpen ? book.Province(_province) : null;
            if (card == null)
            {
                return;
            }

            string shape = $"{_province}:{card.OwnerId}:{card.ControllerId}:{card.CanIntegrate}";
            if (shape != _built)
            {
                if (_context.Session.IsBusy)
                {
                    _window.Clear();
                    _built = string.Empty;
                    return;
                }

                _built = shape;
                _window.Clear();
                _view = new ProvinceView(_window.Body, _context, card, Open);
            }

            _view.Show(card);
        }
    }
}
