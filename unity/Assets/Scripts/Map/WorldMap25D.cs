using System;
using UnityEngine;

namespace GS.Unity.Map
{
    public enum MapOverlayMode
    {
        Politik,
        Medan,
        Stabilitas,
        Ekonomi,
        Hubungan,
        Perang,
        Kemajuan,
    }

    public sealed class WorldMap25D : MonoBehaviour
    {
        public const float MapWidth = 200f;
        public const float MapHeight = 100f;
        public const float SeaFloorY = -0.22f;
        public const float MaxLandY = 0.46f;

        private Texture2D _idTex;
        private Texture2D _depthTex;
        private Texture2D _macroTex;
        private Texture2D _climateTex;
        private Texture2D _coastSdfTex;
        private Texture2D _waterNormalTex;
        private Texture2D _foamNoiseTex;
        private MapPalette _palette;
        private CountryColors _countryColors;
        private TerrainSurface _surface;

        public WorldIdTable Table { get; private set; }
        public MapOverlayMode Mode { get; private set; } = MapOverlayMode.Politik;
        public TerrainSurface Surface => _surface;
        public LandMask Land { get; private set; }
        public CountryColors Colors => _countryColors;
        public Texture2D IdTexture => _idTex;
        public Texture2D WaterNormalTexture => _waterNormalTex;
        public Texture2D FoamNoiseTexture => _foamNoiseTex;
        public Texture2D PaletteTexture => _palette.Texture;
        public MapModeCatalog Modes { get; private set; }
        public float SelectedIndex { get; private set; }

        public void Initialize()
        {
            _macroTex = Resources.Load<Texture2D>("Map/world_z0_albedo");
            _depthTex = Resources.Load<Texture2D>("Map/world_hd_depth");
            _idTex = Resources.Load<Texture2D>("Map/world_z0_id");
            _coastSdfTex = Resources.Load<Texture2D>("Map/world_coast_sdf");
            _waterNormalTex = Resources.Load<Texture2D>("Map/water_normal");
            _foamNoiseTex = Resources.Load<Texture2D>("Map/water_foam_noise");
            _climateTex = Resources.Load<Texture2D>("Map/world_climate");
            TextAsset tableAsset = Resources.Load<TextAsset>("Map/world_id_table");
            Table = new WorldIdTable(tableAsset != null ? tableAsset.text : "{}");

            TerrainHdSettings terrain = TerrainHdSettings.Load();
            var coast = new CoastField(_coastSdfTex, terrain.coastSdfRangeUnits);
            _surface = new TerrainSurface(HdHeightLoader.LoadBundled(), new HeightMapping(terrain, coast));
            TextAsset colorAsset = Resources.Load<TextAsset>("Map/country_colors");
            _countryColors = new CountryColors(colorAsset != null ? colorAsset.text : "{}");
            Land = new LandMask(coast, _idTex);

            Modes = MapModeCatalog.Load();
            _palette = new MapPalette();
            ApplyPoliticalPalette();
            ApplyModeGlobals(Mode);
        }

        public void BindTerrainGlobals()
        {
            Shader.SetGlobalTexture("_AtlasMacroTex", _macroTex);
            Shader.SetGlobalTexture("_IdTex", _idTex);
            Shader.SetGlobalVector("_IdTexelSize", new Vector4(1f / _idTex.width, 1f / _idTex.height, 0f, 0f));
            Shader.SetGlobalTexture("_PaletteTex", _palette.Texture);
            Shader.SetGlobalTexture("_SeaDepthTex", _depthTex);
            Shader.SetGlobalTexture("_CoastSdfTex", _coastSdfTex);
            Shader.SetGlobalTexture("_ClimateTex", _climateTex);
            Shader.SetGlobalTexture("_WaterNormalTex", _waterNormalTex);
            Shader.SetGlobalTexture("_FoamNoiseTex", _foamNoiseTex);
            Shader.SetGlobalVector("_LightDir", new Vector4(0.42f, 0.82f, -0.38f, 0f));
        }

        public void SetSelected(string countryId)
        {
            if (Table == null)
            {
                return;
            }

            SelectedIndex =
                !string.IsNullOrEmpty(countryId) && Table.TryById(countryId, out WorldCountryEntry e) ? e.index : 0f;
            Shader.SetGlobalFloat("_SelectedIndex", SelectedIndex);
        }

        public void UpdatePalette(MapOverlayMode mode, Func<string, Color> colorOf)
        {
            Mode = mode;
            ApplyModeGlobals(mode);
            if (Table == null || _palette == null)
            {
                return;
            }

            if (Modes.Of(mode).hasLegend && colorOf != null)
            {
                _palette.Fill(Table, colorOf, true);
                return;
            }

            ApplyPoliticalPalette();
        }

        public int PaintSlot(string countryId) =>
            Table.TryById(countryId, out WorldCountryEntry entry)
                ? entry.index
                : _palette.GuestSlot(countryId, _countryColors.Of(countryId));

        public bool PickCountry(Ray ray, out WorldCountryEntry entry)
        {
            entry = null;
            if (_idTex == null || Table == null)
            {
                return false;
            }

            if (!TerrainRaycast.Hit(_surface, ray, out Vector3 hit))
            {
                return false;
            }

            float u = hit.x / MapWidth + 0.5f;
            float v = hit.z / MapHeight + 0.5f;
            int px = Mathf.Clamp(Mathf.FloorToInt(u * _idTex.width), 0, _idTex.width - 1);
            int py = Mathf.Clamp(Mathf.FloorToInt(v * _idTex.height), 0, _idTex.height - 1);
            Color32 sample = _idTex.GetPixel(px, py);
            int idx = sample.r + (sample.g << 8);
            return idx > 0 && Table.TryByIndex(idx, out entry);
        }

        public float SurfaceHeight(float worldX, float worldZ)
        {
            return _surface.HeightAt(worldX, worldZ);
        }

        public Vector3 SurfaceNormal(float worldX, float worldZ)
        {
            _surface.Sample(worldX, worldZ, out Vector3 normal);
            return normal;
        }

        public bool IsUnderWater(float worldX, float worldZ)
        {
            return _surface.IsUnderWater(worldX, worldZ);
        }

        public Vector3 UvToWorld(float uvX, float uvY)
        {
            float wx = (uvX - 0.5f) * MapWidth;
            float wz = (uvY - 0.5f) * MapHeight;
            return new Vector3(wx, SurfaceHeight(wx, wz), wz);
        }

        private void ApplyModeGlobals(MapOverlayMode mode)
        {
            MapModeDef def = Modes.Of(mode);
            Shader.SetGlobalFloat("_TintStrength", def.tintStrength);
            Shader.SetGlobalFloat("_PolMode", def.countryFill ? 1f : 0f);
        }

        private void ApplyPoliticalPalette()
        {
            _palette.Fill(Table, id => _countryColors.Of(id), true);
        }
    }
}
