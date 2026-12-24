using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class HudRaycaster : GraphicRaycaster
    {
        public bool IsHeld { get; set; }

        public override void Raycast(PointerEventData eventData, List<RaycastResult> resultAppendList)
        {
            int first = resultAppendList.Count;
            base.Raycast(eventData, resultAppendList);
            if (!IsHeld || resultAppendList.Count == first)
            {
                return;
            }

            RaycastResult shield = resultAppendList[first];
            shield.gameObject = gameObject;
            resultAppendList.RemoveRange(first, resultAppendList.Count - first);
            resultAppendList.Add(shield);
        }
    }
}
