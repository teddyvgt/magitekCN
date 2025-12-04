using ff14bot;
using ff14bot.Enums;
using Magitek.Utilities;
using Magitek.Extensions;

namespace Magitek.Utilities.Routines
{
    internal static class Dancer
    {
        public static WeaveWindow GlobalCooldown = new WeaveWindow(ClassJobType.Dancer, Spells.Cascade);

        public static bool CheckTTDIsEnemyDyingSoon(int seconds)
        {
            if (Core.Me.CurrentTarget == null) return false;
            if (GameObjectExtensions.IsBoss(Core.Me.CurrentTarget)) return false;
            return Combat.CurrentTargetCombatTimeLeft < seconds;
        }
    }
}