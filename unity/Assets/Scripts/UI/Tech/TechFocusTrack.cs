using System;
using GS.Research;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal static class TechFocusTrack
    {
        private const int Levels = 3;

        public static void Add(RectTransform track, TechFocus current, Action<TechFocus> pick)
        {
            const float Share = 1f / Levels;
            for (int index = 0; index < Levels; index++)
            {
                var level = (TechFocus)index;
                Button hit = LeverArt.Hit(track, "Focus_" + index, () => pick(level));
                var slot = new Vector4(index * Share, 0f, (index + 1) * Share, 1f);
                UiPlace.Set(hit.GetComponent<RectTransform>(), slot, Vector4.zero);
                Image notch = LeverArt.Piece(hit.transform, level <= current ? "takik_isi" : "takik_kosong");
                var middle = new Vector4(0f, 0.5f, 1f, 0.5f);
                UiPlace.Set(notch.rectTransform, middle, new Vector4(1f, -9f, -1f, 9f));
            }
        }
    }
}
