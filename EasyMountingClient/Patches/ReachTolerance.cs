using EFT;
using UnityEngine;

namespace EasyMountingClient.Patches
{
    internal static class ReachTolerance
    {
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
                if (Physics.CapsuleCast(p1, p2, 0.3f, delta.normalized, out _, delta.magnitude, LayersMaskController.PlayerStaticCollisionsMask))
                {
                    return;
                }
            }

            ctx.TransformPosition = target;
        }
    }
}
