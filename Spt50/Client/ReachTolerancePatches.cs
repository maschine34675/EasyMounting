using System.Reflection;
using EFT.WeaponMountingStates;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace EasyMountingClient.Patches
{
    internal class ReachToleranceUpdatePatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(IdleWeaponMountingState), nameof(IdleWeaponMountingState.ManualAnimatorMoveUpdate));
        }
        [PatchPrefix]
        static void Prefix(IdleWeaponMountingState __instance, out Vector3? __state)
        {
            __state = null;

            var data = __instance._mountingPointData;
            if (__instance._exiting || data == null || __instance._timer <= data.CurrentApproachTime ||
                !LocalPlayerCheck.IsLocal(__instance.MovementContext))
            {
                return;
            }

            Vector3 target = data.PlayerTargetPos;
            Vector3 current = __instance.MovementContext.TransformPosition;
            if ((current - target).sqrMagnitude > ReachTolerance.GetReachSqr())
            {
                return;
            }

            __state = target;
            data.PlayerTargetPos = current;
        }
        [PatchFinalizer]
        static void Finalizer(IdleWeaponMountingState __instance, Vector3? __state)
        {
            if (__state.HasValue)
            {
                __instance._mountingPointData.PlayerTargetPos = __state.Value;
            }
        }
    }
    internal class ReachToleranceApproachPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(IdleWeaponMountingState), nameof(IdleWeaponMountingState.TryApproachTargetPosition));
        }

        [PatchPrefix]
        static void Prefix(IdleWeaponMountingState __instance, float deltaTime, out Vector3? __state)
        {
            __state = null;
            var data = __instance._mountingPointData;
            var context = __instance.MovementContext;
            if (data == null || __instance._timer + deltaTime <= data.CurrentApproachTime ||
                !LocalPlayerCheck.IsLocal(context))
            {
                return;
            }

            Vector3 target = data.PlayerTargetPos;
            Vector3 current = context.TransformPosition;
            Vector3 offset = current - target;
            offset.y = 0f;
            if (offset.sqrMagnitude > ReachTolerance.GetReachSqr())
            {
                return;
            }
            if (offset.sqrMagnitude > 0f && !context.CanWalk)
            {
                return;
            }

            __state = target;
            data.PlayerTargetPos = current;
        }

        [PatchPostfix]
        static void Postfix(IdleWeaponMountingState __instance, Vector3? __state)
        {
            if (__state.HasValue)
            {
                ReachTolerance.SafeSnap(__instance.MovementContext, __state.Value);
            }
        }

        [PatchFinalizer]
        static void Finalizer(IdleWeaponMountingState __instance, Vector3? __state)
        {
            if (__state.HasValue)
            {
                __instance._mountingPointData.PlayerTargetPos = __state.Value;
            }
        }
    }
}
