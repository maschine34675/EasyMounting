using System.Reflection;
using HarmonyLib;
using EFT.WeaponMounting;
using SPTushonka.Reflection.Patching;

namespace EasyMountingClient.Patches
{
    internal class SkipMountClipCheckPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(WeaponMountingComponent), "CheckIfTargetPosReachable");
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
