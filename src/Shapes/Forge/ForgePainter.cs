using System;
using System.Collections.Generic;

namespace GS.Shapes
{
    internal static class ForgePainter
    {
        private const string DeepDomain = "deep";
        private const string FutureScheme = "future";

        public static ForgePaint Paint(ForgeRules rules, NationDesign nation, ForgeKind kind, float age)
        {
            ForgePalette palette = PaletteAt(rules.Ages, kind.IsMilitary, age);
            if (!kind.IsMilitary)
            {
                return new ForgePaint(palette, palette.Colors[0], palette.Colors[0]);
            }

            ForgeZone zone = rules.ZoneOf(nation.CountryId);
            ShapeColor[] today = Shift(rules.Paint, nation, Today(rules, zone, nation, kind.Domain));
            ShapeColor[] later = Pick(zone.Schemes[FutureScheme], nation.Chance(11));
            float fade = Math.Clamp(Ramp(rules.Paint, age), 0f, 1f) * rules.Paint.Future[kind.Domain];
            var colors = new List<ShapeColor>(palette.Colors) { [0] = ShapeColor.Mix(today[0], later[0], fade) };
            colors[ForgePalette.Slots - 1] = ShapeColor.Mix(palette.Colors[ForgePalette.Slots - 1], later[2], fade);
            var painted = new ForgePalette(colors, palette.Rough, palette.Metal)
            {
                Emit = palette.Emit,
                Edge = palette.Edge,
            };
            ShapeColor second = ShapeColor.Mix(today[1], later[1], fade);
            ShapeColor third = ShapeColor.Mix(today[2], ShapeColor.Mix(later[0], later[1], 0.5f), fade);
            return new ForgePaint(painted, second, third)
            {
                Pattern = zone.Patterns[(int)(nation.Chance(7) * (zone.Patterns.Count - 0.01f))],
                PatternSize = rules.Paint.Sizes[kind.Domain] * (0.8f + (0.5f * nation.Chance(5))),
                PatternStrength = 1f - (fade * (1f - rules.Paint.FuturePattern)),
                PatternSeed = nation.Chance(3) * 40f,
            };
        }

        private static float Ramp(ForgePaintRules paint, float age) =>
            (age - paint.FadeFrom) / (paint.FadeTo - paint.FadeFrom);

        private static ShapeColor[] Today(ForgeRules rules, ForgeZone zone, NationDesign nation, string domain)
        {
            return domain == DeepDomain ? rules.Paint.Deep : Pick(zone.Schemes[domain], nation.Chance(13));
        }

        private static ShapeColor[] Pick(IReadOnlyList<ShapeColor[]> schemes, float chance) =>
            schemes[(int)(chance * (schemes.Count - 0.01f))];

        private static ShapeColor[] Shift(ForgePaintRules paint, NationDesign nation, ShapeColor[] colors)
        {
            float warmth = ((nation.Chance(17) * 2f) - 1f) * paint.Warmth;
            float tone = ((nation.Chance(19) * 2f) - 1f) * paint.Tone;
            return Array.ConvertAll(colors, color => color.Shifted(warmth, tone));
        }

        private static ForgePalette PaletteAt(IReadOnlyList<ForgeAge> ages, bool isMilitary, float age)
        {
            int next = 1;
            while (next < ages.Count - 1 && ages[next].Start < age)
            {
                next++;
            }

            ForgeAge early = ages[next - 1];
            ForgeAge late = ages[next];
            float part = Math.Clamp((age - early.Start) / (late.Start - early.Start), 0f, 1f);
            return isMilitary
                ? ForgePalette.Mix(early.Military, late.Military, part)
                : ForgePalette.Mix(early.Civil, late.Civil, part);
        }
    }
}
