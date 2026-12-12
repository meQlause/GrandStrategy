using System;
using System.IO;
using GS.Unity.Map;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    public sealed class StartMenuController : MonoBehaviour
    {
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
        private GameObject _root;
        private Text _pickedLabel;
        private Text _seedLabel;
        private Text _scaleLabel;
        private RectTransform _listBox;
        private InputField _search;
        private string _selectedCountry = "idn";
        private int _seedIdx;
        private bool _fullWorld = true;

        public void Initialize(WorldIdTable table, Action<string, long, string, bool> onStart)
        {
            _table = table;
            _onStart = onStart;
            BuildUi();
            RefreshList(string.Empty);
        }

        public void Hide()
        {
            if (_root != null)
            {
                _root.SetActive(false);
            }
        }

        private void BuildUi()
        {
            var canvasGo = new GameObject(
                "StartMenuCanvas",
                typeof(Canvas),
                typeof(CanvasScaler),
                typeof(GraphicRaycaster)
            );
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 50;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            _root = canvasGo;

            RectTransform bg = UiFactory.Panel(canvasGo.transform, "Bg", new Color(0.10f, 0.09f, 0.07f, 0.92f));
            UiFactory.Stretch(bg);

            RectTransform card = UiFactory.Panel(bg, "Card", UiFactory.PaperPanel);
            card.anchorMin = new Vector2(0.14f, 0.08f);
            card.anchorMax = new Vector2(0.86f, 0.92f);
            card.offsetMin = Vector2.zero;
            card.offsetMax = Vector2.zero;

            Text title = UiFactory.Label(
                card,
                "Title",
                "GRAND STRATEGY — DUNIA TAHUN 2000",
                34,
                TextAnchor.MiddleCenter
            );
            title.rectTransform.anchorMin = new Vector2(0.04f, 0.88f);
            title.rectTransform.anchorMax = new Vector2(0.96f, 0.97f);
            title.rectTransform.offsetMin = Vector2.zero;
            title.rectTransform.offsetMax = Vector2.zero;

            _pickedLabel = UiFactory.Label(
                card,
                "Picked",
                "Negara Terpilih: Indonesia (IDN)",
                22,
                TextAnchor.MiddleLeft
            );
            _pickedLabel.rectTransform.anchorMin = new Vector2(0.04f, 0.79f);
            _pickedLabel.rectTransform.anchorMax = new Vector2(0.55f, 0.86f);
            _pickedLabel.rectTransform.offsetMin = Vector2.zero;
            _pickedLabel.rectTransform.offsetMax = Vector2.zero;

            Button seedBtn = UiFactory.ActionButton(card, "SeedBtn", "Seed: 1", CycleSeed);
            RectTransform srt = seedBtn.GetComponent<RectTransform>();
            srt.anchorMin = new Vector2(0.56f, 0.79f);
            srt.anchorMax = new Vector2(0.74f, 0.86f);
            srt.offsetMin = Vector2.zero;
            srt.offsetMax = Vector2.zero;
            _seedLabel = seedBtn.GetComponentInChildren<Text>();

            Button scaleBtn = UiFactory.ActionButton(card, "ScaleBtn", "192 Negara", ToggleScale);
            RectTransform scrt = scaleBtn.GetComponent<RectTransform>();
            scrt.anchorMin = new Vector2(0.76f, 0.79f);
            scrt.anchorMax = new Vector2(0.96f, 0.86f);
            scrt.offsetMin = Vector2.zero;
            scrt.offsetMax = Vector2.zero;
            _scaleLabel = scaleBtn.GetComponentInChildren<Text>();

            RectTransform inputBg = UiFactory.Panel(card, "SearchBg", UiFactory.PaperDark);
            inputBg.anchorMin = new Vector2(0.04f, 0.70f);
            inputBg.anchorMax = new Vector2(0.96f, 0.77f);
            inputBg.offsetMin = Vector2.zero;
            inputBg.offsetMax = Vector2.zero;
            _search = inputBg.gameObject.AddComponent<InputField>();
            Text st = UiFactory.Label(inputBg, "Text", string.Empty, 20);
            UiFactory.Stretch(st.rectTransform, 12f, 4f);
            _search.textComponent = st;
            _search.onValueChanged.AddListener(RefreshList);

            _listBox = UiFactory.Panel(card, "CountryList", new Color(0f, 0f, 0f, 0.16f));
            _listBox.anchorMin = new Vector2(0.04f, 0.18f);
            _listBox.anchorMax = new Vector2(0.96f, 0.68f);
            _listBox.offsetMin = Vector2.zero;
            _listBox.offsetMax = Vector2.zero;
            var grid = _listBox.gameObject.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(240f, 54f);
            grid.spacing = new Vector2(10f, 10f);
            grid.padding = new RectOffset(10, 10, 10, 10);

            Button startBtn = UiFactory.ActionButton(
                card,
                "StartBtn",
                "Mulai Kampanye",
                () => Launch(false),
                UiFactory.AccentGold
            );
            RectTransform b1 = startBtn.GetComponent<RectTransform>();
            b1.anchorMin = new Vector2(0.04f, 0.04f);
            b1.anchorMax = new Vector2(0.56f, 0.14f);
            b1.offsetMin = Vector2.zero;
            b1.offsetMax = Vector2.zero;

            string savePath = Path.Combine(Application.persistentDataPath, "quicksave.json");
            Button contBtn = UiFactory.ActionButton(card, "ContinueBtn", "Lanjutkan Save", () => Launch(true));
            contBtn.interactable = File.Exists(savePath);
            RectTransform b2 = contBtn.GetComponent<RectTransform>();
            b2.anchorMin = new Vector2(0.59f, 0.04f);
            b2.anchorMax = new Vector2(0.96f, 0.14f);
            b2.offsetMin = Vector2.zero;
            b2.offsetMax = Vector2.zero;
        }

        private void CycleSeed()
        {
            _seedIdx = (_seedIdx + 1) % Seeds.Length;
            _seedLabel.text = "Seed: " + Seeds[_seedIdx];
        }

        private void ToggleScale()
        {
            _fullWorld = !_fullWorld;
            _scaleLabel.text = _fullWorld ? "192 Negara" : "16 Negara Cepat";
        }

        private void RefreshList(string query)
        {
            for (int i = _listBox.childCount - 1; i >= 0; i--)
            {
                Destroy(_listBox.GetChild(i).gameObject);
            }

            if (_table == null)
            {
                return;
            }

            string q = (query ?? string.Empty).Trim().ToUpperInvariant();
            if (q.Length == 0)
            {
                for (int i = 0; i < Presets.Length; i++)
                {
                    if (_table.TryById(Presets[i], out WorldCountryEntry entry))
                    {
                        AddCountryButton(entry);
                    }
                }

                return;
            }

            int shown = 0;
            for (int i = 0; i < _table.All.Count && shown < 15; i++)
            {
                WorldCountryEntry entry = _table.All[i];
                if (entry.name.ToUpperInvariant().Contains(q) || entry.id.ToUpperInvariant().Contains(q))
                {
                    AddCountryButton(entry);
                    shown++;
                }
            }
        }

        private void AddCountryButton(WorldCountryEntry entry)
        {
            WorldCountryEntry captured = entry;
            Color bg = captured.id == _selectedCountry ? UiFactory.AccentGold : UiFactory.ButtonBg;
            UiFactory.ActionButton(
                _listBox,
                "Pick_" + captured.id,
                $"{captured.name} ({captured.id.ToUpperInvariant()})",
                () =>
                {
                    _selectedCountry = captured.id;
                    _pickedLabel.text = $"Negara Terpilih: {captured.name} ({captured.id.ToUpperInvariant()})";
                    RefreshList(_search.text);
                },
                bg
            );
        }

        private void Launch(bool loadSave)
        {
            string scenario = _fullWorld ? "data_world2000" : "data_world2000_subset";
            Hide();
            _onStart?.Invoke(scenario, Seeds[_seedIdx], _selectedCountry, loadSave);
        }
    }
}
