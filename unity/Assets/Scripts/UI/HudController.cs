using System.Text;
using GS.Sim;
using GS.Unity.Map;
using GS.Unity.Sim;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    public sealed class HudController : MonoBehaviour
    {
        private static readonly string[] ScreenNames = { "Negara", "Ekonomi", "Militer", "Riset", "Dunia" };
        private static readonly string[] ScreenIcons =
        {
            "negara_64",
            "ekonomi_64",
            "militer_64",
            "riset_64",
            "dunia_64",
        };
        private static readonly AdvisorDomain[] ScreenDomains =
        {
            AdvisorDomain.Economy,
            AdvisorDomain.Trade,
            AdvisorDomain.Military,
            AdvisorDomain.Research,
            AdvisorDomain.Diplomacy,
        };

        private GameSession _session;
        private WorldMap25D _map;
        private MapCamera25D _camera;
        private Text _nationNameText;
        private NationFlagSwatch _flag;
        private Text _nationSubText;
        private Text _dateText;
        private Text _stabValText;
        private Text _outValText;
        private Text _debtValText;
        private Text _mpValText;
        private Text _modeBtnText;
        private Button[] _navBtns;
        private Text _toastText;
        private GameObject _toastObj;
        private Text _advisorLineText;
        private GameObject _screenPanel;
        private Text _screenTitle;
        private Text _screenSub;
        private Text _autoBtnText;
        private GameObject _tooltipPanel;
        private Text _tooltipBody;
        private string _tooltipCountry = "idn";
        private GameObject _drawerPanel;
        private PolicyPanelController _policyPanel;
        private WorldPanelsController _worldPanels;
        private CampaignPanelsController _campaignPanels;
        private ChroniclePanelController _chroniclePanel;
        private EraThemeAndAudio _theme;
        private LiveMapMarkers _markers;
        private LivingWorld3D _livingWorld;
        private System.Action _onReturnToMenu;
        private int _activeScreen = -1;

        public void Initialize(
            GameSession session,
            WorldMap25D map,
            MapCamera25D camera,
            LiveMapMarkers markers,
            LivingWorld3D livingWorld,
            System.Action onReturnToMenu
        )
        {
            _session = session;
            _map = map;
            _camera = camera;
            _markers = markers;
            _livingWorld = livingWorld;
            _onReturnToMenu = onReturnToMenu;
            _theme = gameObject.AddComponent<EraThemeAndAudio>();
            _theme.Initialize();
            BuildCanvas();
            _theme.RegisterSurfaces(transform);
            _session.StateChanged += Refresh;
            Refresh();
        }

        public void ShowCountryCard(WorldCountryEntry entry)
        {
            _session.SelectedCountryId = entry.id;
            _map.SetSelected(entry.id);
            OpenScreen(_activeScreen < 0 ? 0 : _activeScreen);
        }

        public void ShowExplainTooltip(string countryId, string topic)
        {
            _tooltipCountry = countryId;
            CauseReport report = _session.Explain(countryId, topic);
            var sb = new StringBuilder();
            sb.AppendLine($"MENGAPA? ({countryId.ToUpperInvariant()} — {topic})");
            if (report == null)
            {
                sb.AppendLine("Data sebab tidak tersedia.");
            }
            else
            {
                sb.AppendLine($"Nilai: {report.Value:F3}");
                foreach (CauseFactor factor in report.Factors)
                {
                    sb.AppendLine($" • {factor.Label}: {factor.Impact:+0.000;-0.000;0.000}");
                }
            }

            _tooltipBody.text = sb.ToString();
            _drawerPanel.SetActive(false);
            _tooltipPanel.SetActive(true);
        }

        private void BuildCanvas()
        {
            var canvasGo = new GameObject("HudCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            BuildTopBar(canvasGo.transform);
            BuildChronicleToast(canvasGo.transform);
            BuildAdvisorCard(canvasGo.transform);
            BuildBottomBar(canvasGo.transform);
            BuildScreenCard(canvasGo.transform);
            BuildDrawer(canvasGo.transform);
            BuildTooltip(canvasGo.transform);
            _worldPanels = new WorldPanelsController(canvasGo.transform, _session, _map, _camera, ShowCountryCard);
            _campaignPanels = new CampaignPanelsController(
                canvasGo.transform,
                _session,
                _map,
                _theme,
                _markers,
                _livingWorld,
                _onReturnToMenu
            );
            _chroniclePanel = new ChroniclePanelController(canvasGo.transform, _session);
        }

        private void BuildTopBar(Transform root)
        {
            RectTransform bar = UiFactory.BorderedPanel(root, "TopBar", UiFactory.PaperPanel);
            bar.anchorMin = new Vector2(0.008f, 0.908f);
            bar.anchorMax = new Vector2(0.992f, 0.988f);
            bar.offsetMin = Vector2.zero;
            bar.offsetMax = Vector2.zero;

            var h = bar.gameObject.AddComponent<HorizontalLayoutGroup>();
            h.padding = new RectOffset(12, 12, 8, 8);
            h.spacing = 8f;
            h.childControlWidth = true;
            h.childControlHeight = true;
            h.childForceExpandHeight = true;
            h.childForceExpandWidth = false;

            RectTransform nat = UiFactory.Panel(bar, "NationBox", new Color(0f, 0f, 0f, 0f));
            nat.gameObject.AddComponent<LayoutElement>().preferredWidth = 220f;
            _flag = new NationFlagSwatch(nat);

            _nationNameText = UiFactory.Label(nat, "NationName", "Indonesia", 21, TextAnchor.MiddleLeft);
            _nationNameText.rectTransform.anchorMin = new Vector2(0.18f, 0.44f);
            _nationNameText.rectTransform.anchorMax = new Vector2(1f, 1f);
            _nationNameText.rectTransform.offsetMin = Vector2.zero;
            _nationNameText.rectTransform.offsetMax = Vector2.zero;

            _nationSubText = UiFactory.Label(
                nat,
                "NationSub",
                "Anda · Atlas",
                14,
                TextAnchor.MiddleLeft,
                UiFactory.TextMuted
            );
            _nationSubText.rectTransform.anchorMin = new Vector2(0.18f, 0f);
            _nationSubText.rectTransform.anchorMax = new Vector2(1f, 0.46f);
            _nationSubText.rectTransform.offsetMin = Vector2.zero;
            _nationSubText.rectTransform.offsetMax = Vector2.zero;

            _dateText = UiFactory.Label(bar, "Date", "2000 M1", 21, TextAnchor.MiddleCenter);
            _dateText.gameObject.AddComponent<LayoutElement>().preferredWidth = 135f;

            Button nextWeekBtn = UiFactory.ActionButton(
                bar,
                "NextWeek",
                "+1 Mgg",
                () => AdvanceTurn(1),
                UiFactory.AccentGold,
                UiFactory.TextOnDark,
                17
            );
            nextWeekBtn.gameObject.AddComponent<LayoutElement>().preferredWidth = 96f;

            Button nextMonthBtn = UiFactory.ActionButton(
                bar,
                "NextMonth",
                "+1 Bln",
                () => AdvanceTurn(4),
                null,
                null,
                17
            );
            nextMonthBtn.gameObject.AddComponent<LayoutElement>().preferredWidth = 92f;

            Button nextYearBtn = UiFactory.ActionButton(
                bar,
                "NextYear",
                "+1 Thn",
                () => AdvanceTurn(52),
                null,
                null,
                17
            );
            nextYearBtn.gameObject.AddComponent<LayoutElement>().preferredWidth = 92f;

            _stabValText = BuildIndicator(bar, "Stabilitas", "stabilitas", "stabilitas_64");
            _outValText = BuildIndicator(bar, "Output", "kualitas_sipil", "uang_64");
            _debtValText = BuildIndicator(bar, "Utang", "kepercayaan", "utang_64");
            _mpValText = BuildIndicator(bar, "Modal Pol", "defisit", "modal_64");

            Button modeBtn = UiFactory.ActionButton(bar, "MapMode", "Peta: Politik", CycleMapMode, null, null, 16);
            modeBtn.gameObject.AddComponent<LayoutElement>().preferredWidth = 175f;
            _modeBtnText = modeBtn.GetComponentInChildren<Text>();
        }

        private Text BuildIndicator(Transform parent, string title, string explainTopic, string iconName)
        {
            RectTransform box = UiFactory.Panel(parent, "Ind_" + title, UiFactory.PaperDark);
            var le = box.gameObject.AddComponent<LayoutElement>();
            le.flexibleWidth = 1f;
            le.minWidth = 128f;
            Button btn = box.gameObject.AddComponent<Button>();
            btn.onClick.AddListener(() => ShowExplainTooltip(_session.PlayerCountryId, explainTopic));

            Image ic = UiFactory.Icon(box, "Ic", iconName);
            ic.rectTransform.anchorMin = new Vector2(0.04f, 0.14f);
            ic.rectTransform.anchorMax = new Vector2(0.30f, 0.86f);
            ic.rectTransform.offsetMin = Vector2.zero;
            ic.rectTransform.offsetMax = Vector2.zero;

            Text lbl = UiFactory.Label(box, "Lbl", title, 13, TextAnchor.MiddleLeft, UiFactory.TextMuted);
            lbl.rectTransform.anchorMin = new Vector2(0.32f, 0.56f);
            lbl.rectTransform.anchorMax = new Vector2(0.98f, 0.98f);
            lbl.rectTransform.offsetMin = Vector2.zero;
            lbl.rectTransform.offsetMax = Vector2.zero;

            Text val = UiFactory.Label(box, "Val", "-", 18, TextAnchor.MiddleLeft);
            val.rectTransform.anchorMin = new Vector2(0.32f, 0.04f);
            val.rectTransform.anchorMax = new Vector2(0.98f, 0.60f);
            val.rectTransform.offsetMin = Vector2.zero;
            val.rectTransform.offsetMax = Vector2.zero;
            return val;
        }

        private void BuildChronicleToast(Transform root)
        {
            RectTransform toast = UiFactory.BorderedPanel(root, "ChronicleToast", UiFactory.PaperDark);
            toast.anchorMin = new Vector2(0.01f, 0.80f);
            toast.anchorMax = new Vector2(0.28f, 0.895f);
            toast.offsetMin = Vector2.zero;
            toast.offsetMax = Vector2.zero;
            Button btn = toast.gameObject.AddComponent<Button>();
            btn.onClick.AddListener(() =>
            {
                CloseOverlays();
                _chroniclePanel.Open();
            });

            Text hdr = UiFactory.Label(toast, "Hdr", "KRONIK", 12, TextAnchor.MiddleLeft, UiFactory.TextMuted);
            hdr.rectTransform.anchorMin = new Vector2(0.04f, 0.66f);
            hdr.rectTransform.anchorMax = new Vector2(0.96f, 0.96f);
            hdr.rectTransform.offsetMin = Vector2.zero;
            hdr.rectTransform.offsetMax = Vector2.zero;

            _toastText = UiFactory.Label(
                toast,
                "Txt",
                "Tahun 2000 — Era baru dunia dimulai.",
                16,
                TextAnchor.UpperLeft
            );
            _toastText.rectTransform.anchorMin = new Vector2(0.04f, 0.06f);
            _toastText.rectTransform.anchorMax = new Vector2(0.96f, 0.66f);
            _toastText.rectTransform.offsetMin = Vector2.zero;
            _toastText.rectTransform.offsetMax = Vector2.zero;
            _toastObj = toast.gameObject;
        }

        private void BuildAdvisorCard(Transform root)
        {
            RectTransform adv = UiFactory.BorderedPanel(root, "AdvisorCard", UiFactory.PaperPanel);
            adv.anchorMin = new Vector2(0.01f, 0.015f);
            adv.anchorMax = new Vector2(0.21f, 0.215f);
            adv.offsetMin = Vector2.zero;
            adv.offsetMax = Vector2.zero;

            Button tipBtn = adv.gameObject.AddComponent<Button>();
            tipBtn.onClick.AddListener(ShowAdvisor);

            _advisorLineText = UiFactory.Label(
                adv,
                "AdvLine",
                "Penasihat siap menganalisis kondisi negara.",
                15,
                TextAnchor.UpperLeft
            );
            _advisorLineText.rectTransform.anchorMin = new Vector2(0.06f, 0.44f);
            _advisorLineText.rectTransform.anchorMax = new Vector2(0.94f, 0.94f);
            _advisorLineText.rectTransform.offsetMin = Vector2.zero;
            _advisorLineText.rectTransform.offsetMax = Vector2.zero;

            Button moreBtn = UiFactory.ActionButton(
                adv,
                "MoreBtn",
                "Lainnya  >",
                () =>
                {
                    bool next = !_drawerPanel.activeSelf;
                    CloseOverlays();
                    _drawerPanel.SetActive(next);
                },
                null,
                null,
                17
            );
            RectTransform mrt = moreBtn.GetComponent<RectTransform>();
            mrt.anchorMin = new Vector2(0.06f, 0.06f);
            mrt.anchorMax = new Vector2(0.94f, 0.40f);
            mrt.offsetMin = Vector2.zero;
            mrt.offsetMax = Vector2.zero;
        }

        private void BuildBottomBar(Transform root)
        {
            var barGo = new GameObject("BottomBar", typeof(RectTransform));
            barGo.transform.SetParent(root, false);
            RectTransform bar = barGo.GetComponent<RectTransform>();
            bar.anchorMin = new Vector2(0.22f, 0.015f);
            bar.anchorMax = new Vector2(0.99f, 0.115f);
            bar.offsetMin = Vector2.zero;
            bar.offsetMax = Vector2.zero;

            var h = barGo.AddComponent<HorizontalLayoutGroup>();
            h.spacing = 12f;
            h.childControlWidth = true;
            h.childControlHeight = true;
            h.childForceExpandWidth = true;
            h.childForceExpandHeight = true;

            _navBtns = new Button[ScreenNames.Length];
            for (int i = 0; i < ScreenNames.Length; i++)
            {
                int idx = i;
                _navBtns[i] = UiFactory.ActionButton(
                    bar,
                    "Btn_" + ScreenNames[i],
                    ScreenNames[i],
                    () => ToggleScreen(idx),
                    UiFactory.PaperPanel,
                    UiFactory.TextLight,
                    19,
                    ScreenIcons[i]
                );
            }
        }

        private void BuildScreenCard(Transform root)
        {
            RectTransform panel = UiFactory.BorderedPanel(root, "ScreenCard", UiFactory.PaperPanel);
            panel.anchorMin = new Vector2(0.55f, 0.13f);
            panel.anchorMax = new Vector2(0.99f, 0.895f);
            panel.offsetMin = Vector2.zero;
            panel.offsetMax = Vector2.zero;
            _screenPanel = panel.gameObject;

            RectTransform header = UiFactory.Panel(panel, "Header", UiFactory.PaperDark);
            header.anchorMin = new Vector2(0f, 0.89f);
            header.anchorMax = new Vector2(1f, 1f);
            header.offsetMin = Vector2.zero;
            header.offsetMax = Vector2.zero;

            _screenTitle = UiFactory.Label(header, "Title", "Negara", 22, TextAnchor.MiddleLeft);
            _screenTitle.rectTransform.anchorMin = new Vector2(0.03f, 0.42f);
            _screenTitle.rectTransform.anchorMax = new Vector2(0.54f, 0.96f);
            _screenTitle.rectTransform.offsetMin = Vector2.zero;
            _screenTitle.rectTransform.offsetMax = Vector2.zero;

            _screenSub = UiFactory.Label(header, "Sub", string.Empty, 14, TextAnchor.MiddleLeft, UiFactory.TextMuted);
            _screenSub.rectTransform.anchorMin = new Vector2(0.03f, 0.04f);
            _screenSub.rectTransform.anchorMax = new Vector2(0.54f, 0.44f);
            _screenSub.rectTransform.offsetMin = Vector2.zero;
            _screenSub.rectTransform.offsetMax = Vector2.zero;

            Button autoBtn = UiFactory.ActionButton(header, "Auto", "Auto: OFF", ToggleAutomation, null, null, 15);
            RectTransform art = autoBtn.GetComponent<RectTransform>();
            art.anchorMin = new Vector2(0.55f, 0.16f);
            art.anchorMax = new Vector2(0.76f, 0.84f);
            art.offsetMin = Vector2.zero;
            art.offsetMax = Vector2.zero;
            _autoBtnText = autoBtn.GetComponentInChildren<Text>();

            Button whyBtn = UiFactory.ActionButton(
                header,
                "Why",
                "?",
                () => ShowExplainTooltip(_session.SelectedCountryId, "stabilitas"),
                null,
                null,
                18
            );
            RectTransform wrt = whyBtn.GetComponent<RectTransform>();
            wrt.anchorMin = new Vector2(0.775f, 0.16f);
            wrt.anchorMax = new Vector2(0.865f, 0.84f);
            wrt.offsetMin = Vector2.zero;
            wrt.offsetMax = Vector2.zero;

            Button closeBtn = UiFactory.ActionButton(
                header,
                "Close",
                "X",
                CloseScreen,
                UiFactory.AccentGold,
                UiFactory.TextOnDark,
                18
            );
            RectTransform crt = closeBtn.GetComponent<RectTransform>();
            crt.anchorMin = new Vector2(0.88f, 0.16f);
            crt.anchorMax = new Vector2(0.975f, 0.84f);
            crt.offsetMin = Vector2.zero;
            crt.offsetMax = Vector2.zero;

            RectTransform tabsBar = UiFactory.Panel(panel, "TabsBar", new Color(0f, 0f, 0f, 0.05f));
            tabsBar.anchorMin = new Vector2(0.02f, 0.805f);
            tabsBar.anchorMax = new Vector2(0.98f, 0.88f);
            tabsBar.offsetMin = Vector2.zero;
            tabsBar.offsetMax = Vector2.zero;
            var th = tabsBar.gameObject.AddComponent<HorizontalLayoutGroup>();
            th.spacing = 6f;
            th.padding = new RectOffset(2, 2, 2, 2);
            th.childControlWidth = true;
            th.childControlHeight = true;
            th.childForceExpandWidth = true;
            th.childForceExpandHeight = true;

            RectTransform scrollContent = UiFactory.ScrollBox(
                panel,
                "ScrollArea",
                new Color(0f, 0f, 0f, 0.03f),
                out ScrollRect scroll
            );
            RectTransform scrollRt = scroll.GetComponent<RectTransform>();
            scrollRt.anchorMin = new Vector2(0.02f, 0.145f);
            scrollRt.anchorMax = new Vector2(0.98f, 0.795f);
            scrollRt.offsetMin = Vector2.zero;
            scrollRt.offsetMax = Vector2.zero;

            RectTransform footer = UiFactory.Panel(panel, "Footer", UiFactory.PaperDark);
            footer.anchorMin = new Vector2(0f, 0f);
            footer.anchorMax = new Vector2(1f, 0.135f);
            footer.offsetMin = Vector2.zero;
            footer.offsetMax = Vector2.zero;

            Text preview = UiFactory.Label(footer, "Preview", string.Empty, 15, TextAnchor.MiddleLeft);
            preview.rectTransform.anchorMin = new Vector2(0.03f, 0.08f);
            preview.rectTransform.anchorMax = new Vector2(0.67f, 0.92f);
            preview.rectTransform.offsetMin = Vector2.zero;
            preview.rectTransform.offsetMax = Vector2.zero;

            Button applyBtn = UiFactory.ActionButton(
                footer,
                "Apply",
                "Terapkan",
                null,
                UiFactory.AccentGold,
                UiFactory.TextOnDark,
                20
            );
            RectTransform apRt = applyBtn.GetComponent<RectTransform>();
            apRt.anchorMin = new Vector2(0.69f, 0.10f);
            apRt.anchorMax = new Vector2(0.97f, 0.90f);
            apRt.offsetMin = Vector2.zero;
            apRt.offsetMax = Vector2.zero;

            _policyPanel = new PolicyPanelController(
                _session,
                tabsBar,
                scrollContent,
                preview,
                applyBtn,
                () =>
                {
                    _theme?.PlaySeal();
                    Refresh();
                }
            );
            _screenPanel.SetActive(false);
        }

        private void BuildDrawer(Transform root)
        {
            RectTransform drawer = UiFactory.BorderedPanel(root, "Drawer", UiFactory.PaperPanel);
            drawer.anchorMin = new Vector2(0.01f, 0.225f);
            drawer.anchorMax = new Vector2(0.24f, 0.79f);
            drawer.offsetMin = Vector2.zero;
            drawer.offsetMax = Vector2.zero;
            var v = drawer.gameObject.AddComponent<VerticalLayoutGroup>();
            v.padding = new RectOffset(12, 12, 12, 12);
            v.spacing = 8f;
            v.childControlWidth = true;
            v.childControlHeight = true;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = true;

            UiFactory.ActionButton(
                drawer,
                "Search",
                "Cari Negara (192)",
                () =>
                {
                    CloseOverlays();
                    _worldPanels.OpenSearch();
                }
            );
            UiFactory.ActionButton(
                drawer,
                "Log",
                "Log Kejadian",
                () =>
                {
                    CloseOverlays();
                    _worldPanels.OpenLog();
                }
            );
            UiFactory.ActionButton(
                drawer,
                "Chronicle",
                "Kronik Dunia",
                () =>
                {
                    CloseOverlays();
                    _chroniclePanel.Open();
                }
            );
            UiFactory.ActionButton(
                drawer,
                "Stats",
                "Statistik & Peringkat",
                () =>
                {
                    CloseOverlays();
                    _campaignPanels.OpenStats();
                }
            );
            UiFactory.ActionButton(
                drawer,
                "Gallery",
                "Animasi Kejadian (43)",
                () =>
                {
                    CloseOverlays();
                    _campaignPanels.OpenClipGallery();
                }
            );
            UiFactory.ActionButton(drawer, "Advisor", "Saran Penasihat", ShowAdvisor);
            UiFactory.ActionButton(
                drawer,
                "PauseMenu",
                "Menu Jeda & Setelan",
                () =>
                {
                    CloseOverlays();
                    _campaignPanels.OpenPauseMenu();
                }
            );
            UiFactory.ActionButton(drawer, "Save", "Simpan Cepat", () => _session.QuickSave());
            UiFactory.ActionButton(drawer, "Load", "Muat Cepat", () => _session.QuickLoad());
            UiFactory.ActionButton(
                drawer,
                "CloseDrawer",
                "Tutup",
                () => _drawerPanel.SetActive(false),
                UiFactory.AccentGold
            );
            _drawerPanel = drawer.gameObject;
            _drawerPanel.SetActive(false);
        }

        private void BuildTooltip(Transform root)
        {
            RectTransform tip = UiFactory.BorderedPanel(root, "Tooltip", UiFactory.PaperPanel);
            tip.anchorMin = new Vector2(0.04f, 0.24f);
            tip.anchorMax = new Vector2(0.53f, 0.86f);
            tip.offsetMin = Vector2.zero;
            tip.offsetMax = Vector2.zero;

            RectTransform tabs = UiFactory.Panel(tip, "TopicTabs", UiFactory.PaperDark);
            tabs.anchorMin = new Vector2(0.02f, 0.86f);
            tabs.anchorMax = new Vector2(0.98f, 0.98f);
            tabs.offsetMin = Vector2.zero;
            tabs.offsetMax = Vector2.zero;
            var th = tabs.gameObject.AddComponent<HorizontalLayoutGroup>();
            th.padding = new RectOffset(4, 4, 4, 4);
            th.spacing = 4f;
            th.childControlWidth = true;
            th.childControlHeight = true;
            th.childForceExpandWidth = true;
            th.childForceExpandHeight = true;
            string[] topics = { "stabilitas", "kepercayaan", "defisit", "kualitas_sipil", "cadangan", "iklim" };
            string[] labels = { "Stab", "Utang", "Defisit", "Mutu", "SDA", "Iklim" };
            for (int i = 0; i < topics.Length; i++)
            {
                string t = topics[i];
                UiFactory.ActionButton(
                    tabs,
                    "Top_" + t,
                    labels[i],
                    () => ShowExplainTooltip(_tooltipCountry, t),
                    null,
                    null,
                    15
                );
            }

            _tooltipBody = UiFactory.Label(tip, "Text", string.Empty, 18, TextAnchor.UpperLeft);
            _tooltipBody.rectTransform.anchorMin = new Vector2(0.03f, 0.16f);
            _tooltipBody.rectTransform.anchorMax = new Vector2(0.97f, 0.84f);
            _tooltipBody.rectTransform.offsetMin = Vector2.zero;
            _tooltipBody.rectTransform.offsetMax = Vector2.zero;

            Button ok = UiFactory.ActionButton(
                tip,
                "CloseTip",
                "Tutup",
                () => _tooltipPanel.SetActive(false),
                UiFactory.AccentGold
            );
            RectTransform okRt = ok.GetComponent<RectTransform>();
            okRt.anchorMin = new Vector2(0.32f, 0.03f);
            okRt.anchorMax = new Vector2(0.68f, 0.14f);
            okRt.offsetMin = Vector2.zero;
            okRt.offsetMax = Vector2.zero;

            _tooltipPanel = tip.gameObject;
            _tooltipPanel.SetActive(false);
        }

        private void CloseOverlays()
        {
            if (_drawerPanel != null)
            {
                _drawerPanel.SetActive(false);
            }

            if (_tooltipPanel != null)
            {
                _tooltipPanel.SetActive(false);
            }
        }

        private void CloseScreen()
        {
            _screenPanel.SetActive(false);
            _activeScreen = -1;
            UpdateNavHighlight();
        }

        private void AdvanceTurn(int weeks)
        {
            _theme?.PlayClick();
            _session.AdvanceWeeks(weeks);
        }

        private void UpdateNavHighlight()
        {
            for (int i = 0; i < _navBtns.Length; i++)
            {
                UiFactory.SetButtonActive(_navBtns[i], i == _activeScreen);
            }
        }

        private void CycleMapMode()
        {
            _theme?.PlayClick();
            int next = ((int)_map.Mode + 1) % 5;
            var mode = (MapOverlayMode)next;
            _modeBtnText.text = "Peta: " + mode;
            _map.UpdatePalette(mode, id => ColorFor(mode, id));
        }

        private Color ColorFor(MapOverlayMode mode, string id)
        {
            CountrySnapshot snap = _session.ReadCountry(id);
            if (snap == null)
            {
                return new Color(0.5f, 0.5f, 0.5f, 0.4f);
            }

            if (mode == MapOverlayMode.Stabilitas)
            {
                float s = Mathf.Clamp01((float)snap.Society.Stability);
                return Color.Lerp(new Color(0.85f, 0.18f, 0.15f, 0.85f), new Color(0.18f, 0.75f, 0.35f, 0.85f), s);
            }

            if (mode == MapOverlayMode.Perang)
            {
                return snap.War.AtWar ? new Color(0.95f, 0.15f, 0.12f, 0.9f) : new Color(0.25f, 0.45f, 0.35f, 0.35f);
            }

            if (mode == MapOverlayMode.Ekonomi)
            {
                float score = Mathf.Clamp01((float)snap.Ranking.Score);
                return Color.Lerp(new Color(0.45f, 0.35f, 0.25f, 0.5f), new Color(0.15f, 0.65f, 0.90f, 0.85f), score);
            }

            return new Color(0.35f, 0.65f, 0.55f, 0.55f);
        }

        private void ToggleScreen(int index)
        {
            _theme?.PlayClick();
            if (_screenPanel.activeSelf && _activeScreen == index)
            {
                CloseScreen();
                return;
            }

            OpenScreen(index);
        }

        private void OpenScreen(int index)
        {
            _activeScreen = index;
            _screenPanel.SetActive(true);
            UpdateNavHighlight();
            RefreshScreenBody();
        }

        private void ToggleAutomation()
        {
            if (_activeScreen < 0 || _session.Sim == null)
            {
                return;
            }

            AdvisorDomain domain = ScreenDomains[_activeScreen];
            string playerId = _session.PlayerCountryId;
            bool cur = _session.Sim.Player.IsAutomated(playerId, domain);
            _session.Sim.Player.SetAutomation(playerId, domain, !cur);
            RefreshScreenBody();
        }

        private void ShowAdvisor()
        {
            AdvisorSuggestion suggestion = _session.Sim?.Player.Advise(_session.PlayerCountryId);
            _tooltipBody.text =
                suggestion == null
                    ? "PENASIHAT: Tidak ada tindakan mendesak saat ini."
                    : $"PENASIHAT ({suggestion.Domain})\nSaran: {suggestion.ActionLabel}\nBiaya Modal Politik: {suggestion.Cost:F2}\nPerkiraan Dampak: {suggestion.ScoreGain:+0.000;-0.000}\nHorizon: {suggestion.HorizonYears} tahun";
            _drawerPanel.SetActive(false);
            _tooltipPanel.SetActive(true);
        }

        private void Refresh()
        {
            _dateText.text = _session.FormattedDate();
            CountrySnapshot player = _session.ReadCountry(_session.PlayerCountryId);
            string playerName =
                _map.Table != null && _map.Table.TryById(_session.PlayerCountryId, out WorldCountryEntry pe)
                    ? pe.name
                    : _session.PlayerCountryId.ToUpperInvariant();
            _nationNameText.text = playerName;
            _flag.Show(_map.Colors, _session.PlayerCountryId);

            if (player != null)
            {
                _theme?.ApplyEraForAiTier(player.AiState.AiLevel);
                string era = _theme != null ? _theme.EraName : "Atlas";
                _nationSubText.text = $"Anda · {era} · #{player.Ranking.Rank}";
                _stabValText.text = $"{player.Society.Stability:P0}";
                double outVal =
                    player.Finance.Output > 0.01
                        ? player.Finance.Output
                        : (player.Stocks.TryGetValue("uang", out double cash) ? cash : 0.0);
                _outValText.text = $"{outVal:N0}";
                _debtValText.text = $"{player.Finance.DebtToOutput:P0}";
                _mpValText.text = $"{player.Actors.Capital:F1}";

                if (player.War.AtWar)
                {
                    _advisorLineText.text = $"Perang aktif melawan {player.War.OpponentId.ToUpperInvariant()}!";
                }
                else if (player.Finance.DebtToOutput > 0.85)
                {
                    _advisorLineText.text = "Utang tinggi! Pantau defisit & pajak.";
                }
                else if (player.Society.Stability < 0.45)
                {
                    _advisorLineText.text = "Stabilitas menurun; tinjau kesejahteraan.";
                }
                else
                {
                    _advisorLineText.text = $"Agenda: {player.Actors.AgendaId}";
                }

                if (_session.LatestYear != null && _toastObj != null)
                {
                    string headline =
                        player.GameEvents != null && player.GameEvents.Count > 0
                            ? $"{_session.LatestYear.Year} — {player.GameEvents[0].Label}"
                            : $"{_session.LatestYear.Year} — Peringkat #{player.Ranking.Rank} ({player.Ranking.Tier})";
                    _toastText.text = headline;
                }
            }

            if (_screenPanel.activeSelf)
            {
                RefreshScreenBody();
            }

            if (_map.Mode != MapOverlayMode.Politik)
            {
                _map.UpdatePalette(_map.Mode, id => ColorFor(_map.Mode, id));
            }
        }

        private void RefreshScreenBody()
        {
            if (_activeScreen < 0)
            {
                return;
            }

            string id = _session.SelectedCountryId;
            string name = _map.Table != null && _map.Table.TryById(id, out WorldCountryEntry entry) ? entry.name : id;
            _screenTitle.text = $"{ScreenNames[_activeScreen]} — {name}";
            string tag = id == _session.PlayerCountryId ? "Negara Anda" : "Negara Asing";
            _screenSub.text = $"{id.ToUpperInvariant()} · {tag}";
            AdvisorDomain domain = ScreenDomains[_activeScreen];
            bool isAuto = _session.Sim != null && _session.Sim.Player.IsAutomated(_session.PlayerCountryId, domain);
            _autoBtnText.text = isAuto ? "Auto: ON" : "Auto: OFF";
            _policyPanel?.ShowScreen(_activeScreen);
        }
    }
}
