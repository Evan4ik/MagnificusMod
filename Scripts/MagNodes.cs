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
using MagModGeneration = MagnificusMod.Generation;
using MagCurrentNode = MagnificusMod.MagCurrentNode;
using static InscryptionAPI.Slots.SlotModificationManager;
using System.ComponentModel;
using Steamworks;

namespace MagnificusMod
{
    class MagNodes
    {


        [HarmonyPatch(typeof(ConsumableItemSlot), "OnCursorStay")]
        public class fixAnnoyingError
        {
            public static bool Prefix(ref ConsumableItemSlot __instance)
            {
                if ( __instance.gameObject.name.ToLower().Contains("brush")) { return false; }
                return true;
            }
        }

        [HarmonyPatch(typeof(ConsumableItemSlot), "OnCursorSelectStart")]
        public class fixAnnoyingError2
        {
            public static bool Prefix(ref ConsumableItemSlot __instance)
            {
                if (__instance.gameObject.name.ToLower().Contains("brush")) { return false; }
                return true;
            }
        }

        [HarmonyPatch(typeof(ConsumableItemSlot), "CursorType", MethodType.Getter)]
        public class fixAnnoyingError3
        {
            public static bool Prefix(ref ConsumableItemSlot __instance, ref CursorType __result)
            {
                if (__instance.gameObject.name.ToLower().Contains("brush"))
                {
                    __result = CursorType.Pickup;
                    return false;
                }
                if (!__instance.Consumable.CanActivate())
                {
                    __result = CursorType.Default;
                }
                __result = CursorType.Pickup;
                return true;
            }
        }

        [HarmonyPatch(typeof(InteractableBase), "CursorType", MethodType.Getter)]
        public class FixNewGameCursor
        {
            public static bool Prefix(ref ConsumableItemSlot __instance, ref CursorType __result)
            {
                if (__instance.gameObject.name.Contains("newGameCard"))
                {
                    __result = CursorType.Pickup;
                    return false;
                }
                __result = CursorType.Default;
                return true;
            }
        }

        [HarmonyPatch(typeof(CardSingleChoicesSequencer), "CostChoiceChosen")]
        public class Patch
        {
            public static IEnumerator Postfix(IEnumerator enumerator, SelectableCard card)
            {
		if (SceneLoader.ActiveSceneName != "finale_magnificus") {
		    yield return enumerator;
		    yield break;
		}
                CardInfo cardInfo;
		if (card.ChoiceInfo.resourceType == ResourceType.Blood)
		{
		    GemType gemType = GemType.Green;
		    switch (card.ChoiceInfo.resourceAmount)
		    {
			case 1:
			    gemType = GemType.Orange;
			    break;
			case 2:
			    gemType = GemType.Green;
			    break;
			case 3:
			    gemType = GemType.Blue;
			    break;
		    }
		    List<CardInfo> list = CardLoader.GetUnlockedCards(CardMetaCategory.ChoiceNode, CardTemple.Wizard).FindAll((CardInfo x) => x.gemsCost.Count == 1 && x.gemsCost[0] == gemType);
		    cardInfo = list.Count <= 0 ? null : CardLoader.Clone(list[SeededRandom.Range(0, list.Count, Environment.TickCount)]);
		}
		else
		{
		    List<CardInfo> list = CardLoader.GetUnlockedCards(CardMetaCategory.ChoiceNode, CardTemple.Wizard).FindAll((CardInfo x) => x.BloodCost == 1 && x.GetExtendedProperty("ManaCost") != null);
		    cardInfo = list.Count == 0 ? null : CardLoader.Clone(list[SeededRandom.Range(0, list.Count, Environment.TickCount)]);
		}

		if (cardInfo == null)
		{
		    cardInfo = CardLoader.GetCardByName("mag_he");
		}
                card.SetInfo(cardInfo);
                card.SetFaceDown(false, false);
                card.SetInteractionEnabled(false);
		card.SetCardback(Tools.getImage("magcardback.png"));
                yield return new WaitUntil(() => !InputButtons.GetButton(Button.Select));
                bool cardTaken = false;
                card.SetEnabled(true);
                card.SetInteractionEnabled(true);
                card.CursorSelectEnded = (Action<MainInputInteractable>)Delegate.Combine(card.CursorSelectEnded, new Action<MainInputInteractable>(delegate (MainInputInteractable i)
                {
                    cardTaken = true;
                }));
                yield return new WaitUntil(() => cardTaken);
                card.SetEnabled(false);
                card.SetInteractionEnabled(false);
                yield break;
            }
        }

        [HarmonyPatch(typeof(CardSingleChoicesSequencer), "GetCardbackTexture")]
        public class BackTexturePatch
        {
            public static bool Prefix(CardChoice choice, ref CardSingleChoicesSequencer __instance, ref Texture __result)
            {
                if (SceneLoader.ActiveSceneName != "finale_magnificus")
                {
                    return true;
                }
                if (choice.resourceType == ResourceType.Blood)
                {
                    Texture2D texture2D = Tools.getImage("card_" + choice.resourceAmount.ToString() + "mox.png");
                    __result = texture2D;
                }
                else if (choice.resourceType == ResourceType.Bone)
                {
                    choice.resourceType = ResourceType.Bone;
                    __result = Tools.getImage("card_manamox.png");
                }
                return false;
            }
        }


        [HarmonyPatch(typeof(SpecialNodeHandler), "StartSpecialNodeSequence")]
        public class MapGeneratorPatch
        {
            public static bool Prefix(ref SpecialNodeHandler __instance, SpecialNodeData nodeData)
            {
                if (nodeData is BleachNode.BleachEvent)
                {
                    if (__instance.gameObject.GetComponent<BleachNode.bleachnpaint>() == null)
                        __instance.gameObject.AddComponent<BleachNode.bleachnpaint>();
                    __instance.StartCoroutine(__instance.gameObject.GetComponent<BleachNode.bleachnpaint>().sequencer(nodeData as BleachNode.BleachEvent));
		    return false;
                } else if (nodeData is MergeNode.MergeEvent)
                {
                    if (__instance.gameObject.GetComponent<MergeNode.merge>() == null)
                        __instance.gameObject.AddComponent<MergeNode.merge>();
                    __instance.StartCoroutine(__instance.gameObject.GetComponent<MergeNode.merge>().sequencer(nodeData as MergeNode.MergeEvent));
		    return false;
                } else if (nodeData is CopyCardNode.CopyEvent)
                {
                    if (__instance.gameObject.GetComponent<CopyCardNode.copycard>() == null)
                        __instance.gameObject.AddComponent<CopyCardNode.copycard>();
                    __instance.StartCoroutine(__instance.gameObject.GetComponent<CopyCardNode.copycard>().sequencer(nodeData as CopyCardNode.CopyEvent));
		    return false;
                } else if (nodeData is CauldronNode.CauldronEvent)
                {
                    if (__instance.gameObject.GetComponent<CauldronNode.cauldron>() == null)
                        __instance.gameObject.AddComponent<CauldronNode.cauldron>();
                    __instance.StartCoroutine(__instance.gameObject.GetComponent<CauldronNode.cauldron>().sequencer(nodeData as CauldronNode.CauldronEvent));
		    return false;
                } else if (nodeData is ShopNode.ShopEvent)
                {
                    if (__instance.gameObject.GetComponent<ShopNode.cardshop>() == null)
                        __instance.gameObject.AddComponent<ShopNode.cardshop>();
                    __instance.StartCoroutine(__instance.gameObject.GetComponent<ShopNode.cardshop>().sequencer(nodeData as ShopNode.ShopEvent));
		    return false;
                } else if (nodeData is ChangeCostNode.CostChangeEvent)
                {
                    if (__instance.gameObject.GetComponent<ChangeCostNode.changecost>() == null)
                        __instance.gameObject.AddComponent<ChangeCostNode.changecost>();
                    __instance.StartCoroutine(__instance.gameObject.GetComponent<ChangeCostNode.changecost>().sequencer(nodeData as ChangeCostNode.CostChangeEvent));
		    return false;
                } else if (nodeData is EnchantNode.EnchantEvent)
                {
                    if (__instance.gameObject.GetComponent<EnchantNode.enchant>() == null)
                        __instance.gameObject.AddComponent<EnchantNode.enchant>();
                    __instance.StartCoroutine(__instance.gameObject.GetComponent<EnchantNode.enchant>().sequencer(nodeData as EnchantNode.EnchantEvent));
		    return false;
                } else if (nodeData is PaintDeathCard.DeathCardEvent)
                {
                    if (__instance.gameObject.GetComponent<PaintDeathCard.paintdeathcard>() == null)
                        __instance.gameObject.AddComponent<PaintDeathCard.paintdeathcard>();
                    __instance.StartCoroutine(__instance.gameObject.GetComponent<PaintDeathCard.paintdeathcard>().sequencer(nodeData as PaintDeathCard.DeathCardEvent));
		    return false;
                } else if (nodeData is MagDeck.CustomNodeDeck)
                {
                    if (__instance.gameObject.GetComponent<MagDeck.magdeck>() == null)
                        __instance.gameObject.AddComponent<MagDeck.magdeck>();
                    __instance.StartCoroutine(__instance.gameObject.GetComponent<MagDeck.magdeck>().sequencer(nodeData as MagDeck.CustomNodeDeck));
		    return false;
                } else if (nodeData is PaintingNode.PaintingEvent)
                {
                    if (__instance.gameObject.GetComponent<PaintingNode.painting>() == null)
                        __instance.gameObject.AddComponent<PaintingNode.painting>();
                    __instance.StartCoroutine(__instance.gameObject.GetComponent<PaintingNode.painting>().sequencer(nodeData as PaintingNode.PaintingEvent));
		    return false;
                } else if (nodeData is EdaxioNode.EdaxioEvent)
                {
                    if (__instance.gameObject.GetComponent<EdaxioNode.magedaxio>() == null)
                        __instance.gameObject.AddComponent<EdaxioNode.magedaxio>();
                    __instance.StartCoroutine(__instance.gameObject.GetComponent<EdaxioNode.magedaxio>().sequencer(nodeData as EdaxioNode.EdaxioEvent));
		    return false;
                } else if (nodeData is UpgradeSpellNode.UpgradeSpellEvent)
                {
                    if (__instance.gameObject.GetComponent<UpgradeSpellNode.espearaspell>() == null)
                        __instance.gameObject.AddComponent<UpgradeSpellNode.espearaspell>();
                    __instance.StartCoroutine(__instance.gameObject.GetComponent<UpgradeSpellNode.espearaspell>().sequencer(nodeData as UpgradeSpellNode.UpgradeSpellEvent));
		    return false;
                } else if (nodeData is SpellChoiceNode.SpellCardChoice)
                {
                    if (__instance.gameObject.GetComponent<SpellChoiceNode.spellchoice>() == null)
                        __instance.gameObject.AddComponent<SpellChoiceNode.spellchoice>();
                    __instance.StartCoroutine(__instance.gameObject.GetComponent<SpellChoiceNode.spellchoice>().sequencer(nodeData as SpellChoiceNode.SpellCardChoice));
		    return false;
                }
		return true;
            }
	}



        [HarmonyPatch(typeof(ConfirmStoneButton), "PressButton")]
        public class PressButtonFix
        {
            public static bool Prefix(ref ConfirmStoneButton __instance)
            {
                AudioController.Instance.PlaySound3D("card_death", MixerGroup.TableObjectsSFX, __instance.transform.position, 1f, 0f, null, null, null, null, false);
                __instance.ShowPressed();
                __instance.Disable();
                if (SceneLoader.ActiveSceneName != "finale_magnificus")
                {
                    Singleton<TableVisualEffectsManager>.Instance.ThumpTable(0.2f);
                }
                return false;
            }
        }


        [HarmonyPatch(typeof(CardInfo), "GemsCost", MethodType.Getter)]
        public class DanielMullinsWriteBetterCode //I don't know why this code works
        {
            public static bool Prefix(ref List<GemType> __result, ref CardInfo __instance)
            {
                List<GemType> gCost = new List<GemType>(__instance.gemsCost);
                foreach (CardModificationInfo cardModificationInfo in __instance.mods)
                {

                    if (cardModificationInfo.nullifyGemsCost)
                    {
                        gCost = new List<GemType>();
                    }
                    if (cardModificationInfo.addGemCost.Count > 0)
                    {
                        List<GemType> list = new List<GemType>();
                        for (int i = 0; i < cardModificationInfo.addGemCost.Count; i++)
                        {
                            list.Add(cardModificationInfo.addGemCost[i]);
                            gCost = list;

                        }
                        gCost = list;
                    }
                }
                __instance.gemsCost = gCost;
                __result = gCost;
                return false;
            }
        }
    }
}
