using System;
using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.UI
{
    [Serializable]
    public sealed class HudColors
    {
        public string panel;
        public string well;
        public string selected;
        public string edge;
        public string text;
        public string muted;
        public string line;
        public string good;
        public string bad;
        public string accent;
        public string badge;
        public string navActive;
        public string turnText;
        public string bronze;
        public string bronzeLight;
        public string bronzeFill;
    }

    [Serializable]
    public sealed class HudSizes
    {
        public float topBarMinY;
        public float topBarMaxY;
        public float bottomBarMaxY;
        public float panelMinX;
        public float panelMinY;
        public float panelMaxY;
        public float chipMinWidth;
        public float sparkWidth;
        public float sparkHeight;
        public float sparkLine;
        public float bigSparkHeight;
        public float turnWidth;
        public int labelFont;
        public int valueFont;
        public int deltaFont;
        public int bodyFont;
        public int titleFont;
        public int navFont;
        public float rowHeight;
        public float tierHeight;
        public float summaryWidth;
        public float summaryHeight;
        public float longPressSeconds;
    }

    [Serializable]
    public sealed class HudFormatRules
    {
        public string[] compactSuffixes;
        public string[] dollarSuffixes;
        public string[] dollarNames;
        public double compactStep;
        public int trendMonths;
        public int chainDepth;
        public double zeroEpsilon;
    }

    [Serializable]
    public sealed class HudIndicatorDef
    {
        public string id;
        public string label;
        public string topic;
        public string format;
        public string lever;
        public string leverLabel;
        public bool inverse;
    }

    [Serializable]
    public sealed class HudLink
    {
        public string key;
        public string topic;
    }

    [Serializable]
    public sealed class HudTexts
    {
        public string why;
        public string perMonths;
        public string parts;
        public string chain;
        public string because;
        public string noParts;
        public string projection;
        public string current;
        public string apply;
        public string applyHint;
        public string lainnya;
        public string close;
        public string week;
        public string summary;
    }

    [Serializable]
    public sealed class HudStyle
    {
        private const string ResourcePath = "UI/ui_hud";

        private static HudStyle _current;

        public HudColors colors;
        public HudSizes sizes;
        public HudFormatRules format;
        public HudIndicatorDef[] indicators;
        public HudIndicatorDef[] projection;
        public HudLink[] links;
        public HudTexts texts;
        public string leverTitle;

        public static HudStyle Current => _current ??= Load();

        public Color Of(string hex) => ColorUtility.TryParseHtmlString(hex, out Color color) ? color : Color.magenta;

        public Dictionary<string, string> LinkTable()
        {
            var table = new Dictionary<string, string>();
            foreach (HudLink link in links)
            {
                table[link.key] = link.topic;
            }

            return table;
        }

        private static HudStyle Load()
        {
            TextAsset asset = Resources.Load<TextAsset>(ResourcePath);
            return JsonUtility.FromJson<HudStyle>(asset.text);
        }
    }
}
