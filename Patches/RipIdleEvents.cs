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
    class RipIdle
    {
		[HarmonyPatch(typeof(SpiderIdleEvent), "EventSequence")]
		public class spiderlol
		{
			public static IEnumerator Postfix(IEnumerator enumerator)
			{

			    if (SceneLoader.ActiveSceneName != "finale_magnificus")
				yield return enumerator;
			    yield break;
			}
		}

		[HarmonyPatch(typeof(LookOffIdleEvent), "EventSequence")]
		public class spiderlol2
		{
			public static IEnumerator Postfix(IEnumerator enumerator)
			{
			    if (SceneLoader.ActiveSceneName != "finale_magnificus")
				yield return enumerator;
			    yield break;
			}
		}

		[HarmonyPatch(typeof(FingerTappingIdleEvent), "EventSequence")]
		public class spiderlol3
		{
			public static IEnumerator Postfix(IEnumerator enumerator)
			{
			    if (SceneLoader.ActiveSceneName != "finale_magnificus")
				yield return enumerator;
			    yield break;
			}
		}
	}
}
