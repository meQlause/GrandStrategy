using System;
using System.IO;
using GS.Data;
using GS.Events;
using GS.Sim;

namespace GS.Console
{
    public static class RunCommand
    {
        public static int Execute(string[] args, TextWriter output)
        {
            TextWriter writer = output ?? throw new ArgumentNullException(nameof(output));
            try
            {
                Run(RunOptions.Parse(args), writer);
                return 0;
            }
            catch (Exception error) when (error is ArgumentException or FormatException or InvalidDataException)
            {
                writer.WriteLine("error: " + error.Message);
                return 1;
            }
        }

        private static void Run(RunOptions options, TextWriter output)
        {
            string directory = options.DataDirectory ?? DataDirectory.Find();
            ContentSet content = ContentLoader.Load(directory);
            EventCatalog catalog = EventLoader.Load(directory, content);
            var simulation = new Simulation(content, options.Seed, null, catalog);
            var report = new CsvReport(simulation);
            var kronik = new KronikWriter(simulation);
            YearSnapshotEventArgs? finalSnapshot = null;
            simulation.YearCompleted += (sender, snapshot) =>
            {
                report.Add(snapshot);
                kronik.Add(snapshot);
                finalSnapshot = snapshot;
            };
            simulation.Run(options.Years);
            Directory.CreateDirectory(options.OutputDirectory);
            File.WriteAllLines(Path.Combine(options.OutputDirectory, "yearly.csv"), report.Lines);
            File.WriteAllLines(Path.Combine(options.OutputDirectory, "kronik.txt"), kronik.Lines);
            SummaryWriter.Write(simulation, options.Years, finalSnapshot!, output);
        }
    }
}
