using System;
using UnityEngine;

namespace GS.Unity.UI
{
    internal sealed class WindowBackKey : MonoBehaviour
    {
        public Action Pressed { get; set; }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                Pressed?.Invoke();
            }
        }
    }
}
