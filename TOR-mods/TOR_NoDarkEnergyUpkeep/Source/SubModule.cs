using System;
using HarmonyLib;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace TOR_NoDarkEnergyUpkeep
{
    public class SubModule : MBSubModuleBase
    {
        private static readonly Harmony HarmonyInstance = new Harmony("tor.nodarkenergyupkeep");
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
                NoDarkEnergyUpkeepPatches.Apply(HarmonyInstance);
            }
            catch (Exception ex)
            {
                Debug.Print($"[TOR_NoDarkEnergyUpkeep] Failed to apply Harmony patches: {ex}");
            }
        }
    }
}
