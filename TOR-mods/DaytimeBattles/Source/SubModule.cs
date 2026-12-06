using System;
using HarmonyLib;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace DaytimeBattles
{
    public class SubModule : MBSubModuleBase
    {
        private static readonly Harmony HarmonyInstance = new Harmony("general.daytimebattles");
        private static bool _patched;

        protected override void OnSubModuleLoad()
        {
            base.OnSubModuleLoad();

            if (_patched)
            {
                return;
            }

            _patched = true;

            try
            {
                DaytimeBattlesPatches.Apply(HarmonyInstance);
            }
            catch (Exception ex)
            {
                Debug.Print($"[DaytimeBattles] Failed to apply Harmony patches: {ex}");
            }
        }

        public override void OnMissionBehaviorInitialize(Mission mission)
        {
            base.OnMissionBehaviorInitialize(mission);

            if (mission != null && DaytimeBattlesPatches.IsBattleMission(mission.SceneName))
            {
                mission.AddMissionBehavior(new DaytimeBattleMissionBehavior());
            }
        }
    }
}
