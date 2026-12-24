using System;
using UnityEngine;

namespace GS.Unity.UI
{
    internal readonly struct SectionEntry
    {
        public SectionEntry(SectionSlot slot, Action<RectTransform, SectionContext> build)
        {
            Slot = slot;
            Build = build;
        }

        public SectionSlot Slot { get; }

        public Action<RectTransform, SectionContext> Build { get; }
    }
}
