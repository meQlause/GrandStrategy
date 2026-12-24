using System.Collections.Generic;
using GS.Research;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal static class TechIcons
    {
        private const string Fallback = "riset";

        private static readonly Dictionary<string, string> Icons = new Dictionary<string, string>
        {
            ["energi"] = "energi",
            ["energi_nuklir"] = "nuklir",
            ["angkutan"] = "kargo",
            ["komputasi"] = "cip",
            ["komputasi_ai"] = "program_ai",
            ["telekomunikasi"] = "propaganda",
            ["medis"] = "kesehatan",
            ["genetika"] = "benih",
            ["industri"] = "barang_industri",
            ["pangan"] = "pangan",
            ["lingkungan"] = "iklim",
            ["konstruksi"] = "rumah",
            ["darat"] = "darat",
            ["laut"] = "armada",
            ["udara"] = "pesawat",
            ["udara_rudal"] = "rudal",
            ["udara_pertahanan"] = "pertahanan",
            ["udara_drone"] = "sasaran",
            ["strategis"] = "nuklir",
            ["siber"] = "intelijen",
            ["antariksa"] = "dunia",
            ["ekonomi"] = "ekonomi",
            ["sosial"] = "pendidikan",
            ["eksotis"] = "riset",
        };

        public static void Show(Image target, TechBranch branch) => Put(target, branch.BranchId);

        public static void Show(Image target, TechTree tree, TechNode node)
        {
            TechBranch branch = tree.Branches[node.Branch];
            string lane = branch.BranchId + "_" + branch.Lanes[node.Lane].LaneId;
            Put(target, Icons.ContainsKey(lane) ? lane : branch.BranchId);
        }

        private static void Put(Image target, string key) =>
            UiSkin.Simple(target, "Ikon/" + Icons.GetValueOrDefault(key, Fallback));
    }
}
