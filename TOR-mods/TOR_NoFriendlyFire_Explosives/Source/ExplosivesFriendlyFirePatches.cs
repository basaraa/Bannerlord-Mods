using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace TOR_NoFriendlyFire_Explosives
{
    internal static class ExplosivesFriendlyFirePatches
    {
        [ThreadStatic]
        private static bool _inFirearmsExplosion;

        internal static void Apply(Harmony harmony)
        {
            PatchMethod(
                harmony,
                "TOR_Core.BattleMechanics.Firearms.FirearmsMissionLogic",
                "ApplySplashDamage",
                prefixName: nameof(FirearmsSplashPrefix),
                finalizerName: nameof(FirearmsSplashFinalizer));

            PatchMethod(
                harmony,
                "TOR_Core.Extensions.AgentExtensions",
                "ApplyDamage",
                prefixName: nameof(ApplyDamagePrefix));

            PatchMethod(
                harmony,
                "TOR_Core.Models.TORAbilityModel",
                "ApplySpellDamageToAgents",
                prefixName: nameof(ApplySpellDamageToAgentsPrefix));

            PatchMethod(
                harmony,
                "TOR_Core.Utilities.TORMissionHelper",
                "DamageAgents",
                prefixName: nameof(DamageAgentsPrefix));
        }

        private static void PatchMethod(
            Harmony harmony,
            string typeName,
            string methodName,
            string prefixName = null,
            string finalizerName = null)
        {
            var targetType = AccessTools.TypeByName(typeName);
            if (targetType == null)
            {
                Debug.Print($"[TOR_NoFriendlyFire_Explosives] Could not find type '{typeName}'.");
                return;
            }

            var targetMethod = AccessTools.Method(targetType, methodName);
            if (targetMethod == null)
            {
                Debug.Print($"[TOR_NoFriendlyFire_Explosives] Could not find method '{typeName}.{methodName}'.");
                return;
            }

            var prefix = prefixName != null
                ? new HarmonyMethod(typeof(ExplosivesFriendlyFirePatches).GetMethod(prefixName, BindingFlags.Static | BindingFlags.NonPublic))
                : null;
            var finalizer = finalizerName != null
                ? new HarmonyMethod(typeof(ExplosivesFriendlyFirePatches).GetMethod(finalizerName, BindingFlags.Static | BindingFlags.NonPublic))
                : null;

            harmony.Patch(targetMethod, prefix: prefix, finalizer: finalizer);
        }

        private static void FirearmsSplashPrefix()
        {
            _inFirearmsExplosion = true;
        }

        private static void FirearmsSplashFinalizer()
        {
            _inFirearmsExplosion = false;
        }

        private static bool ApplyDamagePrefix(Agent agent, Agent damager)
        {
            if (_inFirearmsExplosion && damager != null && IsFriendlyOrSelf(damager, agent))
            {
                return false;
            }

            return true;
        }

        private static void ApplySpellDamageToAgentsPrefix(ref IEnumerable<Agent> agents, Agent caster, object abilityTemplate)
        {
            if (abilityTemplate != null)
            {
                return;
            }

            agents = FilterHostileAgents(agents, caster);
        }

        private static void DamageAgentsPrefix(ref IEnumerable<Agent> agents, Agent damager, object originSpellTemplate)
        {
            if (originSpellTemplate != null)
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
