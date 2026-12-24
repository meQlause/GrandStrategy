using System;
using System.Collections.Generic;

namespace GS.Land
{
    public sealed class LandOrder
    {
        private const int Steps = 64;

        private readonly double[][] _limits;
        private readonly int[] _open;
        private readonly double[] _built;

        public LandOrder(LandSurvey survey, SpreadField field, int provinceCount)
        {
            LandSurvey land = survey ?? throw new ArgumentNullException(nameof(survey));
            SpreadField spread = field ?? throw new ArgumentNullException(nameof(field));
            _limits = new double[provinceCount + 1][];
            _open = new int[provinceCount + 1];
            _built = new double[provinceCount + 1];
            List<double>[] costs = Collect(land, spread, provinceCount);
            for (int province = 0; province <= provinceCount; province++)
            {
                costs[province].Sort();
                _open[province] = costs[province].Count;
                _limits[province] = Sample(costs[province]);
            }
        }

        public int OpenCells(int province) => _open[province];

        public double BuiltCells(int province) => _built[province];

        public double LimitOf(int province, double share)
        {
            double[] limits = _limits[province];
            double place = Math.Clamp(share, 0.0, 1.0) * Steps;
            int low = Math.Min((int)place, Steps - 1);
            return limits[low] + ((limits[low + 1] - limits[low]) * (place - low));
        }

        private static double[] Sample(List<double> sorted)
        {
            var limits = new double[Steps + 1];
            for (int step = 1; step <= Steps && sorted.Count > 0; step++)
            {
                limits[step] = sorted[(int)Math.Round((sorted.Count - 1) * (step / (double)Steps))];
            }

            return limits;
        }

        private List<double>[] Collect(LandSurvey survey, SpreadField field, int provinceCount)
        {
            var costs = new List<double>[provinceCount + 1];
            for (int province = 0; province <= provinceCount; province++)
            {
                costs[province] = new List<double>();
            }

            for (int cell = 0; cell < survey.CellCount; cell++)
            {
                int province = survey.ProvinceAt(cell);
                if (province != 0 && field.IsReached(cell) && !field.IsProtected(cell))
                {
                    costs[province].Add(field.CostAt(cell));
                    _built[province] += survey.BuiltAt(cell) / 255.0;
                }
            }

            return costs;
        }
    }
}
