using System.Collections.Generic;
using System.Reflection;
using EFT;
using EFT.Animations;
using EFT.WeaponMounting;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace EasyMountingClient.Patches
{
    internal class WidenMountLayerMaskPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return ComponentConstructor();
        }

        internal static MethodBase ComponentConstructor()
        {
            return AccessTools.Constructor(typeof(WeaponMountingComponent), new[]
            {
                typeof(WeaponMountingView),
                typeof(MovementContext),
                typeof(ProceduralWeaponAnimation),
                typeof(IMountingPointDetectionSettings),
                typeof(IMountingMovementSettings),
                typeof(PlayerSpring)
            });
        }

        [PatchPostfix]
        static void Postfix(WeaponMountingComponent __instance)
        {
            if (!IsLocalPlayer(__instance))
            {
                return;
            }

            var detectionSystem = __instance._detectionSystem;
            if (detectionSystem == null)
            {
                return;
            }

            if (!Plugin.Enabled.Value)
            {
                Plugin.Log.LogInfo("Disabled via config - _mainDetectionLayer left at vanilla value: " + Describe(detectionSystem._mainDetectionLayer));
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

            detectionSystem._mainDetectionLayer |= extra;
            Plugin.Log.LogInfo("Ledge/railing mount-point _mainDetectionLayer is now: " + Describe(detectionSystem._mainDetectionLayer));
        }
        private static bool IsLocalPlayer(WeaponMountingComponent component)
        {
            return LocalPlayerCheck.IsLocal(component?._movementContext);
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
