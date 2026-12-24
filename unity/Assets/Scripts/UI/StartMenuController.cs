using System;
using System.IO;
using System.Linq;
using GS.Unity.Map;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    public sealed class StartMenuController : MonoBehaviour
    {
        private const int Columns = 5;
        private const int SearchLimit = 15;

        private static readonly string[] Presets =
        {
            "idn",
            "usa",
            "chn",
            "ind",
            "rus",
            "deu",
            "jpn",
            "bra",
            "nga",
            "sau",
        };

        private static readonly long[] Seeds = { 1, 3, 5, 11, 42 };

        private WorldIdTable _table;
        private Action<string, long, string, bool> _onStart;
        private StartMenuView _view;
        private string _selected = "idn";
        private int _seedIndex;
        private bool _isFullWorld = true;

        public void Initialize(WorldIdTable table, Action<string, long, string, bool> onStart)
        {
            _table = table;
            _onStart = onStart;
            _view = new StartMenuView(transform, Columns);
            _view.Search.onValueChanged.AddListener(RefreshList);
            _view.Seed.onClick.AddListener(CycleSeed);
            _view.Scale.onClick.AddListener(ToggleScale);
            _view.Start.onClick.AddListener(() => Launch(false));
            _view.Continue.onClick.AddListener(() => Launch(true));
            _view.Continue.interactable = File.Exists(Path.Combine(Application.persistentDataPath, "quicksave.json"));
            ShowChoices();
            RefreshList(string.Empty);
        }

        public void Hide() => _view?.Root.SetActive(false);

        private void ShowChoices()
        {
            string name =
                _table != null && _table.TryById(_selected, out WorldCountryEntry entry) ? entry.name : _selected;
            _view.Picked.text = $"Negara terpilih: {name} ({_selected.ToUpperInvariant()})";
            _view.Seed.GetComponentInChildren<Text>().text = "Seed: " + Seeds[_seedIndex];
            _view.Scale.GetComponentInChildren<Text>().text = _isFullWorld ? "192 negara" : "16 negara (cepat)";
        }

        private void CycleSeed()
        {
            _seedIndex = (_seedIndex + 1) % Seeds.Length;
            ShowChoices();
        }

        private void ToggleScale()
        {
            _isFullWorld = !_isFullWorld;
            ShowChoices();
        }

        private void RefreshList(string query)
        {
            HudUi.Clear(_view.List);
            if (_table == null)
            {
                return;
            }

            string wanted = (query ?? string.Empty).Trim().ToUpperInvariant();
            var found =
                wanted.Length == 0
                    ? _table
                        .All.Where(entry => Presets.Contains(entry.id))
                        .OrderBy(entry => Array.IndexOf(Presets, entry.id))
                    : _table
                        .All.Where(entry =>
                            entry.name.ToUpperInvariant().Contains(wanted)
                            || entry.id.ToUpperInvariant().Contains(wanted)
                        )
                        .Take(SearchLimit);
            foreach (WorldCountryEntry entry in found.ToList())
            {
                Choice(entry);
            }
        }

        private void Choice(WorldCountryEntry entry)
        {
            Button pick = UiFactory.ActionButton(
                _view.List,
                "Pick_" + entry.id,
                entry.name,
                () =>
                {
                    _selected = entry.id;
                    ShowChoices();
                    RefreshList(_view.Search.text);
                },
                null,
                null,
                UiMetrics.Font(13f)
            );
            UiFactory.SetButtonActive(pick, entry.id == _selected);
        }

        private void Launch(bool isSaved)
        {
            string scenario = _isFullWorld ? "data_world2000" : "data_world2000_subset";
            Hide();
            _onStart?.Invoke(scenario, Seeds[_seedIndex], _selected, isSaved);
        }
    }
}
