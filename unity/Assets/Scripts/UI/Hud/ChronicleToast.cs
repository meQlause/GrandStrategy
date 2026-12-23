using GS.Sim;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class ChronicleToast
    {
        private Text _text;

        public void Build(Transform root, System.Action onTap)
        {
            RectTransform toast = UiFactory.Panel(root, "ChronicleToast", Color.white);
            UiSkin.Sliced(toast.GetComponent<Image>(), "kartu_kabar");
            HudUi.Anchor(toast, 0.004f, 0.8f, 0.28f, 0.895f);
            toast.gameObject.AddComponent<Button>().onClick.AddListener(() => onTap());
            Text header = UiFactory.Label(toast, "Hdr", "KRONIK", 12, TextAnchor.MiddleLeft, UiPalette.Muted);
            HudUi.Anchor(header.rectTransform, 0.04f, 0.66f, 0.96f, 0.96f);
            _text = UiFactory.Label(toast, "Txt", "Tahun 2000 - Era baru dunia dimulai.", 16, TextAnchor.UpperLeft);
            HudUi.Anchor(_text.rectTransform, 0.04f, 0.06f, 0.96f, 0.66f);
        }

        public void Show(YearSnapshotEventArgs year, CountrySnapshot player)
        {
            if (year == null)
            {
                return;
            }

            _text.text =
                player.GameEvents != null && player.GameEvents.Count > 0
                    ? $"{year.Year} - {player.GameEvents[0].Label}"
                    : $"{year.Year} - Peringkat #{player.Ranking.Rank} ({player.Ranking.Tier})";
        }
    }
}
