namespace GS.Unity.UI
{
    internal static class ProvinceNames
    {
        private const string Mark = "_p";

        public static string Label(string provinceId)
        {
            int cut = provinceId.LastIndexOf(Mark, System.StringComparison.Ordinal);
            return cut < 0 ? ChartData.Name(provinceId) : "Provinsi " + provinceId.Substring(cut + Mark.Length);
        }
    }
}
