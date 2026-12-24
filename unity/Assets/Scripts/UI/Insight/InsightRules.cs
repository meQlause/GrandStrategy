using System;
using UnityEngine;

namespace GS.Unity.UI
{
    [Serializable]
    internal sealed class ProgressClass
    {
        public string name = string.Empty;
        public string icon = string.Empty;
        public double min;
    }

    [Serializable]
    internal sealed class ProgressRules
    {
        public bool usesDollarIncome;
        public double incomeLow;
        public double incomeHigh;
        public double incomeWeight;
        public double educationWeight;
        public double healthWeight;
        public ProgressClass[] classes = Array.Empty<ProgressClass>();
    }

    [Serializable]
    internal sealed class InsightName
    {
        public string id = string.Empty;
        public string name = string.Empty;
        public string icon = string.Empty;
    }

    [Serializable]
    internal sealed class LeverBundle
    {
        public string name = string.Empty;
        public string[] targets = Array.Empty<string>();
    }

    [Serializable]
    internal sealed class InsightRules
    {
        private static InsightRules _current;

        public double peoplePerWorker;
        public double unhappyBelow;
        public double fastInflation;
        public double hotResistance;
        public ProgressRules progress = new ProgressRules();
        public string[] wealthNames = Array.Empty<string>();
        public InsightName[] reserveNames = Array.Empty<InsightName>();
        public LeverBundle[] stimulusGroups = Array.Empty<LeverBundle>();
        public InsightName[] names = Array.Empty<InsightName>();

        public static InsightRules Current =>
            _current ??= JsonUtility.FromJson<InsightRules>(Resources.Load<TextAsset>("UI/ui_insight").text);

        public static string NameOf(string id) => Entry(id)?.name ?? ChartData.Name(id);

        public static string IconOf(string id) => Entry(id)?.icon ?? id;

        public static string ReserveName(string id) =>
            Array.Find(Current.reserveNames, item => item.id == id)?.name ?? NameOf(id);

        public static string WealthName(double share)
        {
            string[] ladder = Current.wealthNames;
            return ladder[Math.Min(ladder.Length - 1, Math.Max(0, (int)(share * ladder.Length)))];
        }

        public static string People(double workers) =>
            ChartFormat.Value(ChartUnit.Amount, workers * Current.peoplePerWorker);

        private static InsightName Entry(string id) => Array.Find(Current.names, item => item.id == id);
    }
}
