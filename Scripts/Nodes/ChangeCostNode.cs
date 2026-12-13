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
    public class ChangeCostNode {

        public class CostChangeEvent : SpecialNodeData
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

            public string name = "changecost";
        }

        public class changecost : CardChoicesSequencer
        {
            public ConfirmStoneButton confirmStone { get; set; }

            public void removeselectablecardfromdeck(SelectableCard component)
            {
                base.StartCoroutine(this.removeselectablecardfromdeckie(component));
            }

            public void cardpickingupscropt(SelectableCard component)
            {
                bool flag = !component.Anim.FaceDown;
                if (flag)
                {
                    bool flag2 = this.done;
                    if (flag2)
                    {
                        GameObject.Find("TESTSTONE").GetComponent<BoxCollider>().size = new Vector3(0f, 0f, 0f);
                        GameObject.Find("TESTSTONE").SetActive(false);
                        component.ExitBoard(0.3f, new Vector3(-1f, -1f, 6f));
                        Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, true);
                        this.confirmStone.Exit();
                        bool flag3 = Singleton<GameFlowManager>.Instance != null;
                        if (flag3)
                        {
                            Singleton<GameFlowManager>.Instance.TransitionToGameState(GameState.Map, null);
                        }
                        SaveManager.SaveToFile(true);
                    }
                    else
                    {
                        Singleton<ViewManager>.Instance.SwitchToView(View.Choices, false, true);
                        component.ExitBoard(0.3f, new Vector3(-1f, -1f, 6f));
                        GameObject.Find("TESTSTONE").GetComponent<BoxCollider>().size = new Vector3(0f, 0f, 0f);
                        Destroy(GameObject.Find("TESTSTONE"));
                        List<CardInfo> listOfCards = new List<CardInfo>();
                        foreach (CardInfo card in RunState.Run.playerDeck.Cards)
                        {
                            listOfCards.Add(card);
                        }
                        listOfCards.RemoveAll((CardInfo x) => x.SpecialAbilities.Contains(SpecialTriggeredAbility.RandomCard) || x.traits.Contains(Trait.Pelt) || x.traits.Contains(Trait.EatsWarrens));
                        listOfCards.RemoveAll((CardInfo x) => x.gemsCost.Count < 1);
                        listOfCards.RemoveAll((CardInfo x) => x.gemsCost.Count > 2);
                        GameObject theDeck = Singleton<DeckReviewSequencer>.Instance.gameObject;
                        theDeck.transform.parent = GameObject.Find("GameTable").transform;
                        theDeck.transform.localPosition = new Vector3(0, 5.01f, -2f);
                        Singleton<MagnificusGameFlowManager>.Instance.StartCoroutine(Singleton<DeckReviewSequencer>.Instance.cardArray.SelectCardFrom(listOfCards, null, new Action<SelectableCard>(this.removeselectablecardfromdeck)));
                        for (int i = 0; i < theDeck.transform.childCount; i++)
                        {
                            this.cardpickedfromdeck.Add(theDeck.transform.GetChild(i).gameObject.GetComponent<SelectableCard>());
                        }
                    }
                }
            }

            public IEnumerator removeselectablecardfromdeckie(SelectableCard component)
            {
                this.cardpickedfromdeck.Remove(component);
                this.cd = 0;
                GameObject table = GameObject.Find("GameTable");
                Tween.Position(component.transform, new Vector3(table.transform.position.x, 14.75f, -1f + table.transform.position.z), 0.15f, 0.1f, null, Tween.LoopType.None, null, null, true);
                yield return new WaitForSeconds(0.2f);
                GameObject.Instantiate(Resources.Load("prefabs\\specialnodesequences\\ConfirmStoneButton")).name = "TESTSTONE";
                GameObject.Find("TESTSTONE").AddComponent<BoxCollider>().size = new Vector3(1.4f, 0.2f, 2.1f);
                this.confirmStone = GameObject.Find("TESTSTONE").GetComponentInChildren<ConfirmStoneButton>();
                GameObject.Find("TESTSTONE").transform.position = new Vector3(table.transform.position.x, 25.75f, -2.6f + table.transform.position.z);
                Tween.Position(GameObject.Find("TESTSTONE").transform, new Vector3(table.transform.position.x, 14.75f, -2.6f + table.transform.position.z), 0.35f, 0.1f, null, Tween.LoopType.None, null, null, true);
                GameObject.Find("TESTSTONE").transform.Find("Anim").Find("model").Find("ConfirmButton").Find("Quad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = (Resources.Load("art/cards/copycard_button") as Texture2D);
                Color gemColor = new Color(1, 1, 1, 1);
                Color gemColor2 = new Color(1, 1, 1, 1);
                switch (component.Info.gemsCost[0])
                {
                    case GemType.Green:
                        gemColor = new Color(0, 0.5f, 1, 1);
                        gemColor2 = new Color(0, 0.25f, 0.75f, 1);
                        break;
                    case GemType.Blue:
                        gemColor = new Color(1, 0.5f, 0, 1);
                        gemColor2 = new Color(0.75f, 0.25f, 0, 1);
                        break;
                    case GemType.Orange:
                        gemColor = new Color(0, 1f, 0f, 1);
                        gemColor2 = new Color(0, 0.75f, 0f, 1);
                        break;
                }
                GameObject.Find("TESTSTONE").transform.Find("Anim").Find("model").Find("ConfirmButton").gameObject.GetComponent<ConfirmStoneButton>().defaultColor = gemColor2;
                GameObject.Find("TESTSTONE").transform.Find("Anim").Find("model").Find("ConfirmButton").gameObject.GetComponent<ConfirmStoneButton>().currentInteractableColor = gemColor2;
                GameObject.Find("TESTSTONE").transform.Find("Anim").Find("model").Find("ConfirmButton").gameObject.GetComponent<ConfirmStoneButton>().highlightedColor = gemColor;
                foreach (SelectableCard VARIABLE in this.cardpickedfromdeck)
                {
                    VARIABLE.ExitBoard(0.3f, new Vector3(-1f, -1f, 6f));
                }
                component.gameObject.GetComponent<BoxCollider>().enabled = true;
                component.Initialize(component.Info, new Action<SelectableCard>(this.cardpickingupscropt), null, false, null);
                component.SetCardback(Tools.getImage("magcardback.png"));
                this.confirmStone.Enter();
                yield return this.confirmStone.WaitUntilConfirmation();
                CardModificationInfo cardModificationInfo = new CardModificationInfo();
                List<GemType> noCost = new List<GemType>();
                bool flag = component.Info.name == "mag_BellMage" && component.Info.HasModFromCardMerge();
                if (flag)
                {
                    List<Texture> nothin = new List<Texture>();
                    component.Info.gemsCost = noCost;
                    component.Info.decals = nothin;
                    cardModificationInfo.bloodCostAdjustment = 1;
                    nothin = null;
                }
                bool flag2 = component.Info.gemsCost.Count > 0;
                if (flag2)
                {
                    List<GemType> orange = new List<GemType>();
                    orange.Add(GemType.Orange);
                    List<GemType> green = new List<GemType>();
                    green.Add(GemType.Green);
                    List<GemType> blue = new List<GemType>();
                    blue.Add(GemType.Blue);
                    bool flag3 = component.Info.gemsCost.Count == 2;
                    if (flag3)
                    {
                        orange.Add(GemType.Green);
                        green.Add(GemType.Blue);
                        blue.Add(GemType.Orange);
                    }
                    cardModificationInfo.nullifyGemsCost = true;
                    if (component.Info.gemsCost.Count == 1)
                    {
                        switch (component.Info.gemsCost[0])
                        {
                            case GemType.Green:
                                cardModificationInfo.addGemCost = blue;
                                break;
                            case GemType.Blue:
                                cardModificationInfo.addGemCost = orange;
                                break;
                            case GemType.Orange:
                                cardModificationInfo.addGemCost = green;
                                break;
                        }
                    }
                    else
                    {
                        if (component.Info.gemsCost.Contains(GemType.Green) && component.Info.gemsCost.Contains(GemType.Orange))
                        {
                            cardModificationInfo.addGemCost = blue;
                        }
                        else if (component.Info.gemsCost.Contains(GemType.Blue) && component.Info.gemsCost.Contains(GemType.Orange))
                        {
                            cardModificationInfo.addGemCost = green;
                        }
                        else if (component.Info.gemsCost.Contains(GemType.Blue) && component.Info.gemsCost.Contains(GemType.Green))
                        {
                            cardModificationInfo.addGemCost = orange;
                        }

                        if (component.Info.gemsCost[0] == component.Info.gemsCost[1])
                        {
                            GemType doubleC = component.Info.gemsCost[0];
                            switch (doubleC)
                            {
                                case GemType.Green:
                                    cardModificationInfo.addGemCost = new List<GemType> { GemType.Blue, GemType.Blue };
                                    break;
                                case GemType.Blue:
                                    cardModificationInfo.addGemCost = new List<GemType> { GemType.Orange, GemType.Orange };
                                    break;
                                case GemType.Orange:
                                    cardModificationInfo.addGemCost = new List<GemType> { GemType.Green, GemType.Green };
                                    break;
                            }
                        }

                    }
                }
                component.Anim.SetFaceDown(true, false);
                yield return new WaitForSeconds(0.25f);
                RunState.Run.playerDeck.ModifyCard(component.Info, cardModificationInfo);
                component.SetInfo(component.Info);
                component.Anim.FaceDown = true;
                AudioController.Instance.PlaySound2D("magnificus_brush_splatter_bleach", MixerGroup.None, 0.5f, 0f, null, null, null, null, false);
                yield return new WaitForSeconds(0.25f);
                AudioController.Instance.PlaySound2D("magnificus_brush_splatter_color", MixerGroup.None, 0.5f, 0f, null, null, null, null, false);
                component.Anim.SetFaceDown(false, false);
                this.done = true;
                component.Anim.FaceDown = false;
                yield return new WaitForSeconds(0.25f);
                base.StartCoroutine(Singleton<TextDisplayer>.Instance.ShowUntilInput("Your card's cost has been changed..", -2.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true));
                this.confirmStone.Disable();
                yield break;
            }

            public IEnumerator sequencer(CostChangeEvent tradeCardsData)
            {
                this.done = false;
                GameObject.Find("Player").GetComponentInChildren<ViewManager>().SwitchToView(View.Choices, false, false);
                yield return new WaitForSeconds(1f);
                List<CardInfo> listOfCards = new List<CardInfo>();
                foreach (CardInfo card in RunState.Run.playerDeck.Cards)
                {
                    listOfCards.Add(card);
                }
                listOfCards.RemoveAll((CardInfo x) => x.SpecialAbilities.Contains(SpecialTriggeredAbility.RandomCard) || x.traits.Contains(Trait.Pelt) || x.traits.Contains(Trait.EatsWarrens));
                listOfCards.RemoveAll((CardInfo x) => x.gemsCost.Count < 1);
                listOfCards.RemoveAll((CardInfo x) => x.gemsCost.Count > 2);
                GameObject theDeck = Singleton<DeckReviewSequencer>.Instance.gameObject;
                theDeck.transform.parent = GameObject.Find("GameTable").transform;
                theDeck.transform.localPosition = new Vector3(0, 5.01f, -2f);
                theDeck.transform.localScale = new Vector3(1, 1, 1);
                Singleton<MagnificusGameFlowManager>.Instance.StartCoroutine(Singleton<DeckReviewSequencer>.Instance.cardArray.SelectCardFrom(listOfCards, null, new Action<SelectableCard>(this.removeselectablecardfromdeck)));
                for (int i = 0; i < theDeck.transform.childCount; i++)
                {
                    this.cardpickedfromdeck.Add(theDeck.transform.GetChild(i).gameObject.GetComponent<SelectableCard>());
                }
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Do you have a card that has a cost you are unsatisfied with?", -2.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
                if (listOfCards.Count < 1)
                {
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("No. It appears not.", -2.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
                    Singleton<GameFlowManager>.Instance.TransitionToGameState(GameState.Map, null);
                }
                yield break;
            }

            public int i = 0;

            public int cd = 0;

            public int card = 0;

            public int selectingoptions = 3;

            public List<SelectableCard> cardpicked = new List<SelectableCard>();

            public List<SelectableCard> cardpickedfromdeck = new List<SelectableCard>();

            public List<SelectableCard> created = new List<SelectableCard>();

            public bool done = false;
        }

    }
}
