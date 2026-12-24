using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using UnityEngine.Rendering;
namespace UnityEngine
{
    [AttributeUsage(AttributeTargets.Field)] public class SerializeField : Attribute { }
    [AttributeUsage(AttributeTargets.All)] public class HideInInspector : Attribute { }
    public class RangeAttribute : Attribute { public RangeAttribute(float a, float b) { } }
    public class TooltipAttribute : Attribute { public TooltipAttribute(string a) { } }
    public class RuntimeInitializeOnLoadMethodAttribute : Attribute { public RuntimeInitializeOnLoadMethodAttribute(RuntimeInitializeLoadType t) { } }
    public enum RuntimeInitializeLoadType { AfterSceneLoad }
    public class YieldInstruction { } public class WaitForEndOfFrame : YieldInstruction { } public class WaitForSeconds : YieldInstruction { public WaitForSeconds(float s) { } } public class WaitForSecondsRealtime : YieldInstruction { public WaitForSecondsRealtime(float s) { } }
    public class Coroutine : YieldInstruction { public Stack<IEnumerator> S = new Stack<IEnumerator>(); public bool Done; }
    public class Object
    {
        public string name = ""; internal bool dead;
        static int _n = 1; readonly int _id = _n++; public int GetInstanceID() => _id;
        public static void Destroy(Object o) { if (o is null) return; o.dead = true; o.OnDead(); } public static void Destroy(Object o, float t) => Destroy(o); public static void DestroyImmediate(Object o) => Destroy(o);
        protected virtual void OnDead() { }
        public static bool operator ==(Object a, Object b) { bool an = a is null || a.dead, bn = b is null || b.dead; return an || bn ? an && bn : ReferenceEquals(a, b); }
        public static bool operator !=(Object a, Object b) => !(a == b); public static implicit operator bool(Object o) => o != null;
        public override bool Equals(object o) => ReferenceEquals(this, o); public override int GetHashCode() => _id;
        public static T Instantiate<T>(T o) where T : Object => o is GameObject g ? (T)(Object)g.Clone() : o;
        public static T Instantiate<T>(T o, Transform p) where T : Object { var r = Instantiate(o); if (r is GameObject g) g.transform.SetParent(p, false); return r; }
        public static T FindFirstObjectByType<T>() where T : Object => World.Objects.SelectMany(g => g.comps).OfType<T>().FirstOrDefault();
        public static void DontDestroyOnLoad(Object o) { }
    }
    public class ScriptableObject : Object { }
    public class Component : Object
    {
        public GameObject gameObject; public Transform transform => gameObject.transform;
        public bool TryGetComponent<T>(out T c) => gameObject.TryGetComponent(out c); public T GetComponent<T>() => gameObject.GetComponent<T>(); public T GetComponentInChildren<T>() => gameObject.GetComponentInChildren<T>(); public T[] GetComponentsInChildren<T>() => gameObject.GetComponentsInChildren<T>(); public T[] GetComponentsInChildren<T>(bool b) => gameObject.GetComponentsInChildren<T>();
    }
    public class Behaviour : Component { public bool enabled = true; }
    public class MonoBehaviour : Behaviour
    {
        internal bool started;
        public Coroutine StartCoroutine(IEnumerator e) { var c = new Coroutine(); c.S.Push(e); World.Routines.Add(c); World.Pump(c); return c; }
        public void StopCoroutine(Coroutine c) { c.Done = true; } public void StopAllCoroutines() { }
    }
    public static class World
    {
        public static List<GameObject> Objects = new List<GameObject>(); public static List<Coroutine> Routines = new List<Coroutine>();
        static readonly Dictionary<(Type, string), System.Reflection.MethodInfo> _m = new();
        public static void Pump(Coroutine c)
        {
            while (!c.Done)
            {
                if (c.S.Count == 0) { c.Done = true; return; }
                var top = c.S.Peek(); if (!top.MoveNext()) { c.S.Pop(); continue; }
                if (top.Current is IEnumerator n) { c.S.Push(n); continue; }
                if (top.Current is Coroutine o && o.Done) continue;
                if (top.Current is Networking.UnityWebRequestAsyncOperation) continue;
                return;
            }
        }
        static void Call(MonoBehaviour b, string n)
        {
            var k = (b.GetType(), n); if (!_m.TryGetValue(k, out var m)) _m[k] = m = b.GetType().GetMethod(n, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public);
            m?.Invoke(b, null);
        }
        static List<MonoBehaviour> Live() => Objects.Where(g => g.activeInHierarchy).SelectMany(g => g.comps).OfType<MonoBehaviour>().Where(b => b.enabled && !b.dead).ToList();
        public static void Frame(float dt)
        {
            Time.Step(dt); Graphics.Queue.Clear();
            foreach (var b in Live()) { if (!b.started) { b.started = true; Call(b, "Start"); } }
            foreach (var b in Live()) Call(b, "Update");
            foreach (var c in Routines.ToList()) Pump(c); Routines.RemoveAll(c => c.Done);
            foreach (var b in Live()) Call(b, "LateUpdate");
            Objects.RemoveAll(g => g.dead);
        }
    }
    public class Transform : Component, IEnumerable
    {
        public Transform parent; internal List<Transform> kids = new List<Transform>();
        Vector3 _p; Quaternion _r = Quaternion.identity; Vector3 _s = Vector3.one;
        public Vector3 localPosition { get => _p; set => _p = value; } public Quaternion localRotation { get => _r; set => _r = value; } public Vector3 localScale { get => _s; set => _s = value; }
        public Matrix4x4 localToWorldMatrix { get { var m = Matrix4x4.TRS(_p, _r, _s); return parent is null ? m : parent.localToWorldMatrix * m; } }
        public Matrix4x4 worldToLocalMatrix => localToWorldMatrix.inverse;
        public Vector3 position { get => parent is null ? _p : localToWorldMatrix.MultiplyPoint3x4(Vector3.zero); set => _p = parent is null ? value : parent.worldToLocalMatrix.MultiplyPoint3x4(value); }
        public Quaternion rotation { get => parent is null ? _r : parent.rotation * _r; set => _r = parent is null ? value : Quaternion.Inverse(parent.rotation) * value; }
        public Vector3 forward { get => rotation * Vector3.forward; set => rotation = Quaternion.LookRotation(value); } public Vector3 up => rotation * Vector3.up; public Vector3 right => rotation * Vector3.right;
        public Vector3 lossyScale => localToWorldMatrix.lossyScale; public Vector3 eulerAngles { get => Vector3.zero; set => rotation = Quaternion.Euler(value); }
        public int childCount => kids.Count; public Transform GetChild(int i) => kids[i];
        public void SetParent(Transform p, bool keep = true) { parent?.kids.Remove(this); parent = p; p?.kids.Add(this); }
        public void LookAt(Vector3 t) => rotation = Quaternion.LookRotation(t - position);
        public void SetPositionAndRotation(Vector3 p, Quaternion r) { position = p; rotation = r; } public void SetAsLastSibling() { }
        public Vector3 TransformPoint(Vector3 v) => localToWorldMatrix.MultiplyPoint3x4(v); public Vector3 InverseTransformPoint(Vector3 v) => worldToLocalMatrix.MultiplyPoint3x4(v);
        public IEnumerator GetEnumerator() => kids.GetEnumerator(); public Transform Find(string n) => kids.FirstOrDefault(k => k.gameObject.name == n);
    }
    public enum PrimitiveType { Sphere, Capsule, Cylinder, Cube, Plane, Quad }
    public class GameObject : Object
    {
        internal List<Component> comps = new List<Component>(); public Transform transform; public int layer; public string tag;
        public GameObject() : this("go") { } public GameObject(string n, params Type[] t) { name = n; transform = new Transform { gameObject = this }; comps.Add(transform); World.Objects.Add(this); foreach (var q in t) AddComponent(q); }
        public bool activeSelf { get; private set; } = true; public bool activeInHierarchy => activeSelf && (transform.parent is null || transform.parent.gameObject.activeInHierarchy); public void SetActive(bool b) => activeSelf = b;
        public Component AddComponent(Type t) { if (t == typeof(Transform)) return transform; var c = (Component)Activator.CreateInstance(t, true); c.gameObject = this; comps.Add(c); return c; }
        public T AddComponent<T>() where T : Component => (T)AddComponent(typeof(T));
        public T GetComponent<T>() => comps.OfType<T>().FirstOrDefault();
        public bool TryGetComponent<T>(out T c) { c = GetComponent<T>(); return c != null; }
        IEnumerable<GameObject> Tree() { yield return this; foreach (var k in transform.kids) foreach (var g in k.gameObject.Tree()) yield return g; }
        public T[] GetComponentsInChildren<T>() => Tree().SelectMany(g => g.comps.OfType<T>()).ToArray(); public T[] GetComponentsInChildren<T>(bool b) => GetComponentsInChildren<T>(); public T GetComponentInChildren<T>() => GetComponentsInChildren<T>().FirstOrDefault();
        protected override void OnDead() { foreach (var c in comps) c.dead = true; transform.parent?.kids.Remove(transform); foreach (var k in transform.kids.ToList()) Destroy(k.gameObject); }
        internal GameObject Clone() { var g = new GameObject(name); g.transform.localPosition = transform.localPosition; g.transform.localRotation = transform.localRotation; g.transform.localScale = transform.localScale; foreach (var c in comps) { if (c is MeshFilter f) g.AddComponent<MeshFilter>().sharedMesh = f.sharedMesh; if (c is MeshRenderer r) g.AddComponent<MeshRenderer>().sharedMaterials = r.sharedMaterials; } foreach (var k in transform.kids) k.gameObject.Clone().transform.SetParent(g.transform, false); return g; }
        public static GameObject CreatePrimitive(PrimitiveType t) { var g = new GameObject(t.ToString()); g.AddComponent<MeshFilter>().sharedMesh = new Mesh(); g.AddComponent<MeshRenderer>(); g.AddComponent<Collider>(); return g; }
    }
    public class Collider : Component { public bool enabled; }
    public class MeshFilter : Component { public Mesh sharedMesh; public Mesh mesh { get => sharedMesh; set => sharedMesh = value; } }
    public class Renderer : Component
    {
        public bool enabled = true; public Material[] sharedMaterials = new Material[1]; public Material sharedMaterial { get => sharedMaterials[0]; set => sharedMaterials = new[] { value }; } public Material material { get => sharedMaterial; set => sharedMaterial = value; }
        public ShadowCastingMode shadowCastingMode; public bool receiveShadows; public LightProbeUsage lightProbeUsage; public ReflectionProbeUsage reflectionProbeUsage; public MaterialPropertyBlock block; public void SetPropertyBlock(MaterialPropertyBlock b) => block = b.Copy(); public void GetPropertyBlock(MaterialPropertyBlock b) { } public Bounds bounds => GetComponent<MeshFilter>().sharedMesh.bounds; public int sortingOrder; public bool allowOcclusionWhenDynamic; public MotionVectorGenerationMode motionVectorGenerationMode;
    }
    public enum MotionVectorGenerationMode { ForceNoMotion, Camera, Object }
    public class MeshRenderer : Renderer { }
    public enum LightType { Directional } public class Light : Behaviour { public LightType type; public float intensity; public Color color; public LightShadows shadows; } public enum LightShadows { None, Soft }
    public enum CameraClearFlags { SolidColor, Skybox }
    public class Camera : Behaviour
    {
        public static Camera main => World.Objects.SelectMany(g => g.comps).OfType<Camera>().FirstOrDefault();
        public float fieldOfView = 60, nearClipPlane = .3f, farClipPlane = 1000, orthographicSize = 5; public bool orthographic, allowHDR, allowMSAA; public Color backgroundColor; public CameraClearFlags clearFlags; public float aspect { get => (float)Screen.width / Screen.height; set { } } public int cullingMask; public int pixelHeight => Screen.height; public int pixelWidth => Screen.width; public Rect pixelRect => new Rect(0, 0, Screen.width, Screen.height);
        public Matrix4x4 projectionMatrix { get { float f = 1 / MathF.Tan(fieldOfView * Mathf.Deg2Rad / 2), n = nearClipPlane, q = farClipPlane; var m = default(Matrix4x4); m.m00 = f / aspect; m.m11 = f; m.m22 = -(q + n) / (q - n); m.m23 = -2 * q * n / (q - n); m.m32 = -1; return m; } set { } }
        public Matrix4x4 worldToCameraMatrix { get { var t = transform; return Matrix4x4.Scale(new Vector3(1, 1, -1)) * Matrix4x4.TRS(t.position, t.rotation, Vector3.one).inverse; } }
        public Ray ScreenPointToRay(Vector3 p) => ViewportPointToRay(new Vector3(p.x / Screen.width, p.y / Screen.height, 0));
        public Ray ViewportPointToRay(Vector3 p) { float t = MathF.Tan(fieldOfView * Mathf.Deg2Rad / 2); return new Ray(transform.position, transform.rotation * new Vector3((p.x * 2 - 1) * t * aspect, (p.y * 2 - 1) * t, 1)); }
        public Vector3 WorldToViewportPoint(Vector3 p) { var c = projectionMatrix * worldToCameraMatrix * new Vector4(p.x, p.y, p.z, 1); return new Vector3(c.x / c.w / 2 + .5f, c.y / c.w / 2 + .5f, c.w); }
        public Vector3 WorldToScreenPoint(Vector3 p) { var v = WorldToViewportPoint(p); return new Vector3(v.x * Screen.width, v.y * Screen.height, v.z); }
    }
    public static class GeometryUtility
    {
        public static void CalculateFrustumPlanes(Camera c, Plane[] o)
        {
            var m = c.projectionMatrix * c.worldToCameraMatrix; var r3 = m.GetRow(3);
            for (int i = 0; i < 6; i++) { var r = m.GetRow(i / 2); var v = i % 2 == 0 ? r3 + r : r3 - r; float l = ((Vector3)v).magnitude; o[i] = new Plane((Vector3)v / l, v.w / l); }
        }
        public static bool TestPlanesAABB(Plane[] p, Bounds b) { foreach (var q in p) { var e = b.extents; float r = Mathf.Abs(q.normal.x) * e.x + Mathf.Abs(q.normal.y) * e.y + Mathf.Abs(q.normal.z) * e.z; if (q.GetDistanceToPoint(b.center) < -r) return false; } return true; }
    }
    public static class Time { public static float unscaledDeltaTime, deltaTime, unscaledTime, time, timeScale = 1; public static float realtimeSinceStartup => unscaledTime; public static int frameCount; internal static void Step(float d) { unscaledDeltaTime = deltaTime = d; unscaledTime += d; time = unscaledTime; frameCount++; } }
    public static class Screen { public static int width = 1280, height = 720; public static float dpi = 0; public static ScreenOrientation orientation; public static int sleepTimeout; public static Rect safeArea => new Rect(0, 0, width, height); } public enum ScreenOrientation { LandscapeLeft }
    public static class Application { public static string streamingAssetsPath, persistentDataPath = "/tmp", dataPath; public static bool isMobilePlatform = false; public static int targetFrameRate; public static bool isPlaying = true, isEditor = false; public static void Quit() { } public static RuntimePlatform platform; } public enum RuntimePlatform { WindowsPlayer, Android }
    public static class QualitySettings { public static int vSyncCount; public static int GetQualityLevel() => 1; public static int antiAliasing; }
    public static class Debug { public static void Log(object o) => Console.WriteLine(o); public static void LogWarning(object o) => Console.WriteLine("W " + o); public static void LogError(object o) => Console.WriteLine("E " + o); public static void LogException(Exception e) => Console.WriteLine("EX " + e); }
    public static class SystemInfo { public static bool SupportsTextureFormat(TextureFormat f) => true; public static int systemMemorySize = 8000; public static int processorCount = 4; public static int graphicsMemorySize = 4000; public static bool supportsInstancing = true; }
    public enum TouchPhase { Began, Moved, Stationary, Ended, Canceled } public struct Touch { public int fingerId; public Vector2 position, deltaPosition; public TouchPhase phase; }
    public enum KeyCode { Escape }
    public static class Input { public static int touchCount => 0; public static Touch GetTouch(int i) => default; public static Vector3 mousePosition => default; public static Vector2 mouseScrollDelta => default; public static bool GetMouseButton(int i) => false; public static bool GetMouseButtonDown(int i) => false; public static bool GetMouseButtonUp(int i) => false; public static bool GetKeyDown(KeyCode k) => false; }
    public struct RaycastHit { public Vector3 point, normal; public float distance; } public static class Physics { public static void SyncTransforms() { } public static bool Raycast(Ray r, out RaycastHit h, float d = 0) { h = default; return false; } }
    public class AudioClip : Object { public float length = 1; }
    public class AudioSource : Behaviour { public AudioClip clip; public float volume, spatialBlend, pitch; public bool loop, playOnAwake, mute, ignoreListenerPause; public bool isPlaying => false; public void Play() { } public void Stop() { } public void Pause() { } public void PlayOneShot(AudioClip c, float v = 1) { } }
    public class TextAsset : Object { public string text; public byte[] bytes; }
    public static class JsonUtility { static readonly System.Text.Json.JsonSerializerOptions O = new() { IncludeFields = true, PropertyNameCaseInsensitive = false, AllowTrailingCommas = true, Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() } }; public static T FromJson<T>(string s) => System.Text.Json.JsonSerializer.Deserialize<T>(s, O); public static string ToJson(object o) => ""; }
    public static class GL
    {
        public const int TRIANGLE_STRIP = 5, QUADS = 7, TRIANGLES = 4; static List<(Vector2, Vector3)> _v = new(); static Vector2 _t; static int _mode; internal static Material Pass;
        public static void PushMatrix() { } public static void PopMatrix() { } public static void LoadOrtho() { } public static void Begin(int m) { _mode = m; _v.Clear(); } public static void TexCoord2(float a, float b) => _t = new Vector2(a, b); public static void Vertex3(float a, float b, float c) => _v.Add((_t, new Vector3(a, b, c)));
        public static void End() => Gpu.I.Strip(Pass, _v); public static void Clear(bool a, bool b, Color c) { }
    }
}
namespace Unity.Collections
{
    public enum NativeArrayOptions { UninitializedMemory } public enum Allocator { Temp }
    public struct NativeArray<T> : IDisposable where T : struct { public T[] A; public int Length => A.Length; public T this[int i] { get => A[i]; set => A[i] = value; } public static void Copy(T[] s, int si, NativeArray<T> d, int di, int n) => Array.Copy(s, si, d.A, di, n); public void Dispose() { } public T[] ToArray() => (T[])A.Clone(); }
}
namespace UnityEngine.Networking
{
    public class UnityWebRequestAsyncOperation : YieldInstruction { }
    public class DownloadHandler { public byte[] data; public string text => System.Text.Encoding.UTF8.GetString(data); public string error; }
    public class UnityWebRequest : IDisposable { public enum Result { InProgress, Success, ConnectionError } public string url, error; public Result result; public DownloadHandler downloadHandler = new DownloadHandler(); public static UnityWebRequest Get(string u) => new UnityWebRequest { url = u }; public UnityWebRequestAsyncOperation SendWebRequest() { var p = url.Replace("file://", ""); if (File.Exists(p)) { downloadHandler.data = File.ReadAllBytes(p); result = Result.Success; } else { result = Result.ConnectionError; error = "missing"; } return new UnityWebRequestAsyncOperation(); } public void Dispose() { } }
}
namespace UnityEngine.EventSystems { public class EventSystem : Behaviour { public static EventSystem current => null; public bool IsPointerOverGameObject(int i = 0) => false; public void RaycastAll(PointerEventData d, List<RaycastResult> l) { } public GameObject currentSelectedGameObject => null; } public class PointerEventData { public Vector2 position; public PointerEventData(EventSystem s) { } } public struct RaycastResult { public GameObject gameObject; } }
namespace UnityEngine { public struct LOD { public float screenRelativeTransitionHeight, fadeTransitionWidth; public Renderer[] renderers; public LOD(float h, Renderer[] r) { screenRelativeTransitionHeight = h; renderers = r; fadeTransitionWidth = 0; } } public enum LODFadeMode { None, CrossFade } public class LODGroup : Component { public bool enabled; public float size; public LODFadeMode fadeMode; public bool animateCrossFading; public void SetLODs(LOD[] l) { foreach (var x in l.Skip(1)) foreach (var r in x.renderers) r.enabled = false; } public void RecalculateBounds() { } public LOD[] GetLODs() => null; public void ForceLOD(int i) { } } }

namespace UnityEngine { public class MeshCollider : Collider { public Mesh sharedMesh; public bool convex; } }
