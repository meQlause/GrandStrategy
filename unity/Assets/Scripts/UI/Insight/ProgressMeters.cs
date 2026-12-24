using GS.Sim;
using UnityEngine;

namespace GS.Unity.UI
{
    internal sealed class ProgressMeters
    {
        private readonly MeterRow _wealth;
        private readonly MeterRow _school;
        private readonly MeterRow _health;

        public ProgressMeters(RectTransform column)
        {
            SectionKit.Heading(column, "Penyusun kemajuan");
            _wealth = new MeterRow(column, "pajak_perusahaan", "Pendapatan");
            _school = new MeterRow(column, "pendidikan", "Pendidikan");
            _health = new MeterRow(column, "kesehatan", "Kesehatan");
        }

        public void Show(ProvinceCard card)
        {
            ProvinceProfileReading profile = card.Profile;
            double wealth = ProgressScale.Wealth(card);
            _wealth.Show(wealth, InsightRules.WealthName(wealth));
            _school.Show(profile.Education, InsightRules.NameOf(profile.EducationLevel));
            _health.Show(profile.Health, InsightRules.NameOf(profile.HealthLevel));
        }
    }
}
