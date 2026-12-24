using System.Linq;
using GS.Sim;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal static class ProvinceBars
    {
        private const int Most = 3;

        public static void Add(RectTransform column, SectionContext context)
        {
            var weakest = context
                .Sim.ProvincesOf(context.Country)
                .Select(id => (Id: id, Series: ChartData.Series(context, ChartKeys.Province(id), id)))
                .Where(item => item.Series.Points.Count > 0)
                .OrderBy(item => item.Series.Last)
                .Take(Most)
                .ToList();
            if (weakest.Count == 0)
            {
                return;
            }

            SectionKit.Heading(column, "Provinsi paling goyah");
            foreach (var item in weakest)
            {
                var row = new BarValue(ProvinceNames.Label(item.Id), item.Series.Last, (float)item.Series.Last);
                row.Unit = ChartUnit.Percent;
                row.Change = item.Series.Change;
                BarRows.Share(column, row);
                string id = item.Id;
                var last = (RectTransform)column.GetChild(column.childCount - 1);
                Button hit = LeverArt.Hit(last, "Province_" + id, () => context.OpenProvince?.Invoke(id));
                UiFactory.Stretch(hit.GetComponent<RectTransform>());
            }
        }
    }
}
