using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using GS.Sim;
using GS.Unity.Map;
using GS.Unity.Sim;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace GS.Unity.UI
{
    public sealed class CampaignPanelsController
    {
        private static readonly (string file, string title, string keys)[] ClipCatalog =
        {
            ("nuklir_serangan.mp4", "Serangan Nuklir (Siang)", "nuklir,hulu ledak,atom"),
            ("nuklir_serangan_malam.mp4", "Serangan Nuklir (Malam)", "nuklir malam"),
            ("nuklir_antar_benua.mp4", "Rudal Nuklir Antarbenua", "antarbenua,icbm"),
            ("nuklir_antar_benua_malam.mp4", "Nuklir Antarbenua (Malam)", "icbm malam"),
            ("musim_dingin_nuklir.mp4", "Musim Dingin Nuklir", "musim dingin,fallout"),
            ("perang_front.mp4", "Pertempuran Front", "perang,front,tempur"),
            ("serangan_udara.mp4", "Serangan Udara", "udara,pesawat,bom"),
            ("serangan_udara_malam.mp4", "Serangan Udara (Malam)", "udara malam"),
            ("superioritas_udara.mp4", "Superioritas Udara", "superioritas"),
            ("rudal_konvensional.mp4", "Serangan Rudal Konvensional", "rudal,misil"),
            ("blokade_laut.mp4", "Blokade Laut", "blokade,armada,laut"),
            ("konvoi_blokade.mp4", "Konvoi Diblokade", "konvoi"),
            ("invasi_amfibi.mp4", "Invasi Amfibi", "amfibi,pendaratan"),
            ("pengepungan.mp4", "Pengepungan Kota", "pengepungan,kepung"),
            ("kota_hancur_perang.mp4", "Kota Hancur Perang", "hancur,puing,kerusakan"),
            ("kota_hancur_perang_malam.mp4", "Kota Hancur (Malam)", "hancur malam"),
            ("kota_hangus_pulih.mp4", "Rekonstruksi Kota", "pulih,rekonstruksi"),
            ("perang_saudara.mp4", "Perang Saudara", "saudara,faksi"),
            ("pemberontakan_pendudukan.mp4", "Pemberontakan Pendudukan", "pemberontakan,pendudukan"),
            ("separatisme_negara_baru.mp4", "Separatisme & Negara Baru", "separatisme,merdeka,pisah"),
            ("negara_runtuh.mp4", "Keruntuhan Negara", "runtuh,kolaps,game over"),
            ("pengungsi.mp4", "Arus Pengungsi", "pengungsi,migran"),
            ("asteroid.mp4", "Tumbukan Asteroid", "asteroid,meteor"),
            ("supervolcano.mp4", "Letusan Supervolcano", "supervolcano"),
            ("letusan_merapi.mp4", "Letusan Gunung Berapi", "merapi,gunung,vulkanik"),
            ("gempa_tsunami.mp4", "Gempa & Tsunami", "gempa,tsunami"),
            ("badai_topan.mp4", "Badai Topan Besar", "topan,badai,siklon"),
            ("badai_matahari.mp4", "Badai Matahari", "matahari,geomagnet"),
            ("banjir_naik_muka_laut.mp4", "Banjir & Muka Laut Naik", "banjir,muka laut,pesisir"),
            ("kebakaran_hutan.mp4", "Kebakaran Hutan Luas", "kebakaran,hutan"),
            ("kekeringan_gagal_panen.mp4", "Kekeringan & Gagal Panen", "kekeringan,panen,gelombang panas"),
            ("runtuh_lapisan_es.mp4", "Runtuhnya Lapisan Es", "lapisan es,glasier"),
            ("kelaparan.mp4", "Krisis Kelaparan", "kelaparan,pangan"),
            ("pandemi.mp4", "Pandemi Global", "pandemi,wabah,penyakit"),
            ("kecelakaan_reaktor.mp4", "Kecelakaan Reaktor", "reaktor,radiasi"),
            ("krisis_keuangan.mp4", "Krisis Keuangan & Utang", "krisis,utang,inflasi,gagal bayar"),
            ("guncangan_minyak.mp4", "Guncangan Harga Minyak", "minyak,energi"),
            ("insiden_ai.mp4", "Insiden & Disrupsi AI", "ai,agi,otomasi,superintelijen"),
            ("terobosan_teknologi.mp4", "Terobosan Teknologi", "terobosan,riset,teknologi"),
            ("kota_tumbuh_megapolitan.mp4", "Kota Tumbuh Megapolitan", "megapolitan,urban"),
            ("megaproyek_selesai.mp4", "Megaproyek Selesai", "megaproyek,infrastruktur"),
            ("peluncuran_roket.mp4", "Peluncuran Roket Antariksa", "roket,antariksa,koloni"),
            ("siang_ke_malam.mp4", "Transisi Siang ke Malam", "siang,malam"),
        };

        private readonly GameSession _session;
        private readonly WorldMap25D _map;
        private readonly EraThemeAndAudio _theme;
        private readonly LiveMapMarkers _markers;
        private readonly LivingWorld3D _livingWorld;
        private readonly Action _onReturnToMenu;
        private GameObject _statsPanel;
        private Text _statsBody;
        private GameObject _pausePanel;
        private Text _soundBtnText;
        private Text _gfxBtnText;
        private GameObject _galleryPanel;
        private GameObject _modalPanel;
        private Text _modalTitle;
        private Text _modalBody;
        private RawImage _modalVideoView;
        private VideoPlayer _videoPlayer;
        private int _lastCheckedYear = 2000;
        private bool _wasAtWar;
        private bool _end2500Shown;
        private bool _gameOverShown;

        public CampaignPanelsController(
            Transform canvasRoot,
            GameSession session,
            WorldMap25D map,
            EraThemeAndAudio theme,
            LiveMapMarkers markers,
            LivingWorld3D livingWorld,
            Action onReturnToMenu
        )
        {
            _session = session;
            _map = map;
            _theme = theme;
            _markers = markers;
            _livingWorld = livingWorld;
            _onReturnToMenu = onReturnToMenu;
            BuildStatsPanel(canvasRoot);
            BuildPausePanel(canvasRoot);
            BuildGalleryPanel(canvasRoot);
            BuildModalPanel(canvasRoot);
            _session.StateChanged += OnStateChanged;
        }

        public void OpenStats()
        {
            _pausePanel.SetActive(false);
            _galleryPanel.SetActive(false);
            _statsPanel.SetActive(true);
            RefreshStats();
        }

        public void OpenPauseMenu()
        {
            _session.IsPaused = true;
            _statsPanel.SetActive(false);
            _galleryPanel.SetActive(false);
            _pausePanel.SetActive(true);
        }

        public void OpenClipGallery()
        {
            _statsPanel.SetActive(false);
            _pausePanel.SetActive(false);
            _galleryPanel.SetActive(true);
        }

        private void BuildStatsPanel(Transform root)
        {
            RectTransform panel = UiFactory.BorderedPanel(root, "StatsPanel", UiFactory.PaperPanel);
            panel.anchorMin = new Vector2(0.14f, 0.13f);
            panel.anchorMax = new Vector2(0.96f, 0.89f);
            panel.offsetMin = Vector2.zero;
            panel.offsetMax = Vector2.zero;

            Text title = UiFactory.Label(panel, "Title", "Statistik & Perbandingan Negara", 24);
            title.rectTransform.anchorMin = new Vector2(0.03f, 0.90f);
            title.rectTransform.anchorMax = new Vector2(0.80f, 0.98f);
            title.rectTransform.offsetMin = Vector2.zero;
            title.rectTransform.offsetMax = Vector2.zero;

            Button close = UiFactory.ActionButton(
                panel,
                "CloseStats",
                "Tutup",
                () => _statsPanel.SetActive(false),
                UiFactory.AccentGold
            );
            RectTransform crt = close.GetComponent<RectTransform>();
            crt.anchorMin = new Vector2(0.82f, 0.90f);
            crt.anchorMax = new Vector2(0.97f, 0.98f);
            crt.offsetMin = Vector2.zero;
            crt.offsetMax = Vector2.zero;

            _statsBody = UiFactory.Label(panel, "Body", string.Empty, 18, TextAnchor.UpperLeft);
            _statsBody.rectTransform.anchorMin = new Vector2(0.03f, 0.04f);
            _statsBody.rectTransform.anchorMax = new Vector2(0.97f, 0.88f);
            _statsBody.rectTransform.offsetMin = Vector2.zero;
            _statsBody.rectTransform.offsetMax = Vector2.zero;

            _statsPanel = panel.gameObject;
            _statsPanel.SetActive(false);
        }

        private void BuildPausePanel(Transform root)
        {
            RectTransform panel = UiFactory.BorderedPanel(root, "PauseMenu", UiFactory.PaperPanel);
            panel.anchorMin = new Vector2(0.34f, 0.22f);
            panel.anchorMax = new Vector2(0.66f, 0.80f);
            panel.offsetMin = Vector2.zero;
            panel.offsetMax = Vector2.zero;

            var v = panel.gameObject.AddComponent<VerticalLayoutGroup>();
            v.padding = new RectOffset(18, 18, 18, 18);
            v.spacing = 10f;
            v.childControlWidth = true;
            v.childControlHeight = true;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = true;

            UiFactory.Label(panel, "Title", "MENU JEDA & PENGATURAN", 24, TextAnchor.MiddleCenter);
            UiFactory.ActionButton(
                panel,
                "Resume",
                "Lanjutkan",
                () => _pausePanel.SetActive(false),
                UiFactory.AccentGold
            );
            Button snd = UiFactory.ActionButton(panel, "Sound", "Suara: ON", ToggleSound);
            _soundBtnText = snd.GetComponentInChildren<Text>();
            Button gfx = UiFactory.ActionButton(panel, "Gfx", "Grafis: Tinggi (3D+Malam)", ToggleGfx);
            _gfxBtnText = gfx.GetComponentInChildren<Text>();
            UiFactory.ActionButton(panel, "Save", "Simpan Cepat", () => _session.QuickSave());
            UiFactory.ActionButton(
                panel,
                "Load",
                "Muat Cepat",
                () =>
                {
                    _session.QuickLoad();
                    _pausePanel.SetActive(false);
                }
            );
            UiFactory.ActionButton(
                panel,
                "Menu",
                "Menu Utama",
                () =>
                {
                    _pausePanel.SetActive(false);
                    _onReturnToMenu?.Invoke();
                }
            );

            _pausePanel = panel.gameObject;
            _pausePanel.SetActive(false);
        }

        private void BuildGalleryPanel(Transform root)
        {
            RectTransform panel = UiFactory.BorderedPanel(root, "GalleryPanel", UiFactory.PaperPanel);
            panel.anchorMin = new Vector2(0.24f, 0.13f);
            panel.anchorMax = new Vector2(0.86f, 0.89f);
            panel.offsetMin = Vector2.zero;
            panel.offsetMax = Vector2.zero;

            Text title = UiFactory.Label(panel, "Title", "GALERI ANIMASI KEJADIAN HD (43 KLIP)", 22);
            title.rectTransform.anchorMin = new Vector2(0.03f, 0.90f);
            title.rectTransform.anchorMax = new Vector2(0.80f, 0.98f);
            title.rectTransform.offsetMin = Vector2.zero;
            title.rectTransform.offsetMax = Vector2.zero;

            Button close = UiFactory.ActionButton(
                panel,
                "CloseGallery",
                "Tutup",
                () => _galleryPanel.SetActive(false),
                UiFactory.AccentGold
            );
            RectTransform crt = close.GetComponent<RectTransform>();
            crt.anchorMin = new Vector2(0.82f, 0.90f);
            crt.anchorMax = new Vector2(0.97f, 0.98f);
            crt.offsetMin = Vector2.zero;
            crt.offsetMax = Vector2.zero;

            RectTransform content = UiFactory.ScrollBox(
                panel,
                "GalleryScroll",
                UiFactory.PaperDark,
                out ScrollRect scroll
            );
            RectTransform srt = scroll.GetComponent<RectTransform>();
            srt.anchorMin = new Vector2(0.03f, 0.03f);
            srt.anchorMax = new Vector2(0.97f, 0.88f);
            srt.offsetMin = Vector2.zero;
            srt.offsetMax = Vector2.zero;

            for (int i = 0; i < ClipCatalog.Length; i++)
            {
                string clipFile = ClipCatalog[i].file;
                string clipTitle = ClipCatalog[i].title;
                Button btn = UiFactory.ActionButton(
                    content,
                    "Clip_" + i,
                    $"{i + 1}. {clipTitle}",
                    () =>
                    {
                        _galleryPanel.SetActive(false);
                        ShowModalWithClip(
                            clipTitle.ToUpperInvariant(),
                            $"Pratinjau animasi peta HD ({clipFile}). Klip ini juga terputar otomatis saat kejadian terkait berlangsung.",
                            clipFile
                        );
                    },
                    null,
                    null,
                    17
                );
                btn.gameObject.AddComponent<LayoutElement>().preferredHeight = 46f;
            }

            _galleryPanel = panel.gameObject;
            _galleryPanel.SetActive(false);
        }

        private void BuildModalPanel(Transform root)
        {
            RectTransform panel = UiFactory.BorderedPanel(root, "EventModal", UiFactory.PaperPanel);
            panel.anchorMin = new Vector2(0.18f, 0.14f);
            panel.anchorMax = new Vector2(0.82f, 0.88f);
            panel.offsetMin = Vector2.zero;
            panel.offsetMax = Vector2.zero;

            _modalTitle = UiFactory.Label(panel, "Title", "KEJADIAN PENTING", 24, TextAnchor.MiddleCenter);
            _modalTitle.rectTransform.anchorMin = new Vector2(0.04f, 0.86f);
            _modalTitle.rectTransform.anchorMax = new Vector2(0.96f, 0.97f);
            _modalTitle.rectTransform.offsetMin = Vector2.zero;
            _modalTitle.rectTransform.offsetMax = Vector2.zero;

            var vidGo = new GameObject("EventVideo", typeof(RectTransform), typeof(RawImage), typeof(VideoPlayer));
            vidGo.transform.SetParent(panel, false);
            RectTransform vrt = vidGo.GetComponent<RectTransform>();
            vrt.anchorMin = new Vector2(0.06f, 0.36f);
            vrt.anchorMax = new Vector2(0.94f, 0.85f);
            vrt.offsetMin = Vector2.zero;
            vrt.offsetMax = Vector2.zero;
            _modalVideoView = vidGo.GetComponent<RawImage>();
            _videoPlayer = vidGo.GetComponent<VideoPlayer>();
            _videoPlayer.playOnAwake = false;
            _videoPlayer.isLooping = true;
            _videoPlayer.renderMode = VideoRenderMode.RenderTexture;
            var rt = new RenderTexture(960, 432, 0);
            _videoPlayer.targetTexture = rt;
            _modalVideoView.texture = rt;
            vidGo.SetActive(false);

            _modalBody = UiFactory.Label(panel, "Body", string.Empty, 18, TextAnchor.UpperLeft);
            _modalBody.rectTransform.anchorMin = new Vector2(0.05f, 0.16f);
            _modalBody.rectTransform.anchorMax = new Vector2(0.95f, 0.35f);
            _modalBody.rectTransform.offsetMin = Vector2.zero;
            _modalBody.rectTransform.offsetMax = Vector2.zero;

            Button ok = UiFactory.ActionButton(
                panel,
                "Ack",
                "Mengerti",
                () =>
                {
                    _videoPlayer.Stop();
                    _modalPanel.SetActive(false);
                },
                UiFactory.AccentGold
            );
            RectTransform ort = ok.GetComponent<RectTransform>();
            ort.anchorMin = new Vector2(0.10f, 0.04f);
            ort.anchorMax = new Vector2(0.48f, 0.14f);
            ort.offsetMin = Vector2.zero;
            ort.offsetMax = Vector2.zero;

            Button menu = UiFactory.ActionButton(
                panel,
                "ToMenu",
                "Menu Utama",
                () =>
                {
                    _videoPlayer.Stop();
                    _modalPanel.SetActive(false);
                    _onReturnToMenu?.Invoke();
                }
            );
            RectTransform mrt = menu.GetComponent<RectTransform>();
            mrt.anchorMin = new Vector2(0.52f, 0.04f);
            mrt.anchorMax = new Vector2(0.90f, 0.14f);
            mrt.offsetMin = Vector2.zero;
            mrt.offsetMax = Vector2.zero;

            _modalPanel = panel.gameObject;
            _modalPanel.SetActive(false);
        }

        private void OnStateChanged()
        {
            if (_statsPanel.activeSelf)
            {
                RefreshStats();
            }

            YearSnapshotEventArgs yr = _session.LatestYear;
            if (yr == null || yr.Year <= _lastCheckedYear)
            {
                return;
            }

            _lastCheckedYear = yr.Year;
            CountrySnapshot player = _session.ReadCountry(_session.PlayerCountryId);
            if (!_gameOverShown && (player == null || player.War.Held == 0))
            {
                _gameOverShown = true;
                ShowModalWithClip(
                    "GAME OVER — NEGARA RUNTUH",
                    $"Tahun {yr.Year}: {_session.PlayerCountryId.ToUpperInvariant()} kehilangan seluruh wilayahnya.",
                    "negara_runtuh.mp4"
                );
                return;
            }

            if (!_end2500Shown && yr.Year >= 2500 && player != null)
            {
                _end2500Shown = true;
                ShowModalWithClip(
                    "AKHIR KAMPANYE — TAHUN 2500",
                    $"Selamat! {_session.PlayerCountryId.ToUpperInvariant()} bertahan hingga 2500 (#{player.Ranking.Rank} {player.Ranking.Tier}).",
                    "peluncuran_roket.mp4"
                );
                return;
            }

            if (player != null && player.War.AtWar && !_wasAtWar)
            {
                _wasAtWar = true;
                ShowModalWithClip(
                    $"PERANG PECAH ({yr.Year})",
                    $"Konflik bersenjata melawan {player.War.OpponentId.ToUpperInvariant()} telah dimulai! Pantau front & suplai militer.",
                    "perang_front.mp4"
                );
                return;
            }

            if (player != null && !player.War.AtWar)
            {
                _wasAtWar = false;
            }

            if (player != null && player.GameEvents != null && player.GameEvents.Count > 0)
            {
                EventRecord ev = player.GameEvents[0];
                string choice = string.IsNullOrEmpty(ev.ChoiceName) ? "(otomatis)" : ev.ChoiceName;
                ShowModal(
                    $"EVENT TAHUN {yr.Year}",
                    $"Kejadian: {ev.Label}\nTindakan: {choice}\nSimulasi dijeda otomatis agar Anda dapat meninjau dampaknya."
                );
            }
        }

        private void ToggleSound()
        {
            if (_theme == null)
            {
                return;
            }

            _theme.SoundEnabled = !_theme.SoundEnabled;
            _soundBtnText.text = _theme.SoundEnabled ? "Suara: ON" : "Suara: OFF";
        }

        private void ToggleGfx()
        {
            if (_theme == null)
            {
                return;
            }

            _theme.LowGraphicsMode = !_theme.LowGraphicsMode;
            if (_markers != null)
            {
                _markers.LowGraphicsMode = _theme.LowGraphicsMode;
            }

            if (_livingWorld != null)
            {
                _livingWorld.LowGraphicsMode = _theme.LowGraphicsMode;
            }

            _gfxBtnText.text = _theme.LowGraphicsMode ? "Grafis: Rendah (Hemat)" : "Grafis: Tinggi (3D+Malam)";
        }

        private void ShowModal(string title, string body) =>
            ShowModalWithClip(title, body, MatchClipForText(title + " " + body));

        private void ShowModalWithClip(string title, string body, string clipFile)
        {
            _session.IsPaused = true;
            _theme?.PlaySeal();
            _modalTitle.text = title;
            _modalBody.text = body;
            PlayClip(clipFile);
            _modalPanel.SetActive(true);
        }

        private static string MatchClipForText(string text)
        {
            string lower = (text ?? string.Empty).ToLowerInvariant();
            for (int i = 0; i < ClipCatalog.Length; i++)
            {
                string[] parts = ClipCatalog[i].keys.Split(',');
                for (int k = 0; k < parts.Length; k++)
                {
                    if (lower.Contains(parts[k].Trim()))
                    {
                        return ClipCatalog[i].file;
                    }
                }
            }

            return "terobosan_teknologi.mp4";
        }

        private void PlayClip(string clipFile)
        {
            if (_videoPlayer == null || _modalVideoView == null || (_theme != null && _theme.LowGraphicsMode))
            {
                if (_modalVideoView != null)
                {
                    _modalVideoView.gameObject.SetActive(false);
                }

                return;
            }

            string url = Path.Combine(Application.streamingAssetsPath, "events", clipFile);
            if (!url.Contains("://") && !File.Exists(url))
            {
                _modalVideoView.gameObject.SetActive(false);
                return;
            }

            _modalVideoView.gameObject.SetActive(true);
            _videoPlayer.url = url;
            _videoPlayer.Play();
        }

        private void RefreshStats()
        {
            CountrySnapshot self = _session.ReadCountry(_session.PlayerCountryId);
            CountrySnapshot other = _session.ReadCountry(_session.SelectedCountryId);
            var sb = new StringBuilder();
            if (self != null)
            {
                sb.AppendLine(FormatLine("ANDA", self));
            }

            if (other != null && other.CountryId != _session.PlayerCountryId)
            {
                sb.AppendLine(FormatLine("TERPILIH", other));
            }

            sb.AppendLine();
            sb.AppendLine("=== 10 BESAR KEKUATAN DUNIA ===");
            if (_session.LatestYear != null)
            {
                var ranked = new List<CountrySnapshot>(_session.LatestYear.Countries);
                ranked.Sort((a, b) => b.Ranking.Score.CompareTo(a.Ranking.Score));
                int top = Math.Min(10, ranked.Count);
                for (int i = 0; i < top; i++)
                {
                    CountrySnapshot c = ranked[i];
                    string name =
                        _map.Table != null && _map.Table.TryById(c.CountryId, out WorldCountryEntry e)
                            ? e.name
                            : c.CountryId;
                    sb.AppendLine(
                        $"#{i + 1} {name} ({c.CountryId.ToUpperInvariant()}) — Skor {c.Ranking.Score:F3} ({c.Ranking.Tier}) | Output {c.Finance.Output:N0}"
                    );
                }
            }

            _statsBody.text = sb.ToString();
        }

        private static string FormatLine(string tag, CountrySnapshot c) =>
            $"{tag} [{c.CountryId.ToUpperInvariant()}]: Peringkat #{c.Ranking.Rank} ({c.Ranking.Tier}) | Output {c.Finance.Output:N0} | Stab {c.Society.Stability:P0} | Utang {c.Finance.Debt:N0} | Mutu {c.Finance.CivilQuality:P0} | Lansia {c.ElderlyShare:P0}";
    }
}
