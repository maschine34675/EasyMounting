using EFT;

namespace EasyMountingClient.Patches
{
    internal static class LocalPlayerCheck
    {
        public static bool IsLocal(MovementContext context)
        {
            var player = context?._player;
            return player != null && player.IsYourPlayer;
        }
    }
}
