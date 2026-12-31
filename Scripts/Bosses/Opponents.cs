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
using BossBlueprints = MagnificusMod.BossBlueprints;

namespace MagnificusMod
{
    class BossOpponents
    {


        [HarmonyPatch(typeof(TurnManager), "UpdateSpecialSequencer", new Type[]
        {
            typeof(string)
        })]
        public class SequencerPatch : TurnManager
        {
            public static bool Prefix(TurnManager __instance, string specialBattleId)
            {
                switch (specialBattleId)
                {
                    case "GoobertSequencer":
                        GameObject.Destroy(__instance.SpecialSequencer);
                        __instance.GetType().GetProperty("SpecialSequencer").SetValue(__instance, __instance.gameObject.AddComponent(typeof(GoobertSequencer)));
                        return false;
                    case "EspeararaSequencer":
                        GameObject.Destroy(__instance.SpecialSequencer);
                        __instance.GetType().GetProperty("SpecialSequencer").SetValue(__instance, __instance.gameObject.AddComponent(typeof(EspeararaSequencer)));
                        return false;
                    case "LonelyMageSequencer":
                        GameObject.Destroy(__instance.SpecialSequencer);
                        __instance.GetType().GetProperty("SpecialSequencer").SetValue(__instance, __instance.gameObject.AddComponent(typeof(LonelyMageSequencer)));
                        return false;
                    case "MagnificusSequencer":
                        GameObject.Destroy(__instance.SpecialSequencer);
                        __instance.GetType().GetProperty("SpecialSequencer").SetValue(__instance, __instance.gameObject.AddComponent(typeof(MagnificusSequencer)));
                        return false;

                    case "GoranjSequencer":
                        GameObject.Destroy(__instance.SpecialSequencer);
                        __instance.GetType().GetProperty("SpecialSequencer").SetValue(__instance, __instance.gameObject.AddComponent(typeof(GoranjSequencer)));
                        return false;
                    case "OrluSequencer":
                        GameObject.Destroy(__instance.SpecialSequencer);
                        __instance.GetType().GetProperty("SpecialSequencer").SetValue(__instance, __instance.gameObject.AddComponent(typeof(OrluSequencer)));
                        return false;
                    case "BleeneSequencer":
                        GameObject.Destroy(__instance.SpecialSequencer);
                        __instance.GetType().GetProperty("SpecialSequencer").SetValue(__instance, __instance.gameObject.AddComponent(typeof(BleeneSequencer)));
                        return false;
                    case "MagnusSequencer":
                        GameObject.Destroy(__instance.SpecialSequencer);
                        __instance.GetType().GetProperty("SpecialSequencer").SetValue(__instance, __instance.gameObject.AddComponent(typeof(MagnusSequencer)));
                        return false;


                    case "BleachBattleSequencer":
                        GameObject.Destroy(__instance.SpecialSequencer);
                        __instance.GetType().GetProperty("SpecialSequencer").SetValue(__instance, __instance.gameObject.AddComponent(typeof(BleachBattleSequencer)));
                        return false;
                }
                return true;
            }
        }
        public class GoobertOpponnent : Part1BossOpponent
        {
            public static readonly InscryptionAPI.Encounters.OpponentManager.FullOpponent FullOpponent = InscryptionAPI.Encounters.OpponentManager.Add(MagnificusMod.Plugin.PluginGuid, "GoobertOpponnent", GoobertSequencer.ID, typeof(GoobertOpponnent));
            public static readonly Opponent.Type ID = InscryptionAPI.Encounters.OpponentManager.Add(MagnificusMod.Plugin.PluginGuid, "GoobertOpponnent", GoobertSequencer.ID, typeof(GoobertOpponnent)).Id;
            public override string DefeatedPlayerDialogue
            {
                get
                {
                    return "Disappointing...";
                }
            }

            public bool gooedCards = false;

            public override IEnumerator IntroSequence(EncounterData encounter)
            {
                Singleton<TextDisplayer>.Instance.gameObject.SetActive(false);
                GameObject.Find("PerspectiveUICamera").transform.Find("TextDisplayer").gameObject.SetActive(true);
                AudioController.Instance.FadeOutLoop(0.75f, Array.Empty<int>());
                yield return base.IntroSequence(encounter);
                yield return new WaitForSeconds(0.75f);
                this.SetSceneEffectsShown(true);
                Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, true);
                yield return new WaitForSeconds(1.55f);
                GameObject.Find("GameTable").transform.Find("Goober").transform.localPosition = new Vector3(0, 6, 26);
                GameObject.Find("GameTable").transform.Find("Goober").transform.rotation = Quaternion.Euler(0, 180, 0);
                GameObject.Find("GameTable").transform.Find("Goober").gameObject.SetActive(true);
		GameObject goo = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
		goo.name = "bossGooFloor";
		GameObject.DestroyImmediate(goo.GetComponent<CapsuleCollider>());
		goo.transform.position = GameObject.Find("GameTable").transform.Find("Goober").transform.position + new Vector3(0, -15f, 34);
		goo.transform.localScale = new Vector3(20f, 0.1f, 20f);
		goo.GetComponent<MeshRenderer>().material = new Material(WallTextures.WallMaterials[8]);
		goo.GetComponent<MeshRenderer>().material.mainTextureScale = new Vector2(5, 5);
		goo.gameObject.AddComponent<UVScroller>();
		goo.GetComponent<UVScroller>().XscrollSpeed = 0.001f;
		goo.GetComponent<UVScroller>().YscrollSpeed = 0.001f;
                yield return new WaitForSeconds(0.75f);
		GameObject.Find("deckLight").transform.parent.gameObject.GetComponent<Light>().intensity = 2.25f;
		GameObject.Find("deckLight").transform.parent.gameObject.GetComponent<Light>().color = new Color(0.8f, 1, 0.2f, 1);
                Singleton<ViewManager>.Instance.SwitchToView(View.BossCloseup, false, true);
                base.StartCoroutine(GameObject.Find("TextDisplayer").GetComponent<TextDisplayer>().ShowThenClear("ARRGH!!!", 1.5f, 0f, Emotion.Anger, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Goo, null));
                yield return new WaitForSeconds(0.7f);
		Tween.LocalScale(goo.transform, new Vector3(400f, 0.1f, 400f), 10f, 0.15f, Tween.EaseOut);
                AudioController.Instance.SetLoopAndPlay("Goo_Mage", 0, true, true);
                AudioController.Instance.SetLoopVolume(0.35f, 0.25f, 0, true);
                yield return new WaitForSeconds(0.81f);
                CustomTextDisplayerStuff.setBaseTextDisplayerOn(false);

		GameObject obj = CreateBattleBg();

		obj.GetComponent<MeshRenderer>().material.mainTexture = Tools.getImage("stars.png");
		obj.GetComponent<MeshRenderer>().material.mainTextureScale = new Vector2(7, 7);
		obj.GetComponent<MeshRenderer>().material.color = new Color(1f, 1f, 1f, 1f);
		obj.gameObject.AddComponent<UVScroller>();
		obj.GetComponent<UVScroller>().XscrollSpeed = 0.0025f;
		obj.GetComponent<UVScroller>().YscrollSpeed = 0.0005f;

		Tween.LocalScale(obj.transform, new Vector3(180, 165, 165), 8.5f, 1.5f, Tween.EaseOut);
                Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, false);
                yield break;
            }

	    private static GameObject CreateBattleBg(string name = "battlebg", bool transparent = false) {
		GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
		obj.transform.parent = GameObject.Find("GameTable").transform;
		obj.name = name;
		obj.transform.localPosition = new Vector3(0f, 0f, 50);
		obj.transform.localScale = Vector3.one * 1500;
		GameObject.DestroyImmediate(obj.GetComponent<SphereCollider>());
		MeshFilter meshCollider = obj.GetComponent<MeshFilter>();

		var mesh = meshCollider.mesh;
		mesh.triangles = mesh.triangles.Reverse().ToArray();
		mesh.normals = mesh.normals.Select(n => -n).ToArray();

		if (!transparent)
		    return obj;

		obj.GetComponent<MeshRenderer>().material.SetFloat("_Mode", 3f);
		obj.GetComponent<MeshRenderer>().material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
		obj.GetComponent<MeshRenderer>().material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
		obj.GetComponent<MeshRenderer>().material.SetInt("_ZWrite", 0);
		obj.GetComponent<MeshRenderer>().material.DisableKeyword("_ALPHATEST_ON");
		obj.GetComponent<MeshRenderer>().material.EnableKeyword("_ALPHABLEND_ON");
		obj.GetComponent<MeshRenderer>().material.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
		return obj;
	    }

            public override void SetSceneEffectsShown(bool showEffects)
            {

                if (showEffects)
                {
                    Color darkLimeGreen = GameColors.Instance.darkLimeGreen;
                    darkLimeGreen.a = 0.5f;
                    foreach (CardSlot cardSlot in Singleton<BoardManager>.Instance.AllSlots)
                    {
                        cardSlot.SetColors(darkLimeGreen, GameColors.Instance.limeGreen, GameColors.Instance.darkLimeGreen);
                    }
                }
                else
                {
                    foreach (CardSlot cardSlot in Singleton<BoardManager>.Instance.AllSlots)
                    {
                        cardSlot.ResetColors();
                    }
                }
            }

            public override IEnumerator StartNewPhaseSequence()
            {
                Singleton<MagnificusLifeManager>.Instance.opponentLife = 10;
                Singleton<MagnificusLifeManager>.Instance.opponentLifeCounter.ShowValue(10);
                //if (SaveManager.saveFile.ascensionActive && MagnificusMod.Generation.challenges.Contains("MoreHpOpponent"))
                //{
                    //Singleton<MagnificusLifeManager>.Instance.opponentLife = 15;
                    //Singleton<MagnificusLifeManager>.Instance.opponentLifeCounter.ShowValue(15);
		    //}
                Singleton<ViewManager>.Instance.Controller.LockState = ViewLockState.Locked;
                yield return this.NewPhaseSequence();
                yield return base.ClearQueue();
                base.Blueprint = ScriptableObject.CreateInstance<BossBlueprints.GoobertP2Blueprint>();
                if (RunState.Run.regionTier > 1)
                {
                    base.Blueprint = ScriptableObject.CreateInstance<BossBlueprints.GoobertP2BlueprintBUFF>();
                }
                List<List<CardInfo>> plan = EncounterBuilder.BuildOpponentTurnPlan(base.Blueprint, 0, false);
                base.ReplaceAndAppendTurnPlan(plan);
                Singleton<ViewManager>.Instance.Controller.LockState = ViewLockState.Unlocked;
                yield break;
            }

            public IEnumerator NewPhaseSequence()
            {
                base.TurnPlan.Clear();
                int num = 0;
                foreach (CardSlot cardSlot2 in Singleton<BoardManager>.Instance.PlayerSlotsCopy)
                {
                    if (cardSlot2.Card != null)
			num++;
                }
		Singleton<ViewManager>.Instance.SwitchToView(View.OpponentQueue);
		CustomTextDisplayerStuff.setBaseTextDisplayerOn(true);
                if (num <= 0) {
		    yield return GameObject.Find("TextDisplayer").GetComponent<TextDisplayer>().ShowUntilInput("WHAT? You have NOTHING?", -0.65f, 0.4f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Goo, null, true);
		    yield return GameObject.Find("TextDisplayer").GetComponent<TextDisplayer>().ShowUntilInput("Alright..", -0.65f, 0.4f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Goo, null, true);
		    CustomTextDisplayerStuff.setBaseTextDisplayerOn(false);
		    yield break;
		}
		for (int i = 0; i < GameObject.Find("OpponentSlots").transform.childCount; i++)
		{
		    GameObject.Find("OpponentSlots").transform.GetChild(i).transform.Find("QueuedCardFrame").gameObject.SetActive(false);
		}

		GameObject obj = CreateBattleBg("gooBattleBg", true);

		obj.GetComponent<MeshRenderer>().material.mainTexture = WallTextures.goo;
		obj.GetComponent<MeshRenderer>().material.color = new Color(0f, 0f, 0f, 0f);
		obj.GetComponent<MeshRenderer>().material.mainTextureScale = new Vector2(5, 4);
		obj.transform.localScale = new Vector3(120, 100, 100);
		obj.gameObject.AddComponent<UVScroller>();
		obj.GetComponent<UVScroller>().XscrollSpeed = 0.0055f;
		obj.GetComponent<UVScroller>().YscrollSpeed = 0.0010f;
		Tween.Color(obj.GetComponent<MeshRenderer>().material, new Color(1f, 1f, 0.65f, 0.55f), 4.0f, 4f, Tween.EaseIn);

		yield return GameObject.Find("TextDisplayer").GetComponent<TextDisplayer>().ShowUntilInput("Don't you think those cards are a little too powerful?", -0.65f, 0.4f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Goo, null, true);
		foreach (CardSlot cardSlot in Singleton<BoardManager>.Instance.PlayerSlotsCopy)
		{
		    if (cardSlot.Card == null)
			continue;
		    CardModificationInfo cardModificationInfo = new CardModificationInfo();
		    cardModificationInfo.nonCopyable = true;
		    cardModificationInfo.singletonId = "goodebuff";
		    if (cardSlot.Card.Attack > 0)
		    {
			cardModificationInfo.attackAdjustment = -1;
		    }
		    cardModificationInfo.healthAdjustment = 0;
		    cardSlot.Card.AddTemporaryMod(cardModificationInfo);
		    int dex = cardSlot.Index;
		    GameObject model = GameObject.Find("PlayerSlots").transform.GetChild(dex).GetChild(5).gameObject;

		    GameObject gooDecal = GameObject.Instantiate(model.transform.Find("RenderStatsLayer").Find("Quad").gameObject);
		    gooDecal.transform.parent = model.transform.Find("RenderStatsLayer");
		    gooDecal.name = "gooDecal";
		    gooDecal.GetComponent<MeshRenderer>().material.mainTexture = Resources.Load("art/cards/decals/decal_paint_" + (Random.RandomRangeInt(1, 3))) as Texture2D;
		    gooDecal.transform.localPosition = new Vector3(0, 0, -0.001f);
		    gooDecal.transform.localRotation = Quaternion.Euler(0, 0, 0);
		    gooDecal.transform.localScale = new Vector3(1.075f, 1.045f, 1);
		    gooDecal.SetActive(true);

		    model.GetComponent<Card>().RenderCard();
		}
		AudioController.Instance.PlaySound2D("magnificus_brush_splatter_bleach", MixerGroup.None, 0.5f, 0f, null, null, null, null, false);
		yield return new WaitForSeconds(0.25f);
		AudioController.Instance.PlaySound2D("Footsteps_Goo#5", MixerGroup.None, 0.5f, 0f, null, null, null, null, false);
		yield return new WaitForSeconds(0.1f);
		yield return GameObject.Find("TextDisplayer").GetComponent<TextDisplayer>().ShowUntilInput("That's better.", -0.65f, 0.4f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Goo, null, true);
		yield return new WaitForSeconds(0.1f);
		CustomTextDisplayerStuff.setBaseTextDisplayerOn(false);
		List<CardSlot> list = Singleton<BoardManager>.Instance.OpponentSlotsCopy.FindAll((CardSlot x) => x.opposingSlot.Card == null);
		foreach (CardSlot slot in list)
		{
		    yield return Singleton<BoardManager>.Instance.CreateCardInSlot(CardLoader.GetCardByName("mag_goo"), slot, 0.2f, true);
		    yield return new WaitForSeconds(0.25f);
		    GameObject.Find("OpponentSlots").transform.GetChild(slot.Index).transform.Find("QueuedCardFrame").gameObject.SetActive(false);
		}
		gooedCards = true;
                yield break;
            }

            public override IEnumerator OutroSequence(bool wasDefeated)
            {
		Tween.Color(GameObject.Find("gooBattleBg").GetComponent<MeshRenderer>().material, new Color(1f, 1f, 1f, 0f), 3.0f, 0f, Tween.EaseIn);
		Tween.LocalScale(GameObject.Find("bossGooFloor").transform, new Vector3(0.1f, 0.1f, 0.1f), 3f, 0f, Tween.EaseIn);
                yield return base.OutroSequence(wasDefeated);
            }
        }

        public class EspeararaOpponnent : Part1BossOpponent
        {
            public static readonly InscryptionAPI.Encounters.OpponentManager.FullOpponent FullOpponent = InscryptionAPI.Encounters.OpponentManager.Add(MagnificusMod.Plugin.PluginGuid, "EspeararaOpponnent", EspeararaSequencer.ID, typeof(EspeararaOpponnent));
            public static readonly Opponent.Type ID = InscryptionAPI.Encounters.OpponentManager.Add(MagnificusMod.Plugin.PluginGuid, "EspeararaOpponnent", EspeararaSequencer.ID, typeof(EspeararaOpponnent)).Id;
            public override string DefeatedPlayerDialogue
            {
                get
                {
                    return "My Pike Mage bests another opponent...";
                }
            }

            public static IEnumerator paintTheFloor()
            {
                for (float i = 0; i < 100; i++)
                {
                    float modify = i / 400f;
                    GameObject.Find("DungeonFloor").transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.color = new Color(0.25f + modify, 0.25f - modify, 0.25f - modify, 1);
                    yield return new WaitForSeconds(0.01f);
                }
                //GameObject.Find("DungeonFloor").transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.color = new Color(0.5f, 0, 0, 1);
                yield break;
            }

            public override IEnumerator IntroSequence(EncounterData encounter)
            {
                AudioController.Instance.FadeOutLoop(0.75f, Array.Empty<int>());
                yield return base.IntroSequence(encounter);
                Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, true);

                GameObject.Find("Player").transform.Find("PixelCameraParent").Find("Pixel Camera").gameObject.GetComponent<Camera>().backgroundColor = new Color(0.4f, 0, 0);

                CustomTextDisplayerStuff.switchToSpeakerStyle(1);
                AudioController.Instance.SetLoopAndPlay("Pike_Mage", 0, true, true);
                AudioController.Instance.SetLoopVolume(0.85f, 0.25f, 0, true);
                yield return new WaitForSeconds(1.55f);
                GameObject.Find("GameTable").transform.Find("Espeara").transform.localPosition = new Vector3(0, -10f, 36f);
                GameObject.Find("GameTable").transform.Find("Espeara").transform.localScale = new Vector3(5, 0, 5);
                GameObject.Find("GameTable").transform.Find("Espeara").transform.localRotation = Quaternion.Euler(1, 270, 320);
                GameObject.Find("GameTable").transform.Find("Espeara").gameObject.SetActive(true);
                Tween.LocalScale(GameObject.Find("GameTable").transform.Find("Espeara"), new Vector3(5, 6.5f, 5), 0.75f, 0f);
                Tween.LocalScale(GameObject.Find("GameTable").transform.Find("Espeara"), new Vector3(5, 5, 5), 0.2f, 0.751f);
                Tween.LocalRotation(GameObject.Find("GameTable").transform.Find("Espeara"), Quaternion.Euler(1, 270, 400), 0.3f, 0.351f);
                Tween.LocalRotation(GameObject.Find("GameTable").transform.Find("Espeara"), Quaternion.Euler(1, 270, 360), 0.5f, 0.651f);

                yield return new WaitForSeconds(0.25f);
                AudioController.Instance.PlaySound2D("pikespawn", MixerGroup.None, 0.5f, 0f, null, null, null, null, false);
                yield return new WaitForSeconds(0.5f);
                this.SetSceneEffectsShown(true);
                Singleton<ViewManager>.Instance.SwitchToView(View.BossCloseup, false, true);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Just imagine.. You are an ice cube, slowly melting in a hot pan..", -2f, 0f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);

                yield return new WaitForSeconds(1f);
                CustomTextDisplayerStuff.switchToSpeakerStyle(0);
                Singleton<ViewController>.Instance.LockState = ViewLockState.Unlocked;
                Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, false);
                GameObject.Find("GameTable").transform.Find("Espeara").gameObject.AddComponent<SineWaveRotation>();
                GameObject.Find("GameTable").transform.Find("Espeara").gameObject.GetComponent<SineWaveRotation>().originalRotation = new Vector3(1, 270, 0);
                GameObject.Find("GameTable").transform.Find("Espeara").gameObject.GetComponent<SineWaveRotation>().xMagnitude = -2f;
                GameObject.Find("GameTable").transform.Find("Espeara").gameObject.GetComponent<SineWaveRotation>().speed = 1;
                base.StartCoroutine(paintTheFloor());

		GameObject obj = CreateBattleBg();

		obj.GetComponent<MeshRenderer>().material.mainTexture = Tools.getImage("pikebattleaura.png");
		obj.GetComponent<MeshRenderer>().material.mainTextureScale = new Vector2(7, 7);
		obj.GetComponent<MeshRenderer>().material.color = new Color(1f, 1f, 1f, 0.5f);
		obj.gameObject.AddComponent<UVScroller>();
		obj.GetComponent<UVScroller>().XscrollSpeed = 0.0025f;
		obj.GetComponent<UVScroller>().YscrollSpeed = 0.0005f;

		Tween.LocalScale(obj.transform, new Vector3(215, 200, 200), 8.5f, 1.5f, Tween.EaseOut);
                yield return new WaitForSeconds(0.75f);
                Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, false);
                yield break;
            }

	    private static GameObject CreateBattleBg(string name = "battlebg") {
		GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
		obj.transform.parent = GameObject.Find("GameTable").transform;
		obj.name = name;
		obj.transform.localPosition = new Vector3(0f, 0f, 50);
		obj.transform.localScale = Vector3.one * 1500;
		GameObject.DestroyImmediate(obj.GetComponent<SphereCollider>());
		MeshFilter meshCollider = obj.GetComponent<MeshFilter>();

		var mesh = meshCollider.mesh;
		mesh.triangles = mesh.triangles.Reverse().ToArray();
		mesh.normals = mesh.normals.Select(n => -n).ToArray();

		obj.GetComponent<MeshRenderer>().material.SetFloat("_Mode", 3f);
		obj.GetComponent<MeshRenderer>().material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
		obj.GetComponent<MeshRenderer>().material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
		obj.GetComponent<MeshRenderer>().material.SetInt("_ZWrite", 0);
		obj.GetComponent<MeshRenderer>().material.DisableKeyword("_ALPHATEST_ON");
		obj.GetComponent<MeshRenderer>().material.EnableKeyword("_ALPHABLEND_ON");
		obj.GetComponent<MeshRenderer>().material.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
		return obj;
	    }

            public override void SetSceneEffectsShown(bool showEffects)
            {
                if (showEffects)
                {
                    Color brownOrange = GameColors.Instance.brownOrange;
                    brownOrange.a = 0.5f;
                    foreach (CardSlot cardSlot in Singleton<BoardManager>.Instance.AllSlots)
                    {
                        cardSlot.SetColors(GameColors.Instance.orange, brownOrange, GameColors.Instance.orange);
                    }
                }
                else
                {
                    /*
					if (!SaveManager.saveFile.ascensionActive)
					{
						Singleton<TextDisplayer>.Instance.ShowMessage("its over!!");
						Singleton<TableVisualEffectsManager>.Instance.ResetTableColors();
					}
					else
					{
						base.StartCoroutine(KayceeEnd());
					}
					*/
                    foreach (CardSlot cardSlot in Singleton<BoardManager>.Instance.AllSlots)
                    {
                        cardSlot.ResetColors();
                    }
                }
            }

            public override IEnumerator StartNewPhaseSequence()
            {
                Singleton<MagnificusLifeManager>.Instance.opponentLife = 10;
                Singleton<MagnificusLifeManager>.Instance.opponentLifeCounter.ShowValue(10);
                //if (SaveManager.saveFile.ascensionActive && MagnificusMod.Generation.challenges.Contains("MoreHpOpponent"))
                //{
                    //Singleton<MagnificusLifeManager>.Instance.opponentLife = 15;
                    //Singleton<MagnificusLifeManager>.Instance.opponentLifeCounter.ShowValue(15);
		    //}
                Singleton<ViewManager>.Instance.Controller.LockState = ViewLockState.Locked;
                yield return base.ClearQueue();
                yield return this.NewPhaseSequence();
                base.Blueprint = ScriptableObject.CreateInstance<BossBlueprints.EspeararaP2Blueprint>();
                List<List<CardInfo>> plan = EncounterBuilder.BuildOpponentTurnPlan(base.Blueprint, 0, false);
                base.ReplaceAndAppendTurnPlan(plan);
                Singleton<ViewManager>.Instance.Controller.LockState = ViewLockState.Unlocked;
                yield break;
            }

            public IEnumerator NewPhaseSequence()
            {
		CustomTextDisplayerStuff.switchToSpeakerStyle(1);
		GameObject battlebg = GameObject.Find("battlebg");
		Tween.Color(battlebg.GetComponent<MeshRenderer>().material, new Color(1f, 1f, 1f, 0.75f), 2.0f, 1f, Tween.EaseIn);
		battlebg.GetComponent<UVScroller>().XscrollSpeed = 0.0085f;
		Tween.LocalScale(battlebg.transform, new Vector3(155, 200, 155), 2.5f, 0.5f, Tween.EaseOut);

                Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, true);
		yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Haha.. Alright. Let's heat things up then.", 1.5f, 0.4f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);

		GameObject obj = CreateBattleBg("lavabg");

		obj.GetComponent<MeshRenderer>().material.mainTexture = WallTextures.lavafloor;
		obj.GetComponent<MeshRenderer>().material.mainTextureScale = new Vector2(10, 10);
		obj.GetComponent<MeshRenderer>().material.color = new Color(1f, 1f, 1f, 0.5f);
		obj.gameObject.AddComponent<UVScroller>();
		obj.GetComponent<UVScroller>().XscrollSpeed = 0.0055f;

		Tween.LocalScale(obj.transform, new Vector3(215, 200, 200), 8.5f, 2.5f, Tween.EaseOut);

                Singleton<ViewManager>.Instance.SwitchToView(View.OpponentQueue, false, true);
                base.TurnPlan.Clear();
                List<CardSlot> freeSlots = Singleton<BoardManager>.Instance.OpponentSlotsCopy.FindAll((CardSlot x) => x.Card == null);
                if (freeSlots.Count > 0)
                {
                    yield return new WaitForSeconds(0.1f);
                    for (int i = 0; freeSlots.Count > 0 && i < 2; i++)
                    {
                        CardSlot cardSlot = freeSlots[Random.RandomRangeInt(0, freeSlots.Count)];
                        if (cardSlot.Card == null)
                        {
                            yield return new WaitForSeconds(0.1f);
                            yield return Singleton<BoardManager>.Instance.CreateCardInSlot(CardLoader.GetCardByName("mag_BOSStrapspear"), cardSlot, 0.1f, true);
                            freeSlots.Remove(cardSlot);
                        }
                    }
                    Singleton<ViewManager>.Instance.SwitchToView(View.OpponentQueue, false, true);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("These enchanted spears won't just damage your cards..", 1.5f, 0.4f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
                    yield return new WaitForSeconds(0.5f);
                    Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, false);
                }
		CustomTextDisplayerStuff.switchToSpeakerStyle(0);
                yield break;
            }

            public override IEnumerator OutroSequence(bool wasDefeated)
            {
		Tween.Color(GameObject.Find("battlebg").GetComponent<MeshRenderer>().material, new Color(1f, 1f, 1f, 0f), 3.0f, 0f, Tween.EaseIn);
		Tween.Color(GameObject.Find("lavabg").GetComponent<MeshRenderer>().material, new Color(1f, 1f, 1f, 0f), 3.0f, 0f, Tween.EaseIn);
                yield return base.OutroSequence(wasDefeated);
            }

            public bool triggeredEnchantedSpear = false;
        }

        public class LonelyMageOpponnent : Part1BossOpponent
        {
            public static readonly InscryptionAPI.Encounters.OpponentManager.FullOpponent FullOpponent = InscryptionAPI.Encounters.OpponentManager.Add(MagnificusMod.Plugin.PluginGuid, "LonelyMageOpponnent", LonelyMageSequencer.ID, typeof(LonelyMageOpponnent));
            public static readonly Opponent.Type ID = InscryptionAPI.Encounters.OpponentManager.Add(MagnificusMod.Plugin.PluginGuid, "LonelyMageOpponnent", LonelyMageSequencer.ID, typeof(LonelyMageOpponnent)).Id;
            public override string DefeatedPlayerDialogue
            {
                get
                {
                    return "Yet another student, hit off guard by my Lonely Mage..";
                }
            }

            public int phase = 1;

            public int TurnTimerTriggered = 0;

            public bool TurnTimerDialogue = false;

            public override IEnumerator IntroSequence(EncounterData encounter)
            {
                phase = 1;
                TurnTimerDialogue = false;
                Plugin.specialBossSequence = true;
                CustomTextDisplayerStuff.switchToSpeakerStyle(2);
                AudioController.Instance.FadeOutLoop(0.75f, Array.Empty<int>());
                yield return base.IntroSequence(encounter);
                Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, true);
                GameObject.Find("GameTable").transform.Find("LonelyMage").transform.localPosition = new Vector3(0, 1, 15);
                GameObject.Find("GameTable").transform.Find("LonelyMage").gameObject.SetActive(true);
                GameObject.Find("GameTable").transform.Find("LonelyMage").transform.GetChild(2).GetChild(0).GetChild(0).GetChild(1).Find("LeftEye").localScale = new Vector3(1, 1, 1);
                GameObject.Find("GameTable").transform.Find("LonelyMage").transform.GetChild(2).GetChild(0).GetChild(0).GetChild(2).Find("RightEye").localScale = new Vector3(-1, -1, -1);
                GameObject.Find("GameTable").transform.Find("LonelyMage").GetComponent<Animator>().speed = 1;
                yield return new WaitForSeconds(2f);
                this.SetSceneEffectsShown(true);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("W-What? A challenger?", -0.5f, 0f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                yield return new WaitForSeconds(0.26f);
                Singleton<ViewManager>.Instance.SwitchToView(View.BossCloseup, false, true);
                AudioController.Instance.SetLoopAndPlay("Lonely_Mage", 0, true, true);
                AudioController.Instance.SetLoopVolume(0.85f, 0.25f, 0, true);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("FINALLY!! STIMULATION!", -1f, 0f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                Singleton<ViewController>.Instance.LockState = ViewLockState.Unlocked;
                Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, false);
                yield return new WaitForSeconds(1f);
                CustomTextDisplayerStuff.switchToSpeakerStyle(0);
                Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, false);
                yield return new WaitForSeconds(0.15f);
                yield break;
            }

            public override void SetSceneEffectsShown(bool showEffects)
            {

                if (showEffects)
                {
                    foreach (CardSlot cardSlot in Singleton<BoardManager>.Instance.AllSlots)
                    {
                        cardSlot.SetColors(new Color(0, 0.3f, 0.8f, 0.5f), new Color(0, 0.3f, 0.8f, 1), new Color(0, 0.8f, 0.8f, 1));
                    }
                }
                else
                {
                    foreach (CardSlot cardSlot in Singleton<BoardManager>.Instance.AllSlots)
                    {
                        cardSlot.ResetColors();
                    }
                }
            }



            public override IEnumerator StartNewPhaseSequence()
            {
                phase = 2;
                Singleton<MagnificusLifeManager>.Instance.opponentLife = 10;
                Singleton<MagnificusLifeManager>.Instance.opponentLifeCounter.ShowValue(10);
                //if (SaveManager.saveFile.ascensionActive && MagnificusMod.Generation.challenges.Contains("MoreHpOpponent"))
                //{
                    //Singleton<MagnificusLifeManager>.Instance.opponentLife = 15;
                    //Singleton<MagnificusLifeManager>.Instance.opponentLifeCounter.ShowValue(15);
		    //}
                Singleton<ViewManager>.Instance.SwitchToView(View.OpponentQueue, false, true);
                Singleton<ViewManager>.Instance.Controller.LockState = ViewLockState.Locked;
                yield return new WaitForSeconds(0.5f);
                yield return this.NewPhaseSequence();
                base.Blueprint = ScriptableObject.CreateInstance<BossBlueprints.LonelyMageP2BlueprintNERF>();
                if (RunState.Run.regionTier > 0)
                {
                    base.Blueprint = ScriptableObject.CreateInstance<BossBlueprints.LonelyMageP2Blueprint>();
                }
                List<List<CardInfo>> plan = EncounterBuilder.BuildOpponentTurnPlan(base.Blueprint, 0, false);
                base.ReplaceAndAppendTurnPlan(plan);
                Singleton<ViewManager>.Instance.Controller.LockState = ViewLockState.Unlocked;
                yield break;
            }

            public IEnumerator NewPhaseSequence()
            {
                base.TurnPlan.Clear();
                CustomTextDisplayerStuff.switchToSpeakerStyle(2);
                Singleton<ViewManager>.Instance.SwitchToView(View.OpponentQueue, false, true);
                yield return new WaitForSeconds(0.15f);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("I'M STILL NOT STIMULATED ENOUGH!!", 0f, 0f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("I HAVE THE URGE TO SEARCH A CARD PILE!", 0f, 0f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                yield return Singleton<LonelyMageSequencer>.Instance.shuffleBoard();
                yield return new WaitForSeconds(0.5f);
                CustomTextDisplayerStuff.switchToSpeakerStyle(0);

                yield break;
            }



            public static bool timerExpired = false;
        }

        public class MagnificusOpponnent : Part1BossOpponent
        {
            public static readonly InscryptionAPI.Encounters.OpponentManager.FullOpponent FullOpponent = InscryptionAPI.Encounters.OpponentManager.Add(MagnificusMod.Plugin.PluginGuid, "MagnificusOpponnent", MagnificusSequencer.ID, typeof(MagnificusOpponnent));
            public static readonly Opponent.Type ID = InscryptionAPI.Encounters.OpponentManager.Add(MagnificusMod.Plugin.PluginGuid, "MagnificusOpponnent", MagnificusSequencer.ID, typeof(MagnificusOpponnent)).Id;
            public override string DefeatedPlayerDialogue
            {
                get
                {
                    return "You got so far.....";
                }
            }

            public override int StartingLives
            {
                get
                {
                    return 3;
                }
            }

            public override bool GiveCurrencyOnDefeat
            {
                get
                {
                    return false;
                }
            }

            public override IEnumerator IntroSequence(EncounterData encounter)
            {
                Plugin.specialBossSequence = false;
                AudioController.Instance.FadeOutLoop(0.75f, Array.Empty<int>());
                yield return base.IntroSequence(encounter);
                Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, true);
                AudioController.Instance.SetLoopAndPlay("TheArtOfMagicks", 0, true, true);//"RapSong"
                AudioController.Instance.SetLoopVolume(0.85f, 0.25f, 0, true);
                yield return new WaitForSeconds(1.55f);
                this.SetSceneEffectsShown(true);
                yield return new WaitForSeconds(0.5f);
                //this.bossSkull.EnterHand();
                //this.bignificus();
                yield break;
            }

            public override IEnumerator LifeLostSequence()
            {
                if (base.NumLives == 0)
                {
                    Singleton<InteractionCursor>.Instance.InteractionDisabled = true;
                    yield return new WaitForSeconds(0.5f);
                    Singleton<ViewManager>.Instance.SwitchToView(View.BossSkull, false, true);
                    yield return new WaitForSeconds(1.5f);
                    GameObject bossLife = GameObject.Find("bossPainting");
                    bossLife.GetComponent<SineWaveMovement>().enabled = false;
                    yield return new WaitForSeconds(0.5f);
                    Tween.Rotation(bossLife.transform, Quaternion.Euler(0, 145, 0), 0.8f, 0);
                    Tween.Rotation(bossLife.transform, Quaternion.Euler(0, 325, 0), 1.2f, 0.88f);
                    yield return new WaitForSeconds(0.8f);
                    AudioController.Instance.PlaySound2D("magnificus_brush_splatter_bleach", MixerGroup.None, 0.5f, 0f, null, null, null, null, false);
                    bossLife.transform.Find("Frame").Find("CanvasQuad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Tools.getImage("bossdefeated.png");
                    yield return new WaitForSeconds(2f);
                    Singleton<UIManager>.Instance.Effects.GetEffect<ScreenColorEffect>().SetColor(GameColors.Instance.nearBlack);
                    Singleton<UIManager>.Instance.Effects.GetEffect<ScreenColorEffect>().SetIntensity(1f, float.MaxValue);
                    AudioController.Instance.StopAllLoops();
                    Singleton<InteractionCursor>.Instance.SetHidden(true);
                    yield return new WaitForSeconds(0.5f);
                    ////if (SaveFile.IsAscension) { AchievementManager.Unlock(MagnificusMod.Achievements.MagicalLabyrinth); }
                    yield return new WaitForSeconds(3f);
                    if (!SavedVars.LearnedMechanics.Contains("beatmagnificus;"))
                        SavedVars.LearnedMechanics += "beatmagnificus;";
                    if (SaveFile.IsAscension)
                    {
                        AscensionMenuScreens.ReturningFromSuccessfulRun = true;
			KayceeStorage.ScreenState = CardTemple.Wizard;
                        AscensionStatsData.TryIncrementStat(AscensionStat.Type.Victories);
                        AscensionStatsData.TryIncrementStat(AscensionStat.Type.BossesDefeated);
                        foreach (AscensionChallenge item in AscensionSaveData.Data.activeChallenges)
                        {
                            if (!AscensionSaveData.Data.conqueredChallenges.Contains(item))
                                AscensionSaveData.Data.conqueredChallenges.Add(item);
                        }
                        if (!string.IsNullOrEmpty(AscensionSaveData.Data.currentStarterDeck) && !AscensionSaveData.Data.conqueredStarterDecks.Contains(AscensionSaveData.Data.currentStarterDeck))
                        {
                            AscensionSaveData.Data.conqueredStarterDecks.Add(AscensionSaveData.Data.currentStarterDeck);
                        }
                        KayceeStorage.IsMagRun = false;
                        SaveManager.SaveToFile(false);
                        SceneLoader.Load("Ascension_Configure");
                    }
                    else
                    {
                        int regionTier = RunState.Run.regionTier;
                        regionTier++;
                        MagSave.clearedNode = new List<string>();
                        MagSave.SaveLayout(regionTier.ToString());
                        RunState.Run.regionTier = 0;
                        File.WriteAllText(SaveManager.SaveFolderPath + "MagnificusModSave.gwsave", SaveManager.ToJSON(MagSave.GetNodeStuff(false, false)));
                        Tween.Position(GameObject.Find("Player").transform, new Vector3(GameObject.Find("Player").transform.position.x, 12.5f, GameObject.Find("Player").transform.position.z), 0.5f, 0);
                        yield return new WaitForSeconds(0.55f);
                        yield return MagnificusMod.Generation.transition("tower", "none");
                    }
                }
                else
                {
                    yield return base.LifeLostSequence();
                }
                yield break;
            }

            public override void SetSceneEffectsShown(bool showEffects)
            {
                if (showEffects)
                {
                    foreach (CardSlot cardSlot in Singleton<BoardManager>.Instance.AllSlots)
                    {
                        cardSlot.SetColors(GameColors.Instance.darkPurple, GameColors.Instance.darkPurple, GameColors.Instance.purple);
                    }
                }
                else
                {
                    foreach (CardSlot cardSlot in Singleton<BoardManager>.Instance.AllSlots)
                    {
                        cardSlot.ResetColors();
                    }
                }
            }

            public List<CardSlot> BuffedAtkSlots = new();
            public List<CardSlot> BuffedHpSlots = new List<CardSlot>();
            public override IEnumerator StartNewPhaseSequence()
            {
                Singleton<MagnificusLifeManager>.Instance.opponentLife = 10;
                Singleton<MagnificusLifeManager>.Instance.opponentLifeCounter.ShowValue(10);
                //if (SaveManager.saveFile.ascensionActive && MagnificusMod.Generation.challenges.Contains("MoreHpOpponent"))
                //{
                    //Singleton<MagnificusLifeManager>.Instance.opponentLife = 15;
                    //Singleton<MagnificusLifeManager>.Instance.opponentLifeCounter.ShowValue(15);
		    //}
                if (Singleton<MagnificusLifeManager>.Instance.playerLife < 5)
                {
                    Singleton<MagnificusLifeManager>.Instance.playerLife = 5;
                    Singleton<MagnificusLifeManager>.Instance.playerLifeCounter.ShowValue(5);
                }
                int numLives = base.NumLives;
                if (numLives >= 2)
                {
                    Singleton<ViewManager>.Instance.SwitchToView(View.OpponentQueue, false, true);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Perhaps I am slowing down with age..", 0f, 0f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("I must use the brush to my advantage yet again.", 0f, 0f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);

                    foreach (CardSlot slot in Singleton<BoardManager>.Instance.OpponentSlotsCopy)
                    {
                        CardModificationInfo tempMod = new CardModificationInfo();
                        if (slot.Index % 2 == 0)
                        {
                            BuffedAtkSlots.Add(slot);
                            AudioController.Instance.PlaySound2D("magnificus_brush_splatter_color", MixerGroup.None, 0.5f, 0f, null, null, null, null, false);
                            GameObject.Find("OpponentSlots").transform.GetChild(slot.Index).Find("Border").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Generation.slotTextures[2];
                            GameObject.Find("OpponentSlots").transform.GetChild(slot.Index).Find("Border").gameObject.GetComponent<MeshRenderer>().material.name = "2;3";
                            GameObject.Find("OpponentSlots").transform.GetChild(slot.Index).Find("Border").rotation = Quaternion.Euler(90, 0, 0);
                            if (slot.Card != null)
                            {
                                tempMod.attackAdjustment = 1;
                                slot.Card.renderInfo.attackTextColor = new Color(0.41f, 1f, 0.62f, 1f);
                                slot.Card.AddTemporaryMod(tempMod);
                            }
                        }
                        else
                        {
                            BuffedHpSlots.Add(slot);
                            AudioController.Instance.PlaySound2D("magnificus_brush_splatter_color", MixerGroup.None, 0.5f, 0f, null, null, null, null, false);
                            GameObject.Find("OpponentSlots").transform.GetChild(slot.Index).Find("Border").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Generation.slotTextures[4];
                            GameObject.Find("OpponentSlots").transform.GetChild(slot.Index).Find("Border").gameObject.GetComponent<MeshRenderer>().material.name = "4;5";
                            if (slot.Card != null)
                            {
                                tempMod.healthAdjustment = 2;
                                slot.Card.renderInfo.healthTextColor = new Color(1f, 0.24f, 0.435f, 1f);
                                slot.Card.AddTemporaryMod(tempMod);
                            }
                        }
                        yield return new WaitForSeconds(0.5f);
                    }

                    Singleton<ViewController>.Instance.LockState = ViewLockState.Unlocked;
                    Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, false);
                }
                else if (numLives < 2)
                {
                    outOfCardsLine = false;
                    bool hasEdaxio = Singleton<BoardManager>.Instance.GetSlots(true).Find((CardSlot x) => x.Card != null && x.Card.Info.HasAbility(Ability.EdaxioArms)) != null && Singleton<BoardManager>.Instance.GetSlots(true).Find((CardSlot x) => x.Card != null && x.Card.Info.HasAbility(Ability.EdaxioLegs)) != null && Singleton<BoardManager>.Instance.GetSlots(true).Find((CardSlot x) => x.Card != null && x.Card.Info.HasAbility(Ability.EdaxioTorso)) != null && Singleton<BoardManager>.Instance.GetSlots(true).Find((CardSlot x) => x.Card != null && x.Card.Info.HasAbility(Ability.EdaxioHead)) != null;
                    Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, true);
                    Singleton<MagnificusSequencer>.Instance.killedPlanets = -1;

                    AudioController.Instance.FadeOutLoop(0.75f, Array.Empty<int>());


                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("You have impressed me, you truly have..", 0f, 0f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("2 lives down now.", 0f, 0f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Unfortunately for you, I still have a few tricks up my sleeve.", 0f, 0f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);


                    GameObject MagnificusColum = GameObject.Find("MarbleColumn_Opponent");
                    GameObject Magnificus = GameObject.Find("MagnificusAnim");
                    Tween.LocalRotation(Magnificus.transform, Quaternion.Euler(0, 0, 0), 2.5f, 0);
                    yield return new WaitForSeconds(2.5f);
                    GameObject painting = GameObject.Instantiate<GameObject>(GameObject.Find("nodeIconBase"));
                    painting.transform.position = new Vector3(80.757f, 35, 18);
                    painting.transform.localScale = new Vector3(0.5f, 0.35f, 0.3f);
                    painting.transform.Find("Frame").Find("CanvasQuad").gameObject.GetComponent<MeshRenderer>().lightmapIndex = 0;
                    GameObject.Find("MagnificusEnvironment").transform.Find("RenderCamera").parent = painting.transform;
                    painting.transform.Find("RenderCamera").gameObject.SetActive(true);
                    painting.transform.Find("RenderCamera").localPosition = new Vector3(0, 0, 0);
                    painting.transform.Find("RenderCamera").localScale = new Vector3(4, 4, 4);
                    painting.AddComponent<GiantPaintingAnim>().frame = painting.transform.Find("Frame").gameObject;
                    painting.GetComponent<GiantPaintingAnim>().moon = painting.transform.Find("RenderCamera").GetChild(0).Find("Moon").gameObject.GetComponent<SpriteRenderer>();
                    painting.GetComponent<GiantPaintingAnim>().dustParticles = painting.transform.Find("RenderCamera").GetChild(0).Find("Dust").gameObject;
                    painting.GetComponent<GiantPaintingAnim>().blackStreaks = new List<SpriteRenderer>();
                    for (int i = 0; i < painting.transform.Find("RenderCamera").GetChild(0).Find("Streaks").childCount; i++)
                    {
                        painting.GetComponent<GiantPaintingAnim>().blackStreaks.Add(painting.transform.Find("RenderCamera").GetChild(0).Find("Streaks").GetChild(i).gameObject.GetComponent<SpriteRenderer>());
                    }
                    painting.GetComponent<GiantPaintingAnim>().moonGlowRenderers = new List<Renderer> { painting.transform.Find("Frame").Find("Glow_Edge_Right").gameObject.GetComponent<MeshRenderer>(), painting.transform.Find("Frame").Find("Glow_Edge_Left").gameObject.GetComponent<MeshRenderer>() };
                    painting.GetComponent<GiantPaintingAnim>().starStreakParents = new List<Transform> { painting.transform.Find("RenderCamera").GetChild(0).Find("Stars_Streak1"), painting.transform.Find("RenderCamera").GetChild(0).Find("Stars_Streak2"), painting.transform.Find("RenderCamera").GetChild(0).Find("Stars_Streak3") };

                    painting.name = "MoonPainting";
                    GiantPaintingAnim giantPainting = painting.GetComponent<GiantPaintingAnim>();
                    MagnificusAnimationController magnificusAnimationController = Magnificus.GetComponent<MagnificusAnimationController>();
                    /*if (hasEdaxio)
					{
						GameObject.Find("Moon").GetComponent<SpriteRenderer>().material = painting.transform.Find("RenderCamera").GetChild(0).Find("Streaks").GetChild(3).gameObject.GetComponent<SpriteRenderer>().material;
						GameObject.Find("Moon").GetComponent<SpriteRenderer>().sprite = Tools.getSprite("earth_portrait.png");
						GameObject.Find("Moon").transform.localScale = new Vector3(4.5f, 4.5f, 4.5f);
						GameObject.Find("Moon").GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 1);
					}*/
                    yield return new WaitForSeconds(1.5f);
                    giantPainting.Show();
                    AudioController.Instance.SetLoopAndPlay("wind_blow", 0, true, true);
                    AudioController.Instance.SetLoopVolume(0.25f, 4f, 0, true);
                    yield return new WaitForSeconds(4f);
                    magnificusAnimationController.SetHeadTrigger("brush_vertical_1");
                    giantPainting.PaintBlackStreak(0);
                    yield return new WaitForSeconds(1.25f);
                    magnificusAnimationController.SetHeadTrigger("brush_vertical_2");
                    giantPainting.PaintBlackStreak(1);
                    yield return new WaitForSeconds(1.25f);
                    magnificusAnimationController.SetHeadTrigger("brush_vertical_3");
                    giantPainting.PaintBlackStreak(2);
                    yield return new WaitForSeconds(1.25f);
                    magnificusAnimationController.SetHeadTrigger("brush_vertical_4");
                    giantPainting.PaintBlackStreak(3);
                    yield return new WaitForSeconds(0.75f);
                    magnificusAnimationController.SetHeadTrigger("brush_vertical_1");
                    giantPainting.PaintBlackStreak(4);
                    yield return new WaitForSeconds(0.75f);
                    magnificusAnimationController.SetHeadTrigger("brush_vertical_2");
                    giantPainting.PaintBlackStreak(5);
                    yield return new WaitForSeconds(1.5f);
                    magnificusAnimationController.SetHeadTrigger("brush_vertical_3");
                    giantPainting.PaintStarStreak(0);
                    yield return new WaitForSeconds(1.5f);
                    magnificusAnimationController.SetHeadTrigger("brush_vertical_4");
                    giantPainting.PaintStarStreak(1);
                    yield return new WaitForSeconds(1.5f);
                    magnificusAnimationController.SetHeadTrigger("brush_vertical_1");
                    giantPainting.PaintStarStreak(2);
                    yield return new WaitForSeconds(0.75f);
                    magnificusAnimationController.SetHeadTrigger("brush_vertical_2");
                    giantPainting.PaintMoon();
                    if (!hasEdaxio)
                    {
                        GameObject.Find("THE MOOON(Clone)").SetActive(false);
                    }
                    yield return new WaitForSeconds(3.5f);
                    foreach (CardSlot slot in Singleton<BoardManager>.Instance.OpponentSlotsCopy)
                    {
                        CardModificationInfo tempMod = new CardModificationInfo();
                        BuffedAtkSlots = new List<CardSlot>();
                        BuffedHpSlots = new List<CardSlot>();
                        GameObject.Find("OpponentSlots").transform.GetChild(slot.Index).Find("Border").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Generation.slotTextures[0];
                        GameObject.Find("OpponentSlots").transform.GetChild(slot.Index).Find("Border").gameObject.GetComponent<MeshRenderer>().material.name = "0;1";
                    }
                    foreach (CardSlot slot in Singleton<BoardManager>.Instance.OpponentSlotsCopy)
                    {
                        if (slot.Card != null)
                        {
                            yield return slot.Card.Die(false);
                        }
                    }
                    yield return new WaitForSeconds(0.2f);
                    if (Singleton<BoardManager>.Instance.OpponentSlotsCopy.FindAll((CardSlot x) => x.Card != null).Count > 0)
                    {
                        foreach (CardSlot slot in Singleton<BoardManager>.Instance.OpponentSlotsCopy)
                        {
                            if (slot.Card != null)
                            {
                                yield return slot.Card.Die(false);
                            }
                        }
                    }
                    yield return base.ClearQueue();
                    base.TurnPlan.Clear();
                    Tween.Position(painting.transform, new Vector3(80.757f, 5, 18), 1f, 0);
                    Tween.Rotation(Magnificus.transform, Quaternion.Euler(0, 180, 0), 0.65f, 0);
                    Singleton<ViewController>.Instance.LockState = ViewLockState.Unlocked;
                    Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, false);
                    yield return new WaitForSeconds(0.4f);
                    painting.transform.Find("RenderCamera").localScale = new Vector3(0, 0, 0);
                    yield return Singleton<BoardManager>.Instance.CreateCardInSlot(CardLoader.GetCardByName("mag_giantmoon"), Singleton<BoardManager>.Instance.OpponentSlotsCopy[0], 0.1f, true);

                    yield return new WaitForSeconds(0.65f);
                    GameObject.Destroy(painting);
                    MagnificusAnimationController.Instance.SetHeadTrigger("idle");
                    MagnificusAnimationController.Instance.GetComponentInChildren<Animator>().updateMode = AnimatorUpdateMode.Normal;
                }
                yield break;
            }

            public IEnumerator edaxioSummoned()
            {
                AudioController.Instance.StopAllLoops();
                Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, true);
                Singleton<ViewController>.Instance.enabled = false;
                Singleton<CombatBell>.Instance.Pressable = false;
                Singleton<TurnManager>.Instance.IsPlayerTurn = false;
                Singleton<MagnificusSequencer>.Instance.killedPlanets = -5;
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("I'm afraid you've doomed us all, challenger..", 2f, 0f, Emotion.Quiet, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Magnificus, null);
                AudioController.Instance.SetLoopAndPlay("part1_finale_intro", 0, true, true);
                AudioController.Instance.SetLoopVolume(0.85f, 0.25f, 0, true);
                Tween.Position(GameObject.Find("CombatBell_Magnificus").transform, new Vector3(-9.95f, 21.25f, 6.4f), 1.5f, 0);
                Tween.Rotation(Singleton<MagnificusLifeManager>.Instance.gameObject.transform, Quaternion.Euler(25, 12, 52), 3.5f, 0);
                Tween.LocalPosition(Singleton<MagnificusLifeManager>.Instance.gameObject.transform, new Vector3(40f, -32f, -6), 3.5f, 0);
                CardSlot[] bodySlots = new CardSlot[4];//head, arms, torso, legs
                foreach (CardSlot slot in Singleton<BoardManager>.Instance.PlayerSlotsCopy)
                {
                    switch (slot.Card.Info.name)
                    {
                        case "mag_edaxiolegs":
                            bodySlots[3] = Singleton<BoardManager>.Instance.playerSlots[slot.Index];
                            break;
                        case "mag_edaxiotorso":
                            bodySlots[2] = Singleton<BoardManager>.Instance.playerSlots[slot.Index];
                            break;
                        case "mag_edaxioarms":
                            bodySlots[1] = Singleton<BoardManager>.Instance.playerSlots[slot.Index];
                            break;
                        case "mag_edaxiohead":
                            bodySlots[0] = Singleton<BoardManager>.Instance.playerSlots[slot.Index];
                            break;
                    }
                }
                List<PlayableCard> list = Singleton<PlayerHand>.Instance.CardsInHand.FindAll((PlayableCard x) => x != Singleton<PlayerHand>.Instance.ChoosingSlotCard);
                while (list.Count > 0)
                {
                    list[0].SetInteractionEnabled(false);
                    list[0].Anim.PlayDeathAnimation(true);
                    UnityEngine.Object.Destroy(list[0].gameObject, 1f);
                    Singleton<PlayerHand>.Instance.RemoveCardFromHand(list[0]);
                    list.RemoveAt(0);
                }
                Tween.LocalRotation(GameObject.Find("WizardBattleDuelDisk").transform, new Vector3(0, 75, 0), 1.25f, 0);
                Tween.LocalPosition(GameObject.Find("WizardBattleDuelDisk").transform, new Vector3(0.9f, 4.5f, -12.5f), 1.5f, 0.15f);
                foreach (CardSlot slot in Singleton<BoardManager>.Instance.OpponentSlotsCopy)
                {
                    if (slot.Card != null)
                    {
                        yield return slot.Card.Die(false);
                    }
                }
                Tween.Shake(GameObject.Find("PixelCameraParent").transform, GameObject.Find("PixelCameraParent").transform.localPosition, new Vector3(1, 1, 0), 0.25f, 0);
                yield return new WaitForSeconds(0.2f);
                if (Singleton<BoardManager>.Instance.OpponentSlotsCopy.FindAll((CardSlot x) => x.Card != null).Count > 0)
                {
                    foreach (CardSlot slot in Singleton<BoardManager>.Instance.OpponentSlotsCopy)
                    {
                        if (slot.Card != null)
                        {
                            yield return slot.Card.Die(false);
                        }
                    }
                }
                Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, true);
                GameObject[] portraits = new GameObject[4];
                for (int i = 0; i < bodySlots.Length; i++)
                {
                    portraits[i] = GameObject.Find("PlayerSlots").transform.GetChild(bodySlots[i].Index).GetChild(5).gameObject;
                    GameObject.Find("PlayerSlots").transform.GetChild(bodySlots[i].Index).Find("Border").gameObject.SetActive(false);

                }
                AudioController.Instance.PlaySound2D("whoosh2", MixerGroup.None, 0.5f, 0f, null, null, null, null, false);
                Tween.Shake(GameObject.Find("PixelCameraParent").transform, GameObject.Find("PixelCameraParent").transform.localPosition, new Vector3(1, 1, 0), 0.25f, 0.25f);
                Tween.Position(portraits[0].transform, new Vector3(80f, 31.5f, -6), 0.75f, 0f, Tween.EaseInBack);
                Tween.LocalRotation(portraits[0].transform, Quaternion.Euler(5, 180, 0), 0.75f, 0f, Tween.EaseInStrong);
                Tween.Position(portraits[1].transform, new Vector3(79.93f, 29f, -6.8f), 0.75f, 0.15f, Tween.EaseInBack);
                Tween.LocalRotation(portraits[1].transform, Quaternion.Euler(25, 180, 180), 0.75f, 0.15f, Tween.EaseInStrong);
                Tween.Position(portraits[2].transform, new Vector3(80f, 26f, -7f), 0.75f, 0.3f, Tween.EaseInBack);
                Tween.LocalRotation(portraits[2].transform, Quaternion.Euler(10, 180, 0), 0.75f, 0.3f, Tween.EaseInStrong);
                Tween.Position(portraits[3].transform, new Vector3(80f, 22f, -8.4f), 0.75f, 0.45f, Tween.EaseInBack);
                Tween.LocalRotation(portraits[3].transform, Quaternion.Euler(20, 180, 0), 0.75f, 0.45f, Tween.EaseInStrong);
                Tween.Shake(GameObject.Find("PixelCameraParent").transform, GameObject.Find("PixelCameraParent").transform.localPosition, new Vector3(1, 1, 0), 0.25f, 0.75f);
                yield return new WaitForSeconds(1.5f);
                yield return Singleton<MagnificusOpponnent>.Instance.ClearQueue();
                Tween.Shake(GameObject.Find("MarbleColumn_Opponent").transform, GameObject.Find("MarbleColumn_Opponent").transform.localPosition, new Vector3(1, 1, 1), 6.5f, 0);
                Tween.Shake(GameObject.Find("MagnificusAnim").transform, GameObject.Find("MagnificusAnim").transform.localPosition, new Vector3(0.5f, 0.5f, 0.5f), 6.5f, 0);
                GameObject.Find("PlayerSlots").transform.parent = GameObject.Find("GameTable").transform;
                Tween.LocalPosition(GameObject.Find("PlayerSlots").transform, new Vector3(-5.5f, -2.5f, 14.75f), 1.45f, 0, Tween.EaseIn);
                yield return new WaitForSeconds(3.5f);
                AudioController.Instance.PlaySound2D("glitch_error", MixerGroup.None, 0.5f, 0f, null, null, null, null, false);
                yield return Singleton<TextDisplayer>.Instance.ShowThenClear("Au Revoir", 0.5f, 0f, Emotion.Anger, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Magnificus, null);
                Tween.LocalScale(GameObject.Find("MagnificusAnim").transform, new Vector3(0, 1, 0), 0.25f, 0.25f);
                Tween.Shake(GameObject.Find("Pixel Camera").transform, GameObject.Find("Pixel Camera").transform.localPosition, new Vector3(1, 1, 0), 0.25f, 0f);
                yield return new WaitForSeconds(3.5f);
                AudioController.Instance.PlaySound2D("whoosh2", MixerGroup.None, 0.5f, 0f, null, null, null, null, false);
                Tween.LocalRotation(GameObject.Find("PlayerSlots").transform, new Vector3(0, 340, 0), 1.5f, 0, Tween.EaseLinear);
                Tween.LocalPosition(GameObject.Find("PlayerSlots").transform, new Vector3(-5.5f, 52.5f, 14.75f), 0.45f, 0, Tween.EaseInBack);
                Tween.Shake(GameObject.Find("Pixel Camera").transform, GameObject.Find("Pixel Camera").transform.localPosition, new Vector3(1, 1, 0), 0.25f, 0f);
                Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, true);
                Tween.Position(GameObject.Find("Player").transform, new Vector3(93.95f, 22f, -55f), 15f, 0);
                GameObject ruins = GameObject.Find("Ruins");
                ruins.GetComponent<SineWaveMovement>().enabled = false;
                ruins.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
                ruins.transform.position = new Vector3(80.575f, 8.6187f, 34.8342f);
                ruins.transform.localRotation = Quaternion.Euler(5f, 69f, 0);
                GameObject MagnificusColum = GameObject.Find("MarbleColumn_Opponent");
                Tween.Rotation(MagnificusColum.transform, Quaternion.Euler(15, 21, 12), 3f, 0);
                Tween.Position(MagnificusColum.transform, new Vector3(80.5f, -32, 52), 15, 0);
                GameObject.Find("bossPainting").GetComponent<SineWaveMovement>().enabled = false;
                Tween.Position(GameObject.Find("bossPainting").transform, new Vector3(44.5f, 18.6f, -33.5f), 9f, 0);
                Tween.Position(Singleton<MagnificusDuelDisk>.Instance.gameObject.transform, new Vector3(0.89f, -15.5f, -4.85f), 4f, 0);
                GameObject.Find("CardBattle_Magnificus").transform.Find("Hand").position = new Vector3(0, -900, 0);
                Tween.LocalPosition(GameObject.Find("CardBattle_Magnificus").transform, new Vector3(0, -150f, 0), 60f, 0);
                Tween.Rotation(GameObject.Find("tbPillar").transform, Quaternion.Euler(5.2f, 4.3f, 7.5f), 1.25f, 0);//135.7913 22 -107.6007
                Tween.Position(GameObject.Find("tbPillar").transform, new Vector3(80f, -5.3f, -13.5f), 9f, 0);
                Tween.Position(GameObject.Find("3DPortraitSlots").transform, new Vector3(80f, -3.1383f, -14f), 9f, 0);
                Tween.LocalRotation(GameObject.Find("Player").transform, Quaternion.Euler(2.88f, 337f, 352.65f), 45f, 0.1f);
                Tween.Position(GameObject.Find("Player").transform, new Vector3(135.8f, 22f, -107f), 45f, 15f);
                GameObject.Find("crates").transform.position = new Vector3(104.76f, 13.85f, 47.85f);
                GameObject.Find("swordModel").transform.rotation = Quaternion.Euler(55f, 12.3f, 10.82f);
                GameObject.Find("swordModel").transform.position = new Vector3(26.9f, 13.85f, 41f);
                GameObject.Find("floatingBook").transform.position = new Vector3(84.7f, 18.14f, 112.5f);
                GameObject.Find("PikeModel").transform.position = new Vector3(125.3f, 37.3f, 58);
                GameObject.Find("PikeModel").transform.rotation = Quaternion.Euler(350.8f, 354.2f, 90);
                GameObject.Find("cloth3D").transform.position = new Vector3(80.575f, 41.8f, 28.25f);
                GameObject.Find("cloth3D").transform.rotation = Quaternion.Euler(0, 90, 0);
                GameObject.Find("cloth3D").transform.localScale = new Vector3(1, 1, 1);
                Tween.LocalRotation(GameObject.Find("crates").transform, Quaternion.Euler(53, 12, 96), 20f, 0);
                GameObject.Find("easel").transform.position = new Vector3(106, 13.85f, -9.3f);
                GameObject.Find("easel").transform.Find("Easel").Find("EaselAnim").GetChild(3).gameObject.GetComponent<BoxCollider>().size = new Vector3(0, 0, 0);
                GameObject.Find("easel").transform.Find("Easel").Find("EaselAnim").GetChild(3).Find("Quad").Find("CardBase").Find("RenderStatsLayer").Find("BendableCard").Find("Mesh").gameObject.GetComponent<SkinnedMeshRenderer>().materials[0].mainTexture = Tools.getImage("magcardbackground.png");
                GameObject.Find("easel").transform.Find("Easel").Find("EaselAnim").GetChild(3).Find("Quad").Find("CardBase").Find("RenderStatsLayer").Find("BendableCard").Find("Mesh").gameObject.GetComponent<SkinnedMeshRenderer>().materials[1].mainTexture = Tools.getImage("magcardback.png");
                Tween.LocalRotation(GameObject.Find("easel").transform, Quaternion.Euler(15, 64, 61), 20f, 0);
                GameObject.Find("MagnificusEnvironment").transform.Find("gooBottle").gameObject.SetActive(true);
                GameObject.Find("MagnificusEnvironment").transform.Find("gooBottle").position = new Vector3(112.6f, 13.85f, -17.57f);
                yield return new WaitForSeconds(60f);
                Singleton<TextDisplayer>.Instance.Clear();
                GameObject newGame = Instantiate(Resources.Load("prefabs/environment/sanctum/NewGameCard_Sanctum") as GameObject);
                newGame.name = "newGameCard";
                newGame.transform.position = new Vector3(136.4f, 35.5f, -105f);
                newGame.transform.localRotation = Quaternion.Euler(0, 0, 0);
                newGame.transform.Find("RectangleParticles").gameObject.SetActive(false);
                newGame.AddComponent<BoxCollider>().size = new Vector3(0.5f, 0.75f, 2);
                newGame.AddComponent<MainInputInteractable>().CursorSelectStarted = (Action<MainInputInteractable>)Delegate.Combine(newGame.AddComponent<MainInputInteractable>().CursorSelectStarted, new Action<MainInputInteractable>(delegate (MainInputInteractable i)
                {
                    StoryEventsData.SetEventCompleted(StoryEvent.StartScreenNewGameUnlocked, true, false);
                    newGame.GetComponent<BoxCollider>().size = new Vector3(0, 0, 0);
                    AudioController.Instance.PlaySound3D("newgame_card_taken", MixerGroup.ExplorationSFX, newGame.transform.position, 1f, 0f, null, null, null, null, false);
                    newGame.transform.Find("RectangleParticles").gameObject.SetActive(true);
                    SaveManager.SaveToFile();
                }));
                Tween.Position(newGame.transform, new Vector3(136.4f, 28.5f, -105f), 5f, 0);
                while (true)
                {
                    if (newGame.transform.Find("RectangleParticles").gameObject.activeSelf)
                    {
                        yield return new WaitForSeconds(0.5f);
                        newGame.SetActive(false);
                    }
                    yield return new WaitForSeconds(1f);
                    break;
                }
                yield break;
            }


            public bool outOfCardsLine = false;
        }

        public class GoranjOpponent : Part1BossOpponent
        {
            public static readonly InscryptionAPI.Encounters.OpponentManager.FullOpponent FullOpponent = InscryptionAPI.Encounters.OpponentManager.Add(MagnificusMod.Plugin.PluginGuid, "GoranjOpponent", GoranjSequencer.ID, typeof(GoranjOpponent));
            public static readonly Opponent.Type ID = InscryptionAPI.Encounters.OpponentManager.Add(MagnificusMod.Plugin.PluginGuid, "GoranjOpponent", GoranjSequencer.ID, typeof(GoranjOpponent)).Id;
            public override string DefeatedPlayerDialogue
            {
                get
                {
                    return "[c:g1]Yet[c:] [c:g2]another[c:] [c:g1]soul[c:] [c:g2]I[c:] [c:g1]claim.[c:] [c:g2]Banish[c:] [c:g1]yourself[c:] [c:g2]to[c:] [c:g1]the[c:] [c:g2]depths,[c:] [c:g1]and[c:] [c:g2]do[c:] [c:g1]not[c:] [c:g2]return.[c:]";
                }
            }

            public override IEnumerator IntroSequence(EncounterData encounter)
            {
                AudioController.Instance.FadeOutLoop(0.75f, Array.Empty<int>());
                yield return base.IntroSequence(encounter);
                yield return new WaitForSeconds(0.75f);
                if (!SavedVars.LearnedMechanics.Contains("goranjboss;"))
                {
                    yield return new WaitForSeconds(2.05f);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput(".. Where on earth is my [c:g1]Goo Mage[c:]?", 2f, 0f, Emotion.Quiet, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Magnificus, null);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Have your.. Modifications removed him?", 2f, 0f, Emotion.Anger, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Magnificus, null);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("This tampering has gone on for far too long. I shall not allow it anymore.", 2f, 0f, Emotion.Anger, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Magnificus, null);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("When we face off, I won't be holding myself back.", 2f, 0f, Emotion.Anger, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Magnificus, null);
                    SavedVars.LearnedMechanics += "goranjboss;";
                }
                GameObject bossPainting = GameObject.Instantiate(GameObject.Find("GameTable").transform.Find("LifePainting").gameObject);
                bossPainting.name = "goranjPainting";
                bossPainting.SetActive(true);
                bossPainting.transform.parent = GameObject.Find("GameTable").transform;
                bossPainting.transform.localPosition = new Vector3(0f, -5f, 13.5f);
                bossPainting.transform.localRotation = Quaternion.Euler(0, 0, 0);
                bossPainting.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
                bossPainting.transform.Find("Frame").Find("CanvasQuad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Tools.getImage("goranjboss.png");
                bossPainting.transform.Find("Frame").Find("Glow_Edge_Right").gameObject.SetActive(true);
                bossPainting.transform.Find("Frame").Find("Glow_Edge_Left").gameObject.SetActive(true);
                bossPainting.transform.Find("Frame").Find("Glow_Edge_Right").gameObject.GetComponent<MeshRenderer>().material.color = new Color(1, 0.5f, 0f, 1f);
                bossPainting.transform.Find("Frame").Find("Glow_Edge_Left").gameObject.GetComponent<MeshRenderer>().material.color = new Color(0.4f, 1f, 0.4f, 1f);
                bossPainting.GetComponent<SineWaveMovement>().originalPosition = new Vector3(0f, 5.5f, 13.5f);
                bossPainting.GetComponent<SineWaveMovement>().enabled = false;
                this.SetSceneEffectsShown(true);
                ChallengeActivationUI.TryShowActivation(KayceeFixes.ChallengeManagement.MasterBosses);
                Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, true);
                CustomTextDisplayerStuff.switchToSpeakerStyle(3);
                yield return new WaitForSeconds(1.55f);
                Tween.LocalPosition(bossPainting.transform, new Vector3(0f, 6f, 13.5f), 0.45f, 0f);
                GameObject.Find("deckLight").transform.parent.gameObject.GetComponent<Light>().intensity = 3f;
                GameObject.Find("deckLight").transform.parent.gameObject.GetComponent<Light>().color = new Color(1, 0.7f, 0, 1);
                yield return new WaitForSeconds(0.35f);
                Singleton<ViewManager>.Instance.SwitchToView(View.BossCloseup, false, true);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("[c:g1]Halt![c:] [c:g2]A[c:] [c:g1]challenger[c:] [c:g2]dare[c:] [c:g1]approach?![c:]", 2f, 0f, Emotion.Anger, TextDisplayer.LetterAnimation.WavyJitter);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("[c:g1]Quaint,[c:] [c:g2]I[c:] [c:g1]shall[c:] [c:g2]make[c:] [c:g1]mince[c:] [c:g2]meat[c:] [c:g1]out[c:] [c:g2]of[c:] [c:g1]you.[c:]", 2f, 0f, Emotion.Anger, TextDisplayer.LetterAnimation.WavyJitter);
                yield return new WaitForSeconds(0.1f);
                CustomTextDisplayerStuff.switchToSpeakerStyle(0);
                Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, false);
                bossPainting.GetComponent<SineWaveMovement>().enabled = true;
                yield return new WaitForSeconds(0.5f);
                AudioController.Instance.SetLoopAndPlay("Goo_Mage", 0, true, true);
                AudioController.Instance.SetLoopVolume(0.35f, 0.25f, 0, true);
                yield return new WaitForSeconds(0.15f);
                yield break;
            }

            public override void SetSceneEffectsShown(bool showEffects)
            {

                if (showEffects)
                {
                    Color darkLimeGreen = GameColors.Instance.darkLimeGreen;
                    darkLimeGreen.a = 0.5f;
                    Color brownOrange = GameColors.Instance.brownOrange;
                    brownOrange.a = 0.5f;
                    foreach (CardSlot cardSlot in Singleton<BoardManager>.Instance.AllSlots)
                    {
                        if (cardSlot.Index % 2 == 0)
                        {
                            cardSlot.SetColors(darkLimeGreen, GameColors.Instance.limeGreen, GameColors.Instance.darkLimeGreen);
                        }
                        else
                        {
                            cardSlot.SetColors(GameColors.Instance.orange, brownOrange, GameColors.Instance.orange);
                        }
                    }
                }
                else
                {
                    foreach (CardSlot cardSlot in Singleton<BoardManager>.Instance.AllSlots)
                    {
                        cardSlot.ResetColors();
                    }
                }
            }

            public override IEnumerator StartNewPhaseSequence()
            {
                Singleton<MagnificusLifeManager>.Instance.opponentLife = 10;
                Singleton<MagnificusLifeManager>.Instance.opponentLifeCounter.ShowValue(10);
                //if (SaveManager.saveFile.ascensionActive && MagnificusMod.Generation.challenges.Contains("MoreHpOpponent"))
                //{
                    //Singleton<MagnificusLifeManager>.Instance.opponentLife = 15;
                    //Singleton<MagnificusLifeManager>.Instance.opponentLifeCounter.ShowValue(15);
		    //}
                Singleton<ViewManager>.Instance.Controller.LockState = ViewLockState.Locked;
                Singleton<ViewManager>.Instance.SwitchToView(View.Default);

                CustomTextDisplayerStuff.switchToSpeakerStyle(3);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("[c:g1]Irritating,[c:] [c:g2]you[c:] [c:g1]persist.[c:] [c:g2]You[c:] [c:g1]have[c:] [c:g2]bound[c:] [c:g1]me[c:] [c:g2]to[c:] [c:g1]excert[c:] [c:g2]my[c:] [c:g1]blade.[c:]", 2f, 0.5f, Emotion.Anger, TextDisplayer.LetterAnimation.WavyJitter);
                CustomTextDisplayerStuff.switchToSpeakerStyle(0);

                base.Blueprint = ScriptableObject.CreateInstance<BossBlueprints.GoranjP2Blueprint>();
                List<List<CardInfo>> plan = EncounterBuilder.BuildOpponentTurnPlan(base.Blueprint, 0, false);
                base.ReplaceAndAppendTurnPlan(plan);
                Singleton<ViewManager>.Instance.Controller.LockState = ViewLockState.Unlocked;
                yield break;
            }


            public override IEnumerator OutroSequence(bool wasDefeated)
            {
                CustomTextDisplayerStuff.switchToSpeakerStyle(3);
                yield return base.OutroSequence(wasDefeated);
            }
        }

        public class OrluOpponent : Part1BossOpponent
        {
            public static readonly InscryptionAPI.Encounters.OpponentManager.FullOpponent FullOpponent = InscryptionAPI.Encounters.OpponentManager.Add(MagnificusMod.Plugin.PluginGuid, "OrluOpponent", OrluSequencer.ID, typeof(OrluOpponent));
            public static readonly Opponent.Type ID = InscryptionAPI.Encounters.OpponentManager.Add(MagnificusMod.Plugin.PluginGuid, "OrluOpponent", OrluSequencer.ID, typeof(OrluOpponent)).Id;
            public override string DefeatedPlayerDialogue
            {
                get
                {
                    return "[c:g2]Farewell,[c:] [c:g3]young[c:] [c:g2]mage![c:] [c:g3]'Twas[c:] [c:g2]a[c:] [c:g3]fantastic[c:] [c:g2]duel.[c:]";
                }
            }

            public override IEnumerator IntroSequence(EncounterData encounter)
            {
                AudioController.Instance.FadeOutLoop(0.75f, Array.Empty<int>());
                yield return base.IntroSequence(encounter);
                yield return new WaitForSeconds(0.75f);
                GameObject.Find("Player").transform.Find("PixelCameraParent").Find("Pixel Camera").gameObject.GetComponent<Camera>().backgroundColor = new Color(0.4f, 0.15f, 0.4f, 1);
                GameObject bossPainting = GameObject.Instantiate(GameObject.Find("GameTable").transform.Find("LifePainting").gameObject);
                bossPainting.name = "orluPainting";
                bossPainting.SetActive(true);
                bossPainting.transform.parent = GameObject.Find("GameTable").transform;
                bossPainting.transform.localPosition = new Vector3(0f, 15f, 13.5f);
                bossPainting.transform.localRotation = Quaternion.Euler(0, 0, 0);
                bossPainting.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
                bossPainting.transform.Find("Frame").Find("CanvasQuad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Tools.getImage("orluboss.png");
                bossPainting.transform.Find("Frame").Find("Glow_Edge_Right").gameObject.SetActive(true);
                bossPainting.transform.Find("Frame").Find("Glow_Edge_Left").gameObject.SetActive(true);
                bossPainting.transform.Find("Frame").Find("Glow_Edge_Right").gameObject.GetComponent<MeshRenderer>().material.color = new Color(0.5f, 0.8f, 1f, 1f);
                bossPainting.transform.Find("Frame").Find("Glow_Edge_Left").gameObject.GetComponent<MeshRenderer>().material.color = new Color(1f, 0.57f, 0f, 1f);
                bossPainting.GetComponent<SineWaveMovement>().originalPosition = new Vector3(0f, 4.5f, 13.5f);
                bossPainting.GetComponent<SineWaveMovement>().yMagnitude = -0.5f;
                bossPainting.GetComponent<SineWaveMovement>().enabled = false;
                this.SetSceneEffectsShown(true);
                ChallengeActivationUI.TryShowActivation(KayceeFixes.ChallengeManagement.MasterBosses);
                Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, true);
                yield return new WaitForSeconds(1.55f);
                Tween.LocalPosition(bossPainting.transform, new Vector3(0f, 6f, 13.5f), 0.45f, 0f);
                GameObject.Find("deckLight").transform.parent.gameObject.GetComponent<Light>().intensity = 3f;
                GameObject.Find("deckLight").transform.parent.gameObject.GetComponent<Light>().color = new Color(0.25f, 0f, 0.25f, 1);
                AudioController.Instance.SetLoopAndPlay("Pike_Mage", 0, true, true);
                AudioController.Instance.SetLoopVolume(0.85f, 0.25f, 0, true);
                CustomTextDisplayerStuff.switchToSpeakerStyle(4);
                yield return new WaitForSeconds(0.35f);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("[c:g2]Hmm?[c:] [c:g3]An[c:] [c:g2]opponent..?[c:]", 2f, 0f, Emotion.Curious, TextDisplayer.LetterAnimation.WavyJitter);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("[c:g2]I[c:] [c:g3]haven't[c:] [c:g2]had[c:] [c:g3]a[c:] [c:g2]duel[c:] [c:g3]in[c:] [c:g2]a[c:] [c:g3]century![c:]", 2f, 0f, Emotion.Curious, TextDisplayer.LetterAnimation.WavyJitter);
                Singleton<ViewManager>.Instance.SwitchToView(View.BossCloseup, false, true);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("[c:g2]Have[c:] [c:g3]at[c:] [c:g2]thee![c:]", 2f, 0f, Emotion.Curious, TextDisplayer.LetterAnimation.WavyJitter);
                yield return new WaitForSeconds(0.1f);
                CustomTextDisplayerStuff.switchToSpeakerStyle(0);
                GameObject clouds = Instantiate(GameObject.Find("DungeonFloor"));
                clouds.transform.localScale = new Vector3(650, 1550, 1);
                clouds.transform.position = new Vector3(-1500, 3.25f, 0);
                clouds.transform.localRotation = Quaternion.Euler(88.9999f, 249.95f, 0);
                clouds.transform.Find("BrickGround").GetComponent<MeshRenderer>().material.mainTexture = Tools.getImage("cloudfloor.png");
                clouds.transform.Find("BrickGround").GetComponent<MeshRenderer>().material.color = new Color(1, 0.8f, 1, 1);
                clouds.transform.Find("BrickGround").GetComponent<MeshRenderer>().material.mainTextureScale = new Vector2(65, 25);
                clouds.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.SetTexture("_BumpMap", Tools.getImage("cloudfloornormal.png") as Texture);
                clouds.transform.Find("BrickGround").gameObject.AddComponent<UVScroller>();
                clouds.transform.Find("BrickGround").gameObject.GetComponent<UVScroller>().XscrollSpeed = 0.0002f;
                clouds.transform.Find("BrickGround").gameObject.GetComponent<UVScroller>().YscrollSpeed = 0.0002f;
                for (int i = 0; i < GameObject.Find("lanterns").transform.childCount; i++)
                {
                    GameObject.Find("lanterns").transform.GetChild(i).gameObject.SetActive(false);
                }
                Tween.LocalPosition(clouds.transform, new Vector3(0, 3.25f, 0), 4f, 0);
                Tween.LocalPosition(GameObject.Find("scenery").transform, new Vector3(0, -25, 0), 5f, 4f);
                Tween.LocalPosition(GameObject.Find("DungeonFloor").transform, new Vector3(340f, -7f, -600f), 0.5f, 3.5f);
                Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, false);
                bossPainting.GetComponent<SineWaveMovement>().enabled = true;
                yield return new WaitForSeconds(0.15f);
                yield break;
            }

            public override void SetSceneEffectsShown(bool showEffects)
            {

                if (showEffects)
                {
                    Color brownOrange = GameColors.Instance.brownOrange;
                    brownOrange.a = 0.5f;
                    foreach (CardSlot cardSlot in Singleton<BoardManager>.Instance.AllSlots)
                    {
                        if (cardSlot.Index % 2 == 0)
                        {
                            cardSlot.SetColors(GameColors.Instance.orange, brownOrange, GameColors.Instance.orange);
                        }
                        else
                        {
                            cardSlot.SetColors(new Color(0, 0.3f, 0.8f, 0.5f), new Color(0, 0.3f, 0.8f, 1), new Color(0, 0.8f, 0.8f, 1));
                        }
                    }
                }
                else
                {
                    foreach (CardSlot cardSlot in Singleton<BoardManager>.Instance.AllSlots)
                    {
                        cardSlot.ResetColors();
                    }
                }
            }

            public override IEnumerator StartNewPhaseSequence()
            {
                Singleton<MagnificusLifeManager>.Instance.opponentLife = 10;
                Singleton<MagnificusLifeManager>.Instance.opponentLifeCounter.ShowValue(10);
                //if (SaveManager.saveFile.ascensionActive && MagnificusMod.Generation.challenges.Contains("MoreHpOpponent"))
                //{
                    //Singleton<MagnificusLifeManager>.Instance.opponentLife = 15;
                    //Singleton<MagnificusLifeManager>.Instance.opponentLifeCounter.ShowValue(15);
		    //}
                Singleton<ViewManager>.Instance.Controller.LockState = ViewLockState.Locked;
                Singleton<ViewManager>.Instance.SwitchToView(View.Default);
                CustomTextDisplayerStuff.switchToSpeakerStyle(4);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("[c:g2]A[c:] [c:g3]fierce[c:] [c:g2]opponent[c:] [c:g3]you[c:] [c:g2]are![c:]", 2f, 0f, Emotion.Curious, TextDisplayer.LetterAnimation.WavyJitter);
                int summoned = 0;
                CardModificationInfo thief = new CardModificationInfo();
                thief.abilities = new List<Ability> { SigilCode.OrluHit.ability };
                foreach (CardSlot slot in Singleton<BoardManager>.Instance.OpponentSlotsCopy)
                {
                    if (slot.Card == null && summoned < 2)
                    {
                        summoned++;
                        CardInfo valk = CardLoader.GetCardByName("mag_BOSSvalkyrie");
                        valk.mods.Add(thief);
                        yield return Singleton<BoardManager>.Instance.CreateCardInSlot(valk, slot, 0.2f, true);
                    }
                }
                if (summoned < 1)
                {
                    yield return Singleton<BoardManager>.Instance.OpponentSlotsCopy[0].Card.Die(false);
                    yield return Singleton<BoardManager>.Instance.OpponentSlotsCopy[3].Card.Die(false);
                    foreach (CardSlot slot in Singleton<BoardManager>.Instance.OpponentSlotsCopy)
                    {
                        if (slot.Card == null)
                        {
                            CardInfo valk = CardLoader.GetCardByName("mag_BOSSvalkyrie");
                            valk.mods.Add(thief);
                            yield return Singleton<BoardManager>.Instance.CreateCardInSlot(valk, slot, 0.2f, true);
                        }
                    }
                }
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("[c:g2]I'll[c:] [c:g3]just[c:] [c:g2]have[c:] [c:g3]to[c:] [c:g2]use[c:] [c:g3]some[c:] [c:g2]more[c:] [c:g3]dirty[c:] [c:g2]tricks[c:] [c:g3]to[c:] [c:g2]beat[c:] [c:g3]you![c:]", 2f, 0f, Emotion.Curious, TextDisplayer.LetterAnimation.WavyJitter);
                if (summoned < 1)
                {
                    GameObject spell = GameObject.Instantiate<GameObject>(Singleton<SelectableCardArray>.Instance.selectableCardPrefab);
                    spell.name = "WindSpell";
                    spell.transform.SetParent(GameObject.Find("GameTable").transform);
                    spell.transform.localPosition = new Vector3(-4.65f, 5.55f, 4.3f);
                    spell.transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
                    spell.transform.localRotation = Quaternion.Euler(65, 0, 0);
                    spell.SetActive(false);
                    SelectableCard component10 = spell.GetComponent<SelectableCard>();
                    component10.Anim.PlayQuickRiffleSound();
                    component10.Initialize(CardLoader.GetCardByName("mag_windspell"));
                    Singleton<ViewManager>.Instance.SwitchToView(View.Board, false, true);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("[c:g2]And[c:] [c:g3]something[c:] [c:g2]else,[c:] [c:g3]why[c:] [c:g2]not.[c:]", 2f, 0f, Emotion.Curious, TextDisplayer.LetterAnimation.WavyJitter);
                    spell.SetActive(true);
                    Tween.LocalPosition(spell.transform, new Vector3(0f, 5.55f, 4.3f), 0.15f, 0);
                    yield return new WaitForSeconds(0.125f);
                    AudioController.Instance.PlaySound2D("wizard_opponent_summon", MixerGroup.TableObjectsSFX, 1f, 0f, null, null, null, null, false);
                    CardModificationInfo fly = new CardModificationInfo();
                    fly.abilities = new List<Ability> { Ability.Flying };
                    foreach (CardSlot slot in Singleton<BoardManager>.Instance.OpponentSlotsCopy)
                    {
                        if (slot.Card != null)
                        {
                            slot.Card.AddTemporaryMod(fly);
                            if (GameObject.Find("OpponentSlots").transform.GetChild(slot.Index).childCount > 5)
                            {
                                GameObject model = GameObject.Find("OpponentSlots").transform.GetChild(slot.Index).GetChild(5).gameObject;
                                model.GetComponent<Card>().RenderCard();
                            }
                        }
                    }
                    yield return new WaitForSeconds(0.65f);
                    Tween.LocalPosition(spell.transform, new Vector3(8.65f, 5.55f, 4.3f), 0.25f, 0);
                    yield return new WaitForSeconds(0.35f);
                    spell.SetActive(false);
                    Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, false);
                    GameObject.Destroy(spell);
                }
                CustomTextDisplayerStuff.switchToSpeakerStyle(0);
                base.Blueprint = ScriptableObject.CreateInstance<BossBlueprints.OrluP2Blueprint>();
                List<List<CardInfo>> plan = EncounterBuilder.BuildOpponentTurnPlan(base.Blueprint, 0, false);
                base.ReplaceAndAppendTurnPlan(plan);
                Singleton<ViewManager>.Instance.Controller.LockState = ViewLockState.Unlocked;
                yield break;
            }

            public override IEnumerator OutroSequence(bool wasDefeated)
            {
                CustomTextDisplayerStuff.switchToSpeakerStyle(4);
                yield return base.OutroSequence(wasDefeated);
            }

            private IEnumerator hideSpell(GameObject spell)
            {
                yield return new WaitForSeconds(0.25f);
                spell.SetActive(false);
            }
        }

        public class BleeneOpponent : Part1BossOpponent
        {
            public static readonly InscryptionAPI.Encounters.OpponentManager.FullOpponent FullOpponent = InscryptionAPI.Encounters.OpponentManager.Add(MagnificusMod.Plugin.PluginGuid, "BleeneOpponent", BleeneSequencer.ID, typeof(BleeneOpponent));
            public static readonly Opponent.Type ID = InscryptionAPI.Encounters.OpponentManager.Add(MagnificusMod.Plugin.PluginGuid, "BleeneOpponent", BleeneSequencer.ID, typeof(BleeneOpponent)).Id;
            public override string DefeatedPlayerDialogue
            {
                get
                {
                    return "[c:g3]Whoops![c:] [c:g1]Looks[c:] [c:g3]you[c:] [c:g1]need[c:] [c:g3]to[c:] [c:g1]study[c:] [c:g3]up[c:] [c:g1]on[c:] [c:g3]mox.[c:]";
                }
            }

	    public static List<Ability> notedSigils = new List<Ability>();

            public override IEnumerator IntroSequence(EncounterData encounter)
            {
                for (int j = 0; j < 3; j++)
                {
                    GameObject flyingbooks = GameObject.Instantiate(GameObject.Find("floatingBook"));
                    flyingbooks.transform.parent = GameObject.Find("GameTable").transform;
                    float x = j == 1 ? -25 : 25;
                    if (j < 2)
                    {
                        flyingbooks.transform.localPosition = new Vector3(x, 6, 32);
                    }
                    else
                    {
                        flyingbooks.transform.localPosition = new Vector3(0, -1, 34);
                    }
                    flyingbooks.transform.rotation = Quaternion.Euler(Random.RandomRangeInt(-10, 10), Random.RandomRangeInt(0, 360), Random.RandomRangeInt(-10, 10));
                    for (int i = 0; i < flyingbooks.transform.childCount; i++)
                    {
                        flyingbooks.transform.GetChild(i).gameObject.GetComponent<SineWaveMovement>().originalPosition.x += Random.RandomRangeInt(-3, 3);
                        flyingbooks.transform.GetChild(i).gameObject.GetComponent<SineWaveMovement>().originalPosition.y += Random.RandomRangeInt(-3, 3);
                        flyingbooks.transform.GetChild(i).gameObject.GetComponent<SineWaveMovement>().originalPosition.z += Random.RandomRangeInt(-3, 3);
                        List<Color> colors = new List<Color> { new Color(1, 1, 1, 1), new Color(0.65f, 1, 0.65f, 1), new Color(1, 0.65f, 0.65f, 1), new Color(0.65f, 0.65f, 1, 1) };
                        flyingbooks.transform.GetChild(i).gameObject.GetComponent<MeshRenderer>().material.color = colors[Random.RandomRangeInt(0, colors.Count)];
                    }
                }
                AudioController.Instance.FadeOutLoop(0.75f, Array.Empty<int>());
		notedSigils = new List<Ability>();
                yield return base.IntroSequence(encounter);
                yield return new WaitForSeconds(0.75f);
                GameObject bossPainting = GameObject.Instantiate(GameObject.Find("GameTable").transform.Find("LifePainting").gameObject);
                bossPainting.name = "bleenePainting";
                bossPainting.SetActive(true);
                bossPainting.transform.parent = GameObject.Find("GameTable").transform;
                bossPainting.transform.localPosition = new Vector3(0f, -5f, 13.5f);
                bossPainting.transform.localRotation = Quaternion.Euler(0, 0, 0);
                bossPainting.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
                bossPainting.transform.Find("Frame").Find("CanvasQuad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Tools.getImage("bleeneboss.png");
                bossPainting.transform.Find("Frame").Find("Glow_Edge_Right").gameObject.SetActive(true);
                bossPainting.transform.Find("Frame").Find("Glow_Edge_Left").gameObject.SetActive(true);
                bossPainting.transform.Find("Frame").Find("Glow_Edge_Right").gameObject.GetComponent<MeshRenderer>().material.color = new Color(0.4f, 1f, 0.4f, 1f);
                bossPainting.transform.Find("Frame").Find("Glow_Edge_Left").gameObject.GetComponent<MeshRenderer>().material.color = new Color(0.5f, 0.8f, 1f, 1f);
                bossPainting.GetComponent<SineWaveMovement>().originalPosition = new Vector3(0f, 5.5f, 13.5f);
                bossPainting.GetComponent<SineWaveMovement>().enabled = false;
                this.SetSceneEffectsShown(true);
                ChallengeActivationUI.TryShowActivation(KayceeFixes.ChallengeManagement.MasterBosses);
                Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, true);
                yield return new WaitForSeconds(1.55f);
                Tween.LocalPosition(bossPainting.transform, new Vector3(0f, 6f, 13.5f), 0.45f, 0f);
                GameObject.Find("deckLight").transform.parent.gameObject.GetComponent<Light>().intensity = 0.85f;
                GameObject.Find("deckLight").transform.parent.gameObject.GetComponent<Light>().color = new Color(0, 1f, 1f, 1);
                CustomTextDisplayerStuff.switchToSpeakerStyle(5);
                yield return new WaitForSeconds(0.35f);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("[c:g3]Hmm..?[c:] [c:g1]Another[c:] [c:g3]student[c:] [c:g1]here?[c:]", 2f, 0f, Emotion.Anger, TextDisplayer.LetterAnimation.WavyJitter);
                Singleton<ViewManager>.Instance.SwitchToView(View.BossCloseup, false, true);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("[c:g3]Have[c:] [c:g1]you[c:] [c:g3]come[c:] [c:g1]to[c:] [c:g3]assist[c:] [c:g1]my[c:] [c:g3]studies?[c:]", 2f, 0f, Emotion.Anger, TextDisplayer.LetterAnimation.WavyJitter);
                yield return new WaitForSeconds(0.1f);
                CustomTextDisplayerStuff.switchToSpeakerStyle(0);
                Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, false);
                bossPainting.GetComponent<SineWaveMovement>().enabled = true;
                yield return new WaitForSeconds(0.5f);
                AudioController.Instance.SetLoopAndPlay("Lonely_Mage", 0, true, true);
                AudioController.Instance.SetLoopVolume(0.85f, 0.25f, 0, true);
                yield return new WaitForSeconds(0.15f);
                yield break;
            }

            public override void SetSceneEffectsShown(bool showEffects)
            {

                if (showEffects)
                {
                    Color darkLimeGreen = GameColors.Instance.brightLimeGreen;
                    darkLimeGreen.a = 0.5f;
                    foreach (CardSlot cardSlot in Singleton<BoardManager>.Instance.AllSlots)
                    {
                        if (cardSlot.Index % 2 == 0)
                        {
                            cardSlot.SetColors(new Color(0, 0.3f, 0.8f, 0.5f), new Color(0, 0.3f, 0.8f, 1), new Color(0, 0.8f, 0.8f, 1));
                        }
                        else
                        {
                            cardSlot.SetColors(darkLimeGreen, GameColors.Instance.brightLimeGreen, GameColors.Instance.limeGreen);
                        }
                    }
                }
                else
                {
                    foreach (CardSlot cardSlot in Singleton<BoardManager>.Instance.AllSlots)
                    {
                        cardSlot.ResetColors();
                    }
                }
            }

            public override IEnumerator StartNewPhaseSequence()
            {
                Singleton<MagnificusLifeManager>.Instance.opponentLife = 10;
                Singleton<MagnificusLifeManager>.Instance.opponentLifeCounter.ShowValue(10);
                //if (SaveManager.saveFile.ascensionActive && MagnificusMod.Generation.challenges.Contains("MoreHpOpponent"))
                //{
                    //Singleton<MagnificusLifeManager>.Instance.opponentLife = 15;
                    //Singleton<MagnificusLifeManager>.Instance.opponentLifeCounter.ShowValue(15);
		    //}
                CustomTextDisplayerStuff.switchToSpeakerStyle(5);
                Singleton<ViewManager>.Instance.Controller.LockState = ViewLockState.Locked;
                Singleton<ViewManager>.Instance.SwitchToView(View.Default);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("[c:g3]Eureka![c:] [c:g1]Your[c:] [c:g3]elegant[c:] [c:g1]card[c:] [c:g3]play[c:] [c:g1]has[c:] [c:g3]inspired[c:] [c:g3]me[c:] [c:g1]to[c:] [c:g3]pen[c:] [c:g1]some[c:] [c:g3]new[c:] [c:g1]books![c:]", 2f, 0f, Emotion.Anger, TextDisplayer.LetterAnimation.WavyJitter);

		notedSigils.RemoveAll((Ability x) => AbilitiesUtil.GetInfo(x).powerLevel > 5 || AbilitiesUtil.GetInfo(x).powerLevel < 0);
		List<int> selectedIndeces = new List<int>();
		for (int i = 0; i < 4; i++) selectedIndeces.Add(i);

		for (int j = 0; j < (notedSigils.Count <= 5 ? 3 : 2); j++) { // 1 book if less than 5 sigils
		    selectedIndeces.RemoveAt(UnityEngine.Random.RandomRangeInt(0, selectedIndeces.Count));
		}

                foreach (CardSlot slot in Singleton<BoardManager>.Instance.OpponentSlotsCopy)
                {
                    if (!selectedIndeces.Contains(slot.Index) || slot.Card == null)
			continue;
		    yield return slot.Card.Die(false);
                }
                foreach (CardSlot slot in Singleton<BoardManager>.Instance.OpponentSlotsCopy)
                {
                    if (!selectedIndeces.Contains(slot.Index) || slot.Card == null)
			continue;
		    yield return slot.Card.Die(false);
                }
		
		foreach(Ability x in notedSigils) {
		    Debug.Log(AbilitiesUtil.GetInfo(x).rulebookName);
		}
		//notedSigils.AddRange(EnchantNode.subrare);

		foreach (int index in selectedIndeces) {
		    CardInfo book = CardLoader.GetCardByName("mag_bleenebookmanuscript");
		    CardModificationInfo manuscriptMods = new CardModificationInfo();
		    foreach (CardSlot friendSlot in Singleton<BoardManager>.Instance.PlayerSlotsCopy) {
			if (friendSlot.Card == null)
			    continue;
			manuscriptMods.attackAdjustment += friendSlot.Card.Info.Attack;
			manuscriptMods.healthAdjustment += friendSlot.Card.Info.Health;
		    }
		    manuscriptMods.attackAdjustment = Math.Min(manuscriptMods.attackAdjustment, 2) + UnityEngine.Random.Range(-3, 2);
		    manuscriptMods.healthAdjustment = Math.Min(manuscriptMods.attackAdjustment, 5) + UnityEngine.Random.Range(-2, 1);
		    if (manuscriptMods.healthAdjustment < 0) manuscriptMods.healthAdjustment = 0;
		    for (int i = 0; i < UnityEngine.Random.Range(1, 4) && notedSigils.Count > 0; i++) {
			Ability randomAb = notedSigils[UnityEngine.Random.Range(0, notedSigils.Count)];
			notedSigils.RemoveAll((Ability x) => (int)x == (int)randomAb);
			manuscriptMods.abilities.Add(randomAb);
		    }
		    book.mods.Add(manuscriptMods);
		    CardSlot slot = Singleton<BoardManager>.Instance.OpponentSlotsCopy[index];
		    yield return Singleton<BoardManager>.Instance.CreateCardInSlot(book, slot, 0.2f, true);
		}

/*
                foreach (CardSlot slot in Singleton<BoardManager>.Instance.OpponentSlotsCopy)
                {
                    if (slot.Index == summonSlot)
                    {
                        yield return Singleton<BoardManager>.Instance.CreateCardInSlot(book, slot, 0.2f, true);
                        continue;
                    }
                    if (summoned < summon)
                    {
                        summoned++;
                        if (summoned == 1 && selectedBook == "mag_bleenebookfamiliar")
                        {
                            yield return Singleton<BoardManager>.Instance.CreateCardInSlot(CardLoader.GetCardByName("mag_bleenehound"), slot, 0.2f, true);
                        }
                        else if (summoned == 2 && selectedBook == "mag_bleenebookfamiliar")
                        {
                            yield return Singleton<BoardManager>.Instance.CreateCardInSlot(CardLoader.GetCardByName("mag_pheonix"), slot, 0.2f, true);
                        }
                        else
                        {
                            List<string> horde = new List<string> { "mag_skelemage", "mag_gemboundripper", "mag_skelejrsage" };
                            CardInfo cardtoSummon = selectedBook == "mag_bleenebookanimator" ? CardLoader.GetCardByName("PracticeMage") : CardLoader.GetCardByName(horde[UnityEngine.Random.RandomRangeInt(0, horde.Count)]);
                            yield return Singleton<BoardManager>.Instance.CreateCardInSlot(cardtoSummon, slot, 0.2f, true);
                        }
                    }
                }
		*/
		if (selectedIndeces.Count < 2) {
		    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("[c:g3]A[c:] [c:g1]new[c:] [c:g3]book,[c:] [c:g1]which[c:] [c:g3]we[c:] [c:g1]wrote[c:] [c:g3]together![c:]", 2f, 0f, Emotion.Anger, TextDisplayer.LetterAnimation.WavyJitter);
		} else {
		yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("[c:g1]You[c:] [c:g3]had[c:] [c:g1]so[c:] [c:g3]many[c:] [c:g1]sigils,[c:] [c:g3]I[c:] [c:g1]had[c:] [c:g3]to[c:] [c:g1]write[c:] [c:g3]two![c:]", 2f, 0f, Emotion.Anger, TextDisplayer.LetterAnimation.WavyJitter);
		}

                Singleton<BleeneSequencer>.Instance.doneBookLast = true;
                base.Blueprint = ScriptableObject.CreateInstance<BossBlueprints.BleeneP2Blueprint>();
                List<List<CardInfo>> plan = EncounterBuilder.BuildOpponentTurnPlan(base.Blueprint, 0, false);
                base.ReplaceAndAppendTurnPlan(plan);
                Singleton<ViewManager>.Instance.Controller.LockState = ViewLockState.Unlocked;
                CustomTextDisplayerStuff.switchToSpeakerStyle(0);
                yield break;
            }

            public override IEnumerator OutroSequence(bool wasDefeated)
            {
                CustomTextDisplayerStuff.switchToSpeakerStyle(5);
                yield return base.OutroSequence(wasDefeated);
            }
        }

        public class MagnusOpponent : Part1BossOpponent
        {
            public static readonly InscryptionAPI.Encounters.OpponentManager.FullOpponent FullOpponent = InscryptionAPI.Encounters.OpponentManager.Add(MagnificusMod.Plugin.PluginGuid, "MagnusOpponent", MagnusSequencer.ID, typeof(MagnusOpponent));
            public static readonly Opponent.Type ID = InscryptionAPI.Encounters.OpponentManager.Add(MagnificusMod.Plugin.PluginGuid, "MagnusSequencer", MagnusSequencer.ID, typeof(MagnusOpponent)).Id;
            public override string DefeatedPlayerDialogue
            {
                get
                {
                    return "Weak.";
                }
            }

            public override int StartingLives
            {
                get
                {
                    return 3;
                }
            }
            public override bool GiveCurrencyOnDefeat
            {
                get
                {
                    return false;
                }
            }

            public bool outOfCardsLine = false;

            public override IEnumerator IntroSequence(EncounterData encounter)
            {
                AudioController.Instance.FadeOutLoop(0.75f, Array.Empty<int>());
                yield return base.IntroSequence(encounter);
                GameObject bossPainting = GameObject.Find("MagnificusAnim");
                bossPainting.GetComponent<SineWaveMovement>().originalPosition = new Vector3(80.3f, 28.5f, 12);
                bossPainting.GetComponent<SineWaveMovement>().enabled = true;
                this.SetSceneEffectsShown(true);
                Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, true);
                GameObject.Find("deckLight").transform.parent.gameObject.GetComponent<Light>().intensity = 3f;
                GameObject.Find("deckLight").transform.parent.gameObject.GetComponent<Light>().color = new Color(0.6f, 0f, 0.6f, 1);
                yield return new WaitForSeconds(0.35f);
                GameObject.Find("DungeonFloor").transform.Find("Background").gameObject.AddComponent<UVScroller>().XscrollSpeed = -0.0025f;
                GameObject.Find("DungeonFloor").transform.localScale = new Vector3(1, 1, 1);
                AudioController.Instance.SetLoopAndPlay("TheArtOfMagicks", 0, true, true);
                AudioController.Instance.SetLoopVolume(0.65f, 0.25f, 0, true);
                yield break;
            }


            public override IEnumerator LifeLostSequence()
            {
                if (base.NumLives == 0)
                {
                    Singleton<InteractionCursor>.Instance.InteractionDisabled = true;
                    yield return new WaitForSeconds(0.5f);
                    Singleton<ViewManager>.Instance.SwitchToView(View.BossSkull, false, true);
                    yield return new WaitForSeconds(1.5f);
                    GameObject bossLife = GameObject.Find("bossPainting");
                    bossLife.GetComponent<SineWaveMovement>().enabled = false;
                    yield return new WaitForSeconds(0.5f);
                    Tween.Rotation(bossLife.transform, Quaternion.Euler(0, 145, 0), 0.8f, 0);
                    Tween.Rotation(bossLife.transform, Quaternion.Euler(0, 325, 0), 1.2f, 0.88f);
                    yield return new WaitForSeconds(0.8f);
                    AudioController.Instance.PlaySound2D("magnificus_brush_splatter_bleach", MixerGroup.None, 0.5f, 0f, null, null, null, null, false);
                    bossLife.transform.Find("Frame").Find("CanvasQuad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Tools.getImage("bossdefeated.png");
                    yield return new WaitForSeconds(2f);
                    Singleton<UIManager>.Instance.Effects.GetEffect<ScreenColorEffect>().SetColor(GameColors.Instance.nearBlack);
                    Singleton<UIManager>.Instance.Effects.GetEffect<ScreenColorEffect>().SetIntensity(1f, float.MaxValue);
                    AudioController.Instance.StopAllLoops();
                    Singleton<InteractionCursor>.Instance.SetHidden(true);
                    yield return new WaitForSeconds(0.5f);
                    ////if (SaveFile.IsAscension) { AchievementManager.Unlock(MagnificusMod.Achievements.OwloftheBlackForest); }
                    yield return new WaitForSeconds(1f);
                    if (Generation.challenges.Contains("RandomSidedeck") && Generation.challenges.Contains("WeakBleach") && Generation.challenges.Contains("TurnWipeout") && Generation.challenges.Contains("MoreHpOpponent") && Generation.challenges.Contains("Tuition") && Generation.challenges.Contains("MasterMagnus") && Generation.challenges.Contains("GemDependantDeck") && Generation.challenges.Contains("ShieldedMox") && Generation.challenges.Contains("FadingMox") && Generation.challenges.Contains("SmallSpellbook") && Generation.challenges.Contains("IronMaiden") && Generation.challenges.Contains("PaintedSigils"))
                    {
                        yield return new WaitForSeconds(3f);
                        ////AchievementManager.Unlock(MagnificusMod.Achievements.BlackSkullDragon);
                        yield return new WaitForSeconds(1f);
                    }
                    yield return new WaitForSeconds(2f);
                    AscensionMenuScreens.ReturningFromSuccessfulRun = true;
                    AscensionStatsData.TryIncrementStat(AscensionStat.Type.Victories);
                    AscensionStatsData.TryIncrementStat(AscensionStat.Type.BossesDefeated);
                    foreach (AscensionChallenge item in AscensionSaveData.Data.activeChallenges)
                    {
                        if (!AscensionSaveData.Data.conqueredChallenges.Contains(item))
                        {
                            AscensionSaveData.Data.conqueredChallenges.Add(item);
                        }
                    }
                    if (!string.IsNullOrEmpty(AscensionSaveData.Data.currentStarterDeck) && !AscensionSaveData.Data.conqueredStarterDecks.Contains(AscensionSaveData.Data.currentStarterDeck))
                    {
                        AscensionSaveData.Data.conqueredStarterDecks.Add(AscensionSaveData.Data.currentStarterDeck);
                    }
                    KayceeStorage.IsMagRun = false;
                    SaveManager.SaveToFile(false);
                    SceneLoader.Load("Ascension_Configure");
                }
                else
                {
                    yield return base.LifeLostSequence();
                }
                yield break;
            }

            public override void SetSceneEffectsShown(bool showEffects)
            {

                if (showEffects)
                {
                    foreach (CardSlot cardSlot in Singleton<BoardManager>.Instance.AllSlots)
                    {
                        cardSlot.SetColors(GameColors.Instance.lightPurple, GameColors.Instance.brightNearWhite, GameColors.Instance.nearWhite);
                    }
                }
                else
                {
                    foreach (CardSlot cardSlot in Singleton<BoardManager>.Instance.AllSlots)
                    {
                        cardSlot.ResetColors();
                    }
                }
            }

            public override IEnumerator StartNewPhaseSequence()
            {
                Singleton<MagnificusLifeManager>.Instance.opponentLife = 10;
                Singleton<MagnificusLifeManager>.Instance.opponentLifeCounter.ShowValue(10);
                //if (SaveManager.saveFile.ascensionActive && MagnificusMod.Generation.challenges.Contains("MoreHpOpponent"))
                //{
                    //Singleton<MagnificusLifeManager>.Instance.opponentLife = 15;
                    //Singleton<MagnificusLifeManager>.Instance.opponentLifeCounter.ShowValue(15);
		    //}
                if (Singleton<MagnificusLifeManager>.Instance.playerLife < 6)
                {
                    Singleton<MagnificusLifeManager>.Instance.playerLife = 6;
                    Singleton<MagnificusLifeManager>.Instance.playerLifeCounter.ShowValue(6);
                }
                int numLives = base.NumLives;
                if (numLives >= 2)
                {
                    Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, true);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Upsetting. I seem to be losing.", 0f, 0f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);

                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("How about a new rule.", 0f, 0f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    GameObject emeraldMox = GameObject.Instantiate(GameObject.Find("emeraldMoxPref"));
                    emeraldMox.transform.position = new Vector3(58, 7, 6.8f);
                    emeraldMox.transform.localRotation = Quaternion.Euler(15.4f, 337.75f, 31.25f);
                    GameObject rubyMox = GameObject.Instantiate(GameObject.Find("rubyMoxPref"));
                    rubyMox.transform.position = new Vector3(100f, 7, -7);
                    rubyMox.transform.localRotation = Quaternion.Euler(27.6f, 45.75f, 0);
                    GameObject sapphireMox = GameObject.Instantiate(GameObject.Find("sapphireMoxPref"));
                    sapphireMox.transform.position = new Vector3(80, 7, 5.85f);
                    Tween.Position(emeraldMox.transform, new Vector3(58, 21, 6.8f), 1.25f, 0);
                    Tween.Position(rubyMox.transform, new Vector3(100, 22.5f, -7f), 1f, 0);
                    Tween.Position(sapphireMox.transform, new Vector3(80, 23, 5.85f), 1.5f, 0);

                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Everytime [c:g2]you[c:] play a mox, [c:g2]I[c:] restore 1 health.", 0f, 0f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    emeraldMox.AddComponent<SineWaveMovement>().speed = 1f;
                    emeraldMox.GetComponent<SineWaveMovement>().yMagnitude = -0.35f;
                    emeraldMox.GetComponent<SineWaveMovement>().originalPosition = new Vector3(58, 20.65f, -2.6f);
                    rubyMox.AddComponent<SineWaveMovement>().speed = 1f;
                    rubyMox.GetComponent<SineWaveMovement>().yMagnitude = 0.55f;
                    rubyMox.GetComponent<SineWaveMovement>().originalPosition = new Vector3(100, 23.05f, -7f);
                    sapphireMox.AddComponent<SineWaveMovement>().speed = 1f;
                    sapphireMox.GetComponent<SineWaveMovement>().yMagnitude = 1f;
                    sapphireMox.GetComponent<SineWaveMovement>().originalPosition = new Vector3(100, 23f, -7f);
                    Singleton<ViewController>.Instance.LockState = ViewLockState.Unlocked;
                    Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, false);
                }
                else if (numLives < 2)
                {
                    Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, true);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Frustrating. I must use my last resort.", 0f, 0f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    GameObject.Find("MagnificusAnim").GetComponent<SineWaveMovement>().enabled = false;
                    foreach (CardSlot slot in Singleton<BoardManager>.Instance.OpponentSlotsCopy)
                    {
                        if (slot.Card != null)
                        {
                            yield return slot.Card.Die(false);
                        }
                    }
                    yield return new WaitForSeconds(0.2f);
                    if (Singleton<BoardManager>.Instance.OpponentSlotsCopy.FindAll((CardSlot x) => x.Card != null).Count > 0)
                    {
                        foreach (CardSlot slot in Singleton<BoardManager>.Instance.OpponentSlotsCopy)
                        {
                            if (slot.Card != null)
                            {
                                yield return slot.Card.Die(false);
                            }
                        }
                    }
                    Tween.LocalRotation(GameObject.Find("MagnificusAnim").transform, Quaternion.Euler(45, 0, 0), 0.45f, 0);
                    yield return base.ClearQueue();
                    Tween.Position(GameObject.Find("MagnificusAnim").transform, new Vector3(80.3f, 22.5f, -12f), 0.25f, 0.3f);
                    yield return new WaitForSeconds(0.55f);
                    GameObject.Destroy(GameObject.Find("MagnificusAnim"));
                    base.TurnPlan.Clear();
                    yield return Singleton<BoardManager>.Instance.CreateCardInSlot(CardLoader.GetCardByName("mag_giantmagnus"), Singleton<BoardManager>.Instance.OpponentSlotsCopy[0], 0.1f, true);
                    if (Singleton<MagnusSequencer>.Instance.eventState == 1)
			Tween.Color(GameObject.Find("DungeonFloor").transform.Find("Background").gameObject.GetComponent<MeshRenderer>().material, new Color(0f,0f,0f,1f), 1f, 0f, Tween.EaseOut);
                }
                Singleton<ViewManager>.Instance.Controller.LockState = ViewLockState.Unlocked;
                yield break;
            }
        }

        public class GoobertSequencer : Part1BossBattleSequencer
        {
            public static readonly string ID = InscryptionAPI.Encounters.SpecialSequenceManager.Add(MagnificusMod.Plugin.PluginGuid, "GoobertSequencer", typeof(GoobertSequencer)).Id;
            public override Opponent.Type BossType
            {
                get
                {
                    return (Opponent.Type)101;
                }
            }

            public override StoryEvent DefeatedStoryEvent
            {
                get
                {
                    return (StoryEvent)1001;
                }
            }

	    public static bool gooComment = false;

            public override bool RespondsToOtherCardResolve(PlayableCard otherCard)
            {
                return !gooComment && otherCard.Info.name == "mag_goo";
            }

            public override IEnumerator OnOtherCardResolve(PlayableCard otherCard)
            {
		gooComment = true;
		Singleton<ViewManager>.Instance.SwitchToView(View.OpponentQueue);
		CustomTextDisplayerStuff.setBaseTextDisplayerOn(true);
		yield return GameObject.Find("TextDisplayer").GetComponent<TextDisplayer>().ShowUntilInput("Did I tell you I was also practicing my [c:g1]sculpting[c:]?", -0.65f, 0.4f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Goo, null, true);
		CustomTextDisplayerStuff.setBaseTextDisplayerOn(false);
		yield break;
            }

            public override bool RespondsToUpkeep(bool playerUpkeep)
            {
                return true;
            }

            public override EncounterData BuildCustomEncounter(CardBattleNodeData nodeData)
            {
                EncounterData encounterData = base.BuildCustomEncounter(nodeData);
                EncounterBlueprintData blueprint = ScriptableObject.CreateInstance<BossBlueprints.GoobertP1Blueprint>();
                if (RunState.Run.regionTier > 1)
                {
                    blueprint = ScriptableObject.CreateInstance<BossBlueprints.GoobertP1BlueprintBUFF>();
                }
                encounterData.Blueprint = blueprint;
                encounterData.opponentType = GoobertOpponnent.FullOpponent.Id;
                encounterData.opponentTurnPlan = EncounterBuilder.BuildOpponentTurnPlan(blueprint, 15 + 3, false);
		gooComment = false;
                return encounterData;
            }
        }

        public class GoranjSequencer : Part1BossBattleSequencer
        {
            public static readonly string ID = InscryptionAPI.Encounters.SpecialSequenceManager.Add(MagnificusMod.Plugin.PluginGuid, "GoranjSequencer", typeof(GoranjSequencer)).Id;
            public override Opponent.Type BossType
            {
                get
                {
                    return (Opponent.Type)111;
                }
            }

            public override StoryEvent DefeatedStoryEvent
            {
                get
                {
                    return (StoryEvent)1001;
                }
            }

            public override bool RespondsToOtherCardResolve(PlayableCard otherCard)
            {
                return otherCard.slot.IsPlayerSlot && (otherCard.Info.name == "MasterGoranj" || otherCard.Info.name == "mag_drake");
            }

            public override IEnumerator OnOtherCardResolve(PlayableCard otherCard)
            {
                CustomTextDisplayerStuff.switchToSpeakerStyle(3);
                if (otherCard.Info.name == "MasterGoranj")
                {
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("[c:g1]Eh?[c:] [c:g2]Some[c:] [c:g1]sort[c:] [c:g2]of[c:] [c:g1]immitation[c:] [c:g2]of[c:] [c:g1]me?[c:]", -0.65f, 0.4f, Emotion.Anger, TextDisplayer.LetterAnimation.WavyJitter, DialogueEvent.Speaker.Single, null, true);
                }
                else if (otherCard.Info.name == "mag_drake")
                {
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("[c:g1]Pathetic.[c:] [c:g2]My[c:] [c:g1]Drake[c:] [c:g2]was[c:] [c:g1]much[c:] [c:g2]grander[c:] [c:g1]than[c:] [c:g2]that.[c:]", -0.65f, 0.4f, Emotion.Anger, TextDisplayer.LetterAnimation.WavyJitter, DialogueEvent.Speaker.Single, null, true);
                }
                CustomTextDisplayerStuff.switchToSpeakerStyle(0);
                yield break;
            }

	    public static int gooCleaned = 0;

            public override bool RespondsToUpkeep(bool playerUpkeep)
            {
		return playerUpkeep && (Singleton<TurnManager>.Instance.Opponent.NumLives < 2 || (Singleton<TurnManager>.Instance.TurnNumber > 1 && gooCleaned < 3));
            }

            public override IEnumerator OnUpkeep(bool playerUpkeep)
            {
		if (Singleton<TurnManager>.Instance.TurnNumber > 1 && gooCleaned < 3 && Singleton<TurnManager>.Instance.Opponent.NumLives > 1)
		{
		    CustomTextDisplayerStuff.switchToSpeakerStyle(3);
		    switch (gooCleaned) {
			case 0:
			    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("[c:g1]What[c:] [c:g2]is[c:] [c:g1]all[c:] [c:g2]this[c:] [c:g1]FILTH[c:] [c:g2]covering[c:] [c:g1]my[c:] [c:g2]grand[c:] [c:g1]castle's[c:] [c:g2]walls?[c:]", -0.65f, 0.6f, Emotion.Anger, TextDisplayer.LetterAnimation.WavyJitter, DialogueEvent.Speaker.Single, null, true);
			    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("[c:g1]Get[c:] [c:g2]it[c:] [c:g1]OFF![c:]", -0.25f, 0.5f, Emotion.Anger, TextDisplayer.LetterAnimation.WavyJitter, DialogueEvent.Speaker.Single, null, true);
			    foreach(Transform wall in GameObject.Find("walls").transform) {
				if (wall == null || wall.childCount < 1 || wall.Find("BrickGround") == null) continue;
				if (wall.position.z < -130) break;

				if (wall.gameObject.name.Contains("gooFloor")) { 
				    if (Random.RandomRangeInt(0, 100) > 85)
					GameObject.Destroy(wall.gameObject);
				    continue;
				}
				
				wall.GetChild(0).gameObject.GetComponent<MeshRenderer>().material = WallTextures.WallMaterials[1];
				wall.GetChild(0).gameObject.GetComponent<MeshRenderer>().material.color = new Color(0.8f, 1f, 0.2f, 1);
			    }
			    AudioController.Instance.PlaySound2D("Footsteps_Goo#3", MixerGroup.None, 1.25f, 0f, null, null, null, null, false);
			    GameObject gooOrb = GameObject.Instantiate(Resources.Load("prefabs/factoryindoors/gooplane3d/GooOrb") as GameObject);
			    gooOrb.name = "gooOrb";
			    gooOrb.transform.position = GameObject.Find("goranjPainting").transform.position + new Vector3(0f, 10f, 5f);
			    gooOrb.transform.localScale = Vector3.one * 3f;
			    Vector3 targetPos = gooOrb.transform.position + new Vector3(0, -11f, -13f);
			    Tween.Position(gooOrb.transform, targetPos, 1.25f, 0f, Tween.EaseOut);
			    yield return new WaitForSeconds(1.26f);
			    GameObject.DestroyImmediate(gooOrb);

			    List<CardSlot> gooSlots = new List<CardSlot>();
			    List<CardSlot> playerCards = Singleton<BoardManager>.Instance.PlayerSlotsCopy;
			    playerCards.RemoveAll((CardSlot x) => x.Card == null);
			    while (playerCards.Count > 2)
				playerCards.RemoveAt(Random.RandomRangeInt(0, playerCards.Count));

			    List<CardSlot> oppCards = Singleton<BoardManager>.Instance.OpponentSlotsCopy;
			    oppCards.RemoveAll((CardSlot x) => x.Card == null);
			    while (oppCards.Count > 1)
				oppCards.RemoveAt(Random.RandomRangeInt(0, oppCards.Count));

			    gooSlots.AddRange(playerCards);
			    gooSlots.AddRange(oppCards);

			    foreach (CardSlot cardSlot in gooSlots)
			    {
				if (cardSlot.Card == null)
				    continue;
				CardModificationInfo cardModificationInfo = new CardModificationInfo();
				cardModificationInfo.nonCopyable = true;
				cardModificationInfo.singletonId = "goodebuff";
				if (cardSlot.Card.Attack > 0)
				    cardModificationInfo.attackAdjustment = -1;
				cardSlot.Card.AddTemporaryMod(cardModificationInfo);
				int dex = cardSlot.Index;
				GameObject model = GameObject.Find(cardSlot.IsPlayerSlot ? "PlayerSlots" : "OpponentSlots").transform.GetChild(dex).GetChild(5).gameObject;

				GameObject gooDecal = GameObject.Instantiate(model.transform.Find("RenderStatsLayer").Find("Quad").gameObject);
				gooDecal.transform.parent = model.transform.Find("RenderStatsLayer");
				gooDecal.name = "gooDecal";
				gooDecal.GetComponent<MeshRenderer>().material.mainTexture = Resources.Load("art/cards/decals/decal_paint_" + (Random.RandomRangeInt(1, 3))) as Texture2D;
				gooDecal.transform.localPosition = new Vector3(0, 0, -0.001f);
				gooDecal.transform.localRotation = Quaternion.Euler(0, 0, 0);
				gooDecal.transform.localScale = new Vector3(1.075f, 1.045f, 1);
				gooDecal.SetActive(true);

				model.GetComponent<Card>().RenderCard();
			    }
			    AudioController.Instance.PlaySound2D("magnificus_brush_splatter_bleach", MixerGroup.None, 0.5f, 0f, null, null, null, null, false);
			    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("[c:g1]Vile[c:] [c:g2]sludge![c:]", -0.25f, 0.5f, Emotion.Anger, TextDisplayer.LetterAnimation.WavyJitter, DialogueEvent.Speaker.Single, null, true);
			    break;
			case 1:
			    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("[c:g1]It[c:] [c:g2]still[c:] [c:g1]lingers![c:]", -0.65f, 0.6f, Emotion.Anger, TextDisplayer.LetterAnimation.WavyJitter, DialogueEvent.Speaker.Single, null, true);
			    foreach(Transform wall in GameObject.Find("walls").transform) {
				if (wall == null || wall.childCount < 1 || wall.Find("BrickGround") == null) continue;
				if (wall.position.z < -130) break;

				if (wall.gameObject.name.Contains("gooFloor")) { 
				    if (Random.RandomRangeInt(0, 100) > 45)
					GameObject.Destroy(wall.gameObject);
				    continue;
				}
				
				wall.GetChild(0).gameObject.GetComponent<MeshRenderer>().material.color = new Color(0.94f, 0.4f, 0.35f, 1f);
				if (wall.GetChild(0).gameObject.GetComponent<UVScroller>() != null)
				    GameObject.DestroyImmediate(wall.GetChild(0).gameObject.GetComponent<UVScroller>());
			    }
			    AudioController.Instance.PlaySound2D("Footsteps_Goo#2", MixerGroup.None, 1.25f, 0f, null, null, null, null, false);
			    gooOrb = GameObject.Instantiate(Resources.Load("prefabs/factoryindoors/gooplane3d/GooOrb") as GameObject);
			    gooOrb.name = "gooOrb";
			    gooOrb.transform.position = GameObject.Find("goranjPainting").transform.position + new Vector3(0f, 10f, 5f);
			    gooOrb.transform.localScale = Vector3.one * 3.5f;
			    targetPos = gooOrb.transform.position + new Vector3(0, -11f, -13f);
			    Tween.Position(gooOrb.transform, targetPos, 1.25f, 0f, Tween.EaseOut);
			    yield return new WaitForSeconds(1.26f);
			    GameObject.DestroyImmediate(gooOrb);

			    gooSlots = new List<CardSlot>();
			    playerCards = Singleton<BoardManager>.Instance.PlayerSlotsCopy;
			    playerCards.RemoveAll((CardSlot x) => x.Card != null);
			    while (playerCards.Count > 1) playerCards.RemoveAt(Random.RandomRangeInt(0, playerCards.Count));

			    oppCards = Singleton<BoardManager>.Instance.OpponentSlotsCopy;
			    oppCards.RemoveAll((CardSlot x) => x.Card != null);
			    while (oppCards.Count > 3) oppCards.RemoveAt(Random.RandomRangeInt(0, oppCards.Count));

			    gooSlots.AddRange(playerCards);
			    gooSlots.AddRange(oppCards);

			    foreach (CardSlot slot in gooSlots)
			    {
				base.StartCoroutine(Singleton<BoardManager>.Instance.CreateCardInSlot(CardLoader.GetCardByName("mag_gooset"), slot, 0.2f, true));
			    }

			    AudioController.Instance.PlaySound2D("Footsteps_Goo#5", MixerGroup.None, 1.25f, 0f, null, null, null, null, false);
			    yield return new WaitForSeconds(1.25f);
			    break;
			case 2:
			    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("[c:g1]Grraa[c:][c:g2]aaah!![c:]", -0.65f, 0.6f, Emotion.Anger, TextDisplayer.LetterAnimation.WavyJitter, DialogueEvent.Speaker.Single, null, true);
			    foreach(Transform wall in GameObject.Find("walls").transform) {
				if (wall == null || wall.childCount < 1 || wall.Find("BrickGround") == null) continue;
				if (wall.position.z < -130) break;

				if (wall.gameObject.name.Contains("gooFloor")) { 
				    GameObject.Destroy(wall.gameObject);
				    continue;
				}
				
				wall.GetChild(0).gameObject.GetComponent<MeshRenderer>().material.color = wall.localScale.y <= 50 ? new Color(1f, 0.35f, 0f, 1f) : new Color(0.75f, 0.45f, 0f, 1f);
			    }

			    foreach(Transform light in GameObject.Find("scenery").transform.Find("lights")) {
				if (light.position.z < -100)
				    continue;
				light.gameObject.GetComponent<Light>().color =new Color(0.95f, 0.8f, 0.5f, 1);
			    }

			    AudioController.Instance.PlaySound2D("Footsteps_Goo#3", MixerGroup.None, 1.25f, 0f, null, null, null, null, false);
			    gooOrb = GameObject.Instantiate(Resources.Load("prefabs/factoryindoors/gooplane3d/GooOrb") as GameObject);
			    gooOrb.name = "gooOrb";
			    gooOrb.transform.position = GameObject.Find("goranjPainting").transform.position + new Vector3(0f, 10f, 5f);
			    gooOrb.transform.localScale = Vector3.one * 4.0f;
			    targetPos = gooOrb.transform.position + new Vector3(0, -11f, -13f);
			    Tween.Position(gooOrb.transform, targetPos, 1.25f, 0f, Tween.EaseOut);
			    yield return new WaitForSeconds(1.26f);
			    GameObject.DestroyImmediate(gooOrb);

                            Singleton<ViewManager>.Instance.SwitchToView(View.OpponentQueue, false, false);
			    foreach (CardSlot slot in Singleton<BoardManager>.Instance.OpponentSlotsCopy)
			    {
				if (slot.Card == null)
				    continue;
				CardModificationInfo goo = new CardModificationInfo();
				goo.abilities = new List<Ability> { SigilCode.GoobertDebuff.ability };
				slot.Card.AddTemporaryMod(goo);
			    }

			    AudioController.Instance.PlaySound2D("Footsteps_Goo#5", MixerGroup.None, 1.25f, 0f, null, null, null, null, false);
			    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("[c:g1]Now![c:] [c:g2]Back[c:] [c:g1]to[c:] [c:g2]its[c:] [c:g1]former[c:] [c:g2]glory![c:]", -0.65f, 0.6f, Emotion.Anger, TextDisplayer.LetterAnimation.WavyJitter, DialogueEvent.Speaker.Single, null, true);
			    yield return new WaitForSeconds(0.65f);
			    break;
		    }
		    gooCleaned++;
		    CustomTextDisplayerStuff.switchToSpeakerStyle(0);
		    yield break;
		}

                if (targetSlots.Count > 0)
                    yield return StrikeSwordSequence();
                yield return ChooseTargetsSequence();
                yield break;
            }

            public IEnumerator ChooseTargetsSequence()
            {
                Singleton<ViewManager>.Instance.Controller.LockState = ViewLockState.Locked;
                yield return new WaitForSeconds(0.3f);
                int num = SaveManager.SaveFile.GetCurrentRandomSeed() + Singleton<TurnManager>.Instance.TurnNumber;
                if (this.targetIconPrefab == null)
                {
                    this.targetIconPrefab = ResourceBank.Get<GameObject>("Prefabs/Cards/SpecificCardModels/CannonTargetIcon");
                }
                List<CardSlot> opponentSlotsCopy = Singleton<BoardManager>.Instance.OpponentSlotsCopy;
                opponentSlotsCopy.RemoveAll((CardSlot x) => this.targetSlots.Contains(x));
                List<CardSlot> playerSlotsCopy = Singleton<BoardManager>.Instance.PlayerSlotsCopy;
                playerSlotsCopy.RemoveAll((CardSlot x) => this.targetSlots.Contains(x));
                this.targetSlots.Clear();
                int targSlot = SeededRandom.Range(0, opponentSlotsCopy.Count, num++);
                this.targetSlots.Add(opponentSlotsCopy[targSlot]);
                this.targetSlots.Add(playerSlotsCopy[targSlot]);
                Singleton<ViewManager>.Instance.SwitchToView(View.Board, false, true);
                yield return new WaitForSeconds(0.25f);
                foreach (CardSlot slot in this.targetSlots)
                {
                    yield return new WaitForSeconds(0.05f);
                    GameObject slotType = slot.IsPlayerSlot ? GameObject.Find("PlayerSlots") : GameObject.Find("OpponentSlots");
                    GameObject gameObject = GameObject.Instantiate<GameObject>(this.targetIconPrefab, slotType.transform);
                    gameObject.transform.position = slotType.transform.GetChild(slot.Index).position;
                    gameObject.transform.localPosition = new Vector3(gameObject.transform.localPosition.x, 5, gameObject.transform.localPosition.z);
                    gameObject.transform.localScale = new Vector3(15, 10f, 15);
                    gameObject.transform.localRotation = Quaternion.identity;
                    if (slot.IsPlayerSlot)
                    {
                        gameObject.transform.Find("Icon").gameObject.GetComponent<MeshRenderer>().material.color = new Color(0f, 1f, 0.22f, 1);
                    }
                    else
                    {
                        gameObject.transform.Find("Icon").gameObject.GetComponent<MeshRenderer>().material.color = new Color(0.85f, 0.5f, 0f, 1);
                    }
                    this.targetIcons.Add(gameObject);
                }
                yield return new WaitForSeconds(0.3f);
                yield break;
            }

            private IEnumerator StrikeSwordSequence()
            {
                GameObject spell = GameObject.Instantiate<GameObject>(Singleton<SelectableCardArray>.Instance.selectableCardPrefab);
                spell.name = "GoranjRageSpell";
                spell.transform.SetParent(GameObject.Find("GameTable").transform);
                spell.transform.localPosition = new Vector3(-4.65f, 5.55f, 4.3f);
                spell.transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
                spell.transform.localRotation = Quaternion.Euler(65, 0, 0);
                spell.SetActive(false);
                SelectableCard component10 = spell.GetComponent<SelectableCard>();
                component10.Anim.PlayQuickRiffleSound();
                component10.Initialize(CardLoader.GetCardByName("mag_goranjrage"));
                for (int i = 0; i < this.targetSlots.Count; i++)
                {
                    CardSlot slot = this.targetSlots[i];
                    if (slot.Card != null && !slot.Card.Dead)
                    {
                        playedStrikeDialogue = !this.playedStrikeDialogue;
                        CustomTextDisplayerStuff.switchToSpeakerStyle(3);
                        base.StartCoroutine(Singleton<TextDisplayer>.Instance.ShowThenClear(string.Format("[c:{0}]STRIKE![c:]", this.playedStrikeDialogue ? "g1" : "g2"), 2f, 0f, Emotion.Anger, TextDisplayer.LetterAnimation.WavyJitter));
                        yield return new WaitForSeconds(0.3f);
                        if (i == 0)
                            spell.SetActive(true);
                        Singleton<ViewManager>.Instance.SwitchToView(View.Board, false, true);
                        Tween.LocalPosition(spell.transform, new Vector3(0f, 5.55f, 4.3f), 0.15f, 0);
                        yield return new WaitForSeconds(0.125f);
                        this.CleanUpTargetIcon(this.targetIcons[i]);
                        yield return new WaitForSeconds(0.1666f);
                        AudioController.Instance.PlaySound2D("wizard_opponent_summon", MixerGroup.TableObjectsSFX, 1f, 0f, null, null, null, null, false);
                        yield return slot.Card.TakeDamage(10, null);
                        Tween.LocalPosition(spell.transform, new Vector3(8.65f, 5.55f, 4.3f), 0.25f, 0);
                        base.StartCoroutine(hideSpell(spell));
                    }
                }
                this.CleanupTargetIcons();
                yield return new WaitForSeconds(0.65f);
                CustomTextDisplayerStuff.switchToSpeakerStyle(0);
                yield break;
            }

            private IEnumerator hideSpell(GameObject spell)
            {
                yield return new WaitForSeconds(0.25f);
                spell.SetActive(false);
            }

            private void CleanUpTargetIcon(GameObject icon)
            {
                Tween.LocalScale(icon.transform, Vector3.zero, 0.1f, 0f, Tween.EaseIn, Tween.LoopType.None, null, delegate ()
                {
                    GameObject.Destroy(icon);
                }, true);
            }

            public void CleanupTargetIcons()
            {
                this.targetIcons.ForEach(delegate (GameObject x)
                {
                    if (x != null)
                    {
                        this.CleanUpTargetIcon(x);
                    }
                });
                this.targetIcons.Clear();

            }

            public override EncounterData BuildCustomEncounter(CardBattleNodeData nodeData)
            {
                EncounterData encounterData = base.BuildCustomEncounter(nodeData);
                EncounterBlueprintData blueprint = ScriptableObject.CreateInstance<BossBlueprints.GoranjP1Blueprint>();
                encounterData.Blueprint = blueprint;
                encounterData.opponentType = GoranjOpponent.FullOpponent.Id;
                encounterData.opponentTurnPlan = EncounterBuilder.BuildOpponentTurnPlan(blueprint, 15 + 3, false);
		gooCleaned = 0;
                return encounterData;
            }

            public bool playedStrikeDialogue = false;

            public List<CardSlot> targetSlots = new List<CardSlot>();

            public List<GameObject> targetIcons = new List<GameObject>();

            public GameObject targetIconPrefab;
        }

        public class OrluSequencer : Part1BossBattleSequencer
        {
            public static readonly string ID = InscryptionAPI.Encounters.SpecialSequenceManager.Add(MagnificusMod.Plugin.PluginGuid, "OrluSequencer", typeof(OrluSequencer)).Id;
            public override Opponent.Type BossType
            {
                get
                {
                    return (Opponent.Type)112;
                }
            }

            public override bool RespondsToOtherCardResolve(PlayableCard otherCard)
            {
                return otherCard.Info.name == "mag_pheonix" || otherCard.Info.name == "MasterOrlu";
            }

            public override IEnumerator OnOtherCardResolve(PlayableCard otherCard)
            {
                CustomTextDisplayerStuff.switchToSpeakerStyle(4);
                if (otherCard.Info.name == "MasterOrlu")
                {
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("[c:g2]Ooh![c:] [c:g3]What[c:] [c:g2]a[c:] [c:g3]great[c:] [c:g2]portrait![c:]", -0.65f, 0.4f, Emotion.Curious, TextDisplayer.LetterAnimation.WavyJitter, DialogueEvent.Speaker.Single, null, true);
                }
                else if (otherCard.Info.name == "mag_pheonix")
                {
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("[c:g2]A[c:] [c:g3]replica[c:] [c:g2]of[c:] [c:g3]my[c:] [c:g2]loyal[c:] [c:g3]phoenix,[c:] [c:g2]isn't[c:] [c:g3]she[c:] [c:g2]absolutely[c:] [c:g3]stunning?[c:]", -0.65f, 0.4f, Emotion.Curious, TextDisplayer.LetterAnimation.WavyJitter, DialogueEvent.Speaker.Single, null, true);
                }
                CustomTextDisplayerStuff.switchToSpeakerStyle(0);
                yield break;
            }


            public override bool RespondsToUpkeep(bool playerUpkeep)
            {
                return playerUpkeep && Singleton<MagnificusLifeManager>.Instance.opponentLife < 5 && !doneVampireValk;
            }

            public override IEnumerator OnUpkeep(bool playerUpkeep)
            {
                int summoned = 0;
                CardModificationInfo vampire = new CardModificationInfo();
                vampire.abilities = new List<Ability> { SigilCode.LifeSteal.ability };
                int limit = Singleton<OrluOpponent>.Instance.NumLives < 1 ? 2 : 1;
                foreach (CardSlot slot in Singleton<BoardManager>.Instance.OpponentSlotsCopy)
                {
                    if (slot.Card == null && summoned < limit)
                    {
                        summoned++;
                        CardInfo valk = CardLoader.GetCardByName("mag_BOSSvalkyrie");
                        valk.mods.Add(vampire);
                        yield return Singleton<BoardManager>.Instance.CreateCardInSlot(valk, slot, 0.2f, true);
                    }
                }
                if (summoned > 0)
                {
                    doneVampireValk = true;
                    CustomTextDisplayerStuff.switchToSpeakerStyle(4);
                    if (Singleton<OrluOpponent>.Instance.NumLives > 1)
                    {
                        yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("[c:g2]I[c:] [c:g3]see[c:] [c:g2]you've[c:] [c:g3]done[c:] [c:g2]a[c:] [c:g3]fair[c:] [c:g2]bit[c:] [c:g3]of[c:] [c:g2]damage![c:]", 2f, 0f, Emotion.Curious, TextDisplayer.LetterAnimation.WavyJitter);
                        yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("[c:g2]Don't[c:] [c:g3]mind[c:] [c:g2]if[c:] [c:g3]I[c:] [c:g2]just[c:] [c:g3]place[c:] [c:g2]my[c:] [c:g3]thieves..[c:]", 2f, 0f, Emotion.Curious, TextDisplayer.LetterAnimation.WavyJitter);
                    }
                    else
                    {
                        yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("[c:g2]Don't[c:] [c:g3]mind[c:] [c:g2]if[c:] [c:g3]I[c:] [c:g2]just[c:] [c:g3]place[c:] [c:g2]my[c:] [c:g3]thieves..[c:]", 2f, 0f, Emotion.Curious, TextDisplayer.LetterAnimation.WavyJitter);
                    }
                    CustomTextDisplayerStuff.switchToSpeakerStyle(0);
                }
                yield break;
            }

            public static void resetValk()
            {
                doneVampireValk = false;
            }

            public static bool doneVampireValk = false;


            public override StoryEvent DefeatedStoryEvent
            {
                get
                {
                    return (StoryEvent)1001;
                }
            }

            public override EncounterData BuildCustomEncounter(CardBattleNodeData nodeData)
            {
                EncounterData encounterData = base.BuildCustomEncounter(nodeData);
                EncounterBlueprintData blueprint = ScriptableObject.CreateInstance<BossBlueprints.OrluP1Blueprint>();
                encounterData.Blueprint = blueprint;
                encounterData.opponentType = OrluOpponent.FullOpponent.Id;
                encounterData.opponentTurnPlan = EncounterBuilder.BuildOpponentTurnPlan(blueprint, 15 + 3, false);
                return encounterData;
            }
        }

        public class BleeneSequencer : Part1BossBattleSequencer
        {
            public static readonly string ID = InscryptionAPI.Encounters.SpecialSequenceManager.Add(MagnificusMod.Plugin.PluginGuid, "BleeneSequencer", typeof(BleeneSequencer)).Id;
            public override Opponent.Type BossType
            {
                get
                {
                    return (Opponent.Type)113;
                }
            }

            public override bool RespondsToOtherCardResolve(PlayableCard otherCard)
            {
                return otherCard.slot.IsPlayerSlot;
            }

            public override IEnumerator OnOtherCardResolve(PlayableCard otherCard)
            {
                CustomTextDisplayerStuff.switchToSpeakerStyle(5);
                if (otherCard.Info.name == "MasterBleene")
                {
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("[c:g3]An[c:] [c:g1]excellent[c:] [c:g3]portrait[c:] [c:g1]by[c:] [c:g3]the[c:] [c:g1]Master.[c:]", -0.65f, 0.4f, Emotion.Anger, TextDisplayer.LetterAnimation.WavyJitter, DialogueEvent.Speaker.Single, null, true);
                }
                else if (otherCard.Info.name == "mag_bleenehound")
                {
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("[c:g3]Looks[c:] [c:g1]like[c:] [c:g3]you[c:] [c:g1]got[c:] [c:g3]a[c:] [c:g1]hound[c:] [c:g3]of[c:] [c:g1]your[c:] [c:g3]own![c:]", -0.65f, 0.4f, Emotion.Anger, TextDisplayer.LetterAnimation.WavyJitter, DialogueEvent.Speaker.Single, null, true);
                }
		if (!otherCard.Info.HasTrait(Trait.Gem))
		    BleeneOpponent.notedSigils.AddRange(otherCard.Info.Abilities);
		Debug.Log(BleeneOpponent.notedSigils.Count);
                CustomTextDisplayerStuff.switchToSpeakerStyle(0);
                yield break;
            }


            public override bool RespondsToUpkeep(bool playerUpkeep)
            {
                return playerUpkeep && Singleton<TurnManager>.Instance.TurnNumber > 1;
            }

            public List<string> books = new List<string> { "mag_bleenebookalchemy", "mag_bleenebookbuffgems", "mag_bleenebookgold", "mag_bleenebookimpaled", "mag_bleenebookrepulsive", "mag_bleenebookrevivor", "mag_bleenebooksharp", "mag_bleenebookrunes", "mag_bleenebookslime", "mag_bleenebookstinky" };

            public override IEnumerator OnUpkeep(bool playerUpkeep)
            {
                if (!doneBookLast)
                {
                    doneBookLast = true;
                    List<CardSlot> availableSlots = new List<CardSlot>();
                    foreach (CardSlot slot in Singleton<BoardManager>.Instance.OpponentSlotsCopy)
                    {
                        if (slot.Card == null)
                        {
                            availableSlots.Add(slot);
                        }
                    }
                    if (availableSlots.Count > 0)
                    {
                        CustomTextDisplayerStuff.switchToSpeakerStyle(5);
                        if (!playedBookDialogue)
                        {
                            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("[c:g3]Oh[c:] [c:g1]yes,[c:] [c:g3]I[c:] [c:g1]do[c:] [c:g3]love[c:] [c:g1]a[c:] [c:g3]good[c:] [c:g1]book.[c:]", -0.65f, 0.4f, Emotion.Anger, TextDisplayer.LetterAnimation.WavyJitter, DialogueEvent.Speaker.Single, null, true);
                            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("[c:g3]Let[c:] [c:g1]me[c:] [c:g3]share[c:] [c:g1]some[c:] [c:g3]of[c:] [c:g1]my[c:] [c:g3]favourites[c:] [c:g1]with[c:] [c:g3]you.[c:]", -0.65f, 0.4f, Emotion.Anger, TextDisplayer.LetterAnimation.WavyJitter, DialogueEvent.Speaker.Single, null, true);
                            playedBookDialogue = true;
                        }
                        CardInfo book = CardLoader.GetCardByName(books[UnityEngine.Random.RandomRangeInt(0, books.Count)]);
                        books.Remove(book.name);
                        yield return Singleton<BoardManager>.Instance.CreateCardInSlot(book, availableSlots[UnityEngine.Random.RandomRangeInt(0, availableSlots.Count)], 0.2f, true);
                        yield return Singleton<TextDisplayer>.Instance.ShowUntilInput(book.description, -0.65f, 0.4f, Emotion.Anger, TextDisplayer.LetterAnimation.WavyJitter, DialogueEvent.Speaker.Single, null, true);
                    }
                    else
                    {
                        doneBookLast = false;
                    }
                    CustomTextDisplayerStuff.switchToSpeakerStyle(0);
                    yield break;
                }
                doneBookLast = !doneBookLast;
                yield break;
            }

            public override StoryEvent DefeatedStoryEvent
            {
                get
                {
                    return (StoryEvent)1001;
                }
            }

            public override EncounterData BuildCustomEncounter(CardBattleNodeData nodeData)
            {
                EncounterData encounterData = base.BuildCustomEncounter(nodeData);
                EncounterBlueprintData blueprint = ScriptableObject.CreateInstance<BossBlueprints.BleeneP1Blueprint>();
                encounterData.Blueprint = blueprint;
                encounterData.opponentType = BleeneOpponent.FullOpponent.Id;
                encounterData.opponentTurnPlan = EncounterBuilder.BuildOpponentTurnPlan(blueprint, 15 + 3, false);
                return encounterData;
            }
            public bool doneBookLast = false;

            public bool playedBookDialogue = false;
        }

        public class MagnusSequencer : Part1BossBattleSequencer
        {
            public static readonly string ID = InscryptionAPI.Encounters.SpecialSequenceManager.Add(MagnificusMod.Plugin.PluginGuid, "MagnusSequencer", typeof(MagnusSequencer)).Id;
            public override Opponent.Type BossType
            {
                get
                {
                    return (Opponent.Type)114;
                }
            }

            public override bool RespondsToOtherCardResolve(PlayableCard otherCard)
            {
                return otherCard.slot.IsPlayerSlot && otherCard.HasTrait(Trait.Gem) && Singleton<MagnusOpponent>.Instance.NumLives == 2;
            }

            public override IEnumerator OnOtherCardResolve(PlayableCard otherCard)
            {
                Singleton<MagnificusLifeManager>.Instance.opponentLife += 1;
                Singleton<MagnificusLifeManager>.Instance.OpponentCounter.ShowValue(Singleton<MagnificusLifeManager>.Instance.opponentLife, false);
                yield break;
            }

            public override bool RespondsToOtherCardDie(PlayableCard card, CardSlot deathSlot, bool fromCombat, PlayableCard killer)
            {
                bool isDeckCard = false;
                if (deathSlot != null)
                {
                    if (deathSlot.IsPlayerSlot) { return false; }
                    foreach (CardModificationInfo mod in card.TemporaryMods)
                    {
                        if (mod.singletonId == null) { continue; }
                        if (mod.singletonId == "DECKCARD")
                        {
                            isDeckCard = true;
                        }
                    }
                }
                return (deathSlot.Card == null || deathSlot.Card.Dead) && (card.Info.name == "mag_BOSStrapspear" || isDeckCard || card.Info.name == "mag_giantmagnus" || card.Info.name.Contains("mag_hydra"));
            }

            public static bool removePlanetMods = false;
            public override IEnumerator OnOtherCardDie(PlayableCard card, CardSlot deathSlot, bool fromCombat, PlayableCard killer)
            {
                if (card.Info.name == "mag_BOSStrapspear")
                {
                    yield return new WaitForSeconds(0.1f);
                    Singleton<ViewManager>.Instance.SwitchToView(View.Default);
                    yield return Singleton<MagnificusLifeManager>.Instance.ShowLifeLoss(true, 1);
                }
                else if (card.Info.name == "mag_giantmagnus")
                {
                    yield return Singleton<BoardManager>.Instance.CreateCardInSlot(CardLoader.GetCardByName("mag_hydragreen"), Singleton<BoardManager>.Instance.OpponentSlotsCopy[0], 0.1f, true);
                    yield return Singleton<BoardManager>.Instance.CreateCardInSlot(CardLoader.GetCardByName("mag_hydrablue"), Singleton<BoardManager>.Instance.OpponentSlotsCopy[1], 0.1f, true);
                    yield return Singleton<BoardManager>.Instance.CreateCardInSlot(CardLoader.GetCardByName("mag_hydraorange"), Singleton<BoardManager>.Instance.OpponentSlotsCopy[2], 0.1f, true);
                    yield return Singleton<BoardManager>.Instance.CreateCardInSlot(CardLoader.GetCardByName("mag_hydrablack"), Singleton<BoardManager>.Instance.OpponentSlotsCopy[3], 0.1f, true);
                    yield return new WaitForSeconds(0.25f);
                    for (int i = 0; i < 3; i++)
                    {
                        CardModificationInfo tempMod = new CardModificationInfo();
                        tempMod.singletonId = "planetMod";
                        tempMod.attackAdjustment = -Singleton<BoardManager>.Instance.opponentSlots[i].Card.Attack;
                        Singleton<BoardManager>.Instance.opponentSlots[i].Card.AddTemporaryMod(tempMod);
                    }
                    removePlanetMods = true;
                    Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, true);
                    AudioController.Instance.PlaySound2D("ghosty_fade", MixerGroup.None, 1.5f, 0f, null, null, null, null, false);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("[c:g1]We[c:] [c:g2]have[c:] [c:g3]become[c:] four!", -0.5f, 1.75f, Emotion.Neutral, TextDisplayer.LetterAnimation.WavyJitter);
                    yield return new WaitForSeconds(0.1f);
                    Singleton<ViewController>.Instance.LockState = ViewLockState.Unlocked;
                    Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, false);
                }
                else if (card.Info.name == "mag_hydragreen")
                {
                    Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, true);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Do you think it bothers us? To see the snake, the [c:g1]protectors[c:] perish.", -0.5f, 1.15f, Emotion.Neutral, TextDisplayer.LetterAnimation.WavyJitter);
                    yield return new WaitForSeconds(0.1f);
                    Singleton<ViewController>.Instance.LockState = ViewLockState.Unlocked;
                    Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, false);
                }
                else if (card.Info.name == "mag_hydrablue")
                {
                    Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, true);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("To Think; To Think [c:g3]Knowledge[c:], [c:g3]Information[c:] could be lost so easily. Its so easy.", -0.5f, 1f, Emotion.Neutral, TextDisplayer.LetterAnimation.WavyJitter);
                    yield return new WaitForSeconds(0.1f);
                    Singleton<ViewController>.Instance.LockState = ViewLockState.Unlocked;
                    Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, false);
                }
                else if (card.Info.name == "mag_hydraorange")
                {
                    Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, true);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("The crystal. No matter. The [c:g2]Power[c:], the [c:g2]Source[c:]. It's gone. But its no matter. No matter.", -0.5f, 1f, Emotion.Neutral, TextDisplayer.LetterAnimation.WavyJitter);
                    yield return new WaitForSeconds(0.1f);
                    Singleton<ViewController>.Instance.LockState = ViewLockState.Unlocked;
                    Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, false);
                }
                else if (card.Info.name == "mag_hydrablack")
                {
                    Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, true);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("I will follow you to your last days. To the end of the earth. To the end of the moon. I follow.", -0.5f, 1f, Emotion.Neutral, TextDisplayer.LetterAnimation.WavyJitter);
                    yield return new WaitForSeconds(0.1f);
                    Singleton<ViewController>.Instance.LockState = ViewLockState.Unlocked;
                    Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, false);
                }
                else
                {
                    yield return new WaitForSeconds(0.1f);
                    yield return Singleton<CardSpawner>.Instance.SpawnCardToHand(card.Info, 0.25f);
                    yield return new WaitForSeconds(0.45f);
                }
                yield break;
            }

            public override bool RespondsToUpkeep(bool playerUpkeep)
            {
                return playerUpkeep && Singleton<TurnManager>.Instance.TurnNumber > 1 && Singleton<MagnusOpponent>.Instance.NumLives > 1 || playerUpkeep && Singleton<MagnusOpponent>.Instance.NumLives == 1 && removePlanetMods;
            }

	    // TODO Replace goranj with castle brick texture
            public List<Texture2D> textures = new List<Texture2D> {
            WallTextures.goo,
	    WallTextures.lava,
            Tools.getImage("magnusstars.png"),
	    WallTextures.castle,
            Tools.getImage("cloudfloor.png"),
            Tools.getImage("magnusstars.png")
	    };

            public override IEnumerator OnUpkeep(bool playerUpkeep)
            {
		GameObject dungeonFloor = GameObject.Find("DungeonFloor").transform.Find("Background").gameObject;
                if (Singleton<MagnusOpponent>.Instance.NumLives == 1 && removePlanetMods)
                {
                    removePlanetMods = false;
                    for (int j = 0; j < 3; j++)
                    {
                        for (int i = 0; i < Singleton<BoardManager>.Instance.opponentSlots[j].Card.temporaryMods.Count; i++)
                        {
                            if (Singleton<BoardManager>.Instance.opponentSlots[j].Card == null) { continue; }
                            if (Singleton<BoardManager>.Instance.opponentSlots[j].Card.temporaryMods[i].singletonId == "planetMod")
                            {
                                Singleton<BoardManager>.Instance.opponentSlots[j].Card.temporaryMods[i].attackAdjustment = 0;

                            }
                        }
                    }
                    yield break;
                }
                else if (Singleton<MagnusOpponent>.Instance.NumLives == 1 && !removePlanetMods)
                {
                    yield break;
                }
                if (eventState == 0)
                {
                    eventState = 1;
                    if (eventsDone >= textures.Count) { eventsDone = 0; }
		    dungeonFloor.GetComponent<MeshRenderer>().material.mainTexture = textures[eventsDone];
		    Color texColor = eventsDone != 3 ? new Color(1f,1f,1f,1f) : new Color(1f, 0.5f, 0.2f, 1f);
		    Tween.Color(dungeonFloor.GetComponent<MeshRenderer>().material, texColor, 1f, 0f, Tween.EaseIn);
                    if (eventsDone == 3) { base.StartCoroutine(ChooseTargetsSequence()); }
                    yield break;
                }
                else if (eventState == 1)
                {
                    if (eventsDone == 0)
                    {
                        if (Singleton<BoardManager>.Instance.PlayerSlotsCopy.FindAll((CardSlot x) => x.Card != null).Count > 0)
                        {
                            Singleton<ViewManager>.Instance.SwitchToView(View.OpponentQueue, false, true);
                            yield return new WaitForSeconds(0.25f);
                            foreach (CardSlot cardSlot in Singleton<BoardManager>.Instance.PlayerSlotsCopy)
                            {
                                if (cardSlot.Card != null)
                                {
                                    CardModificationInfo cardModificationInfo = new CardModificationInfo();
                                    cardModificationInfo.nonCopyable = true;
                                    cardModificationInfo.singletonId = "goodebuff";
                                    if (cardSlot.Card.Attack > 0)
                                    {
                                        cardModificationInfo.attackAdjustment = -1;
                                    }
                                    cardModificationInfo.healthAdjustment = 0;
                                    cardSlot.Card.AddTemporaryMod(cardModificationInfo);
                                    int dex = cardSlot.Index;
                                    GameObject model = GameObject.Find("PlayerSlots").transform.GetChild(dex).GetChild(5).gameObject;

                                    GameObject gooDecal = GameObject.Instantiate(model.transform.Find("RenderStatsLayer").Find("Quad").gameObject);
                                    gooDecal.transform.parent = model.transform.Find("RenderStatsLayer");
                                    gooDecal.name = "gooDecal";
                                    gooDecal.GetComponent<MeshRenderer>().material.mainTexture = Resources.Load("art/cards/decals/decal_paint_" + (Random.RandomRangeInt(1, 3))) as Texture2D;
                                    gooDecal.transform.localPosition = new Vector3(0, 0, -0.001f);
                                    gooDecal.transform.localRotation = Quaternion.Euler(0, 0, 0);
                                    gooDecal.transform.localScale = new Vector3(1.075f, 1.045f, 1);
                                    gooDecal.SetActive(true);


                                    model.GetComponent<Card>().RenderCard();
                                }
                            }
                            AudioController.Instance.PlaySound2D("magnificus_brush_splatter_bleach", MixerGroup.None, 0.5f, 0f, null, null, null, null, false);
                            yield return new WaitForSeconds(0.25f);
                            AudioController.Instance.PlaySound2D("Footsteps_Goo#5", MixerGroup.None, 0.5f, 0f, null, null, null, null, false);
                            Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, false);
                        }
                    }
                    else if (eventsDone == 1)
                    {
                        if (Singleton<BoardManager>.Instance.OpponentSlotsCopy.FindAll((CardSlot x) => x.Card == null).Count > 0)
                        {
                            Singleton<ViewManager>.Instance.SwitchToView(View.OpponentQueue, false, true);
                            yield return new WaitForSeconds(0.2f);
                            foreach (CardSlot cardSlot in Singleton<BoardManager>.Instance.OpponentSlotsCopy)
                            {
                                if (cardSlot.Card == null)
                                {
                                    yield return Singleton<BoardManager>.Instance.CreateCardInSlot(CardLoader.GetCardByName("mag_BOSStrapspear"), cardSlot, 0.1f, true);
                                }
                            }
                            Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, false);
                        }
                    }
                    else if (eventsDone == 2)
                    {
                        if (Singleton<BoardManager>.Instance.OpponentSlotsCopy.FindAll((CardSlot x) => x.Card == null).Count > 0 && Singleton<Deck>.Instance.CardsInDeck > 0)
                        {
                            {
                                Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, true);
                                SelectableCard selectedCard = null;
                                float yPos = 75f;
                                GameObject.Find("SelectableCardArray").transform.localPosition = new Vector3(-0.72f, 6.685f, 4.059f);
                                GameObject.Find("SelectableCardArray").transform.localRotation = Quaternion.Euler(0, 180, 0);
                                Tween.LocalPosition(GameObject.Find("SelectableCardArray").transform, new Vector3(-0.72f, yPos, 4.059f), 1.25f, 0f);
                                Tween.LocalRotation(GameObject.Find("SelectableCardArray").transform, Quaternion.Euler(70, 0, 0), 0.5f, (0.1f * Singleton<Deck>.Instance.CardsInDeck));
                                base.StartCoroutine(fixCardBacks());
                                base.StartCoroutine(Singleton<BoardManager>.Instance.CardSelector.SelectCardFrom(Singleton<Deck>.Instance.cards, (Singleton<CardDrawPiles>.Instance as CardDrawPiles3D).Pile, delegate (SelectableCard x)
                                {
                                    selectedCard = x;
                                }, null, true));
                                float waitTime = 0.25f;
                                yield return new WaitForSeconds((0.1f * Singleton<Deck>.Instance.CardsInDeck) + waitTime);
                                selectedCard = GameObject.Find("SelectableCardArray").transform.GetChild(Random.RandomRangeInt(0, Singleton<Deck>.Instance.CardsInDeck)).gameObject.GetComponentInChildren<SelectableCard>();
                                Vector3 selectedCardPos = new Vector3(80f, 27.5f, -30f);
                                selectedCard.transform.position = new Vector3(80f, 17.5f, -30f);
                                ; selectedCard.transform.localScale = new Vector3(2, 2, 2);
                                Tween.Position(selectedCard.transform, selectedCardPos, 0.75f, 0f, Tween.EaseIn, Tween.LoopType.None, null, null, true);
                                yield return new WaitForSeconds(0.5f);
                                Tween.Position(selectedCard.transform, selectedCardPos + Vector3.back * -2f, 0.5f, 0.2f, Tween.EaseIn, Tween.LoopType.None, null, null, true);
                                selectedCard.transform.parent = Singleton<BoardManager>.Instance.transform;
                                yield return new WaitForSeconds(0.6f);
                                UnityEngine.Object.Destroy(selectedCard.gameObject, 0.1f);
                                int emptySlot = -1;
                                foreach (CardSlot slot in Singleton<BoardManager>.Instance.OpponentSlotsCopy)
                                {
                                    if (slot.Card == null)
                                    {
                                        emptySlot = slot.Index;
                                        break;
                                    }
                                }
                                CardInfo urCard = selectedCard.Info;
                                CardModificationInfo tempMod = new CardModificationInfo();
                                tempMod.singletonId = "DECKCARD";
                                if (emptySlot < 0)
                                {
                                    bool isDeckCard = false;
                                    foreach (CardModificationInfo mod in Singleton<BoardManager>.Instance.OpponentSlotsCopy[emptySlot].Card.TemporaryMods)
                                    {
                                        if (mod.singletonId == null) { continue; }
                                        if (mod.singletonId == "DECKCARD")
                                        {
                                            isDeckCard = true;
                                        }
                                    }
                                    int slot = isDeckCard ? 3 : 0;
                                    yield return Singleton<BoardManager>.Instance.opponentSlots[slot].Card.Die(false);
                                    yield return Singleton<BoardManager>.Instance.CreateCardInSlot(urCard, Singleton<BoardManager>.Instance.OpponentSlotsCopy[slot], 0.1f, true);
                                    Singleton<BoardManager>.Instance.OpponentSlotsCopy[slot].Card.AddTemporaryMod(tempMod);
                                }
                                else
                                {
                                    yield return Singleton<BoardManager>.Instance.CreateCardInSlot(urCard, Singleton<BoardManager>.Instance.OpponentSlotsCopy[emptySlot], 0.1f, true);
                                    Singleton<BoardManager>.Instance.OpponentSlotsCopy[emptySlot].Card.AddTemporaryMod(tempMod);
                                }
                                if ((Singleton<CardDrawPiles>.Instance as CardDrawPiles3D).Pile != null)
                                {
                                    Singleton<Deck>.Instance.cards.Remove(urCard);
                                    base.StartCoroutine((Singleton<CardDrawPiles>.Instance as CardDrawPiles3D).Pile.SpawnCards(Singleton<Deck>.Instance.cards.Count, 1f));
                                }
                            }
                        }
                    }
                    else if (eventsDone == 3)
                    {
                        GameObject spell = GameObject.Instantiate<GameObject>(Singleton<SelectableCardArray>.Instance.selectableCardPrefab);
                        spell.name = "GoranjRageSpell";
                        spell.transform.SetParent(GameObject.Find("GameTable").transform);
                        spell.transform.localPosition = new Vector3(-4.65f, 5.55f, 15.3f);
                        spell.transform.localScale = new Vector3(2.5f, 2.5f, 2.5f);
                        spell.transform.localRotation = Quaternion.Euler(65, 0, 0);
                        spell.SetActive(false);
                        SelectableCard component10 = spell.GetComponent<SelectableCard>();
                        component10.Anim.PlayQuickRiffleSound();
                        component10.Initialize(CardLoader.GetCardByName("mag_goranjrage"));
                        for (int i = 0; i < this.targetSlots.Count; i++)
                        {
                            CardSlot slot = this.targetSlots[i];
                            if (slot.Card != null && !slot.Card.Dead)
                            {
                                yield return new WaitForSeconds(0.3f);
                                if (i == 0)
                                {
                                    spell.SetActive(true);
                                }
                                Singleton<ViewManager>.Instance.SwitchToView(View.Board, false, true);
                                Tween.LocalPosition(spell.transform, new Vector3(0f, 5.55f, 15.3f), 0.15f, 0);
                                yield return new WaitForSeconds(0.125f);
                                this.CleanUpTargetIcon(this.targetIcons[i]);
                                yield return new WaitForSeconds(0.1666f);
                                AudioController.Instance.PlaySound2D("wizard_opponent_summon", MixerGroup.TableObjectsSFX, 1f, 0f, null, null, null, null, false);
                                yield return slot.Card.TakeDamage(10, null);
                                Tween.LocalPosition(spell.transform, new Vector3(8.65f, 5.55f, 15.3f), 0.25f, 0);
                                base.StartCoroutine(hideSpell(spell));
                            }
                        }
                        this.CleanupTargetIcons();
                    }

                    else if (eventsDone == 4)
                    {
                        if (Singleton<BoardManager>.Instance.OpponentSlotsCopy.FindAll((CardSlot x) => x.Card == null).Count > 0)
                        {
                            Singleton<ViewManager>.Instance.SwitchToView(View.OpponentQueue, false, true);
                            yield return new WaitForSeconds(0.2f);
                            CardModificationInfo vampire = new CardModificationInfo();
                            vampire.abilities.Add(SigilCode.LifeSteal.ability);
                            CardModificationInfo looter = new CardModificationInfo();
                            looter.abilities.Add(SigilCode.OrluHit.ability);
                            int summoned = 0;
                            foreach (CardSlot cardSlot in Singleton<BoardManager>.Instance.OpponentSlotsCopy)
                            {
                                if (cardSlot.Card == null && summoned < 2)
                                {
                                    summoned++;
                                    CardInfo thief = CardLoader.GetCardByName("mag_BOSSvalkyrie");
                                    if (summoned < 1)
                                    {
                                        thief.mods.Add(vampire);
                                    }
                                    else { thief.mods.Add(looter); }
                                    yield return Singleton<BoardManager>.Instance.CreateCardInSlot(thief, cardSlot, 0.1f, true);
                                }
                            }
                            Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, false);
                        }
                    }
                    else if (eventsDone == 5)
                    {
                        if (Singleton<BoardManager>.Instance.OpponentSlotsCopy.FindAll((CardSlot x) => x.Card == null).Count > 0)
                        {
                            List<string> books = new List<string> { "mag_bleenebookalchemy", "mag_bleenebookbuffgems", "mag_bleenebookgold", "mag_bleenebookimpaled", "mag_bleenebookrepulsive", "mag_bleenebookrevivor", "mag_bleenebooksharp", "mag_bleenebookrunes", "mag_bleenebookslime", "mag_bleenebookstinky" };
                            Singleton<ViewManager>.Instance.SwitchToView(View.OpponentQueue, false, true);
                            yield return new WaitForSeconds(0.2f);
                            int summoned = 0;
                            foreach (CardSlot cardSlot in Singleton<BoardManager>.Instance.OpponentSlotsCopy)
                            {
                                if (cardSlot.Card == null && summoned < 2)
                                {
                                    summoned++;
                                    int chosen = UnityEngine.Random.RandomRangeInt(0, books.Count);
                                    yield return Singleton<BoardManager>.Instance.CreateCardInSlot(CardLoader.GetCardByName(books[chosen]), cardSlot, 0.1f, true);
                                    books.RemoveAt(chosen);
                                }
                            }
                            Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, false);
                        }
                    }
                    eventsDone++;
                    eventState = 2;
		    Tween.Color(dungeonFloor.GetComponent<MeshRenderer>().material, new Color(0f,0f,0f,1f), 1f, 0f, Tween.EaseOut);
                }
                else
                {
                    eventState = 0;
                }
                yield break;
            }

            public IEnumerator fixCardBacks()
            {
                yield return new WaitForSeconds(0.1f * Singleton<Deck>.Instance.CardsInDeck);
                for (int i = 0; i < GameObject.Find("SelectableCardArray").transform.childCount; i++)
                {
                    GameObject.Find("SelectableCardArray").transform.GetChild(i).gameObject.GetComponent<BoxCollider>().enabled = false;
                    GameObject.Find("SelectableCardArray").transform.GetChild(i).gameObject.GetComponentInChildren<SkinnedMeshRenderer>().materials[1].mainTexture = Tools.getImage("magcardback.png");
                    GameObject.Find("SelectableCardArray").transform.GetChild(i).gameObject.GetComponent<BoxCollider>().size = new Vector3(0, 0, 0);
                }
                yield break;
            }

            public IEnumerator ChooseTargetsSequence()
            {
                int num = SaveManager.SaveFile.GetCurrentRandomSeed() + Singleton<TurnManager>.Instance.TurnNumber;
                if (this.targetIconPrefab == null)
                {
                    this.targetIconPrefab = ResourceBank.Get<GameObject>("Prefabs/Cards/SpecificCardModels/CannonTargetIcon");
                }
                List<CardSlot> opponentSlotsCopy = Singleton<BoardManager>.Instance.OpponentSlotsCopy;
                opponentSlotsCopy.RemoveAll((CardSlot x) => this.targetSlots.Contains(x));
                List<CardSlot> playerSlotsCopy = Singleton<BoardManager>.Instance.PlayerSlotsCopy;
                playerSlotsCopy.RemoveAll((CardSlot x) => this.targetSlots.Contains(x));
                this.targetSlots.Clear();
                int targSlot = SeededRandom.Range(0, opponentSlotsCopy.Count, num++);
                this.targetSlots.Add(opponentSlotsCopy[targSlot]);
                this.targetSlots.Add(playerSlotsCopy[targSlot]);
                yield return new WaitForSeconds(0.25f);
                foreach (CardSlot slot in this.targetSlots)
                {
                    yield return new WaitForSeconds(0.05f);
                    GameObject slotType = slot.IsPlayerSlot ? GameObject.Find("PlayerSlots") : GameObject.Find("OpponentSlots");
                    GameObject gameObject = GameObject.Instantiate<GameObject>(this.targetIconPrefab, slotType.transform);
                    gameObject.transform.position = slotType.transform.GetChild(slot.Index).position;
                    gameObject.transform.localPosition = new Vector3(gameObject.transform.localPosition.x, 5, gameObject.transform.localPosition.z);
                    gameObject.transform.localScale = new Vector3(15, 10f, 15);
                    gameObject.transform.localRotation = Quaternion.identity;
                    if (slot.IsPlayerSlot)
                    {
                        gameObject.transform.Find("Icon").gameObject.GetComponent<MeshRenderer>().material.color = new Color(0f, 1f, 0.22f, 1);
                    }
                    else
                    {
                        gameObject.transform.Find("Icon").gameObject.GetComponent<MeshRenderer>().material.color = new Color(0.85f, 0.5f, 0f, 1);
                    }
                    this.targetIcons.Add(gameObject);
                }
                yield break;
            }


            private IEnumerator hideSpell(GameObject spell)
            {
                yield return new WaitForSeconds(0.25f);
                spell.SetActive(false);
            }

            private void CleanUpTargetIcon(GameObject icon)
            {
                Tween.LocalScale(icon.transform, Vector3.zero, 0.1f, 0f, Tween.EaseIn, Tween.LoopType.None, null, delegate ()
                {
                    GameObject.Destroy(icon);
                }, true);
            }

            public void CleanupTargetIcons()
            {
                this.targetIcons.ForEach(delegate (GameObject x)
                {
                    if (x != null)
                    {
                        this.CleanUpTargetIcon(x);
                    }
                });
                this.targetIcons.Clear();
            }

            public override StoryEvent DefeatedStoryEvent
            {
                get
                {
                    return (StoryEvent)1001;
                }
            }

            public override EncounterData BuildCustomEncounter(CardBattleNodeData nodeData)
            {
                EncounterData encounterData = base.BuildCustomEncounter(nodeData);
                EncounterBlueprintData blueprint = ScriptableObject.CreateInstance<BossBlueprints.MagnusP1Blueprint>();
                encounterData.Blueprint = blueprint;
                encounterData.opponentType = MagnusOpponent.FullOpponent.Id;
                encounterData.opponentTurnPlan = EncounterBuilder.BuildOpponentTurnPlan(blueprint, 15 + 3, false);
                EncounterData.StartCondition startCondition = new EncounterData.StartCondition();
                startCondition.cardsInOpponentSlots[0] = CardLoader.GetCardByName("mag_BOSSmagnusmox");
                encounterData.startConditions.Add(startCondition);
                return encounterData;
            }
            public int eventState = 0;

            public int eventsDone = 0;

            public List<CardSlot> targetSlots = new List<CardSlot>();

            public List<GameObject> targetIcons = new List<GameObject>();

            public GameObject targetIconPrefab;
        }

        public class EspeararaSequencer : Part1BossBattleSequencer
        {
            public static readonly string ID = InscryptionAPI.Encounters.SpecialSequenceManager.Add(MagnificusMod.Plugin.PluginGuid, "EspeararaSequencer", typeof(EspeararaSequencer)).Id;
            public override Opponent.Type BossType
            {
                get
                {
                    return (Opponent.Type)102;
                }
            }

            public override StoryEvent DefeatedStoryEvent
            {
                get
                {
                    return (StoryEvent)1002;
                }
            }


            public override bool RespondsToOtherCardDie(PlayableCard card, CardSlot deathSlot, bool fromCombat, PlayableCard killer)
            {
                return (card.Info.name == "mag_BOSStrapspear" && (deathSlot.Card == null || deathSlot.Card.Dead));
            }


            public override IEnumerator OnOtherCardDie(PlayableCard card, CardSlot deathSlot, bool fromCombat, PlayableCard killer)
            {
                Singleton<EspeararaOpponnent>.Instance.triggeredEnchantedSpear = true;
                yield return new WaitForSeconds(0.1f);
                Singleton<ViewManager>.Instance.SwitchToView(View.Default);
                yield return Singleton<MagnificusLifeManager>.Instance.ShowLifeLoss(true, 1);
                yield break;
            }

            public override bool RespondsToOtherCardResolve(PlayableCard otherCard)
            {
                return otherCard.Info.mods.Count > 0 && otherCard.Info.HasTrait(Trait.EatsWarrens);
            }

            public override IEnumerator OnOtherCardResolve(PlayableCard otherCard)
            {
                CustomTextDisplayerStuff.switchToSpeakerStyle(1);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Hah! Using one of my own spells against me?", -0.65f, 0.4f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
                yield return new WaitForSeconds(0.1f);
                CustomTextDisplayerStuff.switchToSpeakerStyle(0);
                yield break;
            }

            public override bool RespondsToUpkeep(bool playerUpkeep)
            {
                return true;
            }

            public override EncounterData BuildCustomEncounter(CardBattleNodeData nodeData)
            {
                EncounterData encounterData = base.BuildCustomEncounter(nodeData);
                EncounterBlueprintData blueprint = ScriptableObject.CreateInstance<BossBlueprints.EspeararaP1Blueprint>();
                if (RunState.Run.regionTier < 1)
                {
                    blueprint = ScriptableObject.CreateInstance<BossBlueprints.EspeararaP1BlueprintNERF>();
                }
                else if (RunState.Run.regionTier > 1)
                {
                    EncounterData.StartCondition startCondition = new EncounterData.StartCondition();
                    startCondition.cardsInOpponentSlots[0] = CardLoader.GetCardByName("mag_BOSSspear");
                    encounterData.startConditions.Add(startCondition);
                }
                encounterData.Blueprint = blueprint;
                encounterData.opponentType = EspeararaOpponnent.FullOpponent.Id;
                encounterData.opponentTurnPlan = EncounterBuilder.BuildOpponentTurnPlan(blueprint, 15 + 3, false);
                return encounterData;
            }

            public static bool triggeredEnchantedSpear = false;
        }

        public class LonelyMageSequencer : Part1BossBattleSequencer
        {
            public static readonly string ID = InscryptionAPI.Encounters.SpecialSequenceManager.Add(MagnificusMod.Plugin.PluginGuid, "LonelyMageSequencer", typeof(LonelyMageSequencer)).Id;
            public override Opponent.Type BossType
            {
                get
                {
                    return (Opponent.Type)103;
                }
            }

            public static int turnsSinceDeckKill = 0;

            public override StoryEvent DefeatedStoryEvent
            {
                get
                {
                    return (StoryEvent)1003;
                }
            }

            public override bool RespondsToTurnEnd(bool playerTurnEnd)
            {
                return !playerTurnEnd && Singleton<LonelyMageOpponnent>.Instance.phase > 1;
            }

            public override IEnumerator OnTurnEnd(bool playerTurnEnd)
            {

                yield return new WaitForSeconds(0.75f);
                if (turnsSinceDeckKill % 3 == 0 && turnsSinceDeckKill > 0)
                {
                    bool hasEmptySlot = false;
                    foreach (CardSlot slot in Singleton<BoardManager>.Instance.OpponentSlotsCopy)
                    {
                        if (slot.Card == null) { hasEmptySlot = true; }
                    }
                    if (hasEmptySlot)
                    {
                        CustomTextDisplayerStuff.switchToSpeakerStyle(2);
                        yield return shuffleBoard(false);
                        CustomTextDisplayerStuff.switchToSpeakerStyle(0);
                    }
                }
                turnsSinceDeckKill++;
                base.StartCoroutine(bellTimer());
                yield break;
            }

            public IEnumerator fixCardBacks()
            {
                yield return new WaitForSeconds(0.1f * Singleton<Deck>.Instance.CardsInDeck);
                for (int i = 0; i < GameObject.Find("SelectableCardArray").transform.childCount; i++)
                {
                    GameObject.Find("SelectableCardArray").transform.GetChild(i).gameObject.GetComponentInChildren<SkinnedMeshRenderer>().materials[1].mainTexture = Tools.getImage("magcardback.png");
                    GameObject.Find("SelectableCardArray").transform.GetChild(i).gameObject.GetComponent<BoxCollider>().size = new Vector3(0, 0, 0);
                }
                yield break;
            }

            public IEnumerator shuffleBoard(bool firstTime = true)
            {
                turnsSinceDeckKill = 0;
                SelectableCard selectedCard = null;
                if (Singleton<Deck>.Instance.CardsInDeck <= 0)
                {
                    if (firstTime)
                    {
                        Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, true);
                        yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("HEY.. YOU DON'T HAVE ANY CARDS LEFT?", 0f, 0f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                        yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("BORING!", 0f, 0f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    }
                    yield break;
                }
                Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, true);
                float yPos = firstTime ? 2.5f : -75f;

                GameObject cardSelector = Singleton<BoardManager>.Instance.cardSelector.gameObject;

                if (cardSelector.GetComponent<SelectableCardPairArray>() != null)
                {
                    GameObject.DestroyImmediate(cardSelector.GetComponent<SelectableCardPairArray>());
                    cardSelector.AddComponent<SelectableCardArray>().selectableCardPrefab = Singleton<SelectableCardArray>.Instance.selectableCardPrefab;
                }

                GameObject.Find("SelectableCardArray").transform.localPosition = new Vector3(-0.72f, 6.685f, 4.059f);
                GameObject.Find("SelectableCardArray").transform.localRotation = Quaternion.Euler(0, 180, 0);
                Tween.LocalPosition(GameObject.Find("SelectableCardArray").transform, new Vector3(-0.72f, yPos, 4.059f), 1.25f, 0f);
                Tween.LocalRotation(GameObject.Find("SelectableCardArray").transform, Quaternion.Euler(70, 0, 0), 0.5f, (0.1f * Singleton<Deck>.Instance.CardsInDeck));
                base.StartCoroutine(fixCardBacks());
                base.StartCoroutine(Singleton<BoardManager>.Instance.CardSelector.SelectCardFrom(Singleton<Deck>.Instance.cards, (Singleton<CardDrawPiles>.Instance as CardDrawPiles3D).Pile, delegate (SelectableCard x)
                {
                    selectedCard = x;
                }, null, true));
                float waitTime = firstTime ? 1.5f : 0.25f;
                yield return new WaitForSeconds((0.1f * Singleton<Deck>.Instance.CardsInDeck) + waitTime);
                //Tween.LocalRotation(GameObject.Find("SelectableCardArray").transform, Quaternion.Euler(0, 0, 0), 0.5f, 0f);




                selectedCard = GameObject.Find("SelectableCardArray").transform.GetChild(Random.RandomRangeInt(0, Singleton<Deck>.Instance.CardsInDeck)).gameObject.GetComponentInChildren<SelectableCard>();
                Vector3 selectedCardPos = firstTime ? selectedCard.transform.position : new Vector3(GameObject.Find("SelectableCardArray").transform.position.x, 2.5f, GameObject.Find("SelectableCardArray").transform.transform.position.z);
                Tween.Position(selectedCard.transform, selectedCardPos + Vector3.back * -2f, 0.5f, 0f, Tween.EaseIn, Tween.LoopType.None, null, null, true);
                selectedCard.transform.parent = Singleton<BoardManager>.Instance.transform;
                if (firstTime)
                {
                    Tween.LocalPosition(GameObject.Find("SelectableCardArray").transform, new Vector3(-0.72f, -75f, 4.059f), 5f, 0.4f);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("WOW! COOL CARD!!", 0f, 0f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                }
                //GameObject.Destroy(GameObject.Find("SelectableCardArray"));
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("FINDERS KEEPERS!", 0f, 0f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                UnityEngine.Object.Destroy(selectedCard.gameObject, 0.1f);
                int emptySlot = -1;
                int safestSlot = 999;
                foreach (CardSlot slot in Singleton<BoardManager>.Instance.OpponentSlotsCopy)
                {
                    int safety = -50;
                    if (slot.opposingSlot.Card != null) safety = slot.opposingSlot.Card.Attack;
                    if (slot.Card != null) safety += 50;

                    if (safety < safestSlot)
                    {
                        emptySlot = slot.Index;
                        safestSlot = safety;
                    }

                }
                CardInfo urCard = selectedCard.Info;
                CardModificationInfo tempMod = new CardModificationInfo();
                tempMod.singletonId = "DECKCARD";
                if (Singleton<BoardManager>.Instance.OpponentSlotsCopy[emptySlot].Card != null) { yield return Singleton<BoardManager>.Instance.opponentSlots[emptySlot].Card.Die(false); }

                yield return Singleton<BoardManager>.Instance.CreateCardInSlot(urCard, Singleton<BoardManager>.Instance.OpponentSlotsCopy[emptySlot], 0.1f, true);
                if (Singleton<BoardManager>.Instance.OpponentSlotsCopy[emptySlot].Card != null)
                {
                    Singleton<BoardManager>.Instance.OpponentSlotsCopy[emptySlot].Card.AddTemporaryMod(tempMod);
                }
                if ((Singleton<CardDrawPiles>.Instance as CardDrawPiles3D).Pile != null)
                {
                    Singleton<Deck>.Instance.cards.Remove(urCard);
                    base.StartCoroutine((Singleton<CardDrawPiles>.Instance as CardDrawPiles3D).Pile.SpawnCards(Singleton<Deck>.Instance.cards.Count, 1f));
                }
                yield break;
            }

            public static IEnumerator bellTimer()
            {
                while (Singleton<TurnManager>.Instance.PlayerPhase != TurnManager.PlayerTurnPhase.Main)
                {
                    yield return new WaitForSeconds(0.25f);
                }
                if (GameObject.Find("BellTime") is null)
                {
                    GameObject BellTimer = GameObject.Instantiate(GameObject.Find("PlayerLife"));
                    BellTimer.name = "BellTime";
                    BellTimer.transform.parent = GameObject.Find("PlayerLife").transform.parent;
                    BellTimer.transform.localScale = new Vector3(0.3f, 0.25f, 0.25f);
                    BellTimer.transform.localPosition = new Vector3(-3.2f, 23.35f, 18.3f);
                    BellTimer.transform.GetChild(1).gameObject.SetActive(false);
                    BellTimer.transform.GetChild(2).gameObject.GetComponent<MeshRenderer>().material.color = new Color(0, 0, 1, 1);
                }
                for (int i = 0; i < 6; i++)
                {
                    GameObject.Find("BellTime").GetComponent<LifeTotalCounter3D>().ShowValue(6 - i);
                    yield return new WaitForSeconds(1f);
                    if (!Singleton<TurnManager>.Instance.IsPlayerTurn || Singleton<MagnificusLifeManager>.Instance.opponentLife < 1 || Singleton<MagnificusLifeManager>.Instance.playerLife < 1)
                    {
                        yield break;
                    }
                    if (!Singleton<CombatBell>.Instance.Pressable)
                    {
                        i -= 1;
                    }
                }
                GameObject.Find("BellTime").GetComponent<LifeTotalCounter3D>().ShowValue(0);
                if (Singleton<CombatBell>.Instance.Pressable && Singleton<TurnManager>.Instance.IsPlayerTurn)
                {
                    Singleton<CombatBell>.Instance.OnCursorSelectStart();
                    Singleton<LonelyMageOpponnent>.Instance.TurnTimerTriggered++;
                    if (!Singleton<LonelyMageOpponnent>.Instance.TurnTimerDialogue)
                    {
                        Singleton<LonelyMageOpponnent>.Instance.TurnTimerDialogue = true;
                        CustomTextDisplayerStuff.switchToSpeakerStyle(2);
                        yield return new WaitForSeconds(0.5f);
                        yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("I'M GROWING IMPATIENT!\nI NEED MORE STIMULATION!!", -0.65f, 0.4f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
                        CustomTextDisplayerStuff.switchToSpeakerStyle(0);
                    }
                }
                yield break;
            }

            public override bool RespondsToOtherCardResolve(PlayableCard otherCard)
            {
                return otherCard.Info.name == "mag_potion" && otherCard.Info.HasTrait(Trait.EatsWarrens);
            }

            public override IEnumerator OnOtherCardResolve(PlayableCard otherCard)
            {
                CustomTextDisplayerStuff.switchToSpeakerStyle(2);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("WOW!! I REMEMBER BREWING THAT!", -0.65f, 0.4f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
                yield return new WaitForSeconds(0.1f);
                CustomTextDisplayerStuff.switchToSpeakerStyle(0);
                yield break;
            }

            public override bool RespondsToOtherCardDie(PlayableCard card, CardSlot deathSlot, bool fromCombat, PlayableCard killer)
            {
                bool isDeckCard = false;
                if (deathSlot != null)
                {
                    if (deathSlot.IsPlayerSlot) { return false; }
                    foreach (CardModificationInfo mod in card.TemporaryMods)
                    {
                        if (mod.singletonId == null) { continue; }
                        if (mod.singletonId == "DECKCARD")
                        {
                            isDeckCard = true;
                        }
                    }
                }
                return isDeckCard && (deathSlot.Card == null || deathSlot.Card.Dead);
            }

            public override IEnumerator OnOtherCardDie(PlayableCard card, CardSlot deathSlot, bool fromCombat, PlayableCard killer)
            {
                yield return new WaitForSeconds(0.2f);
                yield return Singleton<CardSpawner>.Instance.SpawnCardToHand(card.Info, 0.25f);
                yield return new WaitForSeconds(0.45f);
                yield break;
            }

            public override bool RespondsToUpkeep(bool playerUpkeep)
            {
                return true;
            }

            public override EncounterData BuildCustomEncounter(CardBattleNodeData nodeData)
            {
                EncounterData encounterData = base.BuildCustomEncounter(nodeData);
                EncounterBlueprintData blueprint = ScriptableObject.CreateInstance<BossBlueprints.LonelyMageP1Blueprint>();
                if (RunState.Run.regionTier > 0)
                {
                    EncounterData.StartCondition startCondition = new EncounterData.StartCondition();
                    startCondition.cardsInOpponentSlots[3] = CardLoader.GetCardByName("StimMage");
                    encounterData.startConditions.Add(startCondition);
                }
                else
                {
                    blueprint = ScriptableObject.CreateInstance<BossBlueprints.LonelyMageP1BlueprintNERF>();
                }
                encounterData.Blueprint = blueprint;
                encounterData.opponentTurnPlan = EncounterBuilder.BuildOpponentTurnPlan(blueprint, 15 + 3, false);
                encounterData.opponentType = LonelyMageOpponnent.FullOpponent.Id;
                return encounterData;
            }
        }

        public class MagnificusSequencer : Part1BossBattleSequencer
        {
            public static readonly string ID = InscryptionAPI.Encounters.SpecialSequenceManager.Add(MagnificusMod.Plugin.PluginGuid, "MagnificusSequencer", typeof(MagnificusSequencer)).Id;
            public override Opponent.Type BossType
            {
                get
                {
                    return (Opponent.Type)104;
                }
            }

            public override StoryEvent DefeatedStoryEvent
            {
                get
                {
                    return (StoryEvent)1004;
                }
            }

            /*
			public override bool RespondsToOtherCardDrawn(PlayableCard card)
			{
				return card != null;
			}

			public override IEnumerator OnOtherCardDrawn(PlayableCard card)
			{
				bool flag = !card.Info.HasTrait(Trait.Gem);
				if (flag)
				{
					AudioController.Instance.PlaySound2D("magnificus_brush_splatter_bleach", MixerGroup.None, 0.5f, 0f, null, null, null, null, false);
					List<Ability> none = new List<Ability>();
					CardModificationInfo negateMod = new CardModificationInfo();
					CardInfo cardInfo = card.Info.Clone() as CardInfo;
					bool flag2 = card.Info.name != "!DEATHCARD_BASE";
					if (flag2)
					{
						bool flag3 = card.Info.ModAbilities.Count > 0;
						if (flag3)
						{
							cardInfo = CardLoader.GetCardByName(card.Info.name);
						}
						foreach (CardModificationInfo mod in card.Info.mods)
						{
							bool flag4 = mod.abilities.Count < 1;
							if (flag4)
							{
								cardInfo.mods.Add(mod);
							}
						}
						List<CardModificationInfo>.Enumerator enumerator = default(List<CardModificationInfo>.Enumerator);
						negateMod.negateAbilities = card.Info.Abilities;
						cardInfo.Mods.Add(negateMod);
						card.SetInfo(cardInfo);
					}
					else
					{
						foreach (CardModificationInfo mod2 in card.Info.mods)
						{
							mod2.abilities = new List<Ability>();
						}
						List<CardModificationInfo>.Enumerator enumerator2 = default(List<CardModificationInfo>.Enumerator);
					}
					yield return new WaitForSeconds(0.5f);
					AudioController.Instance.PlaySound2D("magnificus_brush_splatter_color", MixerGroup.None, 0.5f, 0f, null, null, null, null, false);
					List<Ability> ability = new List<Ability>
					{
						Ability.DrawRabbits,
						Ability.GemDependant,
						Ability.SplitStrike,
						SigilCode.GemGuardianFix.ability,
						SigilCode.GemAbsorber.ability,
						Ability.BuffGems,
						Ability.BuffNeighbours,
						Ability.Sharp,
						SigilCode.BlueMageDraw.ability,
						SigilCode.MagDropRubyOnDeath.ability,
						SigilCode.MagDropEmeraldOnDeath.ability,
						SigilCode.LifeUpOmega.ability,
						Ability.GemDependant,
						Ability.Reach,
						Ability.QuadrupleBones,
						SigilCode.RandomPower.ability,
						Ability.MoveBeside
					};
					Ability randomAbility = ability[UnityEngine.Random.Range(0, ability.Count)];
					CardModificationInfo cardModificationInfo = new CardModificationInfo(randomAbility);
					card.AddTemporaryMod(cardModificationInfo);
					(Singleton<PlayerHand>.Instance as PlayerHand3D).MoveCardAboveHand(card);
				}
				yield break;
			}
			*/
            /*public override bool RespondsToOtherCardDie(PlayableCard card, CardSlot deathSlot, bool fromCombat, PlayableCard killer)
			{
				return (card.Info.name == "mag_BOSSmagnusmox" && fromCombat && (deathSlot.Card == null || deathSlot.Card.Dead));
			}

			public override IEnumerator OnOtherCardDie(PlayableCard card, CardSlot deathSlot, bool fromCombat, PlayableCard killer)
			{
				if (card.Info.name == "mag_BOSSmagnusmox")
                {
					yield return GameObject.Find("TextDisplayer").GetComponent<TextDisplayer>().ShowUntilInput("Impressive. You managed to destroy that mox.", -0.65f, 0.4f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Goo, null, true);
				}
				yield break;
			}*/

            public override bool RespondsToOtherCardResolve(PlayableCard otherCard)
            {
                return !otherCard.slot.IsPlayerSlot && Singleton<MagnificusOpponnent>.Instance.NumLives <= 2 && !otherCard.HasTrait(Trait.Giant) || otherCard.slot.IsPlayerSlot && (otherCard.HasAbility(Ability.EdaxioHead) || otherCard.HasAbility(Ability.EdaxioArms) || otherCard.HasAbility(Ability.EdaxioLegs) || otherCard.HasAbility(Ability.EdaxioTorso));
            }

            public override IEnumerator OnOtherCardResolve(PlayableCard otherCard)
            {
                if (!otherCard.slot.IsPlayerSlot)
                {
                    CardModificationInfo tempMod = new CardModificationInfo();
                    if (Singleton<MagnificusOpponnent>.Instance.BuffedAtkSlots.Contains(otherCard.slot))
                    {
                        tempMod.attackAdjustment = 1;
                        otherCard.renderInfo.attackTextColor = new Color(0.41f, 1f, 0.62f, 1f);
                    }
                    else if (Singleton<MagnificusOpponnent>.Instance.BuffedHpSlots.Contains(otherCard.slot))
                    {
                        tempMod.healthAdjustment = 2;
                        otherCard.renderInfo.healthTextColor = new Color(1f, 0.24f, 0.435f, 1f);
                    }
                    otherCard.AddTemporaryMod(tempMod);
                }
                else//spaghetti
                {
                    if (otherCard.HasAbility(Ability.EdaxioLegs))
                    {
                        otherCard.renderInfo.nameOverride = "Free Legs";
                        foreach (CardSlot slot in Singleton<BoardManager>.Instance.PlayerSlotsCopy)
                        {
                            if (slot.Card != null && slot.Card.HasAnyOfAbilities(Ability.EdaxioArms, Ability.EdaxioHead, Ability.EdaxioTorso))
                            {
                                CardModificationInfo tempMod = new CardModificationInfo();
                                tempMod.attackAdjustment = 3;
                                slot.Card.AddTemporaryMod(tempMod);
                            }
                        }
                        yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Just what do you think you're doing?", 1.5f, 0.4f, Emotion.Curious, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
                    }
                    else if (otherCard.HasAbility(Ability.EdaxioTorso))
                    {
                        otherCard.renderInfo.nameOverride = "Unsealed Body";
                        foreach (CardSlot slot in Singleton<BoardManager>.Instance.PlayerSlotsCopy)
                        {
                            if (slot.Card != null && slot.Card.HasAnyOfAbilities(Ability.EdaxioArms, Ability.EdaxioHead, Ability.EdaxioLegs))
                            {
                                CardModificationInfo tempMod = new CardModificationInfo();
                                tempMod.healthAdjustment = 5;
                                slot.Card.AddTemporaryMod(tempMod);
                            }
                        }
                        yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Do not.", 1.5f, 0.4f, Emotion.Anger, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
                    }
                    else if (otherCard.HasAbility(Ability.EdaxioArms))
                    {
                        otherCard.renderInfo.nameOverride = "Released Arms";
                        foreach (CardSlot slot in Singleton<BoardManager>.Instance.PlayerSlotsCopy)
                        {
                            if (slot.Card != null && slot.Card.HasAnyOfAbilities(Ability.EdaxioTorso, Ability.EdaxioHead, Ability.EdaxioLegs))
                            {
                                CardModificationInfo tempMod = new CardModificationInfo();
                                tempMod.healthAdjustment = 2;
                                tempMod.attackAdjustment = 1;
                                slot.Card.AddTemporaryMod(tempMod);
                            }
                        }
                        yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Trying to pull a trick as dirty as that..", 1.5f, 0.4f, Emotion.Quiet, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
                    }
                    else if (otherCard.HasAbility(Ability.EdaxioHead))
                    {
                        otherCard.renderInfo.nameOverride = "Unleashed Tyrant";
                        foreach (CardSlot slot in Singleton<BoardManager>.Instance.PlayerSlotsCopy)
                        {
                            if (slot.Card != null && slot.Card.HasAbility(Ability.EdaxioArms))
                            {
                                CardModificationInfo tempMod = new CardModificationInfo();
                                tempMod.abilities = new List<Ability> { Ability.DoubleStrike };
                                slot.Card.AddTemporaryMod(tempMod);
                            }
                            else if (slot.Card != null && slot.Card.HasAbility(Ability.EdaxioTorso))
                            {
                                CardModificationInfo tempMod = new CardModificationInfo();
                                tempMod.abilities = new List<Ability> { Ability.DeathShield };
                                slot.Card.AddTemporaryMod(tempMod);
                            }
                            else if (slot.Card != null && slot.Card.HasAbility(Ability.EdaxioLegs))
                            {
                                CardModificationInfo tempMod = new CardModificationInfo();
                                tempMod.abilities = new List<Ability> { Ability.GainAttackOnKill };
                                slot.Card.AddTemporaryMod(tempMod);
                            }
                        }
                        yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("...", 1.5f, 0.4f, Emotion.Quiet, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
                    }
                    bool hasArms = !otherCard.HasAbility(Ability.EdaxioArms) && Singleton<BoardManager>.Instance.GetSlots(true).Find((CardSlot x) => x.Card != null && x.Card.Info.HasAbility(Ability.EdaxioArms)) != null;
                    bool hasLegs = !otherCard.HasAbility(Ability.EdaxioLegs) && Singleton<BoardManager>.Instance.GetSlots(true).Find((CardSlot x) => x.Card != null && x.Card.Info.HasAbility(Ability.EdaxioLegs)) != null;
                    bool hasTorso = !otherCard.HasAbility(Ability.EdaxioTorso) && Singleton<BoardManager>.Instance.GetSlots(true).Find((CardSlot x) => x.Card != null && x.Card.Info.HasAbility(Ability.EdaxioTorso)) != null;
                    bool hasHead = !otherCard.HasAbility(Ability.EdaxioHead) && Singleton<BoardManager>.Instance.GetSlots(true).Find((CardSlot x) => x.Card != null && x.Card.Info.HasAbility(Ability.EdaxioHead)) != null;
                    bool hasEdaxio = otherCard.HasAbility(Ability.EdaxioHead) && hasArms && hasTorso && hasLegs;
                    if (hasArms)
                    {
                        CardModificationInfo tempMod = new CardModificationInfo();
                        tempMod.attackAdjustment = 1;
                        tempMod.healthAdjustment = 1;
                        otherCard.AddTemporaryMod(tempMod);
                        if (hasLegs && hasTorso && hasHead) { hasEdaxio = true; }
                    }
                    if (hasLegs)
                    {
                        CardModificationInfo tempMod = new CardModificationInfo();
                        tempMod.attackAdjustment = 2;
                        otherCard.AddTemporaryMod(tempMod);
                        if (hasArms && hasTorso && hasHead) { hasEdaxio = true; }
                    }
                    if (hasTorso)
                    {
                        CardModificationInfo tempMod = new CardModificationInfo();
                        tempMod.healthAdjustment = 3;
                        otherCard.AddTemporaryMod(tempMod);
                        if (hasLegs && hasArms && hasHead) { hasEdaxio = true; }
                    }
                    if (hasHead)
                    {
                        if (otherCard.HasAbility(Ability.EdaxioArms))
                        {
                            CardModificationInfo tempMod = new CardModificationInfo();
                            tempMod.abilities = new List<Ability> { Ability.DoubleStrike };
                            otherCard.AddTemporaryMod(tempMod);
                        }
                        else if (otherCard.HasAbility(Ability.EdaxioTorso))
                        {
                            CardModificationInfo tempMod = new CardModificationInfo();
                            tempMod.abilities = new List<Ability> { Ability.DeathShield };
                            otherCard.AddTemporaryMod(tempMod);
                        }
                        else if (otherCard.HasAbility(Ability.EdaxioLegs))
                        {
                            CardModificationInfo tempMod = new CardModificationInfo();
                            tempMod.abilities = new List<Ability> { Ability.GainAttackOnKill };
                            otherCard.AddTemporaryMod(tempMod);
                        }
                    }
                    List<CardSlot> list = Singleton<BoardManager>.Instance.GetSlots(true);
                    string slotName = "PlayerSlots";
                    foreach (CardSlot slot in list)
                    {
                        if (slot.Card != null && slot.Card.Info != otherCard.Info)
                        {
                            int dex;
                            dex = slot.Index;
                            if (GameObject.Find(slotName).transform.GetChild(dex).childCount > 6)
                            {
                                GameObject model = GameObject.Find(slotName).transform.GetChild(dex).GetChild(5).gameObject;
                                model.GetComponent<Card>().RenderCard();
                            }
                        }
                    }
                    if (hasEdaxio)
                    {
                        yield return Singleton<MagnificusOpponnent>.Instance.edaxioSummoned();
                    }
                }
                yield break;
            }

            public override bool RespondsToOtherCardDie(PlayableCard card, CardSlot deathSlot, bool fromCombat, PlayableCard killer)
            {
                return card.Info.name == "mag_giantmoon" && (deathSlot.Card == null || deathSlot.Card.Dead) || card.Info.name == "mag_giantearth" && (deathSlot.Card == null || deathSlot.Card.Dead) || Singleton<MagnificusOpponnent>.Instance.NumLives < 2 && killedPlanets < 5 && killedPlanets >= 0 && !deathSlot.IsPlayerSlot;
            }

            public static List<string> planets = new List<string> { "mag_neptune", "mag_mercury" };
            public int killedPlanets = -1;
            public static bool removePlanetMods = false;
            public static bool edaxioDialogue = false;

            public override IEnumerator OnOtherCardDie(PlayableCard card, CardSlot deathSlot, bool fromCombat, PlayableCard killer)
            {
                if (card.Info.name == "mag_giantmoon")
                {
                    AudioController.Instance.FadeOutLoop(0.75f, Array.Empty<int>());
                    yield return new WaitForSeconds(0.2f);
                    planets = new List<string> { "mag_neptune", "mag_mercury", "mag_jupiter", "mag_saturn", "mag_pluto", "mag_uranus" };
                    killedPlanets = 0;
                    yield return Singleton<BoardManager>.Instance.CreateCardInSlot(CardLoader.GetCardByName("mag_giantmoonshards"), Singleton<BoardManager>.Instance.OpponentSlotsCopy[0], 0.1f, true);
                    yield return Singleton<BoardManager>.Instance.CreateCardInSlot(CardLoader.GetCardByName("mag_giantmoonshards2"), Singleton<BoardManager>.Instance.OpponentSlotsCopy[3], 0.1f, true);
                    Singleton<BoardManager>.Instance.OpponentSlotsCopy[3].Card.renderInfo.flippedPortrait = true;
                    Singleton<ViewManager>.Instance.SwitchToView(View.OpponentQueue, false, true);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("I could never allow myself to go down that easily.", 1.5f, 0.4f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);

                    AudioController.Instance.SetLoopAndPlay("TheArtOfMagicks", 0, true, true);
                    AudioController.Instance.SetLoopVolume(0.85f, 0.25f, 0, true);

                    yield return Singleton<BoardManager>.Instance.CreateCardInSlot(CardLoader.GetCardByName("mag_venus"), Singleton<BoardManager>.Instance.OpponentSlotsCopy[1], 0.1f, true);
                    yield return Singleton<BoardManager>.Instance.CreateCardInSlot(CardLoader.GetCardByName("mag_mars"), Singleton<BoardManager>.Instance.OpponentSlotsCopy[2], 0.1f, true);
                    CardModificationInfo tempMod = new CardModificationInfo();
                    tempMod.singletonId = "planetMod";
                    tempMod.attackAdjustment = -Singleton<BoardManager>.Instance.opponentSlots[1].Card.Attack;
                    Singleton<BoardManager>.Instance.opponentSlots[1].Card.AddTemporaryMod(tempMod);
                    CardModificationInfo tempMod2 = new CardModificationInfo();
                    tempMod2.singletonId = "planetMod";
                    tempMod2.attackAdjustment = -Singleton<BoardManager>.Instance.opponentSlots[2].Card.Attack;
                    Singleton<BoardManager>.Instance.opponentSlots[2].Card.AddTemporaryMod(tempMod);
                    removePlanetMods = true;
                    yield return new WaitForSeconds(1.5f);
                    Singleton<ViewController>.Instance.LockState = ViewLockState.Unlocked;
                    Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, false);
                    yield return new WaitForSeconds(0.25f);
                    yield return new WaitForSeconds(0.1f);
                }
                else if (!deathSlot.IsPlayerSlot)
                {
                    List<string> edaxioParts = new List<string> { "mag_edaxiolegs", "mag_edaxiotorso", "mag_edaxioarms", "mag_edaxiohead" };
                    if (RunState.Run.playerDeck.cardIds.Contains("mag_edaxiohead"))
                    {
                        if (killedPlanets >= edaxioParts.Count) killedPlanets = edaxioParts.Count - 1;
                        CardInfo edaxioPiece = Singleton<Deck>.Instance.GetCardByName(edaxioParts[killedPlanets]);
                        if (edaxioPiece != null)
                        {
                            Singleton<Deck>.Instance.cards.Remove(edaxioPiece);
                            yield return Singleton<CardSpawner>.Instance.SpawnCardToHand(edaxioPiece, 0.25f);
                            base.StartCoroutine((Singleton<CardDrawPiles>.Instance as CardDrawPiles3D).Pile.SpawnCards(Singleton<Deck>.Instance.cards.Count, 1f));
                            if (!edaxioDialogue)
                            {
                                edaxioDialogue = true;
                                Singleton<ViewManager>.Instance.SwitchToView(View.Hand);
                                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Utter folly.. Getting outside assitance, are we?", 1.5f, 0.4f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);

                            }
                        }
                    }
                    if (killedPlanets < 2)
                    {
                        yield return new WaitForSeconds(0.2f);
                        int planetId = UnityEngine.Random.RandomRangeInt(0, planets.Count);
                        yield return Singleton<BoardManager>.Instance.CreateCardInSlot(CardLoader.GetCardByName(planets[planetId]), deathSlot, 0.1f, true);
                        planets.RemoveAt(planetId);
                        yield return new WaitForSeconds(0.25f);
                    }
                    killedPlanets++;
                }
                yield break;
            }
            public override bool RespondsToUpkeep(bool playerUpkeep)
            {
                return playerUpkeep && removePlanetMods;
            }

            public override IEnumerator OnUpkeep(bool playerUpkeep)
            {
                removePlanetMods = false;
                for (int j = 1; j < 3; j++)
                {
                    for (int i = 0; i < Singleton<BoardManager>.Instance.opponentSlots[j].Card.temporaryMods.Count; i++)
                    {
                        if (Singleton<BoardManager>.Instance.opponentSlots[j].Card == null) { continue; }
                        if (Singleton<BoardManager>.Instance.opponentSlots[j].Card.temporaryMods[i].singletonId == "planetMod")
                        {
                            Singleton<BoardManager>.Instance.opponentSlots[j].Card.temporaryMods[i].attackAdjustment = 0;

                        }
                    }
                }
                yield break;
            }
            public override EncounterData BuildCustomEncounter(CardBattleNodeData nodeData)
            {
                EncounterData encounterData = base.BuildCustomEncounter(nodeData);
                EncounterBlueprintData blueprint = ScriptableObject.CreateInstance<BossBlueprints.MagnificusP1Blueprint>();
                encounterData.Blueprint = blueprint;
                encounterData.opponentTurnPlan = EncounterBuilder.BuildOpponentTurnPlan(blueprint, 15 + 3, false);
                encounterData.opponentType = MagnificusOpponnent.FullOpponent.Id;
                EncounterData.StartCondition startCondition = new EncounterData.StartCondition();
                startCondition.cardsInOpponentSlots[0] = CardLoader.GetCardByName("mag_BOSSmagnusmox");
                encounterData.startConditions.Add(startCondition);
                return encounterData;
            }
        }

        [HarmonyPatch(typeof(CardSpawner), "SpawnPlayableCard")]
        public class FixGiantCard
        {
            public static bool Prefix(ref PlayableCard __result, CardInfo info)
            {
                GameObject gameObject;
                if (info.HasTrait(Trait.Giant) && SceneLoader.ActiveSceneName != "finale_magnificus")
                {
                    gameObject = GameObject.Instantiate<GameObject>(Singleton<CardSpawner>.Instance.GiantPlayableCardPrefab);
                }
                else
                {
                    gameObject = GameObject.Instantiate<GameObject>(Singleton<CardSpawner>.Instance.PlayableCardPrefab);
                }
                PlayableCard component = gameObject.GetComponent<PlayableCard>();
                component.SetInfo(info);
                __result = component;
                return false;
            }
        }

        public class BleachBattleOpponent : Part1Opponent
        {
            public static readonly InscryptionAPI.Encounters.OpponentManager.FullOpponent FullOpponent = InscryptionAPI.Encounters.OpponentManager.Add(MagnificusMod.Plugin.PluginGuid, "BleachBattleSequencer", BleachBattleSequencer.ID, typeof(BleachBattleOpponent));
            public static readonly Opponent.Type ID = InscryptionAPI.Encounters.OpponentManager.Add(MagnificusMod.Plugin.PluginGuid, "BleachBattleSequencer", BleachBattleSequencer.ID, typeof(BleachBattleOpponent)).Id;

            public override IEnumerator IntroSequence(EncounterData encounter)
            {
                Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, false);
                yield return new WaitForSeconds(0.15f);
                Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, false);
                if (!SavedVars.LearnedMechanics.Contains("bleachbattletutorial"))
                {
                    SavedVars.LearnedMechanics += "bleachbattletutorial;";
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("As you engage in combat, you notice ethereal runes surrounding you..", -0.15f, 0.15f);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("It seems as though they were placing a [c:g2]pact[c:] on you..", -0.25f, 0.15f);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Your olden sigils shant be of any use in this battle.", -0.15f, 0.25f);
                }
                yield break;
            }

            public override IEnumerator OutroSequence(bool wasDefeated)
            {
                if (!config.isometricMode) Generation.lastView = LookDirection.North;
                if (!SavedVars.LearnedMechanics.Contains("bleachbattlewin"))
                {
                    SavedVars.LearnedMechanics += "bleachbattlewin;";
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("As the smoke of combat clears, the mysterious runes reveal themselves to you.", -0.15f, 0.15f);
                }
                yield return new WaitForSeconds(0.15f);
                Singleton<FirstPersonController>.Instance.currentZone.GetComponent<RuneBattle>().runes.revealSolution();
            }


            public static bool timerExpired = false;
        }

        public class BleachBattleSequencer : SpecialBattleSequencer
        {
            public static readonly string ID = InscryptionAPI.Encounters.SpecialSequenceManager.Add(MagnificusMod.Plugin.PluginGuid, "BleachBattleSequencer", typeof(BleachBattleSequencer)).Id;


            private readonly List<Ability> ADDITIVE_ABILITIES = new List<Ability>
            {
                SigilCode.BlueMageDraw.ability,
                SigilCode.BoneMarrow.ability,
                SigilCode.MagDropRubyOnDeath.ability,
                Ability.DrawRabbits,
                Ability.Sharp,
                Ability.BuffGems,
                Ability.Submerge,
                Ability.Flying,
                SigilCode.MagDropEmeraldOnDeath.ability,
                SigilCode.MagDropSapphireOnDeath.ability,
                SigilCode.Stimulation.ability,
                SigilCode.MidasTouchA.ability,
                SigilCode.OrluHit.ability,
                Ability.ExplodeGems,
                SigilCode.GemGuardianFix.ability,
                SigilCode.Ignite.ability,
                Ability.GuardDog,
                Ability.Reach,
                SigilCode.RandomPower.ability,
                SigilCode.GemAbsorber.ability,
                Ability.GainAttackOnKill,
                Ability.MoveBeside,
                Ability.VirtualReality,
                Ability.GemDependant,
                SigilCode.DiscardCards.ability,
                Ability.StrafePush,
                Ability.Tutor,
                Ability.WhackAMole,
                Ability.GuardDog,
                Ability.Sniper,
		SigilCode.Animator.ability,
                SigilCode.SummonRunes.ability,
                Ability.ExplodeOnDeath,
                SigilCode.LifeUpOmega.ability
            };

            public override bool RespondsToOtherCardDrawn(PlayableCard card)
            {
                return card != null;
            }

            public override IEnumerator OnOtherCardDrawn(PlayableCard card)
            {
                if (card.Info.HasTrait(Trait.Gem) || card.Info.HasTrait(Trait.EatsWarrens))
                {
                    if (!SavedVars.LearnedMechanics.Contains("bleachbattlemox"))
                    {
                        (Singleton<PlayerHand>.Instance as PlayerHand3D).MoveCardAboveHand(card);
                        SavedVars.LearnedMechanics += "bleachbattlemox;";
                        yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Ah, but this one does not interest the runes.", 0.15f, 0.15f);
                    }
                    yield break;
                }
                Singleton<ViewManager>.Instance.SwitchToView(View.WizardBattleSlots);
                yield return new WaitForSeconds(0.2f);

                (Singleton<PlayerHand>.Instance as PlayerHand3D).MoveCardAboveHand(card);
                if (card.Info.Abilities.Count > 0)
                {
                    if (!SavedVars.LearnedMechanics.Contains("bleachbattlemechanic"))
                    {
                        yield return Singleton<TextDisplayer>.Instance.ShowUntilInput(string.Format("The pact takes its effect on your {0}..", card.Info.displayedName), -0.15f, 0.15f);
                    }
                    RemoveCardAbilities(card);

                }

                yield return new WaitForSeconds(0.25f);

                AddAbilities(card);
                card.Anim.PlayTransformAnimation();
                yield return new WaitForSeconds(0.2f);
                if (!SavedVars.LearnedMechanics.Contains("bleachbattlemechanic"))
                {
                    SavedVars.LearnedMechanics += "bleachbattlemechanic;";
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("The sigil, replaced, for better or for worse.", 0.15f, 0.15f);
                }
            }

            private void RemoveCardAbilities(PlayableCard card)
            {
                AudioController.Instance.PlaySound2D("magnificus_brush_splatter_bleach", MixerGroup.None, 0.25f);
                CardModificationInfo negateMod = new CardModificationInfo();
                card.Info.abilities.ForEach(delegate (Ability x)
                {
                    negateMod.negateAbilities.Add(x);
                });
                card.Info.Abilities.ForEach(delegate (Ability x)
                {
                    if (!negateMod.negateAbilities.Contains(x)) negateMod.negateAbilities.Add(x);
                });
                if (card.Health < 1) negateMod.healthAdjustment = 1;
                CardInfo cardInfo = card.Info.Clone() as CardInfo;
                cardInfo.Mods.Add(negateMod);
                card.SetInfo(cardInfo);
                card.Anim.LightNegationEffect();
            }

            private void AddAbilities(PlayableCard card)
            {
                AudioController.Instance.PlaySound2D("magnificus_brush_splatter_color", MixerGroup.None, 0.25f);
                Ability ability = ADDITIVE_ABILITIES[Random.Range(0, ADDITIVE_ABILITIES.Count)];
                CardModificationInfo cardModificationInfo = new CardModificationInfo(ability);
                cardModificationInfo.singletonId = "paint";
                card.AddTemporaryMod(cardModificationInfo);
                card.Anim.LightNegationEffect();
            }


            public override EncounterData BuildCustomEncounter(CardBattleNodeData nodeData)
            {

                EncounterData encounterData = new EncounterData();


                List<EncounterBlueprintData> blueprintData = new List<EncounterBlueprintData>(Blueprints.blueprintData[2]);

                blueprintData.RemoveAt(SavedVars.LastBlueprint);
                int blueprintIdx = SeededRandom.Range(0, blueprintData.Count, SaveManager.saveFile.GetCurrentRandomSeed());
                SavedVars.LastBlueprint = blueprintIdx;

                EncounterBlueprintData blueprint = blueprintData[blueprintIdx];
                SaveManager.saveFile.randomSeed++;

                encounterData.Blueprint = blueprint;
                encounterData.opponentType = BleachBattleOpponent.FullOpponent.Id;
                encounterData.opponentTurnPlan = EncounterBuilder.BuildOpponentTurnPlan(blueprint, 15 + 3, false);
                return encounterData;
            }
        }

    }
}
