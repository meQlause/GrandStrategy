using UnityEngine;

namespace GS.Unity.Map
{
    public static class TerrainStyleParams
    {
        public static void Apply(TerrainStyleSettings style)
        {
            PushBiome(style.biome);
            PushFields(style.fields);
            PushForest(style.forest);
            PushVillage(style.village);
            PushShade(style.shade);
            PushUrban(style.urban);
            Vector4 rock = Hex(style.rock);
            Shader.SetGlobalVector("_StyleRock", new Vector4(rock.x, rock.y, rock.z, style.rockAmount));
            Shader.SetGlobalVector(
                "_StyleLandA",
                new Vector4(style.tintMix, style.patchVariation, style.rockSlopeFrom, style.rockSlopeTo)
            );
            Shader.SetGlobalVector(
                "_StyleFade",
                new Vector4(style.fadeFromPixels, style.fadeToPixels, style.patchNoiseScale, style.fields.farBlend)
            );
            Vector4 river = Hex(style.river);
            Shader.SetGlobalVector("_StyleWater", new Vector4(river.x, river.y, river.z, style.urban.influenceLod));
        }

        private static void PushBiome(StyleBiomeColors biome)
        {
            Shader.SetGlobalVectorArray(
                "_StyleBiome",
                new[]
                {
                    Hex(biome.broadleaf),
                    Hex(biome.needle),
                    Hex(biome.crop),
                    Hex(biome.grass),
                    Hex(biome.shrub),
                    Hex(biome.bare),
                    Hex(biome.snow),
                    Hex(biome.wetland),
                }
            );
        }

        private static void PushFields(StyleFieldSettings fields)
        {
            Shader.SetGlobalVectorArray("_StyleFieldColor", HexList(fields.colors, 6));
            Vector4 hedge = Hex(fields.hedge);
            Vector4 mean = Average(fields.colors);
            Shader.SetGlobalVector(
                "_StyleFieldA",
                new Vector4(fields.hedgeAmount, fields.baseStrength, fields.amount, fields.blendBase)
            );
            Shader.SetGlobalVector(
                "_StyleFieldB",
                new Vector4(fields.cellWidth, fields.cellHeight, fields.blockSize, fields.warpAmount)
            );
            Shader.SetGlobalVector("_StyleFieldC", new Vector4(hedge.x, hedge.y, hedge.z, fields.warpFrequency));
            Shader.SetGlobalVector("_StyleFieldMean", new Vector4(mean.x, mean.y, mean.z, fields.cityBoost));
        }

        private static void PushForest(StyleForestSettings forest)
        {
            Shader.SetGlobalVector(
                "_StyleForestA",
                new Vector4(forest.thinByCity, forest.shadowOffset, forest.dotAmount, forest.floorAmount)
            );
            Shader.SetGlobalVector(
                "_StyleForestB",
                new Vector4(forest.floorFrom, forest.floorTo, forest.edgeNoise, forest.edgeNoiseScale)
            );
            Shader.SetGlobalFloat("_StyleForestCell", forest.cellSize);
            Shader.SetGlobalVector("_StyleFloor", Hex(forest.floor));
            Shader.SetGlobalVector("_StyleDot", Hex(forest.dot));
            Shader.SetGlobalVector("_StyleCanopyShadow", Hex(forest.shadow));
        }

        private static void PushVillage(StyleVillageSettings village)
        {
            Vector4 ground = Hex(village.ground);
            Shader.SetGlobalVector(
                "_StyleVillageA",
                new Vector4(village.cell, village.chance, village.radius, village.clumpCell)
            );
            Shader.SetGlobalVector(
                "_StyleVillageB",
                new Vector4(village.houseCell, village.houseFill, village.farFill, village.clumpRadius)
            );
            Shader.SetGlobalVector("_StyleVillageC", new Vector4(ground.x, ground.y, ground.z, village.groundAmount));
            Shader.SetGlobalFloat("_StyleClumpChance", village.clumpChance);
        }

        private static void PushShade(StyleShadeSettings shade)
        {
            Shader.SetGlobalVector(
                "_StyleShadeA",
                new Vector4(shade.gain, shade.aoFloor, shade.lightAmount, shade.darkAmount)
            );
            Shader.SetGlobalVector("_StyleLight", Hex(shade.light));
            Shader.SetGlobalVector("_StyleDark", Hex(shade.dark));
        }

        private static void PushUrban(StyleUrbanSettings urban)
        {
            Shader.SetGlobalVectorArray("_StyleRoof", HexList(urban.roofs, 4));
            Vector4 street = Hex(urban.street);
            Shader.SetGlobalVector(
                "_StyleUrbanA",
                new Vector4(urban.groundAmount, urban.cellSize, urban.roofAmount, urban.townFrom)
            );
            Shader.SetGlobalVector("_StyleUrbanB", new Vector4(urban.coreFrom, urban.coreTo, 0f, 0f));
            Shader.SetGlobalVector("_StyleStreet", new Vector4(street.x, street.y, street.z, urban.influenceGain));
        }

        private static Vector4 Hex(string hex)
        {
            ColorUtility.TryParseHtmlString(hex, out Color color);
            return new Vector4(color.r, color.g, color.b, 1f);
        }

        private static Vector4[] HexList(string[] hexes, int length)
        {
            var list = new Vector4[length];
            for (int index = 0; index < length; index++)
            {
                list[index] = Hex(hexes[index % hexes.Length]);
            }

            return list;
        }

        private static Vector4 Average(string[] hexes)
        {
            Vector4 sum = Vector4.zero;
            foreach (string hex in hexes)
            {
                sum += Hex(hex);
            }

            return sum / hexes.Length;
        }
    }
}
