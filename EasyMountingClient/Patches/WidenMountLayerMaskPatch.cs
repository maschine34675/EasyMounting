using System.Collections.Generic;
using System.Reflection;
using EFT.WeaponMounting;
using HarmonyLib;
using SPT.Reflection.Patching;
using UnityEngine;

namespace EasyMountingClient.Patches
{
    internal class WidenMountLayerMaskPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Constructor(typeof(MountingPointDetectionSystem), new[]
            {
                typeof(IMountingPointDetectionSettings),
                typeof(WeaponMountingView)
            });
        }

        [PatchPostfix]
        static void Postfix(MountingPointDetectionSystem __instance)
        {
            if (!Plugin.Enabled.Value)
            {
                Plugin.Log.LogInfo("Disabled via config - _mainDetectionLayer left at vanilla value: " + Describe(__instance._mainDetectionLayer));
                return;
            }

            LayerMask extra = 0;
            if (Plugin.IncludeLowPolyCollider.Value)
            {
                extra |= LayersMaskController.LowPolyColliderLayerMask;
            }
            if (Plugin.IncludeDoorCollider.Value)
            {
                extra |= 1 << LayersMaskController.DoorLayer;
            }

            __instance._mainDetectionLayer |= extra;
            Plugin.Log.LogInfo("Ledge/railing mount-point _mainDetectionLayer is now: " + Describe(__instance._mainDetectionLayer));
        }

        private static string Describe(LayerMask mask)
        {
            int value = mask.value;
            var names = new List<string>();
            for (int i = 0; i < 32; i++)
            {
                if ((value & (1 << i)) == 0)
                {
                    continue;
                }
                string name = LayerMask.LayerToName(i);
                names.Add(string.IsNullOrEmpty(name) ? $"layer{i}" : name);
            }
            return string.Join(", ", names) + $" (0x{value:X})";
        }
    }
}
