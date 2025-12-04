using ff14bot;
using ff14bot.Enums;
using System.Linq;
using Magitek.Utilities;
using Magitek.Extensions;

namespace Magitek.Utilities.Routines
{
    internal static class Viper
    {
        public static WeaveWindow GlobalCooldown = new WeaveWindow(ClassJobType.Viper, Spells.SteelFangs);

        public static int EnemiesAroundPlayer5Yards;

        public static void RefreshVars()
        {
            if (!Core.Me.InCombat || !Core.Me.HasTarget)
                return;

            EnemiesAroundPlayer5Yards = Combat.Enemies.Count(r => r.Distance(Core.Me) <= 5 + r.CombatReach);
        }

        public static bool CheckTTDIsEnemyDyingSoon(int seconds)
        {
            if (Core.Me.CurrentTarget == null) return false;
            if (Core.Me.CurrentTarget.IsBoss()) return false;
            return Combat.CurrentTargetCombatTimeLeft < seconds;
        }
    }
}