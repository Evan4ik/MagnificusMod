using System;
using System.Collections;
using APIPlugin;
using BepInEx;
using DiskCardGame;
using HarmonyLib;
using Pixelplacement;
using UnityEngine;
using UnityEngine.UIElements;
using System.Reflection;
using UnityEngine.UI;

namespace MagnificusMod
{
	public static class CustomResourceFixes
	{
	    //Most of this is ILLspied from Part3ResourcesManager


	    [HarmonyPatch(typeof(ResourcesManager), "ShowAddEnergy")]
	    public class addEnergyFix
	    {
		public static void Prefix(out ResourcesManager __state, ref ResourcesManager __instance)
		{
		    __state = __instance;
		}

		public static IEnumerator Postfix(IEnumerator enumerator, ResourcesManager __state, int amount)
		{
		    if (SceneLoader.ActiveSceneName != "finale_magnificus" || !Singleton<ResourceDrone>.Instance.gameObject.activeSelf) {
			yield return enumerator;
			yield break;
		    }

		    for (int i = __state.PlayerEnergy - amount; i < __state.PlayerEnergy; i++)
		    {
			Singleton<ResourceDrone>.Instance.SetCellOn(i, true);
			yield return new WaitForSeconds(0.05f);
		    }
		    yield break;
		}
	    }

	    [HarmonyPatch(typeof(ResourcesManager), "ShowAddMaxEnergy")]
	    public class maxEnergyFix
	    {
		public static void Prefix(out ResourcesManager __state, ref ResourcesManager __instance)
		{
		    __state = __instance;
		}

		public static IEnumerator Postfix(IEnumerator enumerator, ResourcesManager __state, int amount)
		{
		    if (SceneLoader.ActiveSceneName != "finale_magnificus" || !Singleton<ResourceDrone>.Instance.gameObject.activeSelf) {
			yield return enumerator;
			yield break;
		    }

		    Singleton<ResourceDrone>.Instance.OpenCell(__state.PlayerMaxEnergy - 1);
		    yield return new WaitForSeconds(0.4f);
		    yield break;
		}
	    }

	    [HarmonyPatch(typeof(ResourcesManager), "ShowSpendEnergy")]
	    public class showEnergyFix
	    {
		public static void Prefix(out ResourcesManager __state, ref ResourcesManager __instance)
		{
		    __state = __instance;
		}

		public static IEnumerator Postfix(IEnumerator enumerator, ResourcesManager __state, int amount)
		{
		    if (SceneLoader.ActiveSceneName != "finale_magnificus" || !Singleton<ResourceDrone>.Instance.gameObject.activeSelf) {
			yield return enumerator;
			yield break;
		    }

		    for (int i = __state.PlayerEnergy + amount - 1; i >= __state.PlayerEnergy; i--)
		    {
			AudioController.Instance.PlaySound3D("crushBlip3", MixerGroup.TableObjectsSFX, __state.transform.position, 0.4f, 0f, new AudioParams.Pitch(0.9f + (float)(__state.PlayerEnergy + i) * 0.05f));
			Singleton<ResourceDrone>.Instance.SetCellOn(i, false);
			yield return new WaitForSeconds(0.05f);
		    }
		    yield break;
		}
	    }

	    // This is custom

	    
	    [HarmonyPatch(typeof(ResourcesManager), "ShowAddBones")]
	    public class addBonesFix
	    {
		public static void Prefix(out ResourcesManager __state, ref ResourcesManager __instance)
		{
		    __state = __instance;
		}

		public static IEnumerator Postfix(IEnumerator enumerator, ResourcesManager __state, int amount, CardSlot slot)
		{
		    if (SceneLoader.ActiveSceneName != "finale_magnificus" || Singleton<ResourceDrone>.Instance.transform.Find("Anim").Find("BonePainting") == null) {
			yield return enumerator;
			yield break;
		    }

		    GameObject num = Singleton<ResourceDrone>.Instance.transform.Find("Anim").Find("BonePainting").Find("num").gameObject;
		    UpdateBoneNum(num, __state.PlayerBones);
		    AudioController.Instance.PlaySound3D("token_enter", MixerGroup.TableObjectsSFX, num.transform.position, 0.4f, 0f, new AudioParams.Pitch(0.9f + (float)(__state.PlayerBones) * 0.05f));
		    yield break;
		}
	    }

	    [HarmonyPatch(typeof(ResourcesManager), "ShowSpendBones")]
	    public class spendBonesFix
	    {
		public static void Prefix(out ResourcesManager __state, ref ResourcesManager __instance)
		{
		    __state = __instance;
		}

		public static IEnumerator Postfix(IEnumerator enumerator, ResourcesManager __state, int amount)
		{
		    if (SceneLoader.ActiveSceneName != "finale_magnificus" || Singleton<ResourceDrone>.Instance.transform.Find("Anim").Find("BonePainting") == null) {
			yield return enumerator;
			yield break;
		    }

		    GameObject num = Singleton<ResourceDrone>.Instance.transform.Find("Anim").Find("BonePainting").Find("num").gameObject;
		    UpdateBoneNum(num, __state.PlayerBones);
		    AudioController.Instance.PlaySound3D("token_exit", MixerGroup.TableObjectsSFX, num.transform.position, 0.4f, 0f, new AudioParams.Pitch(0.9f + (float)(__state.PlayerBones) * 0.05f));
		    yield break;
		}
	    }

	    private static void UpdateBoneNum(GameObject num, int playerBones) {
		    num.GetComponent<LifeTotalCounter3D>().ShowValue(playerBones);
		    bool doubleDigit = playerBones >= 10;
		    num.transform.GetChild(1).gameObject.SetActive(doubleDigit);
		    num.transform.GetChild(2).localPosition = new Vector3(doubleDigit ? 10.5f : 4.7f, 0.0191f, 0);
	    }

	    [HarmonyPatch(typeof(MagnificusResourcesManager), "CleanUp")]
	    public class BonesFix
	    {
		public static void Prefix(out MagnificusResourcesManager __state, ref MagnificusResourcesManager __instance)
		{
		    __state = __instance;
		}
	    
		public static IEnumerator Postfix(IEnumerator enumerator, MagnificusResourcesManager __state)
		{
		    //yield return RemoveBones(PlayerBones);
		    __state.PlayerBones = 0;
		    __state.PlayerMaxEnergy = 0;
		    __state.PlayerEnergy = 0;
		    if (Singleton<ResourceDrone>.Instance != null)
			Singleton<ResourceDrone>.Instance.CloseAllCells();
		    if (Singleton<ResourceDrone>.Instance.transform.Find("Anim").Find("BonePainting") != null) {
			GameObject num = Singleton<ResourceDrone>.Instance.transform.Find("Anim").Find("BonePainting").Find("num").gameObject;
			UpdateBoneNum(num, 0);
		    }
		    yield break;
		}
	    }
	}
}
