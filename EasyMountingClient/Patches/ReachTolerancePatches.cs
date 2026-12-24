using System.Reflection;
using EFT;
using EFT.WeaponMounting;
using EFT.WeaponMountingStates;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace EasyMountingClient.Patches
{
    // The vanilla tolerance is a constant compiled into two methods. IL2CPP has no IL to rewrite, so these patches
    // take over only the step that compares against it and leave every other frame to the game.
    internal static class ReachTolerance
    {
        public const float VanillaReachSqr = 0.008f;

        public static float GetReachSqr()
        {
            float meters = Plugin.ReachToleranceMeters.Value;
            return meters * meters;
        }

        public static void SafeSnap(MovementContext ctx, Vector3 target)
        {
            Vector3 current = ctx.TransformPosition;
            Vector3 delta = target - current;
            if (delta.sqrMagnitude > 0.0001f)
            {
                Vector3 p1 = current + Vector3.up * 0.5f;
                Vector3 p2 = current + Vector3.up * 1.4f;
                if (Physics.CapsuleCast(p1, p2, 0.3f, delta.normalized, delta.magnitude, LayersMaskController.PlayerStaticCollisionsMask))
                {
                    return;
                }
            }

            ctx.TransformPosition = target;
        }
    }

    // While mounted the game ends the mount as soon as the player is further from the stand position than vanilla allows
    internal class ReachToleranceUpdatePatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(IdleWeaponMountingState), nameof(IdleWeaponMountingState.ManualAnimatorMoveUpdate));
        }

        [PatchPrefix]
        static bool Prefix(IdleWeaponMountingState __instance)
        {
            var data = __instance._mountingPointData;
            if (__instance._exiting || __instance._timer <= data.CurrentApproachTime)
            {
                return true;
            }

            var ctx = __instance.MovementContext;
            float distanceSqr = (ctx.TransformPosition - data.PlayerTargetPos).sqrMagnitude;
            if (distanceSqr <= ReachTolerance.VanillaReachSqr || distanceSqr > ReachTolerance.GetReachSqr())
            {
                return true;
            }

            ctx.CanUseProp.Value = false;
            ctx.SetYawLimit(data.YawLimit);
            ctx.SetPitchSmoothly(__instance.UpPitchLimit, __instance.DownPitchLimit);
            __instance.UpdatePlayerBody();
            __instance._player.OnMounting(MountingPacket.EMountingCommand.Update);
            return false;
        }
    }

    // The last step of the approach checks the distance and then snaps the player onto the stand position. This is that
    // method as the game has it, with the configured tolerance and the collision-checked snap.
    internal class ReachToleranceApproachPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(IdleWeaponMountingState), nameof(IdleWeaponMountingState.TryApproachTargetPosition));
        }

        [PatchPrefix]
        static bool Prefix(IdleWeaponMountingState __instance, float deltaTime)
        {
            var data = __instance._mountingPointData;
            float timer = __instance._timer + deltaTime;
            if (timer <= data.CurrentApproachTime)
            {
                return true;
            }

            var ctx = __instance.MovementContext;
            ctx.IgnoreDeltaMovement = true;
            __instance._timer = timer;
            float progress = timer / data.CurrentApproachTime;
            data.TransitionProgress = progress;

            Vector2 startRotation = __instance._startHandsRotation;
            __instance._currentRotation = Mathf.LerpAngle(0f, __instance._enterRotation, progress);
            float yaw = Mathf.LerpAngle(startRotation.x, __instance._targetYawAngle, progress);
            float pitch = Mathf.LerpAngle(startRotation.y, __instance._targetPitchAngle, progress);
            ctx.ApplyRotation(Quaternion.Lerp(__instance._startBodyRotation, data.TargetBodyRotation, progress));
            ctx.Rotation = Vector2.Lerp(startRotation, new Vector2(yaw, pitch), progress);

            if (!ctx.IsInPronePose)
            {
                float tilt = Mathf.Lerp(__instance._startingTilt, __instance._targetTilt, progress);
                ctx.SetTilt(tilt);
                ctx.MountedSmoothedTilt = tilt;
                if (data.MountPointData.MountSideDirection != EMountSideDirection.Forward)
                {
                    ctx.MountedSmoothedTiltForCamera = tilt;
                    ctx.PlayerAnimatorSetTilt(tilt);
                    data.CurrentMountingPointVerticalOffset =
                        -0.1f * Mathf.Abs(__instance._currentRotation) / __instance._maxRotation;
                }
            }

            Vector3 target = data.PlayerTargetPos;
            Vector3 position = ctx.TransformPosition;
            Vector3 motion = Vector3.Lerp(__instance._startPos, target, progress) - position;
            motion.y = 0f;
            Vector3 remaining = position - target;
            remaining.y = 0f;
            if (motion.sqrMagnitude > 0f)
            {
                if (!ctx.CanWalk)
                {
                    ctx.ExitMountedState();
                    return false;
                }
                ctx.ApplyMotion(motion, deltaTime);
                Vector3 direction = ctx.InverseTransformVector(motion.normalized);
                ctx.MovementDirection = new Vector2(direction.x, direction.z);
                ctx.PlayerAnimatorEnableInert(remaining.sqrMagnitude > 0.0005f);
            }

            if (remaining.sqrMagnitude > ReachTolerance.GetReachSqr())
            {
                ctx.ExitMountedState();
                return false;
            }

            ReachTolerance.SafeSnap(ctx, target);
            ctx.ApplyMotion(Vector3.zero, deltaTime);
            ctx.PlayerAnimatorEnableInert(false);
            data.TransitionMounting = false;
            return false;
        }
    }
}
