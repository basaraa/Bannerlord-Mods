using System;
using HarmonyLib;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace TOR_NoFriendlyFire_Explosives
{
    public class SubModule : MBSubModuleBase
    {
        private static readonly Harmony HarmonyInstance = new Harmony("tor.nofriendlyfire.explosives");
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
                ExplosivesFriendlyFirePatches.Apply(HarmonyInstance);
            }
            catch (Exception ex)
            {
                Debug.Print($"[TOR_NoFriendlyFire_Explosives] Failed to apply Harmony patches: {ex}");
            }
        }
    }
}
