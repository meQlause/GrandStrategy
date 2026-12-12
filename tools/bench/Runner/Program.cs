using System;
using System.Diagnostics;
using System.Globalization;
using GS.Data;
using GS.Sim;

namespace GS.ScaleBench
{
    internal static class Program
    {
        public static int Main(string[] args)
        {
            if (args.Length != 4)
            {
                Console.Error.WriteLine("usage: Runner <data-dir> <seed> <window-years> <windows>");
                return 2;
            }

            ContentSet content = ContentLoader.Load(args[0]);
            var simulation = new Simulation(content, long.Parse(args[1], CultureInfo.InvariantCulture));
            int windowWeeks = int.Parse(args[2], CultureInfo.InvariantCulture) * 52;
            int windows = int.Parse(args[3], CultureInfo.InvariantCulture);
            Console.Out.WriteLine("window,countries,weeks,elapsed_ms,ms_per_week");
            for (int window = 1; window <= windows; window++)
            {
                Console.Out.WriteLine(Measure(simulation, window, windowWeeks, content.Countries.Count));
            }

            return 0;
        }

        private static string Measure(Simulation simulation, int window, int weeks, int countries)
        {
            var timer = Stopwatch.StartNew();
            simulation.RunWeeks(weeks);
            double elapsed = timer.Elapsed.TotalMilliseconds;
            string total = elapsed.ToString("F3", CultureInfo.InvariantCulture);
            string perWeek = (elapsed / weeks).ToString("F6", CultureInfo.InvariantCulture);
            return string.Join(",", window, countries, weeks, total, perWeek);
        }
    }
}
