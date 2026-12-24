using System.Collections.Generic;
using System.Linq;
using GS.Sim;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class ProvinceState
    {
        private const double Worn = 0.005;

        private readonly MeterRow _urban;
        private readonly MeterRow _youth;
        private readonly MeterRow _unity;
        private readonly MeterRow _unrest;
        private readonly MeterRow _harm;
        private readonly Text _harmLine;
        private readonly ShareGrid _output;

        public ProvinceState(RectTransform column)
        {
            SectionKit.Heading(column, "Warga dan keadaan");
            _urban = new MeterRow(column, "rumah", "Warga di kota");
            _youth = new MeterRow(column, "rekrutmen", "Usia muda");
            _unity = new MeterRow(column, "bendera", "Menyatu");
            _unrest = new MeterRow(column, "stabilitas", "Ingin merdeka");
            _harm = new MeterRow(column, "front", "Rusak perang");
            _harmLine = SectionKit.Note(column, string.Empty);
            SectionKit.Heading(column, "Bagian dari produksi negara");
            _output = new ShareGrid(column);
        }

        public void Show(ProvinceCard card)
        {
            ProvinceProfileReading profile = card.Profile;
            _urban.Show(profile.Urbanization, InsightRules.NameOf(profile.UrbanizationLevel));
            _youth.Show(profile.Youth, InsightRules.NameOf(profile.YouthLevel));
            _unity.Show(profile.Integration, InsightRules.NameOf(profile.IntegrationStage));
            Unrest(card);
            Harm(card.Damage);
            _output.Show(card.Production);
        }

        private void Unrest(ProvinceCard card)
        {
            bool isLoud = card.Separatism >= card.SeparatismAlarm;
            string value = ChartFormat.Value(ChartUnit.Percent, card.Separatism);
            _unrest.Show(card.Separatism, (value, isLoud ? "Rawan" : "Tenang"), Tone(isLoud));
            _unrest.Mark(card.SeparatismAlarm);
        }

        private void Harm(IReadOnlyDictionary<string, double> damage)
        {
            double worst = damage.Count > 0 ? damage.Values.Max() : 0.0;
            bool isHurt = worst >= Worn;
            string value = ChartFormat.Value(ChartUnit.Percent, worst);
            _harm.Show(worst, (value, isHurt ? "Terparah" : "Utuh"), Tone(isHurt));
            _harmLine.transform.parent.gameObject.SetActive(isHurt);
            var parts = damage.Where(item => item.Value >= Worn).OrderByDescending(item => item.Value);
            _harmLine.text = string.Join(" · ", parts.Select(Named));
        }

        private static string Named(KeyValuePair<string, double> item) =>
            InsightRules.NameOf(item.Key) + " " + ChartFormat.Value(ChartUnit.Percent, item.Value);

        private static Color Tone(bool isBad) => isBad ? UiPalette.Bad : ChartColors.Pick(0);
    }
}
