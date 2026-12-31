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

namespace MagnificusMod
{

	public class Blueprints
	{
		public static List<List<EncounterBlueprintData>> blueprintData = new List<List<EncounterBlueprintData>>
		{
			new List<EncounterBlueprintData>
			{
			ScriptableObject.CreateInstance<MagnificusMod.Region1Blueprints.region1blueprint1>(),
			ScriptableObject.CreateInstance<MagnificusMod.Region1Blueprints.region1blueprint2>(),
			ScriptableObject.CreateInstance<MagnificusMod.Region1Blueprints.region1blueprint3>(),
			ScriptableObject.CreateInstance<MagnificusMod.Region1Blueprints.region1blueprint4>(),
			ScriptableObject.CreateInstance<MagnificusMod.Region1Blueprints.region1blueprint5>(),
			ScriptableObject.CreateInstance<MagnificusMod.Region1Blueprints.region1blueprint6>(),
			ScriptableObject.CreateInstance<MagnificusMod.Region1Blueprints.region1blueprint7>(),
			ScriptableObject.CreateInstance<MagnificusMod.Region1Blueprints.region1blueprint8>(),
			ScriptableObject.CreateInstance<MagnificusMod.Region1Blueprints.region1blueprint9>(),
			ScriptableObject.CreateInstance<MagnificusMod.Region1Blueprints.region1blueprint10>(),
			ScriptableObject.CreateInstance<MagnificusMod.Region1Blueprints.region1blueprint11>(),
			ScriptableObject.CreateInstance<MagnificusMod.Region1Blueprints.region1blueprint12>(),
			ScriptableObject.CreateInstance<MagnificusMod.Region1Blueprints.region1blueprint13>(),
			ScriptableObject.CreateInstance<MagnificusMod.Region1Blueprints.region1blueprint14>(),
			ScriptableObject.CreateInstance<MagnificusMod.Region1Blueprints.region1blueprint15>(),
			ScriptableObject.CreateInstance<MagnificusMod.Region1Blueprints.region1blueprint16>(),
			ScriptableObject.CreateInstance<MagnificusMod.Region1Blueprints.region1blueprint17>()
			},
			new List<EncounterBlueprintData>
			{
			ScriptableObject.CreateInstance<MagnificusMod.Region2Blueprints.region2blueprint1>(),
			ScriptableObject.CreateInstance<MagnificusMod.Region2Blueprints.region2blueprint2>(),
			ScriptableObject.CreateInstance<MagnificusMod.Region2Blueprints.region2blueprint3>(),
			ScriptableObject.CreateInstance<MagnificusMod.Region2Blueprints.region2blueprint4>(),
			ScriptableObject.CreateInstance<MagnificusMod.Region2Blueprints.region2blueprint5>(),
			ScriptableObject.CreateInstance<MagnificusMod.Region2Blueprints.region2blueprint6>(),
			ScriptableObject.CreateInstance<MagnificusMod.Region2Blueprints.region2blueprint7>(),
			ScriptableObject.CreateInstance<MagnificusMod.Region2Blueprints.region2blueprint8>(),
			ScriptableObject.CreateInstance<MagnificusMod.Region2Blueprints.region2blueprint9>(),
			ScriptableObject.CreateInstance<MagnificusMod.Region2Blueprints.region2blueprint10>(),
			ScriptableObject.CreateInstance<MagnificusMod.Region2Blueprints.region2blueprint11>(),
			ScriptableObject.CreateInstance<MagnificusMod.Region2Blueprints.region2blueprint12>(),
			ScriptableObject.CreateInstance<MagnificusMod.Region2Blueprints.region2blueprint13>(),
			ScriptableObject.CreateInstance<MagnificusMod.Region2Blueprints.region2blueprint14>(),
			ScriptableObject.CreateInstance<MagnificusMod.Region2Blueprints.region2blueprint15>(),
			ScriptableObject.CreateInstance<MagnificusMod.Region2Blueprints.region2blueprint16>(),
			ScriptableObject.CreateInstance<MagnificusMod.Region2Blueprints.region2blueprint17>(),
			},										     
			new List<EncounterBlueprintData>						     
			{
			ScriptableObject.CreateInstance<MagnificusMod.Region3Blueprints.region3blueprint1>(),
			ScriptableObject.CreateInstance<MagnificusMod.Region3Blueprints.region3blueprint2>(),
			ScriptableObject.CreateInstance<MagnificusMod.Region3Blueprints.region3blueprint3>(),
			ScriptableObject.CreateInstance<MagnificusMod.Region3Blueprints.region3blueprint4>(),
			ScriptableObject.CreateInstance<MagnificusMod.Region3Blueprints.region3blueprint5>(),
			ScriptableObject.CreateInstance<MagnificusMod.Region3Blueprints.region3blueprint6>(),
			ScriptableObject.CreateInstance<MagnificusMod.Region3Blueprints.region3blueprint7>(),
			ScriptableObject.CreateInstance<MagnificusMod.Region3Blueprints.region3blueprint8>(),
			ScriptableObject.CreateInstance<MagnificusMod.Region3Blueprints.region3blueprint9>(),
			ScriptableObject.CreateInstance<MagnificusMod.Region3Blueprints.region3blueprint10>(),
			ScriptableObject.CreateInstance<MagnificusMod.Region3Blueprints.region3blueprint11>(),
			ScriptableObject.CreateInstance<MagnificusMod.Region3Blueprints.region3blueprint12>(),
			ScriptableObject.CreateInstance<MagnificusMod.Region3Blueprints.region3blueprint13>(),
			ScriptableObject.CreateInstance<MagnificusMod.Region3Blueprints.region3blueprint14>(),
			ScriptableObject.CreateInstance<MagnificusMod.Region3Blueprints.region3blueprint15>(),
			ScriptableObject.CreateInstance<MagnificusMod.Region3Blueprints.region3blueprint16>(),
			ScriptableObject.CreateInstance<MagnificusMod.Region3Blueprints.region3blueprint17>(),
			ScriptableObject.CreateInstance<MagnificusMod.Region3Blueprints.region3blueprint18>(),
			ScriptableObject.CreateInstance<MagnificusMod.Region3Blueprints.region3blueprint19>(),
			}
		};

	}
}
