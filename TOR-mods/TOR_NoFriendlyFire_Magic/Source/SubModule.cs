using System;
using HarmonyLib;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace TOR_NoFriendlyFire_Magic
{
    public class SubModule : MBSubModuleBase
    {
        private static readonly Harmony HarmonyInstance = new Harmony("tor.nofriendlyfire.magic");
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
                MagicFriendlyFirePatches.Apply(HarmonyInstance);
            }
            catch (Exception ex)
            {
                Debug.Print($"[TOR_NoFriendlyFire_Magic] Failed to apply Harmony patches: {ex}");
            }
        }
    }
}
