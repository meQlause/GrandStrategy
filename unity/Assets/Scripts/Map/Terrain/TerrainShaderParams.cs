using UnityEngine;

namespace GS.Unity.Map
{
    public static class TerrainShaderParams
    {
        public const int MaterialCount = 16;

        public static void Apply(TerrainHdSettings s)
        {
            Shader.SetGlobalVector(
                "_TerrFar",
                new Vector4(s.farBlendStart, s.farBlendEnd, s.tintStrength, s.tintLumaStrength)
            );
            Shader.SetGlobalVector(
                "_TerrTint",
                new Vector4(s.tintLumaReference, s.tintChromaMin, s.tintChromaMax, s.unitsPerKitRepeat)
            );
            Shader.SetGlobalVector(
                "_TerrLook",
                new Vector4(s.saturation, s.exposure, s.aoStrength, s.detailNormalStrength)
            );
            Shader.SetGlobalVector(
                "_TerrBlend",
                new Vector4(s.heightBlendScale, s.heightBlendDepth, s.variantTaps, s.variantSharpness)
            );
            Shader.SetGlobalVector(
                "_TerrMix",
                new Vector4(s.variantNoiseScale, s.maxBlendedMaterials, s.coastRangePixels, 0f)
            );
            Shader.SetGlobalVector(
                "_TerrLines",
                new Vector4(s.borderPixels, s.selectedBorderPixels, s.riverPixels, s.lakeOpacity)
            );
            Shader.SetGlobalVector(
                "_TerrExtra",
                new Vector4(s.edgeNoiseScale, s.edgeNoiseAmp, s.detailScale, s.detailAmount)
            );
            Shader.SetGlobalFloat("_TerrSelectTint", s.selectedTint);
            PushPolitical(s);
            SeaShaderParams.Apply(s);
            TerrainStyleParams.Apply(s.style);
            PushMaterials(s.materials);
            Shader.SetGlobalTexture("_KitAlbedo", Resources.Load<Texture2DArray>("Map/Kit/kit_albedo"));
            Shader.SetGlobalTexture("_KitNormal", Resources.Load<Texture2DArray>("Map/Kit/kit_normal"));
        }

        private static void PushPolitical(TerrainHdSettings s)
        {
            Shader.SetGlobalVector(
                "_PolFill",
                new Vector4(s.politicalFillFar, s.politicalFillNear, s.politicalFadeNear, s.politicalFadeFar)
            );
            Shader.SetGlobalVector(
                "_PolShade",
                new Vector4(s.politicalLumaMin, s.politicalLumaMax, s.politicalBandPixels, s.politicalBandStrength)
            );
            Shader.SetGlobalVector(
                "_PolSoften",
                new Vector4(s.borderSmoothTexels, s.weightSmoothTexels, s.weightWarpTexels, s.sideIdTexels)
            );
            Shader.SetGlobalVector("_PolBorder", new Vector4(s.politicalBorderDarken, 0f, 0f, 0f));
            Vector4 line = ToLinear(s.politicalLineColor);
            Vector4 selected = ToLinear(s.politicalSelectedColor);
            Shader.SetGlobalVector("_PolLineColor", new Vector4(line.x, line.y, line.z, s.politicalLineAlpha));
            Shader.SetGlobalVector(
                "_PolSelected",
                new Vector4(selected.x, selected.y, selected.z, s.politicalSelectedAlpha)
            );
        }

        internal static Vector4 ToLinear(Color display)
        {
            return new Vector4(
                Mathf.GammaToLinearSpace(display.r),
                Mathf.GammaToLinearSpace(display.g),
                Mathf.GammaToLinearSpace(display.b),
                1f
            );
        }

        private static void PushMaterials(TerrainMaterialDef[] defs)
        {
            var a = new Vector4[MaterialCount];
            var b = new Vector4[MaterialCount];
            var c = new Vector4[MaterialCount];
            var d = new Vector4[MaterialCount];
            var e = new Vector4[MaterialCount];
            var f = new Vector4[MaterialCount];
            for (int i = 0; i < defs.Length && i < MaterialCount; i++)
            {
                TerrainMaterialDef m = defs[i];
                a[i] = new Vector4(m.driver, m.up0, m.up1, m.gain);
                b[i] = new Vector4(m.latUp0, m.latUp1, m.latDn0, m.latDn1);
                c[i] = new Vector4(m.slopeUp0, m.slopeUp1, m.slopeDn0, m.slopeDn1);
                d[i] = new Vector4(m.tiling, m.style, m.noiseScale, m.noiseAmp);
                e[i] = new Vector4(m.dn0, m.dn1, 0f, 0f);
                f[i] = ToLinear(m.colorMul);
            }

            Shader.SetGlobalVectorArray("_MatA", a);
            Shader.SetGlobalVectorArray("_MatB", b);
            Shader.SetGlobalVectorArray("_MatC", c);
            Shader.SetGlobalVectorArray("_MatD", d);
            Shader.SetGlobalVectorArray("_MatE", e);
            Shader.SetGlobalVectorArray("_MatF", f);
        }
    }
}
