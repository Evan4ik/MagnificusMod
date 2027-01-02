using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using APIPlugin;
using InscryptionAPI.Card;
using InscryptionCommunityPatch.Card;
using BepInEx;
using DiskCardGame;
using HarmonyLib;
using Pixelplacement;
using UnityEngine;
using UnityEngine.UIElements;
using System.Reflection;
using UnityEngine.UI;
using Tools = MagnificusMod.Tools;
using Random = UnityEngine.Random;
using MagSave = MagnificusMod.MagCurrentNode;
using SavedVars = MagnificusMod.SaveVariables;
using KayceeStorage = MagnificusMod.KayceeStorage;

namespace MagnificusMod
{
    class TableRuleBookHostageFixes
    {
		[HarmonyPatch(typeof(TableRuleBook), "MoveOnBoard")]
		public class FixRedText1
		{
			public static void Prefix(out TableRuleBook __state, ref TableRuleBook __instance)
			{
				__state = __instance;
			}

			public static IEnumerator Postfix(IEnumerator enumerator, TableRuleBook __state)
			{
			    if (SceneLoader.ActiveSceneName == "finale_magnificus")
				yield break;
			    yield return enumerator;
			    yield break;
			}
		}

		[HarmonyPatch(typeof(TableRuleBook), "MoveOffBoard")]
		public class FixRedText2
		{
			public static void Prefix(out TableRuleBook __state, ref TableRuleBook __instance)
			{
				__state = __instance;
			}

			public static IEnumerator Postfix(IEnumerator enumerator, TableRuleBook __state)
			{
			    if (SceneLoader.ActiveSceneName == "finale_magnificus")
				yield break;
			    yield return enumerator;
			    yield break;
			}
		}


        [HarmonyAfter(InscryptionAPI.InscryptionAPIPlugin.ModGUID)]
        [HarmonyPatch(typeof(RuleBookInfo), "ConstructPageData")]
        public class AddMissingAbilities
        {
            public static void Postfix(ref RuleBookInfo __instance, ref List<RuleBookPageInfo> __result, AbilityMetaCategory metaCategory)
	    {
		AbilityInfo detonator = AbilityManager.AllAbilityInfos.FirstOrDefault((AbilityInfo x) => x.ability == Ability.ExplodeOnDeath);
		if (detonator != null)  // Detonator deals less damage in magmod
		    detonator.rulebookDescription = String.Format(
			"When [creature] dies, the creature opposing it, as well as adjacent friendly creatures, are dealt {0} damage.",
			SceneLoader.ActiveSceneName == "finale_magnificus" ? 5 : 10
		    );
		
		AbilityInfo gemDetonator = AbilityManager.AllAbilityInfos.FirstOrDefault((AbilityInfo x) => x.ability == Ability.ExplodeGems);
		if (gemDetonator != null)  
		    gemDetonator.rulebookDescription = String.Format(
			"When Gem Cards on the owner's side of the board die, they Detonate (the creature opposing them, as well as adjacent friendly creatures, are dealt {0} damage).",
			SceneLoader.ActiveSceneName == "finale_magnificus" ? 5 : 10
		    );

		if (SceneLoader.ActiveSceneName != "finale_magnificus")
		    return;

		__result = new List<RuleBookPageInfo>();

		List<Ability> bannedAbilities = new List<Ability> { Ability.QuadrupleBones, Ability.BeesOnHit, Ability.PermaDeath, Ability.CellTriStrike, Ability.CellDrawRandomCardOnDeath, Ability.CellBuffSelf, Ability.ConduitSpawnGems, Ability.Transformer, Ability.DeleteFile, Ability.LatchBrittle, Ability.LatchDeathShield, Ability.LatchExplodeOnDeath, Ability.FileSizeDamage, Ability.GainBattery, Ability.ConduitNull, Ability.ConduitBuffAttack, Ability.GemsDraw, Ability.DropRubyOnDeath, Ability.ShieldGems };

		List<int> allAbilities = new List<int>();

		allAbilities.AddRange(AbilityManager.AllAbilityInfos.Where(info => info.LocalizedRulebookDescription != "" && !bannedAbilities.Contains(info.ability)).Select(x => (int)x.ability));

		PageRangeInfo pageRangeAbilities = __instance.pageRanges.Find(i => i.type == PageRangeType.Abilities);
		int min = allAbilities.AsQueryable().Min();
		int max = allAbilities.AsQueryable().Max() + 1;

		List<RuleBookPageInfo> list = __instance.ConstructPages(pageRangeAbilities, max, min, idx => allAbilities.Contains(idx), __instance.FillAbilityPage, Localization.Translate("APPENDIX XII, SUBSECTION VI - ABILITIES {0}"));

		__result.AddRange(list);
	    }
	}

	}
}
