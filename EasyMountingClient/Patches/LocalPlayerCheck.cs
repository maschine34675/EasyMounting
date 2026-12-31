using EFT;

namespace EasyMountingClient.Patches
{
    internal static class LocalPlayerCheck
    {
        public static bool IsLocal(MovementContext context)
        {
            if (context == null)
            {
                return false;
            }

            var player = context._player;
            return player != null && player.IsYourPlayer;
        }
    }
}
