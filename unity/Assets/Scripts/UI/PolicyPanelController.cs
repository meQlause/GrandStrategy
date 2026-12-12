using System;
using System.Collections.Generic;
using GS.Core;
using GS.Sim;
using GS.Unity.Sim;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    public sealed class PolicyPanelController
    {
        private static readonly string[][] TabNamesByScreen =
        {
            new[] { "Ikhtisar", "Kesejahteraan", "Kebijakan" },
            new[] { "Anggaran & Pajak", "Cadangan", "Dagang & Tarif" },
            new[] { "Pasukan & Mutu", "Front & Stok" },
            new[] { "Riset & AI", "Status AI" },
            new[] { "Diplomasi", "Organisasi & Iklim" },
        };

        private static readonly string[][][] LeversByScreenTab =
        {
            new[]
            {
                Array.Empty<string>(),
                new[]
                {
                    "budget:kesehatan",
                    "budget:pendidikan",
                    "budget:kesejahteraan",
                    "social:ubi",
                    "migration:immigration",
                },
                new[] { "governance:civil_liberty", "governance:bureaucracy", "climate:carbon_tax" },
            },
            new[]
            {
                new[]
                {
                    "tax:income",
                    "tax:consumption",
                    "budget:infrastruktur",
                    "budget:investasi",
                    "economy:quality_standard",
                },
                new[]
                {
                    "reserve:pangan",
                    "reserve:energi",
                    "reserve:mineral",
                    "reserve:barang_industri",
                    "reserve:cip",
                },
                new[]
                {
                    "tariff:pangan",
                    "tariff:energi",
                    "tariff:mineral",
                    "tariff:barang_industri",
                    "tariff:cip",
                    "ban:mineral",
                    "ban:barang_industri",
                    "ban:cip",
                },
            },
            new[] { new[] { "budget:militer", "military:mobilization", "military:quality" }, Array.Empty<string>() },
            new[] { new[] { "research:budget", "ai:program" }, Array.Empty<string>() },
            new[] { Array.Empty<string>(), Array.Empty<string>() },
        };

        private static readonly Dictionary<string, string> LeverLabels = new Dictionary<string, string>
        {
            { "tax:income", "Pajak Penghasilan" },
            { "tax:consumption", "Pajak Konsumsi (PPN)" },
            { "budget:kesejahteraan", "Anggaran Kesejahteraan" },
            { "budget:kesehatan", "Anggaran Kesehatan" },
            { "budget:pendidikan", "Anggaran Pendidikan" },
            { "budget:infrastruktur", "Anggaran Infrastruktur" },
            { "budget:investasi", "Anggaran Investasi" },
            { "budget:militer", "Anggaran Militer" },
            { "research:budget", "Anggaran Riset" },
            { "military:mobilization", "Hukum Rekrutmen & Mobilisasi" },
            { "military:quality", "Kualitas Produksi Militer" },
            { "tariff:pangan", "Tarif Impor Pangan" },
            { "tariff:energi", "Tarif Impor Energi" },
            { "tariff:mineral", "Tarif Impor Mineral" },
            { "tariff:barang_industri", "Tarif Barang Industri" },
            { "tariff:cip", "Tarif Impor Cip" },
            { "reserve:pangan", "Target Cadangan Pangan" },
            { "reserve:energi", "Target Cadangan Energi" },
            { "reserve:mineral", "Target Cadangan Mineral" },
            { "reserve:barang_industri", "Target Cadangan Industri" },
            { "reserve:cip", "Target Cadangan Cip" },
            { "migration:immigration", "Kebijakan Imigrasi" },
            { "ban:mineral", "Larangan Ekspor Mineral" },
            { "ban:barang_industri", "Larangan Ekspor Industri" },
            { "ban:cip", "Larangan Ekspor Cip" },
            { "governance:bureaucracy", "Birokrasi & Aparatur" },
            { "climate:carbon_tax", "Pajak Karbon & Emisi" },
            { "ai:program", "Pendanaan Program AI" },
            { "social:ubi", "Jaminan Pendapatan (UBI)" },
            { "governance:civil_liberty", "Kebebasan Sipil" },
            { "economy:quality_standard", "Standar Mutu Nasional" },
        };

        private readonly GameSession _session;
        private readonly RectTransform _tabsBar;
        private readonly RectTransform _container;
        private readonly Text _previewLabel;
        private readonly Button _applyButton;
        private readonly Action _onApplied;
        private readonly Dictionary<string, int> _staged = new Dictionary<string, int>();
        private int _screenIndex = -1;
        private int _tabIndex;
        private string _warConfirmTarget = string.Empty;

        public PolicyPanelController(
            GameSession session,
            RectTransform tabsBar,
            RectTransform container,
            Text previewLabel,
            Button applyButton,
            Action onApplied
        )
        {
            _session = session;
            _tabsBar = tabsBar;
            _container = container;
            _previewLabel = previewLabel;
            _applyButton = applyButton;
            _onApplied = onApplied;
            _applyButton.onClick.AddListener(ApplyStaged);
        }

        public void ShowScreen(int screenIndex)
        {
            if (_screenIndex != screenIndex)
            {
                _staged.Clear();
                _screenIndex = screenIndex;
                _tabIndex = 0;
            }

            RebuildTabs();
            RebuildRows();
            UpdatePreview();
        }

        private void RebuildTabs()
        {
            ClearChildren(_tabsBar);
            if (_screenIndex < 0 || _screenIndex >= TabNamesByScreen.Length)
            {
                return;
            }

            string[] tabs = TabNamesByScreen[_screenIndex];
            for (int i = 0; i < tabs.Length; i++)
            {
                int idx = i;
                Button btn = UiFactory.ActionButton(
                    _tabsBar,
                    "Tab_" + i,
                    tabs[i],
                    () =>
                    {
                        _tabIndex = idx;
                        RebuildTabs();
                        RebuildRows();
                        UpdatePreview();
                    },
                    null,
                    null,
                    16
                );
                UiFactory.SetButtonActive(btn, i == _tabIndex);
            }
        }

        private void RebuildRows()
        {
            ClearChildren(_container);
            if (_screenIndex < 0 || _screenIndex >= LeversByScreenTab.Length || _session.Sim == null)
            {
                return;
            }

            CountrySnapshot snap = _session.ReadCountry(_session.SelectedCountryId);
            BuildSummaryCard(snap);

            if (_session.SelectedCountryId != _session.PlayerCountryId)
            {
                BuildForeignActions(_session.SelectedCountryId);
                return;
            }

            BuildIncomingOffers();

            IReadOnlyDictionary<string, LeverRange> ranges = _session.Sim.LeverRanges;
            string[][] screenTabs = LeversByScreenTab[_screenIndex];
            int safeTab = Mathf.Clamp(_tabIndex, 0, screenTabs.Length - 1);
            string[] levers = screenTabs[safeTab];
            for (int i = 0; i < levers.Length; i++)
            {
                string target = levers[i];
                if (ranges.TryGetValue(target, out LeverRange range) && range.Levels.Count > 0)
                {
                    BuildSegmentedLever(target, range);
                }
            }
        }

        private void BuildSummaryCard(CountrySnapshot snap)
        {
            RectTransform card = UiFactory.BorderedPanel(_container, "SummaryCard", UiFactory.PaperDark);
            var layout = card.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(10, 10, 8, 8);
            layout.spacing = 6f;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            if (snap != null && _screenIndex == 0 && _tabIndex == 0)
            {
                BuildStabilityMeter(card, snap);
            }
            else if (_screenIndex == 2)
            {
                BuildMilitaryIconsStrip(card);
            }

            string text = DeepSystemsFormatter.FormatScreen(_screenIndex, snap, _session);
            Text body = UiFactory.Label(card, "SummaryText", text, 17, TextAnchor.UpperLeft);
            body.verticalOverflow = VerticalWrapMode.Overflow;
            var bodyFitter = body.gameObject.AddComponent<ContentSizeFitter>();
            bodyFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        }

        private static void BuildMilitaryIconsStrip(RectTransform parent)
        {
            var rowGo = new GameObject("UnitIcons", typeof(RectTransform));
            rowGo.transform.SetParent(parent, false);
            rowGo.AddComponent<LayoutElement>().preferredHeight = 46f;
            var h = rowGo.AddComponent<HorizontalLayoutGroup>();
            h.spacing = 6f;
            h.childControlWidth = true;
            h.childControlHeight = true;
            h.childForceExpandWidth = true;
            h.childForceExpandHeight = true;
            string[] icons = { "infantry_128", "armour_128", "artillery_128", "air_128", "naval_128" };
            for (int i = 0; i < icons.Length; i++)
            {
                UiFactory.Icon(rowGo.transform, "U_" + i, icons[i]);
            }
        }

        private static void BuildStabilityMeter(RectTransform parent, CountrySnapshot snap)
        {
            RectTransform track = UiFactory.Panel(parent, "StabTrack", new Color(0.227f, 0.176f, 0.122f, 0.18f));
            track.gameObject.AddComponent<LayoutElement>().preferredHeight = 14f;
            float ratio = Mathf.Clamp01((float)snap.Society.Stability);
            Color barCol = ratio >= 0.55f ? UiFactory.AccentGood : UiFactory.AccentGold;
            RectTransform fill = UiFactory.Panel(track, "StabFill", barCol);
            fill.anchorMin = Vector2.zero;
            fill.anchorMax = new Vector2(ratio, 1f);
            fill.offsetMin = Vector2.zero;
            fill.offsetMax = Vector2.zero;
        }

        private void BuildForeignActions(string target)
        {
            Text hdr = UiFactory.Label(
                _container,
                "ForeignHdr",
                $"Aksi Diplomasi & Perang ({target.ToUpperInvariant()}):",
                18
            );
            hdr.gameObject.AddComponent<LayoutElement>().preferredHeight = 28f;

            string sanctionKey = "sanction:" + target;
            if (_session.Sim.LeverRanges.TryGetValue(sanctionKey, out LeverRange sanctionRange))
            {
                BuildSegmentedLever(sanctionKey, sanctionRange, $"Sanksi Ekonomi ({target.ToUpperInvariant()})");
            }

            AddForeignButton(
                "ProposeAlly",
                "Ajukan Aliansi",
                () =>
                {
                    bool ok = _session.Sim.ProposeDiplomacy(
                        _session.PlayerCountryId,
                        new DiplomacyMove(DiplomacyMoveKind.ProposeAlliance, target, null)
                    );
                    _previewLabel.text = ok ? "Tawaran aliansi dikirim." : "Belum memenuhi syarat aliansi.";
                }
            );

            AddForeignButton(
                "ProposeTrade",
                "Ajukan Pakta Dagang",
                () =>
                {
                    bool ok = _session.Sim.ProposeDiplomacy(
                        _session.PlayerCountryId,
                        new DiplomacyMove(DiplomacyMoveKind.ProposeTradePact, target, null)
                    );
                    _previewLabel.text = ok ? "Tawaran pakta dagang dikirim." : "Belum memenuhi syarat pakta dagang.";
                }
            );

            AddForeignButton(
                "Espionage",
                "Spionase: Curi Teknologi",
                () =>
                {
                    bool ok = _session.Sim.ProposeDiplomacy(
                        _session.PlayerCountryId,
                        new DiplomacyMove(DiplomacyMoveKind.RunEspionage, target, "curi_teknologi")
                    );
                    _previewLabel.text = ok ? "Operasi spionase diluncurkan." : "Spionase belum tersedia/dana kurang.";
                }
            );

            CountrySnapshot self = _session.ReadCountry(_session.PlayerCountryId);
            bool atWarWithTarget = self != null && self.War.AtWar && self.War.OpponentId == target;
            if (atWarWithTarget)
            {
                AddForeignButton(
                    "OfferPeace",
                    "Tawarkan Damai",
                    () =>
                    {
                        bool ok = _session.Sim.Player.OfferPeace(_session.PlayerCountryId, target);
                        _previewLabel.text = ok ? "Tawaran damai dikirim." : "Gagal mengirim tawaran damai.";
                    },
                    UiFactory.AccentGood
                );
            }
            else
            {
                bool armed = _warConfirmTarget == target;
                string caption = armed ? "KONFIRMASI NYATAKAN PERANG?" : "Nyatakan Perang";
                Color col = armed ? UiFactory.AccentGold : new Color(0.50f, 0.16f, 0.14f, 1f);
                AddForeignButton(
                    "DeclareWar",
                    caption,
                    () =>
                    {
                        if (_warConfirmTarget != target)
                        {
                            _warConfirmTarget = target;
                            _previewLabel.text = "Ketuk sekali lagi untuk mengonfirmasi deklarasi perang.";
                            RebuildRows();
                            return;
                        }

                        _warConfirmTarget = string.Empty;
                        bool ok = _session.Sim.Player.DeclareWar(_session.PlayerCountryId, target);
                        _previewLabel.text = ok ? "Perang dinyatakan!" : "Tidak bisa menyatakan perang saat ini.";
                        RebuildRows();
                    },
                    col
                );
            }
        }

        private void AddForeignButton(string name, string caption, Action onClick, Color? bg = null)
        {
            Button btn = UiFactory.ActionButton(_container, name, caption, onClick, bg, null, 17);
            btn.gameObject.AddComponent<LayoutElement>().preferredHeight = 46f;
        }

        private void BuildIncomingOffers()
        {
            IReadOnlyList<PactOffer> offers = _session.Sim.PendingDiplomacyOffers(_session.PlayerCountryId);
            if (offers == null || offers.Count == 0)
            {
                return;
            }

            PactOffer first = offers[0];
            RectTransform row = UiFactory.BorderedPanel(_container, "OfferRow", UiFactory.PaperDark);
            row.gameObject.AddComponent<LayoutElement>().preferredHeight = 52f;
            var h = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            h.padding = new RectOffset(8, 8, 4, 4);
            h.spacing = 6f;
            h.childControlWidth = true;
            h.childControlHeight = true;
            h.childForceExpandHeight = true;
            h.childForceExpandWidth = false;

            Text lbl = UiFactory.Label(
                row,
                "OfferText",
                $"Tawaran {first.Kind} dari {first.ProposerId.ToUpperInvariant()}",
                16
            );
            lbl.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            Button yes = UiFactory.ActionButton(
                row,
                "AcceptOffer",
                "Terima",
                () =>
                {
                    _session.Sim.RespondDiplomacyOffer(first.OfferId, true);
                    RebuildRows();
                },
                UiFactory.AccentGood,
                null,
                16
            );
            yes.gameObject.AddComponent<LayoutElement>().preferredWidth = 88f;

            Button no = UiFactory.ActionButton(
                row,
                "RejectOffer",
                "Tolak",
                () =>
                {
                    _session.Sim.RespondDiplomacyOffer(first.OfferId, false);
                    RebuildRows();
                },
                UiFactory.AccentGold,
                null,
                16
            );
            no.gameObject.AddComponent<LayoutElement>().preferredWidth = 76f;
        }

        private void BuildSegmentedLever(string target, LeverRange range, string overrideLabel = null)
        {
            RectTransform card = UiFactory.BorderedPanel(_container, "Lever_" + target, UiFactory.PaperPanel);
            var v = card.gameObject.AddComponent<VerticalLayoutGroup>();
            v.padding = new RectOffset(8, 8, 6, 6);
            v.spacing = 5f;
            v.childControlWidth = true;
            v.childControlHeight = true;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = false;

            int cur = CurrentStep(target, range);
            int val = _staged.TryGetValue(target, out int stagedVal) ? stagedVal : cur;
            string currentName = LevelLabel(range, val);
            string marker = _staged.ContainsKey(target) ? " *" : string.Empty;
            string title = overrideLabel ?? DisplayLabel(target);

            Text header = UiFactory.Label(card, "Hdr", $"{title}: {currentName}{marker}", 16);
            header.gameObject.AddComponent<LayoutElement>().preferredHeight = 24f;

            var optsGo = new GameObject("Opts", typeof(RectTransform));
            optsGo.transform.SetParent(card, false);
            optsGo.AddComponent<LayoutElement>().preferredHeight = 40f;
            var h = optsGo.AddComponent<HorizontalLayoutGroup>();
            h.spacing = 4f;
            h.childControlWidth = true;
            h.childControlHeight = true;
            h.childForceExpandWidth = true;
            h.childForceExpandHeight = true;

            for (int i = 0; i < range.Levels.Count; i++)
            {
                int stepIdx = i;
                string shortCap = ShortLevelCaption(range, i);
                Button seg = UiFactory.ActionButton(
                    optsGo.transform,
                    "Opt_" + i,
                    shortCap,
                    () => SelectStep(target, cur, stepIdx),
                    null,
                    null,
                    14
                );
                UiFactory.SetButtonActive(seg, i == val);
            }
        }

        private int CurrentStep(string target, LeverRange range)
        {
            CountrySnapshot snap = _session.ReadCountry(_session.PlayerCountryId);
            if (snap != null && snap.Actors.Levers.TryGetValue(target, out double val))
            {
                for (int i = 0; i < range.Levels.Count; i++)
                {
                    if (Mathf.Abs((float)(range.Levels[i] - val)) < 0.0001f)
                    {
                        return i;
                    }
                }
            }

            return 0;
        }

        private void SelectStep(string target, int cur, int next)
        {
            if (next == cur)
            {
                _staged.Remove(target);
            }
            else
            {
                _staged[target] = next;
            }

            RebuildRows();
            UpdatePreview();
        }

        private void UpdatePreview()
        {
            if (_session.Sim == null || _staged.Count == 0)
            {
                _previewLabel.text = "Pilih tingkat kebijakan di atas lalu tekan Terapkan.";
                _applyButton.interactable = false;
                return;
            }

            PolicyPreview preview = _session.Sim.Player.PreviewPolicy(_session.PlayerCountryId, _staged);
            string ok = preview.CanAfford ? "Siap" : "Modal politik kurang";
            _previewLabel.text =
                $"{preview.ChangedCount} ubahan | Biaya {preview.TotalCost:F2} MP\nJeda {preview.MaxDelayMonths} bln ({ok})";
            _applyButton.interactable = preview.CanAfford && preview.ChangedCount > 0;
        }

        private void ApplyStaged()
        {
            if (_session.Sim == null || _staged.Count == 0)
            {
                return;
            }

            if (_session.Sim.Player.ApplyPolicy(_session.PlayerCountryId, _staged))
            {
                _staged.Clear();
                _onApplied?.Invoke();
                RebuildRows();
                UpdatePreview();
            }
        }

        private static string DisplayLabel(string target)
        {
            if (LeverLabels.TryGetValue(target, out string label))
            {
                return label;
            }

            int idx = target.IndexOf(':');
            return idx >= 0 && idx + 1 < target.Length ? target.Substring(idx + 1).Replace('_', ' ') : target;
        }

        private static string LevelLabel(LeverRange range, int index) =>
            index >= 0 && index < range.Names.Count ? range.Names[index].Replace('_', ' ') : index.ToString();

        private static string ShortLevelCaption(LeverRange range, int index)
        {
            string raw = LevelLabel(range, index);
            if (raw.Equals("sangat rendah", StringComparison.OrdinalIgnoreCase))
            {
                return "S.Rendah";
            }

            if (raw.Equals("sangat tinggi", StringComparison.OrdinalIgnoreCase))
            {
                return "S.Tinggi";
            }

            return raw.Length > 0 ? char.ToUpperInvariant(raw[0]) + raw.Substring(1) : raw;
        }

        private static void ClearChildren(RectTransform parent)
        {
            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                UnityEngine.Object.Destroy(parent.GetChild(i).gameObject);
            }
        }
    }
}
