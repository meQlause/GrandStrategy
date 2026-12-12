using System;
using UnityEngine;

namespace GS.Unity.Map
{
    internal static class ProfileMode
    {
        private const string MobileArgument = "-gs-mobile";

        public static bool IsMobile =>
            Application.isMobilePlatform || Array.IndexOf(Environment.GetCommandLineArgs(), MobileArgument) >= 0;
    }
}
