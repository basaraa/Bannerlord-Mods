using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Library;

namespace TOR_NoDarkEnergyUpkeep
{
    internal static class NoDarkEnergyUpkeepPatches
    {
        private const string DarkEnergyResourceId = "DarkEnergy";

        private static MethodInfo _getCharacterInfoForMethod;
        private static FieldInfo _resourceCostField;
        private static FieldInfo _resourceTypeField;

        private static Func<CharacterObject, bool> _isUndead;
        private static Func<CharacterObject, bool> _isTreeSpirit;
        private static Func<int, int> _getWageForTier;

        internal static void Apply(Harmony harmony)
        {
            ApplyDarkEnergyUpkeepPatch(harmony);
            ApplyUndeadGoldWagePatch(harmony);
        }

        private static void ApplyDarkEnergyUpkeepPatch(Harmony harmony)
        {
            var characterExtType = AccessTools.TypeByName("TOR_Core.Extensions.CharacterObjectExtensions");
            var extendedInfoManagerType = AccessTools.TypeByName("TOR_Core.Extensions.ExtendedInfoSystem.ExtendedInfoManager");
            var characterExtendedInfoType = AccessTools.TypeByName("TOR_Core.Extensions.ExtendedInfoSystem.CharacterExtendedInfo");
            var resourceCostTupleType = AccessTools.TypeByName("TOR_Core.Extensions.ExtendedInfoSystem.ResourceCostTuple");

            if (characterExtType == null || extendedInfoManagerType == null || characterExtendedInfoType == null || resourceCostTupleType == null)
            {
                Debug.Print("[TOR_NoDarkEnergyUpkeep] Could not resolve TOR_Core extended info types for Dark Energy upkeep patch.");
                return;
            }

            var targetMethod = AccessTools.Method(characterExtType, "HasCustomResourceUpkeepRequirement", new[] { typeof(CharacterObject) });
            _getCharacterInfoForMethod = AccessTools.Method(extendedInfoManagerType, "GetCharacterInfoFor", new[] { typeof(string) });
            _resourceCostField = AccessTools.Field(characterExtendedInfoType, "ResourceCost");
            _resourceTypeField = AccessTools.Field(resourceCostTupleType, "ResourceType");

            if (targetMethod == null || _getCharacterInfoForMethod == null || _resourceCostField == null || _resourceTypeField == null)
            {
                Debug.Print("[TOR_NoDarkEnergyUpkeep] Could not resolve Dark Energy upkeep members.");
                return;
            }

            var postfixMethod = typeof(NoDarkEnergyUpkeepPatches).GetMethod(
                nameof(HasCustomResourceUpkeepRequirementPostfix),
                BindingFlags.Static | BindingFlags.NonPublic);

            harmony.Patch(targetMethod, postfix: new HarmonyMethod(postfixMethod));
        }

        private static void ApplyUndeadGoldWagePatch(Harmony harmony)
        {
            var partyWageModelType = AccessTools.TypeByName("TOR_Core.Models.TORPartyWageModel");
            var characterExtType = AccessTools.TypeByName("TOR_Core.Extensions.CharacterObjectExtensions");

            if (partyWageModelType == null || characterExtType == null)
            {
                Debug.Print("[TOR_NoDarkEnergyUpkeep] Could not resolve TOR_Core types for undead gold wage patch.");
                return;
            }

            var getCharacterWageMethod = AccessTools.Method(partyWageModelType, "GetCharacterWage", new[] { typeof(CharacterObject) });
            var getWageForTierMethod = AccessTools.Method(partyWageModelType, "GetWageForTier", new[] { typeof(int) });
            var isUndeadMethod = AccessTools.Method(characterExtType, "IsUndead", new[] { typeof(CharacterObject) });
            var isTreeSpiritMethod = AccessTools.Method(characterExtType, "IsTreeSpirit", new[] { typeof(CharacterObject) });

            if (getCharacterWageMethod == null || getWageForTierMethod == null || isUndeadMethod == null || isTreeSpiritMethod == null)
            {
                Debug.Print("[TOR_NoDarkEnergyUpkeep] Could not resolve undead gold wage methods.");
                return;
            }

            _getWageForTier = (Func<int, int>)Delegate.CreateDelegate(typeof(Func<int, int>), getWageForTierMethod);
            _isUndead = (Func<CharacterObject, bool>)Delegate.CreateDelegate(typeof(Func<CharacterObject, bool>), isUndeadMethod);
            _isTreeSpirit = (Func<CharacterObject, bool>)Delegate.CreateDelegate(typeof(Func<CharacterObject, bool>), isTreeSpiritMethod);

            var postfixMethod = typeof(NoDarkEnergyUpkeepPatches).GetMethod(
                nameof(GetCharacterWagePostfix),
                BindingFlags.Static | BindingFlags.NonPublic);

            harmony.Patch(getCharacterWageMethod, postfix: new HarmonyMethod(postfixMethod));
        }

        private static void HasCustomResourceUpkeepRequirementPostfix(CharacterObject character, ref bool __result)
        {
            if (!__result || character == null)
            {
                return;
            }

            var info = _getCharacterInfoForMethod.Invoke(null, new object[] { character.StringId });
            if (info == null)
            {
                return;
            }

            var resourceCost = _resourceCostField.GetValue(info);
            if (resourceCost == null)
            {
                return;
            }

            var resourceType = _resourceTypeField.GetValue(resourceCost) as string;
            if (string.Equals(resourceType, DarkEnergyResourceId, StringComparison.Ordinal))
            {
                __result = false;
            }
        }

        private static void GetCharacterWagePostfix(CharacterObject character, ref int __result)
        {
            if (__result > 0 || character == null)
            {
                return;
            }

            if (_isUndead(character) && !_isTreeSpirit(character))
            {
                __result = _getWageForTier(character.Tier);
            }
        }
    }
}
