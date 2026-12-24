using System; using System.Collections; using System.Collections.Generic; using System.IO; using System.Linq; using System.Reflection; using System.Runtime.CompilerServices; using System.Text; using GS.Data; using GS.Events; using GS.Sim;
// fp <data> <seed> <years> <player|-> [skip type names,...] : hash of the entire world state every year
var content=ContentLoader.Load(args[0]); var catalog=EventLoader.Load(args[0],content);
var sim=new Simulation(content,long.Parse(args[1]),null,catalog); var skip=new HashSet<string>((args.Length>4?args[4]:"").Split(',',StringSplitOptions.RemoveEmptyEntries));
int years=int.Parse(args[2]); for(int y=1;y<=years;y++){ sim.RunWeeks(52); var h=new Walk(skip); h.Go(sim); Console.WriteLine($"{y} {h.H:x16} {h.N}"); }
class Walk{ public ulong H=14695981039346656037; public long N; HashSet<string> skip; Dictionary<object,int> seen=new(ReferenceEqualityComparer.Instance); static Dictionary<Type,FieldInfo[]> cache=new();
 public Walk(HashSet<string> s){skip=s;} void Mix(ulong v){H=(H^v)*1099511628211;H^=H>>29;N++;} static ulong Str(string s){ulong h=1469598103934665603;foreach(char c in s)h=(h^c)*1099511628211;return h;}
 bool Skip(Type t){ if(t.IsArray)return Skip(t.GetElementType()); if(skip.Contains(t.Name))return true; return t.IsGenericType&&t.GetGenericArguments().Any(Skip);}
 public void Go(object root){var st=new Stack<object>(); st.Push(root); while(st.Count>0){object o=st.Pop(); if(o==null){Mix(7);continue;} var t=o.GetType();
  if(o is string s){Mix(Str(s));continue;} if(o is double d){Mix((ulong)BitConverter.DoubleToInt64Bits(d));continue;} if(t.IsPrimitive){Mix(o is bool b?(b?1ul:2ul):o is ulong u?u:o is char c?c:o is float f?(ulong)BitConverter.SingleToInt32Bits(f):o is IntPtr?0:unchecked((ulong)Convert.ToInt64(o)));continue;} if(t.IsEnum){Mix(unchecked((ulong)Convert.ToInt64(o)));continue;}
  if(o is Delegate||o is Type||o is MemberInfo||typeof(System.Threading.Tasks.Task).IsAssignableFrom(t)||t.Namespace!=null&&(t.Namespace.StartsWith("System.Threading")||t.Namespace.StartsWith("System.Reflection")||t.Namespace.StartsWith("Newtonsoft")))continue;
  if(Skip(t))continue;
  if(!t.IsValueType){ if(seen.TryGetValue(o,out int id)){Mix((ulong)id);continue;} seen[o]=seen.Count; }
  if(o is IDictionary dic){Mix((ulong)dic.Count); foreach(DictionaryEntry e in dic){st.Push(e.Value);st.Push(e.Key);} continue;}
  if(t.IsGenericType&&t.Namespace=="System.Collections.Generic"&&o is IEnumerable en){foreach(var x in en)st.Push(x);continue;}
  if(o is Array arr){Mix((ulong)arr.Length); foreach(var x in arr)st.Push(x);continue;}
  if(!cache.TryGetValue(t,out var fs)){var l=new List<FieldInfo>(); for(var q=t;q!=null&&q!=typeof(object);q=q.BaseType)l.AddRange(q.GetFields(BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.DeclaredOnly).Where(f=>!Skip(f.FieldType)&&!skip.Contains(f.Name))); fs=l.OrderBy(f=>f.DeclaringType.Name+"."+f.Name,StringComparer.Ordinal).ToArray(); cache[t]=fs;}
  foreach(var f in fs)st.Push(f.GetValue(o)); } } }
