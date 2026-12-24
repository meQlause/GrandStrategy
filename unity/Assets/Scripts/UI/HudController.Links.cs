using System.Linq;
using System.Text;
using GS.Sim;
using UnityEngine;

namespace GS.Unity.UI
{
    public sealed partial class HudController
    {
        private HudScreensSetup ScreensSetup() =>
            new HudScreensSetup
            {
                Session = _session,
                Map = _map,
                ShowWhy = id => ShowExplainTooltip(id, "stabilitas"),
                Applied = OnPolicyApplied,
                OpenProvince = id => _sheets.OpenProvince(id),
                OpenGrowth = () => OpenKenapa(Growth),
                OpenLegacy = () => _panels.Campaign.OpenLegacy(),
                OpenTech = OpenTech,
                Changed = active => _bottomBar.SetActive(active),
            };

        private static HudIndicatorDef Growth { get; } =
            new HudIndicatorDef
            {
                id = GrowthRow.Topic,
                label = "Pertumbuhan",
                topic = GrowthRow.Topic,
                format = "percent",
            };

        private HudTopBarEvents TopBarEvents() =>
            new HudTopBarEvents
            {
                Tapped = OpenKenapa,
                Held = def => _summary.Show(QuickText(def)),
                Emblem = () => _drawer.Toggle(),
            };

        private HudBottomBarEvents BottomBarEvents() =>
            new HudBottomBarEvents
            {
                Pick = ToggleScreen,
                Advance = Advance,
                Levers = OpenAllLevers,
                Compare = OpenCompare,
            };

        private HudChromeSetup ChromeSetup(Transform root) =>
            new HudChromeSetup
            {
                Context = new SectionContext(_session, _map, Refresh, true)
                {
                    OpenProvince = id => _sheets.OpenProvince(id),
                },
                Notices = NoticeEvents(),
                Watch = WatchEvents(),
                CreatePicker = () => new MapModePicker(_map, new MapModeColors(_session, _map.Modes), () => { }),
                IsBusy = () =>
                    !UiMetrics.IsWide && (_screens.IsOpen || _sheets.IsAnyOpen || _drawer.IsOpen || _panels.IsAnyOpen),
            };

        private HudNoticeEvents NoticeEvents() =>
            new HudNoticeEvents
            {
                Event = () => _sheets.OpenEvent(),
                Peace = () => OpenLevers(2, 3),
                Research = OpenTech,
                Offers = () => OpenLevers(4, 0),
                Debt = () => OpenLevers(1, 1),
                War = () => OpenLevers(2, 2),
                Advisor = ShowAdvisor,
                Chronicle = OpenChronicle,
            };

        private HudWatchEvents WatchEvents() =>
            new HudWatchEvents
            {
                Provinces = () => OpenLevers(0, 0),
                Army = () => OpenLevers(2, 0),
                Research = OpenTech,
                Treaties = () => OpenLevers(4, 0),
            };

        private string QuickText(HudIndicatorDef def)
        {
            string head = _topBar.SummaryOf(def);
            var lines = new StringBuilder(head);
            if (def.format == "dollar" && MoneyText.IsDollar)
            {
                lines.Append("\n").Append(MoneyText.Basis);
            }

            foreach (
                CauseRow row in _readings.Rows(def).OrderByDescending(item => System.Math.Abs(item.Impact)).Take(3)
            )
            {
                lines.Append("\n").Append(row.Label).Append("  ").Append(HudNumbers.Delta(def.format, row.Impact));
            }

            return lines.ToString();
        }

        private void OpenTech()
        {
            PrepareSheet();
            _sheets.OpenTech();
        }

        private void ShowAdvisor()
        {
            AdvisorSuggestion suggestion = _session.Sim?.Player.Advise(_session.PlayerCountryId);
            _drawer.Hide();
            _tooltip.ShowText(AdvisorText(suggestion));
        }

        private static string AdvisorText(AdvisorSuggestion suggestion) =>
            suggestion == null
                ? "PENASIHAT: Tidak ada tindakan mendesak saat ini."
                : $"PENASIHAT ({suggestion.Domain})\nSaran: {suggestion.ActionLabel}\n"
                    + $"Biaya Modal Politik: {suggestion.Cost:F2}\nPerkiraan Dampak: {suggestion.ScoreGain:+0.000;-0.000}\n"
                    + $"Horizon: {suggestion.HorizonYears} tahun";
    }
}
