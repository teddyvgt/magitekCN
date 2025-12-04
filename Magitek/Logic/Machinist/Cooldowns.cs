using ff14bot;
using ff14bot.Managers;
using Magitek.Enumerations;
using Magitek.Extensions;
using Magitek.Logic.Roles;
using Magitek.Models.Machinist;
using Magitek.Utilities;
using System.Threading.Tasks;
using MachinistRoutine = Magitek.Utilities.Routines.Machinist;

namespace Magitek.Logic.Machinist
{
    internal static class Cooldowns
    {
        public static async Task<bool> Hypercharge()
        {
            if (!MachinistSettings.Instance.UseHypercharge)
                return false;

            if (MachinistRoutine.CheckTTDIsEnemyDyingSoon(MachinistSettings.Instance.HyperchargeTimeToKill))
                return false;

            if (!Spells.Hypercharge.IsKnownAndReady())
                return false;

            if (MachinistSettings.Instance.DelayHypercharge)
            {
                if (Spells.Hypercharge.Cooldown.TotalSeconds > MachinistSettings.Instance.DelayHyperchargeSeconds)
                    return false;
            }

            if (ActionResourceManager.Machinist.Heat < 50)
                return false;

            if (ActionResourceManager.Machinist.OverheatRemaining.TotalMilliseconds > 0)
                return false;

            //Don't Hypercharge if we have tools ready
            if (MachinistRoutine.HotAirAnchor.IsKnownAndReady(2500))
                return false;

            if (Spells.Drill.IsKnownAndReady(2500))
                return false;

            if (Spells.ChainSaw.IsKnownAndReady(2500))
                return false;

            //Don't Hypercharge if we have Wildfire ready soon but not enough Heat for Wildfire window
            if (MachinistSettings.Instance.UseWildfire && Spells.Wildfire.IsKnown() && Spells.Wildfire.Cooldown.TotalSeconds < 10)
            {
                if (ActionResourceManager.Machinist.Heat < 50) // Should be higher logic for Wildfire prep
                    return false;
            }

            return await Spells.Hypercharge.Cast(Core.Me);
        }

        public static async Task<bool> Wildfire()
        {
            if (!MachinistSettings.Instance.UseWildfire)
                return false;

            if (MachinistRoutine.CheckTTDIsEnemyDyingSoon(MachinistSettings.Instance.WildfireTimeToKill))
                return false;

            if (!Spells.Wildfire.IsKnownAndReady())
                return false;

            if (MachinistSettings.Instance.DelayWildfire)
            {
                if (Spells.Wildfire.Cooldown.TotalSeconds > MachinistSettings.Instance.DelayWildfireSeconds)
                    return false;
            }

            //Ensure we have Heat or Hypercharge ready
            if (ActionResourceManager.Machinist.Heat < 50 && !Spells.Hypercharge.IsKnownAndReady())
                return false;

            return await Spells.Wildfire.Cast(Core.Me.CurrentTarget);
        }

        public static async Task<bool> Reassemble()
        {
            if (!MachinistSettings.Instance.UseReassemble)
                return false;

            if (MachinistRoutine.CheckTTDIsEnemyDyingSoon(MachinistSettings.Instance.ReassembleTimeToKill))
                return false;

            if (!Spells.Reassemble.IsKnownAndReady())
                return false;

            if (Core.Me.HasAura(Auras.Reassembled))
                return false;

            //Logic to use Reassemble on Drill, Air Anchor, Chain Saw
            bool useOnDrill = MachinistSettings.Instance.UseReassembleOnDrill && Spells.Drill.IsKnownAndReady(2500);
            bool useOnAnchor = MachinistSettings.Instance.UseReassembleOnAA && MachinistRoutine.HotAirAnchor.IsKnownAndReady(2500);
            bool useOnChainSaw = MachinistSettings.Instance.UseReassembleOnChainSaw && Spells.ChainSaw.IsKnownAndReady(2500);

            if (useOnChainSaw)
                return await Spells.Reassemble.Cast(Core.Me);

            if (useOnDrill)
                return await Spells.Reassemble.Cast(Core.Me);

            if (useOnAnchor)
                return await Spells.Reassemble.Cast(Core.Me);

            return false;
        }

        public static async Task<bool> BarrelStabilizer()
        {
            if (!MachinistSettings.Instance.UseBarrelStabilizer)
                return false;

            if (MachinistRoutine.CheckTTDIsEnemyDyingSoon(MachinistSettings.Instance.BarrelStabilizerTimeToKill))
                return false;

            if (!Spells.BarrelStabilizer.IsKnownAndReady())
                return false;

            if (ActionResourceManager.Machinist.Heat >= 50)
                return false;

            return await Spells.BarrelStabilizer.Cast(Core.Me);
        }

        public static async Task<bool> UsePotion()
        {
            if (Spells.Wildfire.IsKnown() && !Spells.Wildfire.IsReady(4000))
                return false;

            return await PhysicalDps.UsePotion(MachinistSettings.Instance);
        }
    }
}