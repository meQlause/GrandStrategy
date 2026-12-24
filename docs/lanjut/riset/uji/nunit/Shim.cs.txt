using System; using System.Collections; using System.Collections.Generic; using System.Globalization; using System.Linq;
namespace NUnit.Framework {
[AttributeUsage(AttributeTargets.Class)] public class TestFixtureAttribute:Attribute{}
[AttributeUsage(AttributeTargets.Method)] public class TestAttribute:Attribute{}
[AttributeUsage(AttributeTargets.Method)] public class SetUpAttribute:Attribute{}
[AttributeUsage(AttributeTargets.Method)] public class TearDownAttribute:Attribute{}
[AttributeUsage(AttributeTargets.Method)] public class OneTimeSetUpAttribute:Attribute{}
[AttributeUsage(AttributeTargets.Method)] public class OneTimeTearDownAttribute:Attribute{}
[AttributeUsage(AttributeTargets.Method,AllowMultiple=true)] public class TestCaseAttribute:Attribute{ public object[] Args; public object ExpectedResult{get;set;}
 public TestCaseAttribute(params object[] args){Args=args??new object[]{null};} public TestCaseAttribute(object a){Args=new[]{a};} }
public class AssertionException:Exception{public AssertionException(string m):base(m){}}
public class IgnoreException:Exception{public IgnoreException(string m):base(m){}}
public delegate void TestDelegate();
public static class TestContext{ public static System.IO.TextWriter Progress=>Console.Out; public static System.IO.TextWriter Out=>Console.Out; public static void WriteLine(string s)=>Console.WriteLine(s);
 public static Ctx CurrentContext=new Ctx(); public class Ctx{public string TestDirectory=>AppContext.BaseDirectory;public string WorkDirectory=>AppContext.BaseDirectory;} }
public static class Eq{
 static bool Num(object o)=>o is sbyte||o is byte||o is short||o is ushort||o is int||o is uint||o is long||o is ulong||o is float||o is double||o is decimal;
 public static bool Same(object a,object b,double? tol=null){
  if(ReferenceEquals(a,b))return true; if(a==null||b==null)return false;
  if(Num(a)&&Num(b)){ if(a is double||b is double||a is float||b is float){double x=Convert.ToDouble(a),y=Convert.ToDouble(b); if(double.IsNaN(x)&&double.IsNaN(y))return true; if(x==y)return true; return tol.HasValue&&Math.Abs(x-y)<=tol.Value;} decimal p=Convert.ToDecimal(a),q=Convert.ToDecimal(b); return tol.HasValue?Math.Abs((double)(p-q))<=tol.Value:p==q;}
  if(a is string||b is string)return a.Equals(b);
  if(a is IDictionary da&&b is IDictionary db){ if(da.Count!=db.Count)return false; foreach(var k in da.Keys){if(!db.Contains(k)||!Same(da[k],db[k],tol))return false;} return true;}
  if(a is IEnumerable ea&&b is IEnumerable eb){var x=ea.Cast<object>().ToList();var y=eb.Cast<object>().ToList(); return x.Count==y.Count&&x.Zip(y,(m,n)=>Same(m,n,tol)).All(r=>r);}
  return a.Equals(b);}
 public static int Cmp(object a,object b){ if(a==null||b==null)throw new AssertionException("null compare"); if(Num(a)&&Num(b)){ if(a is double||b is double||a is float||b is float){double x=Convert.ToDouble(a),y=Convert.ToDouble(b); return x.CompareTo(y);} return Convert.ToDecimal(a).CompareTo(Convert.ToDecimal(b)); } return ((IComparable)a).CompareTo(b);}
 public static string Show(object o){ if(o==null)return "null"; if(o is string s)return "\""+s+"\""; if(o is IEnumerable e)return "< "+string.Join(", ",e.Cast<object>().Take(12).Select(Show))+" >"; return o is IFormattable f?f.ToString(null,CultureInfo.InvariantCulture):o.ToString();}
}
public class Constraint{ public Func<object,bool> F; public string D; public double? Tol; object exp; bool isEq;
 public Constraint(Func<object,bool> f,string d){F=f;D=d;}
 public static Constraint Equal(object e){var c=new Constraint(null,"equal to "+Eq.Show(e)){exp=e,isEq=true}; c.F=o=>Eq.Same(o,c.exp,c.Tol); return c;}
 public Constraint Within(object t){ if(!isEq)throw new NotSupportedException(); Tol=Convert.ToDouble(t);D+=" within "+Tol;return this;}
 public Builder And=>new Builder(c=>new Constraint(o=>F(o)&&c.F(o),D+" and "+c.D));
 public Builder Or=>new Builder(c=>new Constraint(o=>F(o)||c.F(o),D+" or "+c.D));
 public bool Test(object o)=>F(o); }
public class Builder{ readonly Func<Constraint,Constraint> W; public Builder(Func<Constraint,Constraint> w){W=w;}
 public Builder Not=>new Builder(c=>W(new Constraint(o=>!c.F(o),"not "+c.D)));
 public Builder All=>new Builder(c=>W(new Constraint(o=>((IEnumerable)o).Cast<object>().All(c.F),"all "+c.D)));
 public Builder Some=>new Builder(c=>W(new Constraint(o=>((IEnumerable)o).Cast<object>().Any(c.F),"some "+c.D)));
 public Builder None=>new Builder(c=>W(new Constraint(o=>!((IEnumerable)o).Cast<object>().Any(c.F),"none "+c.D)));
 public Builder Count=>new Builder(c=>W(new Constraint(o=>c.F(Size(o)),"count "+c.D))); public Builder Length=>Count;
 public static int Size(object o)=>o is string s?s.Length:((IEnumerable)o).Cast<object>().Count();
 // Within must reach the inner equality constraint, so wrap lazily
 Constraint L(Constraint c)=>new Lazy(c,W);
 class Lazy:Constraint{ public Lazy(Constraint c,Func<Constraint,Constraint> w):base(null,null){inner=c;var r=w(c);F=r.F;D=r.D;} Constraint inner; public new Constraint Within(object t){inner.Within(t);return this;} }
 public Constraint EqualTo(object e)=>W(Constraint.Equal(e)); public Constraint SameAs(object e)=>W(new Constraint(o=>ReferenceEquals(o,e),"same as "+Eq.Show(e)));
 public Constraint GreaterThan(object e)=>W(new Constraint(o=>Eq.Cmp(o,e)>0,"> "+Eq.Show(e))); public Constraint GreaterThanOrEqualTo(object e)=>W(new Constraint(o=>Eq.Cmp(o,e)>=0,">= "+Eq.Show(e))); public Constraint AtLeast(object e)=>GreaterThanOrEqualTo(e);
 public Constraint LessThan(object e)=>W(new Constraint(o=>Eq.Cmp(o,e)<0,"< "+Eq.Show(e))); public Constraint LessThanOrEqualTo(object e)=>W(new Constraint(o=>Eq.Cmp(o,e)<=0,"<= "+Eq.Show(e))); public Constraint AtMost(object e)=>LessThanOrEqualTo(e);
 public Constraint InRange(object a,object b)=>W(new Constraint(o=>Eq.Cmp(o,a)>=0&&Eq.Cmp(o,b)<=0,"in ["+Eq.Show(a)+","+Eq.Show(b)+"]"));
 public Constraint Empty=>W(new Constraint(o=>Size(o)==0,"empty")); public Constraint Null=>W(new Constraint(o=>o==null,"null")); public Constraint True=>W(new Constraint(o=>o is true,"true")); public Constraint False=>W(new Constraint(o=>o is false,"false"));
 public Constraint Zero=>W(Constraint.Equal(0)); public Constraint Positive=>GreaterThan(0); public Constraint Negative=>LessThan(0); public Constraint NaN=>W(new Constraint(o=>double.IsNaN(Convert.ToDouble(o)),"NaN"));
 public Constraint Unique=>W(new Constraint(o=>{var l=((IEnumerable)o).Cast<object>().ToList();return l.Distinct().Count()==l.Count;},"unique"));
 public Constraint Ordered=>W(new OrderedConstraint()); 
 public Constraint EquivalentTo(IEnumerable e)=>W(new Constraint(o=>Bag((IEnumerable)o,e,true),"equivalent to "+Eq.Show(e))); public Constraint SupersetOf(IEnumerable e)=>W(new Constraint(o=>Bag((IEnumerable)o,e,false),"superset of "+Eq.Show(e))); public Constraint SubsetOf(IEnumerable e)=>W(new Constraint(o=>Bag(e,(IEnumerable)o,false),"subset of "+Eq.Show(e)));
 static bool Bag(IEnumerable a,IEnumerable b,bool exact){var l=a.Cast<object>().ToList(); foreach(var x in b){int i=l.FindIndex(y=>Eq.Same(y,x)); if(i<0)return false; l.RemoveAt(i);} return !exact||l.Count==0;}
 public Constraint Contain(object e)=>W(new Constraint(o=>o is string s?s.Contains((string)e,StringComparison.Ordinal):((IEnumerable)o).Cast<object>().Any(x=>Eq.Same(x,e)),"contains "+Eq.Show(e))); public Constraint Contains(object e)=>Contain(e); public Constraint Member(object e)=>Contain(e);
 public Constraint ContainKey(object k)=>W(new Constraint(o=>HasKey(o,k),"contains key "+Eq.Show(k))); public Constraint Key(object k)=>ContainKey(k);
 static bool HasKey(object o,object k){ if(o is IDictionary d)return d.Contains(k); return (bool)o.GetType().GetInterfaces().Append(o.GetType()).Select(t=>t.GetMethod("ContainsKey")).First(m=>m!=null).Invoke(o,new[]{k});}
 public Constraint StartWith(string e)=>W(new Constraint(o=>((string)o).StartsWith(e,StringComparison.Ordinal),"starts with "+e)); public Constraint EndWith(string e)=>W(new Constraint(o=>((string)o).EndsWith(e,StringComparison.Ordinal),"ends with "+e)); public Constraint Match(string e)=>W(new Constraint(o=>System.Text.RegularExpressions.Regex.IsMatch((string)o,e),"matches "+e));
 public Constraint Matches(string e)=>Match(e); public Constraint Matches(Constraint c)=>W(c);
 public Constraint Matches<T>(Predicate<T> p)=>W(new Constraint(o=>p((T)o),"matches predicate")); public Constraint TypeOf<T>()=>W(new Constraint(o=>o!=null&&o.GetType()==typeof(T),"type "+typeof(T))); public Constraint InstanceOf<T>()=>W(new Constraint(o=>o is T,"instance "+typeof(T))); }
public class OrderedConstraint:Constraint{ bool desc; public OrderedConstraint():base(null,"ordered"){F=o=>{var l=((IEnumerable)o).Cast<object>().ToList(); for(int i=1;i<l.Count;i++){int c=Eq.Cmp(l[i-1],l[i]); if(desc?c<0:c>0)return false;} return true;};} public Constraint Descending{get{desc=true;return this;}} public Constraint Ascending=>this;}
public static class Is{ static Builder B=>new Builder(c=>c); public static Builder Not=>B.Not; public static Builder All=>B.All; public static Constraint EqualTo(object e)=>B.EqualTo(e); public static Constraint SameAs(object e)=>B.SameAs(e); public static Constraint GreaterThan(object e)=>B.GreaterThan(e); public static Constraint GreaterThanOrEqualTo(object e)=>B.GreaterThanOrEqualTo(e); public static Constraint AtLeast(object e)=>B.AtLeast(e); public static Constraint LessThan(object e)=>B.LessThan(e); public static Constraint LessThanOrEqualTo(object e)=>B.LessThanOrEqualTo(e); public static Constraint AtMost(object e)=>B.AtMost(e); public static Constraint InRange(object a,object b)=>B.InRange(a,b); public static Constraint Empty=>B.Empty; public static Constraint Null=>B.Null; public static Constraint True=>B.True; public static Constraint False=>B.False; public static Constraint Zero=>B.Zero; public static Constraint Positive=>B.Positive; public static Constraint Negative=>B.Negative; public static Constraint NaN=>B.NaN; public static Constraint Unique=>B.Unique; public static OrderedConstraint Ordered=>new OrderedConstraint(); public static Constraint EquivalentTo(IEnumerable e)=>B.EquivalentTo(e); public static Constraint SupersetOf(IEnumerable e)=>B.SupersetOf(e); public static Constraint SubsetOf(IEnumerable e)=>B.SubsetOf(e); public static Constraint TypeOf<T>()=>B.TypeOf<T>(); public static Constraint InstanceOf<T>()=>B.InstanceOf<T>(); }
public static class Has{ static Builder B=>new Builder(c=>c); public static Builder Count=>B.Count; public static Builder Length=>B.Count; public static Builder All=>B.All; public static Builder Some=>B.Some; public static Builder None=>B.None; public static Constraint Member(object e)=>B.Member(e); }
public static class Does{ static Builder B=>new Builder(c=>c); public static Builder Not=>B.Not; public static Constraint Contain(object e)=>B.Contain(e); public static Constraint ContainKey(object e)=>B.ContainKey(e); public static Constraint StartWith(string e)=>B.StartWith(e); public static Constraint EndWith(string e)=>B.EndWith(e); public static Constraint Match(string e)=>B.Match(e); }
public static class Assert{
 public static long Checks;
 public static void That(object a,Constraint c){That(a,c,"");}
 public static void That(object a,Constraint c,string m){System.Threading.Interlocked.Increment(ref Checks); if(!c.Test(a))throw new AssertionException(m+" expected "+c.D+" but was "+Eq.Show(a));}
 public static void That(bool a){That(a,"");} public static void That(bool a,string m){System.Threading.Interlocked.Increment(ref Checks); if(!a)throw new AssertionException(m+" expected true");}
 public static T Throws<T>(TestDelegate d)where T:Exception{System.Threading.Interlocked.Increment(ref Checks); try{d();}catch(Exception e){ if(e.GetType()==typeof(T))return (T)e; throw new AssertionException("expected "+typeof(T)+" but got "+e);} throw new AssertionException("expected "+typeof(T)+" but nothing thrown");}
 public static T Catch<T>(TestDelegate d)where T:Exception{try{d();}catch(T e){return e;} throw new AssertionException("expected "+typeof(T));}
 public static void DoesNotThrow(TestDelegate d){System.Threading.Interlocked.Increment(ref Checks); try{d();}catch(Exception e){throw new AssertionException("threw "+e);}}
 [System.Diagnostics.CodeAnalysis.DoesNotReturn] public static void Ignore(string m)=>throw new IgnoreException(m); public static void Fail(string m="")=>throw new AssertionException(m); public static void Pass(){} 
 public static void Multiple(TestDelegate d)=>d(); }
}
