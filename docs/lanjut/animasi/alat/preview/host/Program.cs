using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using GS.Unity.Map;
using GS.Unity.Sim;
using UnityEngine;
static class Host
{
    public static GameSession S; public static WorldMap25D Map; public static MapCamera25D Rig; public static LivingWorld3D Living; public static WarStage War; public static GameObject Boot;
    public static void Start(int w, int h, string player, long seed = 1)
    {
        var A = "/home/user/grandstrategy/unity/Assets/"; Resources.Root = A + "Resources"; Resources.Models = "/root/work/preview/models"; Application.streamingAssetsPath = A + "StreamingAssets";
        Screen.width = w; Screen.height = h; Screen.dpi = h * 160f / 411f; new Gpu("/root/work/preview/shaders/out").Target(w, h);
        var cam = new GameObject("MainCamera", typeof(Camera)).GetComponent<Camera>(); cam.fieldOfView = 45; cam.nearClipPlane = .3f; cam.farClipPlane = 400; cam.backgroundColor = new Color(.11f, .16f, .21f);
        Boot = new GameObject("Boot"); var mg = new GameObject("Map"); Map = mg.AddComponent<WorldMap25D>(); Map.Initialize(); mg.AddComponent<HdTerrain>().Initialize(Map, cam);
        Rig = Boot.AddComponent<MapCamera25D>(); Rig.Initialize(Map, cam); S = new GameSession(); S.StartFromDirectory("/home/user/grandstrategy/data/world2000", seed, player);
        Living = Boot.AddComponent<LivingWorld3D>(); Living.Initialize(Map, Rig, S);
        War = Boot.AddComponent<WarStage>(); War.Initialize(Map, Rig, S, Living);
    }
    public static void Look(Vector2 at, float zoom) => Rig.FocusOn(at.x / 200 + .5f, at.y / 100 + .5f, zoom);
    public static void Settle(int max = 1500, float dt = .05f) { for (int i = 0; i < max; i++) { World.Frame(dt); if (i > 90 && i % 10 == 0 && Quiet()) break; System.Threading.Thread.Sleep(5); } }
    public static object Get(object o, string f) => o.GetType().GetField(f, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(o);
    static int _last = -1, _same; static bool Quiet() { var t = (CityMeshLayer)Get(Living, "_towns"); if (t != null && Rig.Zoom < .07f && !(t.IsShown && ((CityChunkPlan)Get(t, "_plan")).Shown.Sum(c => c.Triangles) > 0 && ((CityChunkPlan)Get(t, "_plan")).Shown.All(c => c.IsBuilt && !c.IsBusy && c.Shown == c.Wanted))) return false; int n = World.Objects.Count(o => o.activeInHierarchy); if (n == _last) _same++; else _same = 0; _last = n; return _same > 4; }
    public static void Shot(string path) { var b = Gpu.I.Render(Rig.View); Png.Write(path, Gpu.I.W, Gpu.I.H, b); }
    public static Vector2 City(string name) { var c = WorldCityTable.Load().First(x => x.name == name); return new Vector2((c.uvX - .5f) * 200, (c.uvY - .5f) * 100); }
}
static class Program
{
    // scene label country city zoom power choice left other tilt
    static void Main(string[] a)
    {
        var w = Stopwatch.StartNew(); Host.Start(int.Parse(a[0]), int.Parse(a[1]), a[2]); Fake.Attach(); Host.Map.UpdatePalette(a[3] == "m" ? MapOverlayMode.Medan : MapOverlayMode.Politik, null); Console.WriteLine("start " + w.Elapsed);
        if (a[4] == "perf")
        {
            var b = (CrisisBook)Host.Get(Fake.Stage, "_book"); double T(Action f, int n) { f(); var q = Stopwatch.StartNew(); long m = GC.GetAllocatedBytesForCurrentThread(); for (int i = 0; i < n; i++) f(); Console.WriteLine($"    {q.Elapsed.TotalMilliseconds / n:0.000} ms, {(GC.GetAllocatedBytesForCurrentThread() - m) / n} B"); return 0; }
            Host.S.AdvanceWeeks(3); Console.WriteLine($"cases {b.Cases.Count} book.Read:"); T(b.Read, 50);
            var tools = (CrisisTools)Host.Get(Fake.Stage, "_tools"); var worst = new System.Collections.Generic.List<(double, string)>(); var tot = Stopwatch.StartNew(); foreach (var c in b.Cases) { var q = Stopwatch.StartNew(); new CrisisScene(c, tools); worst.Add((q.Elapsed.TotalMilliseconds, c.Key)); } Console.WriteLine($"locate all {b.Cases.Count}: {tot.ElapsedMilliseconds} ms; worst " + string.Join(" ", worst.OrderByDescending(x => x.Item1).Take(6).Select(x => $"{x.Item2}={x.Item1:0.0}")));
            var late = typeof(CrisisStage).GetMethod("LateUpdate", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance); var act = (Action)Delegate.CreateDelegate(typeof(Action), Fake.Stage, late);
            foreach (var z in new[] { 0f, .03f, .2f, .6f }) { Host.Look(Host.City("Jakarta"), z); Host.Settle(400); Fake.Run(4); Console.WriteLine($"frame zoom {z}:"); T(act, 200); Fake.Report(); }
            Fake.Clear(); foreach (var k in new[] { "gelombang_protes", "wabah_penyakit", "Breaking", "gagal_panen", "banjir_pesisir" }) Fake.Put(k, "", "idn", Fake.Province("idn", "Jakarta"), 1); Host.Look(Host.City("Jakarta"), 0); Host.Settle(400); Fake.Run(10); Console.WriteLine("frame five heavy scenes:"); T(act, 200); Fake.Report(); return;
        }
        if (a[4] == "h") { foreach (var q in new[] { (110.446, -7.54, "Merapi"), (138.727, 35.36, "Fuji"), (15.0, 37.75, "Etna"), (-98.62, 19.02, "Popo"), (100.47,-0.38,"Marapi"), (-19.6,63.6,"Eyja"), (106.8,-6.2,"Jakarta") }) { float x = (float)(q.Item1 / 360 * 200); float best=0; for (float y = -50; y <= 50; y += 100f) { } var uv = Host.City("Jakarta"); Console.WriteLine($"{q.Item3} jkt {uv}"); break; } foreach (var n in new[] { "Jakarta", "Bandung", "Tokyo", "Naples" }) try { var c0 = Host.City(n); float hi = 0; Vector2 at = c0; var sb = new System.Text.StringBuilder(); for (float dx = -2; dx <= 2; dx += .1f) for (float dy = -2; dy <= 2; dy += .1f) { var h = Host.Map.Surface.HeightAt(c0.x + dx, c0.y + dy); if (h > hi) { hi = h; at = c0 + new Vector2(dx, dy); } } Console.WriteLine($"{n} {c0} top {hi} at {at} here {Host.Map.Surface.HeightAt(c0.x, c0.y)}"); for (float d = 0; d <= .5f; d += .05f) Console.Write($"{Host.Map.Surface.HeightAt(at.x + d, at.y):0.000} "); Console.WriteLine(); } catch (Exception e) { Console.WriteLine(n + e.Message); } return; }
        foreach (var line in File.ReadAllLines(a[4]))
        {
            if (line.Trim().Length == 0 || line[0] == '#') continue; var f = line.Split('|').Select(x => x.Trim()).ToArray();
            var o = f.Skip(1).Select(x => x.Split('=')).ToDictionary(x => x[0], x => x[1]); string G(string k, string d) => o.TryGetValue(k, out var v) ? v : d; float N(string k, float d) => o.TryGetValue(k, out var v) ? float.Parse(v, System.Globalization.CultureInfo.InvariantCulture) : d;
            if (f[0] == "ruin") { Fake.Ruin(o["country"], (int)N("months", 13)); continue; }
            if (f[0] == "week") { Host.S.AdvanceWeeks((int)N("n", 1)); Fake.Run(2); continue; }
            if (G("scene", "") == "") { Host.Look(Host.City(G("city", "Jakarta")) + new Vector2(N("x", 0), N("y", 0)), N("zoom", 0)); Host.Settle(); Fake.Run(N("wait", 7)); Fake.Report(); int fr = (int)N("frames", 1); for (int i = 0; i < fr; i++) { if (i > 0) { ((CrisisPace)Host.Get(Fake.Stage, "_pace")).Tick(); World.Frame(.0834f); } Host.Shot(fr == 1 ? $"/tmp/out/{f[0]}.png" : $"/tmp/out/{f[0]}_{i:000}.png"); } continue; }
            Fake.Clear(); var home = Host.City(G("city", "Jakarta")); string c = G("country", "idn");
            foreach (var s in G("scene", "").Split('+')) { var q = s.Split('/'); Fake.Put(q[0], q.Length > 1 ? q[1] : "", c, G("prov", "1") == "0" ? "" : Fake.Province(c, G("city", "Jakarta")), N("power", 1), G("choice", null), N("left", 1), G("other", ""), N("tilt", 0)); }
            Host.Look(home + new Vector2(N("x", 0), N("y", 0)), N("zoom", 0)); Host.Settle(); Fake.Run(.6f); if (G("lock", "1") == "1") Host.Look(Fake.Spot() + new Vector2(N("x", 0), N("y", 0)), N("zoom", 0));
            Fake.Run(1f); Host.Settle(); Fake.Run(N("wait", 6)); Fake.Report();
            int frames = (int)N("frames", 1); float step = N("step", .0834f); for (int i = 0; i < frames; i++) { if (i > 0) { ((CrisisPace)Host.Get(Fake.Stage, "_pace")).Tick(); World.Frame(step); } Host.Shot(frames == 1 ? $"/tmp/out/{f[0]}.png" : $"/tmp/out/{f[0]}_{i:000}.png"); }
            Console.WriteLine($"{f[0]} {w.Elapsed} draws {Gpu.I.Draws} tris {Gpu.I.Tris}");
        }
    }
}
