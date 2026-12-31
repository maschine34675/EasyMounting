using System;
using System.Reflection;
using EFT;
using EFT.Animations;
using EFT.WeaponMounting;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace EasyMountingClient.Patches
{
    internal class ThinRailSynthesisPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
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
            var system = __instance._detectionSystem;
            if (system == null || !LocalPlayerCheck.IsLocal(__instance._movementContext))
            {
                return;
            }
            IntPtr pointer = system.Pointer;
            Action handler = () =>
            {
                MountDebugLog.Log("Surface scan found NO point");
                ThinRailSynthesis.OnNoPointFound(new MountingPointDetectionSystem(pointer));
            };
            system.OnNoPointFound = Il2CppSystem.Delegate.Combine(system.OnNoPointFound, (Il2CppSystem.Action)handler)
                .Cast<Il2CppSystem.Action>();
        }
    }
}
