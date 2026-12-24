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
            Open = null;
        }

        public SectionEntry(SectionSlot slot, Func<RectTransform, SectionContext, IInsightView> open)
        {
            Slot = slot;
            Build = null;
            Open = open;
        }

        public SectionSlot Slot { get; }

        public Action<RectTransform, SectionContext> Build { get; }

        public Func<RectTransform, SectionContext, IInsightView> Open { get; }
    }
}
