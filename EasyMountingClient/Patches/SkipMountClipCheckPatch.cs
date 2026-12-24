using System.Reflection;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using EFT.WeaponMounting;

namespace EasyMountingClient.Patches
{
    internal class SkipMountClipCheckPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(WeaponMountingComponent), nameof(WeaponMountingComponent.CheckIfTargetPosReachable));
        }

        [PatchPrefix]
        static bool Prefix(WeaponMountingComponent __instance, ref bool __result)
        {
            if (!Plugin.SkipClipCheck.Value)
            {
                return true;
            }
            __result = __instance._movementContext.IsGrounded;
            return false;
        }
    }
}
