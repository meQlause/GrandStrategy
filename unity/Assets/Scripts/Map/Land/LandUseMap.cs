using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class LandUseMap
    {
        private const int Rows = 2;
        private const int Lines = 3;

        private readonly LandLookConfig _look;
        private readonly Material _material;
        private readonly Texture2D _table;
        private readonly Vector4[] _limits;
        private readonly float[] _ruins;
        private readonly RenderTexture[] _pages = new RenderTexture[2];
        private int _front;
        private int _strip = -1;

        public LandUseMap(LandGrowthPlan plan, WarGrid grid, LandLookConfig look)
        {
            _look = look;
            _material = new Material(Resources.Load<Shader>("Map/AtlasLandUse"));
            int seats = plan.Seats.List.Count + 1;
            _limits = new Vector4[seats];
            _ruins = new float[seats];
            _table = Create(new Vector2Int(seats, Rows), TextureFormat.RGBAFloat, FilterMode.Point);
            Texture2D order = Create(new Vector2Int(grid.Width, grid.Height), TextureFormat.R16, FilterMode.Bilinear);
            Texture2D seat = Create(new Vector2Int(grid.Width, grid.Height), TextureFormat.R16, FilterMode.Point);
            Fill(order, plan.Costs);
            Fill(seat, plan.Seats.Cells);
            for (int page = 0; page < _pages.Length; page++)
            {
                _pages[page] = CreatePage(grid);
            }

            _material.SetTexture("_OrderTex", order);
            _material.SetTexture("_SeatTex", seat);
            _material.SetTexture("_LimitTex", _table);
            _material.SetVector("_LandGrid", new Vector4(grid.Width, grid.Height, seats, look.blurCells));
            _material.SetVector("_LandSoft", new Vector4(look.softCost, look.edgeNoise, look.noiseScale, 0f));
            var levels = new Vector4(look.suburbLow, look.suburbHigh, look.coreLift, look.ruinFade);
            _material.SetVector("_LandLevels", levels);
            Shader.SetGlobalVector("_LandLook", new Vector4(look.parkShare, look.parkScale, look.cropGain, 0f));
        }

        public bool IsBusy => _strip >= 0;

        public Vector4 LimitsAt(int seat) => _limits[seat];

        public float Put(int seat, Vector4 limits, float ruin)
        {
            Vector4 shift = limits - _limits[seat];
            float moved = Mathf.Max(Mathf.Abs(shift.x), Mathf.Abs(shift.y), Mathf.Abs(shift.z), Mathf.Abs(shift.w));
            moved = Mathf.Max(moved, Mathf.Abs(ruin - _ruins[seat]));
            if (moved >= _look.minShift)
            {
                _limits[seat] = limits;
                _ruins[seat] = ruin;
            }

            return moved;
        }

        public void Begin()
        {
            for (int seat = 0; seat < _limits.Length; seat++)
            {
                Vector4 limits = _limits[seat];
                _table.SetPixel(seat, 0, new Color(limits.x, limits.y, limits.z, limits.w));
                _table.SetPixel(seat, 1, new Color(_ruins[seat], 0f, 0f, 0f));
            }

            _table.Apply(false);
            _strip = 0;
        }

        public void Step()
        {
            RenderTexture back = _pages[1 - _front];
            RenderTexture previous = RenderTexture.active;
            RenderTexture.active = back;
            GL.PushMatrix();
            GL.LoadOrtho();
            _material.SetPass(0);
            DrawStrip((float)_strip / _look.stripCount, (_strip + 1f) / _look.stripCount);
            GL.PopMatrix();
            RenderTexture.active = previous;
            _strip++;
            if (_strip == _look.stripCount)
            {
                _strip = -1;
                _front = 1 - _front;
                Shader.SetGlobalTexture("_LandUseTex", _pages[_front]);
                Shader.SetGlobalFloat("_LandUseOn", 1f);
            }
        }

        public void Close()
        {
            Shader.SetGlobalFloat("_LandUseOn", 0f);
            foreach (RenderTexture page in _pages)
            {
                page.Release();
            }
        }

        private static void DrawStrip(float low, float high)
        {
            GL.Begin(GL.TRIANGLE_STRIP);
            for (int line = 0; line <= Lines; line++)
            {
                float side = line % 2;
                float rise = line / 2 == 0 ? low : high;
                GL.TexCoord2(side, rise);
                GL.Vertex3(side, rise, 0f);
            }

            GL.End();
        }

        private static void Fill(Texture2D texture, ushort[] values)
        {
            texture.SetPixelData(values, 0);
            texture.Apply(false, true);
        }

        private static Texture2D Create(Vector2Int size, TextureFormat format, FilterMode filter)
        {
            return new Texture2D(size.x, size.y, format, false, true)
            {
                filterMode = filter,
                wrapMode = TextureWrapMode.Clamp,
            };
        }

        private static RenderTexture CreatePage(WarGrid grid)
        {
            var linear = RenderTextureReadWrite.Linear;
            var page = new RenderTexture(grid.Width, grid.Height, 0, RenderTextureFormat.ARGB32, linear)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
            };
            page.Create();
            return page;
        }
    }
}
