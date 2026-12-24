using System; using System.Collections.Generic; using System.Diagnostics; using System.IO; using System.Linq; using System.Reflection; using NUnit.Framework;
// args: shard count [filter]
int shard=int.Parse(args[0]),count=int.Parse(args[1]); string filter=args.Length>2?args[2]:null;
const BindingFlags BF=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.Static;
var asms=Directory.GetFiles(AppContext.BaseDirectory,"GS.Tests.*.dll").OrderBy(p=>p,StringComparer.Ordinal).Select(Assembly.LoadFrom).ToList();
var fixtures=asms.SelectMany(a=>a.GetTypes()).Where(t=>t.IsClass&&!t.IsAbstract&&t.GetMethods(BF).Any(IsTest)).OrderBy(t=>t.FullName,StringComparer.Ordinal).ToList();
if(filter!=null)fixtures=fixtures.Where(t=>t.FullName.Contains(filter)).ToList();
// known slow fixtures first, spread over shards
var cost=File.Exists("/tmp/cost.txt")?File.ReadAllLines("/tmp/cost.txt").Select(l=>l.Split(' ')).GroupBy(p=>p[0]).ToDictionary(g=>g.Key,g=>long.Parse(g.First()[1])):new Dictionary<string,long>();
var load=new long[count]; var mine=new List<Type>();
foreach(var t in fixtures.OrderByDescending(t=>cost.GetValueOrDefault(t.FullName,50)).ThenBy(t=>t.FullName,StringComparer.Ordinal)){int s=Array.IndexOf(load,load.Min()); load[s]+=cost.GetValueOrDefault(t.FullName,50); if(s==shard)mine.Add(t);}
int pass=0,fail=0,skip=0;
foreach(var t in mine){var w=Stopwatch.StartNew(); object o=null; Exception boot=null;
 try{o=Activator.CreateInstance(t,true);Run<OneTimeSetUpAttribute>(t,o);}catch(Exception e){boot=e;}
 foreach(var m in t.GetMethods(BF).Where(IsTest)){ var cases=m.GetCustomAttributes<TestCaseAttribute>().ToList(); var sets=cases.Count>0?cases.Select(c=>c.Args):new[]{Array.Empty<object>()};
  foreach(var a in sets){ try{ if(boot!=null)throw boot; Run<SetUpAttribute>(t,o); try{ m.Invoke(o,Fit(m,a)); } finally{ Run<TearDownAttribute>(t,o);} pass++; }
   catch(Exception x){ var e=x; while(e is TargetInvocationException&&e.InnerException!=null)e=e.InnerException; if(e is IgnoreException){skip++;Console.WriteLine($"SKIP {t.FullName}.{m.Name}: {e.Message}");} else {fail++;Console.WriteLine($"FAIL {t.FullName}.{m.Name}({string.Join(",",a)}): {e.GetType().Name} {e.Message}\n{(e is AssertionException?"":e.StackTrace)}");} } } }
 try{Run<OneTimeTearDownAttribute>(t,o);(o as IDisposable)?.Dispose();}catch(Exception e){fail++;Console.WriteLine($"FAIL teardown {t.FullName}: {e}");}
 Console.WriteLine($"TIME {t.FullName} {w.ElapsedMilliseconds}"); }
Console.WriteLine($"SHARD {shard}/{count}: fixtures {mine.Count} pass {pass} fail {fail} skip {skip} checks {Assert.Checks}"); return fail==0?0:1;
static bool IsTest(MethodInfo m)=>m.GetCustomAttribute<TestAttribute>()!=null||m.GetCustomAttributes<TestCaseAttribute>().Any();
static void Run<A>(Type t,object o)where A:Attribute{foreach(var m in t.GetMethods(BF).Where(m=>m.GetCustomAttribute<A>()!=null))m.Invoke(o,null);}
static object[] Fit(MethodInfo m,object[] a){var p=m.GetParameters(); return a.Select((v,i)=>{var pt=Nullable.GetUnderlyingType(p[i].ParameterType)??p[i].ParameterType; return v==null||pt.IsInstanceOfType(v)||pt.IsEnum?v:Convert.ChangeType(v,pt);}).ToArray();}
