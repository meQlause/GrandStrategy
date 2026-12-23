using GS.Sim;
using GS.Unity.Sim;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class HudAdvisorCard
    {
        private Text _line;

        public void Build(Transform root, System.Action onTap)
        {
            RectTransform card = UiFactory.Panel(root, "AdvisorCard", Color.white);
            UiSkin.Sliced(card.GetComponent<Image>(), "kartu_kabar_penting");
            HudUi.Anchor(card, 0.01f, 0.125f, 0.26f, 0.235f);
            card.gameObject.AddComponent<Button>().onClick.AddListener(() => onTap());
            _line = UiFactory.Label(
                card,
                "AdvLine",
                "Penasihat siap menganalisis kondisi negara.",
                17,
                TextAnchor.UpperLeft
            );
            UiFactory.Stretch(_line.rectTransform, 12f, 8f);
        }

        public void Show(CountrySnapshot player)
        {
            if (player.War.AtWar)
            {
                _line.text = $"Perang aktif melawan {player.War.OpponentId.ToUpperInvariant()}!";
            }
            else if (player.Finance.DebtToOutput > 0.85)
            {
                _line.text = "Utang tinggi! Pantau defisit & pajak.";
            }
            else if (player.Society.Stability < 0.45)
            {
                _line.text = "Stabilitas menurun; tinjau kesejahteraan.";
            }
            else
            {
                _line.text = $"Agenda: {player.Actors.AgendaId}";
            }
        }
    }
}
