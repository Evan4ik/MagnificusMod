using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using APIPlugin;
using InscryptionAPI.Card;
using InscryptionCommunityPatch.Card;
using DiskCardGame;
using UnityEngine;
using Pixelplacement;
using SavedVars = MagnificusMod.SaveVariables;

namespace MagnificusMod
{
    public class MergeNode {

        public class MergeEvent : SpecialNodeData
        {
            public CardChoicesType choicesType { get; set; }

            public List<CardChoice> overrideChoices { get; set; }
            public bool gemifyChoices { get; set; }
            public override string PrefabPath
            {
                get
                {
                    return "Prefabs/Map/MapNodesPart1/MapNode_Empty";
                }
            }

            public string name = "mergecard";
        }

        public class merge : CardChoicesSequencer
        {
            public ConfirmStoneButton confirmStone { get; set; }

            bool done = false;
            public void removeselectablecardfromdeck(SelectableCard component)
            {
                base.StartCoroutine(this.removeselectablecardfromdeckie(component, true));
            }

            public void selectstatscard(SelectableCard component)
            {
                base.StartCoroutine(this.selectstatscardie(component));
            }
            public static IEnumerator WaitThenDestroy(GameObject whotokill, float wait)
            {
                yield return new WaitForSeconds(wait);
                Destroy(whotokill);
                yield break;
            }

            public void cardpickingupscropt(SelectableCard component)
            {
                //bool flag = component.Info.HasModFromCardMerge();
                if (done)
                {
                    component.ExitBoard(0.3f, new Vector3(0, 0.5f, 0f));
                    base.StartCoroutine(WaitThenDestroy(GameObject.Find("magMushrooms"), 0.5f));
                    Singleton<GameFlowManager>.Instance.TransitionToGameState(GameState.Map, null);
                }
                else
                {
                    this.cd = 0;
                    Tween.LocalPosition(GameObject.Find("magMushrooms").transform, new Vector3(0, 0, 2), 0.15f, 0f);
                    firstComponent.ExitBoard(0.3f, new Vector3(-1f, -1f, 6f));
                    if (otherComponent != null) { otherComponent.ExitBoard(0.3f, new Vector3(-1f, -1f, 6f)); }

                    try
                    {
                        if (GameObject.Find("TESTSTONE") != null)
                        {
                            GameObject.Find("TESTSTONE").GetComponent<BoxCollider>().size = new Vector3(0f, 0f, 0f);
                            Destroy(GameObject.Find("TESTSTONE"));
                        }
                    }
                    catch { }
                    GameObject.Find("Player").GetComponentInChildren<ViewManager>().SwitchToView(View.Choices, false, false);

                    List<CardInfo> listOfCards = new List<CardInfo>();
                    foreach (CardInfo card in RunState.Run.playerDeck.Cards)
                    {
                        if (mixMatchInfo(card).Count < 2) continue;
                        listOfCards.Add(card);
                    }
                    listOfCards.RemoveAll((CardInfo x) => x.traits.Contains(Trait.Pelt) || x.traits.Contains(Trait.EatsWarrens));
                    GameObject theDeck = Singleton<DeckReviewSequencer>.Instance.gameObject;
                    theDeck.transform.parent = GameObject.Find("GameTable").transform;
                    theDeck.transform.localPosition = new Vector3(0, 5.01f, -2f);
                    theDeck.transform.localScale = new Vector3(1, 1, 1);
                    Singleton<MagnificusGameFlowManager>.Instance.StartCoroutine(Singleton<DeckReviewSequencer>.Instance.cardArray.SelectCardFrom(listOfCards, null, new Action<SelectableCard>(this.selectstatscard)));
                    for (int i = 0; i < theDeck.transform.childCount; i++)
                    {
                        this.cardpickedfromdeck.Add(theDeck.transform.GetChild(i).gameObject.GetComponent<SelectableCard>());
                    }
                }
            }

            public List<CardInfo> mixMatchInfo(CardInfo baseCard)
            {
                List<CardInfo> listOfCards = new List<CardInfo>();
                foreach (CardInfo card in RunState.Run.playerDeck.Cards)
                {
                    listOfCards.Add(card);
                }
                listOfCards.RemoveAll((CardInfo x) => x.traits.Contains(Trait.Pelt) || x.traits.Contains(Trait.EatsWarrens) || x == baseCard || (x.gemsCost.Count > 1 && baseCard.gemsCost.Count > 1) || (baseCard.gemsCost.Count > 1 && x.gemsCost.Count > 0 && baseCard.gemsCost.Contains(x.gemsCost[0])) || (x.gemsCost.Count > 1 && baseCard.gemsCost.Count > 0 && x.gemsCost.Contains(baseCard.gemsCost[0])) || (x.BloodCost > 0 && baseCard.gemsCost.Count > 0) || (baseCard.BloodCost > 0 && x.gemsCost.Count > 0)
                || (x.gemsCost.Count > 1 && x.gemsCost[0] == x.gemsCost[1] && baseCard.gemsCost.Count > 0) || (baseCard.gemsCost.Count > 1 && baseCard.gemsCost[0] == baseCard.gemsCost[1] && x.gemsCost.Count > 0) || (x.BloodCost > 0 && baseCard.BloodCost >= 3) || (baseCard.BloodCost >= 3 && x.BloodCost > 0) || (baseCard.Abilities.Count > 3 && x.abilities.Count > 0) || (x.Abilities.Count > 3 && baseCard.abilities.Count > 0) || baseCard.SpecialStatIcon != SpecialStatIcon.None || x.SpecialStatIcon != SpecialStatIcon.None
        || x.traits.Contains(Trait.Gem) || baseCard.traits.Contains(Trait.Gem));

                return listOfCards;
            }
            public IEnumerator selectstatscardie(SelectableCard component)
            {
                this.cardpickedfromdeck.Remove(component);
                firstComponent = component;
                GameObject table = GameObject.Find("GameTable");
                Tween.Position(component.transform, new Vector3(table.transform.position.x - 0.7f, 14.75f, 0.5f + table.transform.position.z), 0.15f, 0.1f, null, Tween.LoopType.None, null, null, true);
                firstComponent.gameObject.GetComponent<BoxCollider>().enabled = true;
                component.Initialize(component.Info, new Action<SelectableCard>(this.cardpickingupscropt));
                List<CardInfo> listOfCards = mixMatchInfo(component.Info);
                GameObject theDeck = Singleton<DeckReviewSequencer>.Instance.gameObject;
                theDeck.transform.parent = GameObject.Find("GameTable").transform;
                theDeck.transform.localPosition = new Vector3(0, 5.01f, -2f);
                theDeck.transform.localScale = new Vector3(1, 1, 1);
                Singleton<MagnificusGameFlowManager>.Instance.StartCoroutine(Singleton<DeckReviewSequencer>.Instance.cardArray.SelectCardFrom(listOfCards, null, new Action<SelectableCard>(this.removeselectablecardfromdeck)));
                for (int i = 0; i < theDeck.transform.childCount; i++)
                {
                    this.cardpickedfromdeck.Add(theDeck.transform.GetChild(i).gameObject.GetComponent<SelectableCard>());
                }
                //yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Now the mushrooms require a card that they will attach.. Increasing the stats of the host.", -0.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);

                yield break;
            }

            public IEnumerator removeselectablecardfromdeckie(SelectableCard component, bool run)
            {
                /*
				foreach (GameObject group in createdGroups)
				{
					if (group.name != component.gameObject.transform.parent.gameObject.name)
					{
						Destroy(group);
					}
				}*/
                otherComponent = component;
                this.cardpickedfromdeck.Remove(component);
                this.cd = 0;
                GameObject table = GameObject.Find("GameTable");
                Tween.Position(component.transform, new Vector3(table.transform.position.x + 0.85f, 14.75f, table.transform.position.z), 0.15f, 0.1f, null, Tween.LoopType.None, null, null, true);
                Tween.Position(firstComponent.transform, new Vector3(table.transform.position.x - 0.7f, 14.75f, table.transform.position.z), 0.15f, 0.1f, null, Tween.LoopType.None, null, null, true);
                Tween.LocalPosition(GameObject.Find("magMushrooms").transform, new Vector3(0, 0, 1), 0.15f, 0.1f);
                yield return new WaitForSeconds(0.2f);
                GameObject.Instantiate(Resources.Load("prefabs\\specialnodesequences\\ConfirmStoneButton")).name = "TESTSTONE";
                GameObject.Find("TESTSTONE").AddComponent<BoxCollider>().size = new Vector3(1.4f, 0.2f, 2.1f);
                this.confirmStone = GameObject.Find("TESTSTONE").GetComponentInChildren<ConfirmStoneButton>();
                GameObject.Find("TESTSTONE").transform.Find("Anim").Find("model").Find("ConfirmButton").Find("Quad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Tools.getImage("mushroom_button.png");
                Tween.Position(GameObject.Find("TESTSTONE").transform, new Vector3(table.transform.position.x, 14.75f, -2.6f + table.transform.position.z), 0.15f, 0.1f, null, Tween.LoopType.None, null, null, true);
                this.confirmStone = GameObject.Find("TESTSTONE").GetComponentInChildren<ConfirmStoneButton>();
                confirmStone.currentHighlightedColor = new Color(1, 0.666f, 0.05f, 1);
                confirmStone.currentInteractableColor = new Color(0.75f, 0.666f, 0.05f, 1);
                component.gameObject.GetComponent<BoxCollider>().enabled = true;
                component.Initialize(component.Info, new Action<SelectableCard>(this.cardpickingupscropt));
                firstComponent.gameObject.GetComponent<BoxCollider>().enabled = true;
                this.confirmStone.Enter();
                yield return this.confirmStone.WaitUntilConfirmation();
                Singleton<ViewManager>.Instance.SwitchToView(View.TableStraightDown);
                yield return new WaitForSeconds(0.5f);
                int atk = component.Info.Attack + firstComponent.Info.Attack;
                int health = component.Info.Health + firstComponent.Info.Health;
                CardModificationInfo merger = new CardModificationInfo();
                merger.attackAdjustment = atk;
                merger.healthAdjustment = health;
                merger.abilities = component.Info.Abilities;
                merger.abilities.AddRange(firstComponent.Info.Abilities);
                merger.addGemCost = firstComponent.Info.gemsCost;
                merger.addGemCost.AddRange(component.Info.gemsCost);
                merger.bloodCostAdjustment = component.Info.BloodCost + firstComponent.Info.BloodCost;
                //if (atk > 2) { merger.attackAdjustment--; }
                //if (health > 33) { merger.healthAdjustment--; }
                int totalStats = merger.attackAdjustment;
                totalStats += merger.healthAdjustment / 2;/*
				if (totalStats > 4)
				{
					if (merger.abilities.Count < 4)
					{
						if (!firstComponent.Info.HasAbility(Ability.GemDependant))
						{
							merger.abilities.Add(Ability.GemDependant);
						}
						else if (firstComponent.Info.HasAbility(Ability.GemDependant) && !firstComponent.Info.HasAbility(SigilCode.FamiliarA.ability))
						{
							merger.abilities.Add(SigilCode.FamiliarA.ability);
						}
					}
				}*/
                CardInfo newCard = CardLoader.GetCardByName("mag_mushroommage");

                if (firstComponent.Info.name == "BlueMage" && component.Info.name == "BlueMage") { newCard = CardLoader.GetCardByName("BlueMage_Fused"); }
                else if (firstComponent.Info.name == "RubyGolem" && component.Info.name == "RubyGolem") { newCard = CardLoader.GetCardByName("mag_rubymenace"); }
                if (newCard.name != "mag_mushroommage") { merger.attackAdjustment = 0; merger.healthAdjustment = 0; merger.addGemCost = new List<GemType>(); merger.bloodCostAdjustment = 0; }

                newCard.mods.Add(merger);
                RunState.Run.playerDeck.RemoveCard(firstComponent.Info);
                RunState.Run.playerDeck.RemoveCard(component.Info);
                RunState.Run.playerDeck.AddCard(newCard);


                RunState.Run.playerDeck.ModifyCard(newCard, merger);

                firstComponent.SetInfo(newCard);
                firstComponent.RenderCard();
                Tween.Position(firstComponent.transform, new Vector3(table.transform.position.x, 14.75f, -1f + table.transform.position.z), 0.15f, 0f, null, Tween.LoopType.None, null, null, true);

                Destroy(component.gameObject);
                AudioController.Instance.PlaySound2D("wizard_opponent_summon", MixerGroup.TableObjectsSFX, 1f, 0f, null, null, null, null, false);
                yield return new WaitForSeconds(0.5f);
                AudioController.Instance.PlaySound2D("resocket_eyeball", MixerGroup.TableObjectsSFX, 1f, 0f, null, null, null, null, false);
                AudioController.Instance.PlaySound2D("wizard_projectileimpact", MixerGroup.TableObjectsSFX, 1f, 0f, null, null, null, null, false);
                yield return new WaitForSeconds(1.5f);
                Singleton<ViewManager>.Instance.SwitchToView(View.CardMergeConfirm);

                this.confirmStone.Disable();
                this.confirmStone.Exit();
                done = true;
                GameObject.Find("TESTSTONE").GetComponent<BoxCollider>().size = new Vector3(0f, 0f, 0f);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Twisted and warped by the fungi, a new card emerges. Only through pain can one grow…", -2.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
                yield return new WaitForSeconds(0.3f);
                this.confirmStone = null;
                Destroy(GameObject.Find("TESTSTONE"));
                yield break;
            }

            public IEnumerator sequencer(MergeEvent tradeCardsData)
            {
                done = false;
                this.cd = 0;
                GameObject.Find("Player").GetComponentInChildren<ViewManager>().SwitchToView(View.Choices, false, false);
                yield return new WaitForSeconds(1f);
                List<CardInfo> listOfCards = new List<CardInfo>();
                foreach (CardInfo card in RunState.Run.playerDeck.Cards)
                {
                    if (mixMatchInfo(card).Count < 2) continue;
                    listOfCards.Add(card);
                }
                listOfCards.RemoveAll((CardInfo x) => x.traits.Contains(Trait.Pelt) || x.traits.Contains(Trait.EatsWarrens));
                GameObject theDeck = Singleton<DeckReviewSequencer>.Instance.gameObject;
                theDeck.transform.parent = GameObject.Find("GameTable").transform;
                theDeck.transform.localPosition = new Vector3(0, 5.01f, -2f);
                theDeck.transform.localScale = new Vector3(1, 1, 1);
                Singleton<MagnificusGameFlowManager>.Instance.StartCoroutine(Singleton<DeckReviewSequencer>.Instance.cardArray.SelectCardFrom(listOfCards, null, new Action<SelectableCard>(this.selectstatscard)));
                for (int i = 0; i < theDeck.transform.childCount; i++)
                {
                    this.cardpickedfromdeck.Add(theDeck.transform.GetChild(i).gameObject.GetComponent<SelectableCard>());
                }

                GameObject slotMushrooms = Instantiate(GameObject.Find("SlotMushrooms"));
                slotMushrooms.name = "magMushrooms";
                slotMushrooms.transform.parent = base.transform;
                slotMushrooms.transform.localPosition = new Vector3(0, 0, 2);

                for (int i = 0; i < slotMushrooms.transform.childCount; i++)
                {
                    slotMushrooms.transform.GetChild(i).gameObject.SetActive(true);
                    yield return new WaitForSeconds(0.15f);
                }
                if (!SavedVars.LearnedMechanics.Contains("mushrooms") && !SaveManager.saveFile.ascensionActive)
                {
                    SavedVars.LearnedMechanics += "mushrooms;";

                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("You encounter the abnormally disgusting fungi that infests this dungeon.", -2.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("It is said to possess strange properties..", -2.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("The mushrooms yearn for two cards they can [c:g1]merge[c:] together..", -2.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Using some.. highly forbidden means.", -2.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);

                }
                else
                {
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("You encounter the disgusting fungi yet again..", -2.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("The fungi yearn for two card they can [c:g1]splice together[c:]..", -2.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
                }
                if (listOfCards.Count < 2)
                {
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Yet... It seems you do not have two cards worthy of the fungi's touch. Wearisome.", -2.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
                    base.StartCoroutine(WaitThenDestroy(GameObject.Find("magMushrooms"), 0.5f));
                    Singleton<GameFlowManager>.Instance.TransitionToGameState(GameState.Map, null);
                }
                yield break;
            }

            public int i = 0;

            public int card = 0;

            public int cd = 0;

            public SelectableCard firstComponent;
            public SelectableCard otherComponent;
            public List<SelectableCard> cardpicked = new List<SelectableCard>();
            public List<List<CardInfo>> colours = new List<List<CardInfo>> { new List<CardInfo>(), new List<CardInfo>(), new List<CardInfo>() };
            public List<GameObject> createdGroups = new List<GameObject>();

            public List<SelectableCard> cardpickedfromdeck = new List<SelectableCard>();

            public List<SelectableCard> created = new List<SelectableCard>();
        }

    }
}
