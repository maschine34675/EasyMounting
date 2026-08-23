using EFT;
using HarmonyLib;

namespace EasyMountingClient.Patches
{
    internal static class LocalPlayerCheck
    {
        private static readonly AccessTools.FieldRef<MovementContext, Player> PlayerOf =
            AccessTools.FieldRefAccess<MovementContext, Player>("_player");

        public static bool IsLocal(MovementContext context)
        {
            if (context == null)
            {
                return false;
            }

            var player = PlayerOf(context);
            return player != null && player.IsYourPlayer;
        }
    }
}
