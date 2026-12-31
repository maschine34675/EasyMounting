using System;
using Il2CppInterop.Runtime.Attributes;
using UnityEngine;

namespace EasyMountingClient
{
    internal sealed class PluginDriver : MonoBehaviour
    {
        internal static Plugin Owner;

        private static bool _updateFailed;

        public PluginDriver(IntPtr pointer) : base(pointer)
        {
        }

        private void Update()
        {
            try
            {
                Owner?.OnUpdate();
            }
            catch (Exception ex)
            {
                Warn(ex);
            }
        }
        [HideFromIl2Cpp]
        private static void Warn(Exception error)
        {
            if (_updateFailed)
            {
                return;
            }
            _updateFailed = true;
            Plugin.Log.LogWarning("The support hotkey stopped working, further failures are not logged: " + error);
        }
    }
}
