using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace TOR_NoFriendlyFire_Magic
{
    internal static class MagicFriendlyFirePatches
    {
        internal static void Apply(Harmony harmony)
        {
            PatchMethod(
                harmony,
                "TOR_Core.Models.TORAbilityModel",
                "ApplySpellDamageToAgents",
                nameof(ApplySpellDamageToAgentsPrefix));

            PatchMethod(
                harmony,
                "TOR_Core.Utilities.TORMissionHelper",
                "DamageAgents",
                nameof(DamageAgentsPrefix));
        }

        private static void PatchMethod(Harmony harmony, string typeName, string methodName, string prefixName)
        {
            var targetType = AccessTools.TypeByName(typeName);
            if (targetType == null)
            {
                Debug.Print($"[TOR_NoFriendlyFire_Magic] Could not find type '{typeName}'.");
                return;
            }

            var targetMethod = AccessTools.Method(targetType, methodName);
            if (targetMethod == null)
            {
                Debug.Print($"[TOR_NoFriendlyFire_Magic] Could not find method '{typeName}.{methodName}'.");
                return;
            }

            var prefixMethod = typeof(MagicFriendlyFirePatches).GetMethod(prefixName, BindingFlags.Static | BindingFlags.NonPublic);
            harmony.Patch(targetMethod, prefix: new HarmonyMethod(prefixMethod));
        }

        private static void ApplySpellDamageToAgentsPrefix(ref IEnumerable<Agent> agents, Agent caster, object abilityTemplate)
        {
            if (abilityTemplate == null)
            {
                return;
            }

            agents = FilterHostileAgents(agents, caster);
        }

        private static void DamageAgentsPrefix(ref IEnumerable<Agent> agents, Agent damager, object originSpellTemplate)
        {
            if (originSpellTemplate == null)
            {
                return;
            }

            agents = FilterHostileAgents(agents, damager);
        }

        private static IEnumerable<Agent> FilterHostileAgents(IEnumerable<Agent> agents, Agent attacker)
        {
            if (agents == null || attacker == null)
            {
                return agents;
            }

            return agents.Where(agent => !IsFriendlyOrSelf(attacker, agent)).ToList();
        }

        private static bool IsFriendlyOrSelf(Agent attacker, Agent victim)
        {
            if (attacker == null || victim == null)
            {
                return false;
            }

            if (ReferenceEquals(attacker, victim))
            {
                return true;
            }

            var attackerTeam = attacker.Team;
            var victimTeam = victim.Team;
            if (attackerTeam != null && victimTeam != null)
            {
                return attackerTeam == victimTeam || attackerTeam.IsFriendOf(victimTeam);
            }

            return false;
        }
    }
}
