using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using GS.Core;
using GS.Data;
using GS.Events;
using GS.Sim;

// lab <data> <seed> <years> <out> [player] : events per week, event metrics and world state per year
public static class Lab
{
    const BindingFlags F0 = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
    static object Get(object o, string f) => o.GetType().GetField(f, F0).GetValue(o);
    public static int Main(string[] args)
    {
        string dir = args[0]; long seed = long.Parse(args[1]); int years = int.Parse(args[2]); string outp = args[3];
        ContentSet content = ContentLoader.Load(dir);
        EventCatalog catalog = EventLoader.Load(dir, content);
        var sim = new Simulation(content, seed, null, catalog);
        if (args.Length > 4) sim.SetPlayerCountry(args[4]);
        var desk = (EventDesk)Get(sim, "_events");
        var state = (EventState)Get(desk, "_state");
        string[] metrics = catalog.Definitions.SelectMany(d => d.Trigger.Conditions).Select(c => c.Metric).Distinct().Where(m => m != "pangsa_penduduk_provinsi").ToArray();
        using var csv = new StreamWriter(outp + ".csv");
        using var ev = new StreamWriter(outp + ".ev.csv");
        using var log = new StreamWriter(outp + ".log") { AutoFlush = true };
        using var hist = new StreamWriter(outp + ".hist.csv");
        ev.WriteLine("week,year,country,scope,event,label,choice");
        hist.WriteLine("year,kind,text");
        csv.WriteLine("year,id,pop,edu,output,usd,stab,war,crisis,debt,health," + string.Join(",", metrics));
        sim.YearCompleted += (s, snap) =>
        {
            foreach (var x in snap.SecessionEvents) hist.WriteLine($"{snap.Year},secession,\"{x}\"");
            foreach (var x in snap.WarEvents) hist.WriteLine($"{snap.Year},war,{x.Kind}");
            foreach (var c in snap.Countries)
                csv.WriteLine(string.Join(",", snap.Year, c.CountryId, F(c.Stocks, "pekerja"), F(c.Stocks, "pendidikan"), c.Finance.Output.ToString("G6"),
                    sim.Dollars.IsActive ? sim.Dollars.Year(c, c.Finance.Output).ToString("G6") : "0", c.Society.Stability.ToString("G4"), c.War.AtWar ? 1 : 0, c.Finance.IsInCrisis ? 1 : 0, c.Finance.DebtToOutput.ToString("G5"), F(c.Stocks, "kesehatan"))
                    + "," + string.Join(",", metrics.Select(m => state.Read(c.CountryId, m).ToString("G4"))));
            csv.Flush(); ev.Flush(); hist.Flush();
        };
        var watch = Stopwatch.StartNew();
        for (int y = 0; y < years; y++)
        {
            double t0 = watch.Elapsed.TotalSeconds; double max = 0, last = 0;
            for (int w = 0; w < 52; w++)
            {
                double a = watch.Elapsed.TotalSeconds;
                sim.YearCompleted += Keep;
                sim.RunWeeks(1);
                sim.YearCompleted -= Keep;
                last = watch.Elapsed.TotalSeconds - a;
                if (w < 51) max = Math.Max(max, last);
                foreach (var r in ((List<EventRecord>)Get(desk, "_records")).Concat(kept)) if (done.Add(r)) Write(ev, y * 52 + w, 2000 + y, r);
            }
            done.Clear(); kept = new();
            log.WriteLine($"{2001 + y} year={watch.Elapsed.TotalSeconds - t0:F2}s maxweek={max:F3} yearweek={last:F3} mem={GC.GetTotalMemory(false) / 1e6:F0}MB");
        }
        return 0;
    }
    static HashSet<EventRecord> done = new();
    static List<EventRecord> kept = new();
    static void Keep(object s, YearSnapshotEventArgs a) { kept = a.Countries.SelectMany(c => c.GameEvents).ToList(); }
    static void Write(StreamWriter ev, int week, int year, EventRecord r) => ev.WriteLine($"{week},{year},{r.CountryId},{r.ScopeId},{r.EventId},{r.Label},{r.ChoiceName}");
    static string F(IReadOnlyDictionary<string, double> s, string k) => s.TryGetValue(k, out double v) ? v.ToString("G6") : "0";
}
