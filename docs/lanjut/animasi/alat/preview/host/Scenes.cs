using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using GS.Sim;
using GS.Unity.Map;
using UnityEngine;
static class Fake
{
    public static CrisisStage Stage; static List<CrisisCase> _cases; static CrisisBook _book; static CrisisStageConfig _cfg;
    public static void Attach() { Stage = Host.Boot.AddComponent<CrisisStage>(); Stage.Initialize(Host.Map, Host.Rig, Host.S, Host.Living); _book = (CrisisBook)Host.Get(Stage, "_book"); _cases = (List<CrisisCase>)Host.Get(_book, "_cases"); _cfg = (CrisisStageConfig)Host.Get(Stage, "_config"); }
    public static void Clear() { _cases.Clear(); var d = Host.Get(Stage, "_director"); ((List<CrisisEntry>)Host.Get(d, "_entries")).Clear(); ((Dictionary<string, CrisisEntry>)Host.Get(d, "_byKey")).Clear(); ((List<CrisisScene>)Host.Get(d, "_live")).Clear(); ((FxPool)Host.Get(Stage, "_pool")).Clear(); Bump(); }
    static void Bump() => typeof(CrisisBook).GetProperty("Version").SetValue(_book, _book.Version + 1);
    public static CrisisCase Put(string scene, string label, string country, string province, float power, string choice = null, double left = 1, string other = "", float tilt = 0)
    {
        _cfg.TryScene(scene, label, out var cfg); var c = new CrisisCase(scene + label + country + province, cfg) { CountryId = country, ProvinceId = province, Severity = power, OtherId = other, Tilt = tilt };
        var ctor = typeof(TroubleReading).GetConstructors(BindingFlags.NonPublic | BindingFlags.Instance)[0]; var t = (TroubleReading)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(TroubleReading));
        void Set(string n, object v) => typeof(TroubleReading).GetField("<" + n + ">k__BackingField", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(t, v);
        Set("ChoiceId", choice ?? ""); long wk = Host.S.Week; Set("StartWeek", 0L);
        if (left < 1) { Set("SettledWeek", wk - 1000); Set("EndWeek", wk - 1000 + (long)(1000 / (1 - left))); } else { Set("SettledWeek", long.MaxValue); Set("EndWeek", long.MaxValue); }
        c.Trouble = t; _cases.Add(c); Bump(); return c;
    }
    public static string Province(string country, string city) { var war = (WarTools)typeof(WarStage).GetProperty("Tools", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(Host.War); var at = Host.City(city); int cell = war.Grid.CellAt(at); foreach (var c in Host.S.Sim.Countries) if (c.CountryId == country) foreach (var p in c.Provinces) if (Array.IndexOf(war.Layout.CellsOf(p.ProvinceId), cell) >= 0) return p.ProvinceId; return Host.S.Sim.Countries.First(c => c.CountryId == country).Provinces[0].ProvinceId; }
    public static Vector2 Spot(int i = 0) { var d = (CrisisDirector)Host.Get(Stage, "_director"); return d.Live[i].Spot; }
    public static void Report() { foreach (var x in ((WarDirector)Host.Get(Host.War, "_director")).Actors) Console.WriteLine($"  fronts {x.Scene.Track.Key} field {x.Scene.Track.Field != null} center {x.Scene.Center}"); var d = (CrisisDirector)Host.Get(Stage, "_director"); var p = (FxPool)Host.Get(Stage, "_pool"); var t = (CrisisTools)Host.Get(Stage, "_tools"); foreach (var s in d.Live) Console.WriteLine($"  live {s.Case.Key} spot {s.Spot} home {s.Home} sq {s.Square} pow {s.Power} prog {s.Progress} lines {s.Lines.Count} streets {s.HasStreets}"); var l = (CrisisLens)Host.Get(Stage, "_lens"); Console.WriteLine($"  lens dist {l.Distance} upp {l.UnitsPerPoint} head {l.Head} sqh {l.SquareHead}");
        var town = (CityMeshLayer)Host.Get(Host.Living, "_towns"); var plan = (CityChunkPlan)Host.Get(town, "_plan"); var works = (CityWorks)Host.Get(town, "_works"); if (plan != null) foreach (var c in plan.Shown) if (c.Metro != null && c.Metro.Bounds.Contains(d.Live[0].Home) && works.TryLayout(c.Metro, out var lay)) { Console.WriteLine("  metro streets " + string.Join(",", lay.Streets.GroupBy(x => x.Kind).Select(g => g.Key + ":" + g.Count())) + " near " + lay.Streets.Where(x => x.Kind != StreetKind.Local).Min(x => x.Line.Min(q => Vector2.Distance(q, d.Live[0].Home))) + " shown " + town.IsShown); break; }
        Console.WriteLine($"  entries {d.Entries.Count} fx {p.Count} tris {t.Draw.Triangles}"); }
    public static void Ruin(string id, int months)
    {
        var sim = Host.S.Sim; var models = (ModelSet)Host.Get(sim, "_models"); var col = (CollapseStep)Host.Get(sim, "_collapse");
        for (int m = 0; m < months; m++) { var led = models.ById[id].Ledger; led.Remove("pasukan", led.Get("pasukan") * .3); models.Arrears.Set(id, 1.0); models.Society.ResetStability(id, 0.1); col.Month(2001); }
        var r = col.Read(id); Console.WriteLine($"  {id} stage {r.Stage} rebels {string.Join(",", r.Rebels)} cap {r.IsCapitalFight} tilt {r.CapitalTilt} hold {r.Hold} risk {r.AtRisk.Count}");
        _book.Read(); ((WarReplay)Host.Get(Host.War, "_replay")).Record(); ((WarReplay)Host.Get(Host.War, "_replay")).Commit();
    }
    public static void Run(float seconds, float dt = .05f) { for (float t = 0; t < seconds; t += dt) World.Frame(dt); }
}
