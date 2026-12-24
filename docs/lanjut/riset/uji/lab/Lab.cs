using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using GS.Core;
using GS.Data;
using GS.Events;
using GS.Sim;

public static class Lab
{
    public static int Main(string[] args)
    {
        string dir = args[0]; long seed = long.Parse(args[1]); int years = int.Parse(args[2]); string outp = args[3];
        ContentSet content = ContentLoader.Load(dir);
        if (Environment.GetEnvironmentVariable("TREE") != null) { var tr = GS.Research.TechTreeBuilder.Build(content.Research.Tech, seed); Console.WriteLine(string.Join(" ", Enumerable.Range(0, 20).Select(k => tr.Nodes.Count(n => n.Year >= 2000 + k * 25 && n.Year < 2025 + k * 25))) + " | dekade tersepi " + Enumerable.Range(0, 40).Min(k => tr.Nodes.Count(n => n.Year >= 2100 + k * 10 && n.Year < 2110 + k * 10)) + " dekade kosong " + string.Join(",", Enumerable.Range(0, 40).Where(k => tr.Nodes.Count(n => n.Year >= 2100 + k * 10 && n.Year < 2110 + k * 10) == 0).Select(k => 2100 + k * 10)) + " | sejak 2450 per cabang " + string.Join("/", tr.Branches.Select((b, i) => tr.InBranch(i).Count(n => tr.Nodes[n].Year >= 2450))) + " | jarak terbesar " + string.Join("/", tr.Branches.Select((b, i) => { var y = tr.InBranch(i).Select(n => tr.Nodes[n].Year).Where(v => v > 2100).Append(2500).OrderBy(v => v).ToList(); return (int)Enumerable.Range(1, y.Count - 1).Max(k => y[k] - y[k - 1]); }))); return 0; }
        EventCatalog catalog = EventLoader.Load(dir, content);
        var sim = new Simulation(content, seed, null, catalog);
        using var csv = new StreamWriter(outp + ".csv");
        using var log = new StreamWriter(outp + ".log") { AutoFlush = true };
        using var tlog = new StreamWriter(outp + ".tech") { AutoFlush = true };
        using var flog = new StreamWriter(outp + ".eff") { AutoFlush = true };
        bool head = false;
        sim.YearCompleted += (s, snap) =>
        {
            foreach (var c in snap.Countries)
            {
                if (!head)
                {
                    head = true;
                    csv.WriteLine("year,id,pop,edu,gdp,uang,stab,war,rank,defisit,utang,komputasi,pasukan,cip," + string.Join(",", c.TechTiers.Keys));
                }
                csv.WriteLine(string.Join(",", snap.Year, c.CountryId, F(c.Stocks, "pekerja"), F(c.Stocks, "pendidikan"), sim.Dollars.IsActive ? sim.Dollars.Year(c, c.Finance.Output).ToString("G6") : c.Finance.Output.ToString("G6"), F(c.Stocks, "uang"), c.Society.Stability.ToString("G4"), c.War.AtWar ? 1 : 0, c.Ranking.Rank, c.Finance.Deficit.ToString("G5"), c.Finance.Debt.ToString("G5"), F(c.Stocks, "komputasi"), F(c.Stocks, "pasukan"), F(c.Stocks, "cip")) + "," + string.Join(",", c.TechTiers.Values));
            }
            csv.Flush();
            if (sim.Tech != null)
            {
                //KNOWN
                var tech = sim.Tech; var tree = tech.Tree;
                int world = 0; for (int i = 0; i < tree.Nodes.Count; i++) if (snap.Countries.Any(c => tech.State(c.CountryId).Knows(i))) world++;
                var counts = snap.Countries.Select(c => tech.State(c.CountryId).KnownCount).OrderBy(x => x).ToList();
                var focus = new int[tree.Branches.Count]; foreach (var c in snap.Countries) for (int b = 0; b < focus.Length; b++) if (tech.State(c.CountryId).FocusOf(b) == GS.Research.TechFocus.Main) focus[b]++;
                tlog.WriteLine($"{snap.Year},{tree.Nodes.Count},{world},{counts[0]},{counts[counts.Count/2]},{counts[^1]},{snap.Countries.Count},{string.Join("/", focus)},{K(tech,"usa")},{K(tech,"idn")},{K(tech,"chn")},{K(tech,"nga")},{K(tech,"bdi")},{snap.Countries.Sum(c=>c.Finance.Output):F0},{snap.Countries.Count(c=>c.War.AtWar)},{snap.Countries.Count(c=>c.Finance.IsInCrisis)},{snap.Countries.Sum(c=>c.Stocks["pekerja"]):F0},{snap.Countries.Max(c=>c.Stocks.TryGetValue("drone",out double d)?d:0):F1}");
                if (snap.Year % 50 == 0)
                {
                    var tops = new List<double>(); int lop = 0;
                    foreach (var n in tree.Nodes) { var g = snap.Countries.Select(c => tech.State(c.CountryId)).Where(st => st.Knows(n.Index)).GroupBy(st => st.DesignOf(n.Index)).Select(x => x.Count()).ToList(); int tot = g.Sum(); if (tot < 20 || n.Design.Directions.Count < 2) continue; double m = g.Max() / (double)tot; tops.Add(m); if (m > .9) lop++; }
                    flog.WriteLine($"{snap.Year} RANCANGAN n={tops.Count} rata={tops.DefaultIfEmpty(0).Average():F2} >90%={lop}");
                }
                if (snap.Year % 25 == 0) foreach (var id in new[]{"usa","idn","bdi"}) if (snap.Countries.Any(c=>c.CountryId==id)) Dump(tech, id, $"{outp}.board.{id}.{snap.Year}.json");
                if (snap.Year % 100 == 0 || snap.Year == 2050) foreach (var id in new[]{"usa","idn","chn","nga"}) if (snap.Countries.Any(c=>c.CountryId==id)) { var st = tech.State(id); flog.WriteLine($"{snap.Year} {id} speed={st.Speed:F2} total={st.Total:F0} " + string.Join(" ", tech.Channels.Select((c,i)=>$"{c.ChannelId}={tech.State(id).Points(i):F0}"))); }
            }
        };
        var watch = Stopwatch.StartNew();
        double worst = 0;
        for (int y = 0; y < years; y++)
        {
            double t0 = watch.Elapsed.TotalSeconds; double max = 0;
            double last = 0;
            for (int w = 0; w < 52; w++)
            {
                double a = watch.Elapsed.TotalSeconds; sim.RunWeeks(1); last = watch.Elapsed.TotalSeconds - a;
                if (w < 51) max = Math.Max(max, last);
            }
            worst = Math.Max(worst, max);
            log.WriteLine($"{2001 + y} year={watch.Elapsed.TotalSeconds - t0:F2}s maxweek={max:F3} yearweek={last:F3} mem={GC.GetTotalMemory(false) / 1e6:F0}MB");
        }
        return 0;
    }
    static void Dump(TechBoard t, string id, string path)
    {
        var st = t.State(id); var tree = t.Tree;
        var nodes = tree.Nodes.Select(n => new { n.Index, id = n.TechId, n.Name, n.Branch, n.Lane, n.Year, dead = n.Definition.IsDeadEnd, status = t.Status(id, n.Index).ToString(), progress = t.Progress(id, n.Index), left = Math.Min(9999, t.YearsLeft(id, n.Index)), needs = n.Needs, design = st.DesignOf(n.Index),
            designs = n.Design.Directions.Select((d, i) => new { d.Name, d.Gain, d.Loss, gains = t.Gains(id, n.Index, i).Select(g => new { g.Name, g.Change, g.IsGood }) }) });
        var branches = tree.Branches.Select((b, i) => new { b.BranchId, b.Name, b.ShortName, b.OpensAt, lanes = b.Lanes.Select(l => l.Name), focus = (int)st.FocusOf(i), target = st.Target(i) });
        File.WriteAllText(path, System.Text.Json.JsonSerializer.Serialize(new { year = t.Year, nodes, branches }));
    }
    static int K(TechBoard t, string id) { try { return t.State(id).KnownCount; } catch { return -1; } }
    static string F(IReadOnlyDictionary<string, double> s, string k) => s.TryGetValue(k, out double v) ? v.ToString("G6") : "0";
}
