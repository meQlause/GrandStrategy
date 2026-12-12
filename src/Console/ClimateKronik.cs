using System.Collections.Generic;
using System.Globalization;
using GS.Core;
using GS.Sim;

namespace GS.Console
{
    internal sealed class ClimateKronik
    {
        private readonly ClimateMilestones _milestones;
        private readonly HashSet<double> _crossedTemps = new HashSet<double>();
        private readonly HashSet<double> _crossedSea = new HashSet<double>();

        public ClimateKronik(ClimateMilestones milestones)
        {
            _milestones = milestones ?? ClimateMilestones.None;
        }

        public IEnumerable<string> Notable(int year, ClimateReading climate)
        {
            string prefix = year.ToString(CultureInfo.InvariantCulture) + " iklim global: ";
            foreach (double threshold in _milestones.Temperatures)
            {
                if (climate.TemperatureDelta >= threshold && _crossedTemps.Add(threshold))
                {
                    yield return prefix
                        + "suhu mencapai +"
                        + threshold.ToString("F2", CultureInfo.InvariantCulture)
                        + " C (CO2 "
                        + climate.Co2.ToString("F1", CultureInfo.InvariantCulture)
                        + " ppm, muka laut +"
                        + climate.SeaLevelMeters.ToString("F2", CultureInfo.InvariantCulture)
                        + " m)";
                }
            }

            foreach (double threshold in _milestones.SeaLevels)
            {
                if (climate.SeaLevelMeters >= threshold && _crossedSea.Add(threshold))
                {
                    yield return prefix
                        + "muka laut mencapai +"
                        + threshold.ToString("F2", CultureInfo.InvariantCulture)
                        + " m (suhu +"
                        + climate.TemperatureDelta.ToString("F2", CultureInfo.InvariantCulture)
                        + " C)";
                }
            }
        }
    }
}
