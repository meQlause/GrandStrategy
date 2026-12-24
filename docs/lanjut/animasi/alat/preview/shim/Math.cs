using System;
using System.Runtime.InteropServices;
namespace UnityEngine
{
    [Serializable, StructLayout(LayoutKind.Sequential)]
    public struct Vector2 : IEquatable<Vector2>
    {
        public float x, y;
        public Vector2(float x, float y) { this.x = x; this.y = y; }
        public static Vector2 zero => new Vector2(0, 0); public static Vector2 one => new Vector2(1, 1);
        public static Vector2 up => new Vector2(0, 1); public static Vector2 down => new Vector2(0, -1); public static Vector2 right => new Vector2(1, 0); public static Vector2 left => new Vector2(-1, 0);
        public float magnitude => MathF.Sqrt(x * x + y * y); public float sqrMagnitude => x * x + y * y;
        public Vector2 normalized { get { float m = magnitude; return m > 1e-5f ? this / m : zero; } }
        public void Normalize() { this = normalized; }
        public float this[int i] { get => i == 0 ? x : y; set { if (i == 0) x = value; else y = value; } }
        public static float Dot(Vector2 a, Vector2 b) => a.x * b.x + a.y * b.y;
        public static float Distance(Vector2 a, Vector2 b) => (a - b).magnitude;
        public static Vector2 Lerp(Vector2 a, Vector2 b, float t) => a + (b - a) * Mathf.Clamp01(t);
        public static Vector2 LerpUnclamped(Vector2 a, Vector2 b, float t) => a + (b - a) * t;
        public static Vector2 Scale(Vector2 a, Vector2 b) => new Vector2(a.x * b.x, a.y * b.y);
        public static Vector2 Min(Vector2 a, Vector2 b) => new Vector2(Mathf.Min(a.x, b.x), Mathf.Min(a.y, b.y));
        public static Vector2 Max(Vector2 a, Vector2 b) => new Vector2(Mathf.Max(a.x, b.x), Mathf.Max(a.y, b.y));
        public static Vector2 Perpendicular(Vector2 a) => new Vector2(-a.y, a.x);
        public static Vector2 ClampMagnitude(Vector2 a, float m) => a.magnitude > m ? a.normalized * m : a;
        public static Vector2 MoveTowards(Vector2 a, Vector2 b, float d) { var v = b - a; float m = v.magnitude; return m <= d || m == 0 ? b : a + v / m * d; }
        public static float Angle(Vector2 a, Vector2 b) { float d = MathF.Sqrt(a.sqrMagnitude * b.sqrMagnitude); return d < 1e-15f ? 0 : MathF.Acos(Mathf.Clamp(Dot(a, b) / d, -1, 1)) * Mathf.Rad2Deg; }
        public static float SignedAngle(Vector2 a, Vector2 b) => Angle(a, b) * Mathf.Sign(a.x * b.y - a.y * b.x);
        public static Vector2 operator +(Vector2 a, Vector2 b) => new Vector2(a.x + b.x, a.y + b.y);
        public static Vector2 operator -(Vector2 a, Vector2 b) => new Vector2(a.x - b.x, a.y - b.y);
        public static Vector2 operator -(Vector2 a) => new Vector2(-a.x, -a.y);
        public static Vector2 operator *(Vector2 a, float b) => new Vector2(a.x * b, a.y * b);
        public static Vector2 operator *(float b, Vector2 a) => new Vector2(a.x * b, a.y * b);
        public static Vector2 operator *(Vector2 a, Vector2 b) => new Vector2(a.x * b.x, a.y * b.y);
        public static Vector2 operator /(Vector2 a, float b) => new Vector2(a.x / b, a.y / b);
        public static Vector2 operator /(Vector2 a, Vector2 b) => new Vector2(a.x / b.x, a.y / b.y);
        public static bool operator ==(Vector2 a, Vector2 b) => (a - b).sqrMagnitude < 9.99999944E-11f;
        public static bool operator !=(Vector2 a, Vector2 b) => !(a == b);
        public static implicit operator Vector2(Vector3 v) => new Vector2(v.x, v.y);
        public static implicit operator Vector3(Vector2 v) => new Vector3(v.x, v.y, 0);
        public bool Equals(Vector2 o) => x == o.x && y == o.y; public override bool Equals(object o) => o is Vector2 v && Equals(v);
        public override int GetHashCode() => x.GetHashCode() ^ (y.GetHashCode() << 2);
        public override string ToString() => $"({x:F4}, {y:F4})";
    }
    [Serializable]
    public struct Vector2Int : IEquatable<Vector2Int>
    {
        public int x, y; public Vector2Int(int x, int y) { this.x = x; this.y = y; }
        public static Vector2Int operator +(Vector2Int a, Vector2Int b) => new Vector2Int(a.x + b.x, a.y + b.y);
        public static Vector2Int operator -(Vector2Int a, Vector2Int b) => new Vector2Int(a.x - b.x, a.y - b.y);
        public static implicit operator Vector2(Vector2Int v) => new Vector2(v.x, v.y);
        public static bool operator ==(Vector2Int a, Vector2Int b) => a.x == b.x && a.y == b.y; public static bool operator !=(Vector2Int a, Vector2Int b) => !(a == b);
        public bool Equals(Vector2Int o) => this == o; public override bool Equals(object o) => o is Vector2Int v && this == v; public override int GetHashCode() => x * 73856093 ^ y * 83492791;
    }
    [Serializable, StructLayout(LayoutKind.Sequential)]
    public struct Vector3 : IEquatable<Vector3>
    {
        public float x, y, z;
        public Vector3(float x, float y, float z) { this.x = x; this.y = y; this.z = z; }
        public Vector3(float x, float y) { this.x = x; this.y = y; z = 0; }
        public static Vector3 zero => new Vector3(0, 0, 0); public static Vector3 one => new Vector3(1, 1, 1);
        public static Vector3 up => new Vector3(0, 1, 0); public static Vector3 down => new Vector3(0, -1, 0); public static Vector3 right => new Vector3(1, 0, 0); public static Vector3 left => new Vector3(-1, 0, 0);
        public static Vector3 forward => new Vector3(0, 0, 1); public static Vector3 back => new Vector3(0, 0, -1);
        public float magnitude => MathF.Sqrt(x * x + y * y + z * z); public float sqrMagnitude => x * x + y * y + z * z;
        public Vector3 normalized { get { float m = magnitude; return m > 1e-5f ? this / m : zero; } }
        public void Normalize() { this = normalized; }
        public float this[int i] { get => i == 0 ? x : i == 1 ? y : z; set { if (i == 0) x = value; else if (i == 1) y = value; else z = value; } }
        public static float Dot(Vector3 a, Vector3 b) => a.x * b.x + a.y * b.y + a.z * b.z;
        public static Vector3 Cross(Vector3 a, Vector3 b) => new Vector3(a.y * b.z - a.z * b.y, a.z * b.x - a.x * b.z, a.x * b.y - a.y * b.x);
        public static float Distance(Vector3 a, Vector3 b) => (a - b).magnitude;
        public static Vector3 Lerp(Vector3 a, Vector3 b, float t) => a + (b - a) * Mathf.Clamp01(t);
        public static Vector3 LerpUnclamped(Vector3 a, Vector3 b, float t) => a + (b - a) * t;
        public static Vector3 Scale(Vector3 a, Vector3 b) => new Vector3(a.x * b.x, a.y * b.y, a.z * b.z);
        public static Vector3 Min(Vector3 a, Vector3 b) => new Vector3(Mathf.Min(a.x, b.x), Mathf.Min(a.y, b.y), Mathf.Min(a.z, b.z));
        public static Vector3 Max(Vector3 a, Vector3 b) => new Vector3(Mathf.Max(a.x, b.x), Mathf.Max(a.y, b.y), Mathf.Max(a.z, b.z));
        public static Vector3 Normalize(Vector3 a) => a.normalized;
        public static Vector3 ProjectOnPlane(Vector3 v, Vector3 n) => v - n * (Dot(v, n) / Mathf.Max(1e-12f, Dot(n, n)));
        public static Vector3 operator +(Vector3 a, Vector3 b) => new Vector3(a.x + b.x, a.y + b.y, a.z + b.z);
        public static Vector3 operator -(Vector3 a, Vector3 b) => new Vector3(a.x - b.x, a.y - b.y, a.z - b.z);
        public static Vector3 operator -(Vector3 a) => new Vector3(-a.x, -a.y, -a.z);
        public static Vector3 operator *(Vector3 a, float b) => new Vector3(a.x * b, a.y * b, a.z * b);
        public static Vector3 operator *(float b, Vector3 a) => a * b;
        public static Vector3 operator /(Vector3 a, float b) => new Vector3(a.x / b, a.y / b, a.z / b);
        public static bool operator ==(Vector3 a, Vector3 b) => (a - b).sqrMagnitude < 9.99999944E-11f; public static bool operator !=(Vector3 a, Vector3 b) => !(a == b);
        public bool Equals(Vector3 o) => x == o.x && y == o.y && z == o.z; public override bool Equals(object o) => o is Vector3 v && Equals(v);
        public override int GetHashCode() => x.GetHashCode() ^ (y.GetHashCode() << 2) ^ (z.GetHashCode() >> 2);
        public override string ToString() => $"({x:F4}, {y:F4}, {z:F4})";
    }
    [Serializable, StructLayout(LayoutKind.Sequential)]
    public struct Vector4 : IEquatable<Vector4>
    {
        public float x, y, z, w;
        public Vector4(float x, float y, float z, float w) { this.x = x; this.y = y; this.z = z; this.w = w; }
        public Vector4(float x, float y, float z) : this(x, y, z, 0) { }
        public Vector4(float x, float y) : this(x, y, 0, 0) { }
        public static Vector4 zero => default; public static Vector4 one => new Vector4(1, 1, 1, 1);
        public float this[int i] { get => i == 0 ? x : i == 1 ? y : i == 2 ? z : w; set { if (i == 0) x = value; else if (i == 1) y = value; else if (i == 2) z = value; else w = value; } }
        public static float Dot(Vector4 a, Vector4 b) => a.x * b.x + a.y * b.y + a.z * b.z + a.w * b.w;
        public float sqrMagnitude => Dot(this, this); public float magnitude => MathF.Sqrt(sqrMagnitude);
        public static Vector4 Lerp(Vector4 a, Vector4 b, float t) => a + (b - a) * Mathf.Clamp01(t);
        public static Vector4 operator +(Vector4 a, Vector4 b) => new Vector4(a.x + b.x, a.y + b.y, a.z + b.z, a.w + b.w);
        public static Vector4 operator -(Vector4 a, Vector4 b) => new Vector4(a.x - b.x, a.y - b.y, a.z - b.z, a.w - b.w);
        public static Vector4 operator *(Vector4 a, float b) => new Vector4(a.x * b, a.y * b, a.z * b, a.w * b);
        public static Vector4 operator *(float b, Vector4 a) => a * b;
        public static Vector4 operator /(Vector4 a, float b) => a * (1f / b);
        public static bool operator ==(Vector4 a, Vector4 b) => (a - b).sqrMagnitude < 9.99999944E-11f; public static bool operator !=(Vector4 a, Vector4 b) => !(a == b);
        public static implicit operator Vector4(Vector3 v) => new Vector4(v.x, v.y, v.z, 0); public static implicit operator Vector3(Vector4 v) => new Vector3(v.x, v.y, v.z);
        public static implicit operator Vector4(Vector2 v) => new Vector4(v.x, v.y, 0, 0); public static implicit operator Vector2(Vector4 v) => new Vector2(v.x, v.y);
        public bool Equals(Vector4 o) => x == o.x && y == o.y && z == o.z && w == o.w; public override bool Equals(object o) => o is Vector4 v && Equals(v); public override int GetHashCode() => HashCode.Combine(x, y, z, w);
    }
    [Serializable, StructLayout(LayoutKind.Sequential)]
    public struct Color : IEquatable<Color>
    {
        public float r, g, b, a;
        public Color(float r, float g, float b, float a) { this.r = r; this.g = g; this.b = b; this.a = a; }
        public Color(float r, float g, float b) : this(r, g, b, 1) { }
        public static Color white => new Color(1, 1, 1); public static Color black => new Color(0, 0, 0); public static Color red => new Color(1, 0, 0); public static Color green => new Color(0, 1, 0); public static Color blue => new Color(0, 0, 1); public static Color gray => new Color(.5f, .5f, .5f); public static Color grey => gray; public static Color clear => default; public static Color yellow => new Color(1, 0.92f, 0.016f);
        public static Color Lerp(Color a, Color b, float t) { t = Mathf.Clamp01(t); return new Color(a.r + (b.r - a.r) * t, a.g + (b.g - a.g) * t, a.b + (b.b - a.b) * t, a.a + (b.a - a.a) * t); }
        static float L(float c) => c <= 0.04045f ? c / 12.92f : MathF.Pow((c + 0.055f) / 1.055f, 2.4f);
        static float G(float c) => c <= 0.0031308f ? c * 12.92f : 1.055f * MathF.Pow(c, 1 / 2.4f) - 0.055f;
        public Color linear => new Color(L(r), L(g), L(b), a); public Color gamma => new Color(G(r), G(g), G(b), a);
        public float grayscale => 0.299f * r + 0.587f * g + 0.114f * b; public float maxColorComponent => Mathf.Max(r, g, b);
        public static Color operator *(Color a, float b) => new Color(a.r * b, a.g * b, a.b * b, a.a * b); public static Color operator *(Color a, Color b) => new Color(a.r * b.r, a.g * b.g, a.b * b.b, a.a * b.a);
        public static Color operator +(Color a, Color b) => new Color(a.r + b.r, a.g + b.g, a.b + b.b, a.a + b.a);
        public static implicit operator Vector4(Color c) => new Vector4(c.r, c.g, c.b, c.a); public static implicit operator Color(Vector4 c) => new Color(c.x, c.y, c.z, c.w);
        public static bool operator ==(Color a, Color b) => (Vector4)a == (Vector4)b; public static bool operator !=(Color a, Color b) => !(a == b);
        public bool Equals(Color o) => r == o.r && g == o.g && b == o.b && a == o.a; public override bool Equals(object o) => o is Color c && Equals(c); public override int GetHashCode() => HashCode.Combine(r, g, b, a);
        public static void RGBToHSV(Color c, out float h, out float s, out float v) { v = c.maxColorComponent; float m = Mathf.Min(c.r, c.g, c.b), d = v - m; s = v > 0 ? d / v : 0; h = d == 0 ? 0 : v == c.r ? ((c.g - c.b) / d + 6) % 6 / 6 : v == c.g ? ((c.b - c.r) / d + 2) / 6 : ((c.r - c.g) / d + 4) / 6; }
        public static Color HSVToRGB(float h, float s, float v) { float f(float n) { float k = (n + h * 6) % 6; return v - v * s * MathF.Max(0, MathF.Min(MathF.Min(k, 4 - k), 1)); } return new Color(f(5), f(3), f(1)); }
    }
    [Serializable, StructLayout(LayoutKind.Sequential)]
    public struct Color32
    {
        public byte r, g, b, a; public Color32(byte r, byte g, byte b, byte a) { this.r = r; this.g = g; this.b = b; this.a = a; }
        public static implicit operator Color32(Color c) => new Color32((byte)MathF.Round(Mathf.Clamp01(c.r) * 255), (byte)MathF.Round(Mathf.Clamp01(c.g) * 255), (byte)MathF.Round(Mathf.Clamp01(c.b) * 255), (byte)MathF.Round(Mathf.Clamp01(c.a) * 255));
        public static implicit operator Color(Color32 c) => new Color(c.r / 255f, c.g / 255f, c.b / 255f, c.a / 255f);
        public static Color32 Lerp(Color32 a, Color32 b, float t) => Color.Lerp(a, b, t);
    }
    public static class ColorUtility
    {
        public static bool TryParseHtmlString(string s, out Color c)
        {
            c = Color.white; if (string.IsNullOrEmpty(s) || s[0] != '#' || s.Length < 7) return false;
            int P(int i) => Convert.ToInt32(s.Substring(i, 2), 16); c = new Color(P(1) / 255f, P(3) / 255f, P(5) / 255f, s.Length >= 9 ? P(7) / 255f : 1f); return true;
        }
        public static string ToHtmlStringRGB(Color c) { Color32 q = c; return $"{q.r:X2}{q.g:X2}{q.b:X2}"; }
    }
    [Serializable]
    public struct Rect : IEquatable<Rect>
    {
        public float x, y, width, height;
        public Rect(float x, float y, float w, float h) { this.x = x; this.y = y; width = w; height = h; }
        public Rect(Vector2 p, Vector2 s) : this(p.x, p.y, s.x, s.y) { }
        public static Rect MinMaxRect(float a, float b, float c, float d) => new Rect(a, b, c - a, d - b);
        public float xMin { get => x; set { width += x - value; x = value; } } public float yMin { get => y; set { height += y - value; y = value; } }
        public float xMax { get => x + width; set => width = value - x; } public float yMax { get => y + height; set => height = value - y; }
        public Vector2 min { get => new Vector2(xMin, yMin); set { xMin = value.x; yMin = value.y; } } public Vector2 max { get => new Vector2(xMax, yMax); set { xMax = value.x; yMax = value.y; } }
        public Vector2 center { get => new Vector2(x + width / 2, y + height / 2); set { x = value.x - width / 2; y = value.y - height / 2; } }
        public Vector2 size { get => new Vector2(width, height); set { width = value.x; height = value.y; } } public Vector2 position { get => new Vector2(x, y); set { x = value.x; y = value.y; } }
        public bool Contains(Vector2 p) => p.x >= xMin && p.x < xMax && p.y >= yMin && p.y < yMax;
        public bool Overlaps(Rect o) => o.xMax > xMin && o.xMin < xMax && o.yMax > yMin && o.yMin < yMax;
        public bool Equals(Rect o) => x == o.x && y == o.y && width == o.width && height == o.height; public override bool Equals(object o) => o is Rect r && Equals(r); public override int GetHashCode() => HashCode.Combine(x, y, width, height);
        public static bool operator ==(Rect a, Rect b) => a.Equals(b); public static bool operator !=(Rect a, Rect b) => !a.Equals(b);
        public override string ToString() => $"({x},{y},{width},{height})";
    }
    [Serializable]
    public struct Bounds
    {
        Vector3 c, e; public Bounds(Vector3 center, Vector3 size) { c = center; e = size * 0.5f; }
        public Vector3 center { get => c; set => c = value; } public Vector3 extents { get => e; set => e = value; } public Vector3 size { get => e * 2; set => e = value * 0.5f; }
        public Vector3 min { get => c - e; set => SetMinMax(value, max); } public Vector3 max { get => c + e; set => SetMinMax(min, value); }
        public void SetMinMax(Vector3 a, Vector3 b) { e = (b - a) * 0.5f; c = a + e; }
        public void Encapsulate(Vector3 p) => SetMinMax(Vector3.Min(min, p), Vector3.Max(max, p));
        public void Encapsulate(Bounds b) { Encapsulate(b.min); Encapsulate(b.max); }
        public void Expand(float a) => e += Vector3.one * (a * 0.5f); public void Expand(Vector3 a) => e += a * 0.5f;
        public bool Contains(Vector3 p) { var a = min; var b = max; return p.x >= a.x && p.x <= b.x && p.y >= a.y && p.y <= b.y && p.z >= a.z && p.z <= b.z; }
        public float SqrDistance(Vector3 p) { var a = Vector3.Max(Vector3.Max(min - p, p - max), Vector3.zero); return a.sqrMagnitude; }
        public bool Intersects(Bounds b) => min.x <= b.max.x && max.x >= b.min.x && min.y <= b.max.y && max.y >= b.min.y && min.z <= b.max.z && max.z >= b.min.z;
    }
    [StructLayout(LayoutKind.Sequential)]
    public struct Quaternion
    {
        public float x, y, z, w; public Quaternion(float x, float y, float z, float w) { this.x = x; this.y = y; this.z = z; this.w = w; }
        public static Quaternion identity => new Quaternion(0, 0, 0, 1);
        public static Quaternion AngleAxis(float deg, Vector3 a) { a = a.normalized; float h = deg * Mathf.Deg2Rad / 2, s = MathF.Sin(h); return new Quaternion(a.x * s, a.y * s, a.z * s, MathF.Cos(h)); }
        public static Quaternion Euler(float x, float y, float z) => AngleAxis(y, Vector3.up) * AngleAxis(x, Vector3.right) * AngleAxis(z, Vector3.forward);
        public static Quaternion Euler(Vector3 v) => Euler(v.x, v.y, v.z);
        public static Quaternion operator *(Quaternion a, Quaternion b) => new Quaternion(a.w * b.x + a.x * b.w + a.y * b.z - a.z * b.y, a.w * b.y + a.y * b.w + a.z * b.x - a.x * b.z, a.w * b.z + a.z * b.w + a.x * b.y - a.y * b.x, a.w * b.w - a.x * b.x - a.y * b.y - a.z * b.z);
        public static Vector3 operator *(Quaternion q, Vector3 v) { var u = new Vector3(q.x, q.y, q.z); var t = Vector3.Cross(u, v) * 2; return v + t * q.w + Vector3.Cross(u, t); }
        public static Quaternion LookRotation(Vector3 f) => LookRotation(f, Vector3.up);
        public static Quaternion LookRotation(Vector3 f, Vector3 up)
        {
            f = f.normalized; var r = Vector3.Cross(up, f).normalized; if (r.sqrMagnitude < 1e-6f) r = Vector3.right; var u = Vector3.Cross(f, r);
            float m00 = r.x, m01 = u.x, m02 = f.x, m10 = r.y, m11 = u.y, m12 = f.y, m20 = r.z, m21 = u.z, m22 = f.z; float t = m00 + m11 + m22; Quaternion q;
            if (t > 0) { float s = MathF.Sqrt(t + 1) * 2; q = new Quaternion((m21 - m12) / s, (m02 - m20) / s, (m10 - m01) / s, s / 4); }
            else if (m00 > m11 && m00 > m22) { float s = MathF.Sqrt(1 + m00 - m11 - m22) * 2; q = new Quaternion(s / 4, (m01 + m10) / s, (m02 + m20) / s, (m21 - m12) / s); }
            else if (m11 > m22) { float s = MathF.Sqrt(1 + m11 - m00 - m22) * 2; q = new Quaternion((m01 + m10) / s, s / 4, (m12 + m21) / s, (m02 - m20) / s); }
            else { float s = MathF.Sqrt(1 + m22 - m00 - m11) * 2; q = new Quaternion((m02 + m20) / s, (m12 + m21) / s, s / 4, (m10 - m01) / s); }
            return q;
        }
        public static Quaternion FromToRotation(Vector3 a, Vector3 b) { a = a.normalized; b = b.normalized; float d = Vector3.Dot(a, b); if (d < -0.9999f) return AngleAxis(180, Mathf.Abs(a.x) < .9f ? Vector3.Cross(a, Vector3.right) : Vector3.Cross(a, Vector3.up)); var c = Vector3.Cross(a, b); var q = new Quaternion(c.x, c.y, c.z, 1 + d); float m = MathF.Sqrt(q.x * q.x + q.y * q.y + q.z * q.z + q.w * q.w); return new Quaternion(q.x / m, q.y / m, q.z / m, q.w / m); }
        public static Quaternion Inverse(Quaternion q) => new Quaternion(-q.x, -q.y, -q.z, q.w);
        public static Quaternion Slerp(Quaternion a, Quaternion b, float t) { float d = a.x * b.x + a.y * b.y + a.z * b.z + a.w * b.w; float s = d < 0 ? -1 : 1; t = Mathf.Clamp01(t); var q = new Quaternion(a.x + (b.x * s - a.x) * t, a.y + (b.y * s - a.y) * t, a.z + (b.z * s - a.z) * t, a.w + (b.w * s - a.w) * t); float m = MathF.Sqrt(q.x * q.x + q.y * q.y + q.z * q.z + q.w * q.w); return new Quaternion(q.x / m, q.y / m, q.z / m, q.w / m); }
    }
    [StructLayout(LayoutKind.Sequential)]
    public struct Matrix4x4 : IEquatable<Matrix4x4>
    {
        public float m00, m10, m20, m30, m01, m11, m21, m31, m02, m12, m22, m32, m03, m13, m23, m33;
        public static Matrix4x4 identity { get { var m = default(Matrix4x4); m.m00 = m.m11 = m.m22 = m.m33 = 1; return m; } }
        public static Matrix4x4 zero => default;
        unsafe float G(int r, int c) { fixed (float* p = &m00) return p[c * 4 + r]; }
        unsafe void S(int r, int c, float v) { fixed (float* p = &m00) p[c * 4 + r] = v; }
        public float this[int r, int c] { get => G(r, c); set => S(r, c, value); }
        public Vector4 GetColumn(int c) => new Vector4(G(0, c), G(1, c), G(2, c), G(3, c)); public Vector4 GetRow(int r) => new Vector4(G(r, 0), G(r, 1), G(r, 2), G(r, 3));
        public void SetColumn(int c, Vector4 v) { S(0, c, v.x); S(1, c, v.y); S(2, c, v.z); S(3, c, v.w); }
        public static Matrix4x4 operator *(Matrix4x4 a, Matrix4x4 b) { var r = default(Matrix4x4); for (int i = 0; i < 4; i++) for (int j = 0; j < 4; j++) r.S(i, j, a.G(i, 0) * b.G(0, j) + a.G(i, 1) * b.G(1, j) + a.G(i, 2) * b.G(2, j) + a.G(i, 3) * b.G(3, j)); return r; }
        public static Vector4 operator *(Matrix4x4 a, Vector4 v) => new Vector4(a.m00 * v.x + a.m01 * v.y + a.m02 * v.z + a.m03 * v.w, a.m10 * v.x + a.m11 * v.y + a.m12 * v.z + a.m13 * v.w, a.m20 * v.x + a.m21 * v.y + a.m22 * v.z + a.m23 * v.w, a.m30 * v.x + a.m31 * v.y + a.m32 * v.z + a.m33 * v.w);
        public Vector3 MultiplyPoint3x4(Vector3 v) => new Vector3(m00 * v.x + m01 * v.y + m02 * v.z + m03, m10 * v.x + m11 * v.y + m12 * v.z + m13, m20 * v.x + m21 * v.y + m22 * v.z + m23);
        public Vector3 MultiplyPoint(Vector3 v) { var q = this * new Vector4(v.x, v.y, v.z, 1); return new Vector3(q.x / q.w, q.y / q.w, q.z / q.w); }
        public Vector3 MultiplyVector(Vector3 v) => new Vector3(m00 * v.x + m01 * v.y + m02 * v.z, m10 * v.x + m11 * v.y + m12 * v.z, m20 * v.x + m21 * v.y + m22 * v.z);
        public static Matrix4x4 Translate(Vector3 v) { var m = identity; m.m03 = v.x; m.m13 = v.y; m.m23 = v.z; return m; }
        public static Matrix4x4 Scale(Vector3 v) { var m = identity; m.m00 = v.x; m.m11 = v.y; m.m22 = v.z; return m; }
        public static Matrix4x4 Rotate(Quaternion q) { var m = identity; var x = q * Vector3.right; var y = q * Vector3.up; var z = q * Vector3.forward; m.SetColumn(0, x); m.SetColumn(1, y); m.SetColumn(2, z); return m; }
        public static Matrix4x4 TRS(Vector3 p, Quaternion q, Vector3 s) => Translate(p) * Rotate(q) * Scale(s);
        public Vector3 lossyScale => new Vector3(((Vector3)GetColumn(0)).magnitude, ((Vector3)GetColumn(1)).magnitude, ((Vector3)GetColumn(2)).magnitude);
        public float determinant { get { var a = MultiplyVector(Vector3.right); var b = MultiplyVector(Vector3.up); var c = MultiplyVector(Vector3.forward); return Vector3.Dot(Vector3.Cross(a, b), c); } }
        public Matrix4x4 inverse { get { System.Numerics.Matrix4x4 n = new(m00, m01, m02, m03, m10, m11, m12, m13, m20, m21, m22, m23, m30, m31, m32, m33); System.Numerics.Matrix4x4.Invert(n, out var i); return new Matrix4x4 { m00 = i.M11, m01 = i.M12, m02 = i.M13, m03 = i.M14, m10 = i.M21, m11 = i.M22, m12 = i.M23, m13 = i.M24, m20 = i.M31, m21 = i.M32, m22 = i.M33, m23 = i.M34, m30 = i.M41, m31 = i.M42, m32 = i.M43, m33 = i.M44 }; } }
        public bool Equals(Matrix4x4 o) { for (int i = 0; i < 4; i++) for (int j = 0; j < 4; j++) if (G(i, j) != o.G(i, j)) return false; return true; }
    }
    public struct Plane
    {
        public Vector3 normal { get; set; } public float distance { get; set; } public Plane(Vector3 n, float d) { normal = n; distance = d; } public Plane(Vector3 n, Vector3 p) { normal = n.normalized; distance = -Vector3.Dot(normal, p); }
        public float GetDistanceToPoint(Vector3 p) => Vector3.Dot(normal, p) + distance;
        public bool Raycast(Ray r, out float e) { float d = Vector3.Dot(r.direction, normal), n = -Vector3.Dot(r.origin, normal) - distance; e = 0; if (Mathf.Abs(d) < 1e-6f) return false; e = n / d; return e > 0; }
    }
    public struct Ray { public Vector3 origin, direction; public Ray(Vector3 o, Vector3 d) { origin = o; direction = d.normalized; } public Vector3 GetPoint(float t) => origin + direction * t; }
    public static class Mathf
    {
        public const float PI = MathF.PI, Deg2Rad = PI / 180, Rad2Deg = 180 / PI, Infinity = float.PositiveInfinity, NegativeInfinity = float.NegativeInfinity, Epsilon = 1.401298E-45f;
        public static float Sin(float a) => MathF.Sin(a); public static float Cos(float a) => MathF.Cos(a); public static float Tan(float a) => MathF.Tan(a); public static float Asin(float a) => MathF.Asin(a); public static float Acos(float a) => MathF.Acos(a); public static float Atan(float a) => MathF.Atan(a); public static float Atan2(float a, float b) => MathF.Atan2(a, b);
        public static float Sqrt(float a) => MathF.Sqrt(a); public static float Abs(float a) => MathF.Abs(a); public static int Abs(int a) => Math.Abs(a); public static float Pow(float a, float b) => MathF.Pow(a, b); public static float Exp(float a) => MathF.Exp(a); public static float Log(float a) => MathF.Log(a); public static float Log(float a, float b) => MathF.Log(a) / MathF.Log(b); public static float Log10(float a) => MathF.Log10(a);
        public static float Min(float a, float b) => a < b ? a : b; public static float Max(float a, float b) => a > b ? a : b; public static int Min(int a, int b) => Math.Min(a, b); public static int Max(int a, int b) => Math.Max(a, b);
        public static float Min(params float[] v) { float r = v[0]; foreach (var q in v) r = Min(r, q); return r; } public static float Max(params float[] v) { float r = v[0]; foreach (var q in v) r = Max(r, q); return r; }
        public static int Max(params int[] v) { int r = v[0]; foreach (var q in v) r = Max(r, q); return r; } public static int Min(params int[] v) { int r = v[0]; foreach (var q in v) r = Min(r, q); return r; }
        public static float Ceil(float a) => MathF.Ceiling(a); public static float Floor(float a) => MathF.Floor(a); public static float Round(float a) => MathF.Round(a); public static int CeilToInt(float a) => (int)MathF.Ceiling(a); public static int FloorToInt(float a) => (int)MathF.Floor(a); public static int RoundToInt(float a) => (int)MathF.Round(a);
        public static float Sign(float a) => a >= 0 ? 1 : -1; public static float Clamp(float v, float a, float b) => v < a ? a : v > b ? b : v; public static int Clamp(int v, int a, int b) => v < a ? a : v > b ? b : v; public static float Clamp01(float v) => v < 0 ? 0 : v > 1 ? 1 : v;
        public static float Lerp(float a, float b, float t) => a + (b - a) * Clamp01(t); public static float LerpUnclamped(float a, float b, float t) => a + (b - a) * t; public static float InverseLerp(float a, float b, float v) => a != b ? Clamp01((v - a) / (b - a)) : 0;
        public static float SmoothStep(float a, float b, float t) { t = Clamp01(t); t = -2 * t * t * t + 3 * t * t; return b * t + a * (1 - t); }
        public static float MoveTowards(float a, float b, float d) => Abs(b - a) <= d ? b : a + Sign(b - a) * d; public static float Repeat(float t, float l) => Clamp(t - Floor(t / l) * l, 0, l); public static float PingPong(float t, float l) { t = Repeat(t, l * 2); return l - Abs(t - l); }
        public static float DeltaAngle(float a, float b) { float d = Repeat(b - a, 360); return d > 180 ? d - 360 : d; } public static float LerpAngle(float a, float b, float t) => a + DeltaAngle(a, b) * Clamp01(t);
        public static bool Approximately(float a, float b) => Abs(b - a) < Max(1E-06f * Max(Abs(a), Abs(b)), Epsilon * 8); public static bool IsPowerOfTwo(int v) => (v & (v - 1)) == 0; public static int NextPowerOfTwo(int v) { int r = 1; while (r < v) r <<= 1; return r; }
        public static float GammaToLinearSpace(float c) => c <= 0.04045f ? c / 12.92f : MathF.Pow((c + 0.055f) / 1.055f, 2.4f); public static float LinearToGammaSpace(float c) => c <= 0.0031308f ? c * 12.92f : 1.055f * MathF.Pow(c, 1 / 2.4f) - 0.055f; public static ushort FloatToHalf(float f) => BitConverter.HalfToUInt16Bits((Half)f); public static float PerlinNoise(float x, float y) => 0.5f;
    }
    public static class Random
    {
        static System.Random _r = new System.Random(7); public static void InitState(int s) => _r = new System.Random(s);
        public static float value => (float)_r.NextDouble(); public static float Range(float a, float b) => a + (b - a) * value; public static int Range(int a, int b) => b <= a ? a : _r.Next(a, b);
        public static Vector3 insideUnitSphere { get { while (true) { var v = new Vector3(Range(-1f, 1f), Range(-1f, 1f), Range(-1f, 1f)); if (v.sqrMagnitude <= 1) return v; } } }
        public static Vector3 onUnitSphere => insideUnitSphere.normalized;
        public static Vector2 insideUnitCircle { get { while (true) { var v = new Vector2(Range(-1f, 1f), Range(-1f, 1f)); if (v.sqrMagnitude <= 1) return v; } } }
        public static Quaternion rotation => Quaternion.identity;
    }
}
