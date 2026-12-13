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
using Random = UnityEngine.Random;

namespace MagnificusMod
{
    public class SpellChoiceNode {

        public class SpellCardChoice : SpecialNodeData//SpellCardChoice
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

            public string name = "spellchoice";
        }

        public class spellchoice : CardChoicesSequencer
        {

            public ConfirmStoneButton confirmStone { get; set; }

            public ConfirmStoneButton confirmStoneTwo { get; set; }

            public void cardpickingupscropt(SelectableCard component)
            {
                if (component.Anim.FaceDown)
                {
                    Tween.LocalRotation(component.transform, new Vector3(90, 0, 0), 0.1f, 0);
                    component.SetFaceDown(false);
                    if (!string.IsNullOrEmpty(component.Info.description) && !ProgressionData.IntroducedCard(component.Info))
                    {
                        ProgressionData.SetCardIntroduced(component.Info);
                    }
                }
                else
                {
                    ViewManager instance = Singleton<ViewManager>.Instance;
                    instance.ViewChanged = (Action<View, View>)Delegate.Remove(instance.ViewChanged, new Action<View, View>(ViewChanged));

                    Singleton<ViewController>.Instance.LockState = ViewLockState.Locked;
                    Singleton<ViewController>.Instance.allowedViews = new List<View>();
                    component.coll.enabled = false;
                    cardpickedfromdeck.Remove(component);

                    if (RunState.Run.playerDeck.Cards.FindAll((CardInfo x) => x.HasTrait(Trait.EatsWarrens)).Count >= ((SaveManager.saveFile.ascensionActive && Generation.challenges.Contains("SmallSpellbook")) ? 2 : 4))
                    {
                        base.StartCoroutine(tradeSequence(component));
                        return;
                    }
                    Singleton<ViewManager>.Instance.SwitchToView(View.Choices);

                    if (Singleton<DeckSpellBook>.Instance != null)
                        GameObject.Destroy(Singleton<DeckSpellBook>.Instance.gameObject);
                    RunState.Run.playerDeck.AddCard(component.Info);
                    foreach (SelectableCard component2 in cardpickedfromdeck)
                    {
                        component2.ExitBoard(0.3f, new Vector3(0f, 0f, 6f));
                    }
                    base.StartCoroutine(tookCard(component));
                }

            }

            public static IEnumerator tutorialtext(SelectableCard component)
            {
                float savedPos = component.transform.localPosition.x;
                component.coll.enabled = false;
                Tween.LocalPosition(component.transform, new Vector3(0, 6.45f, -2.5f), 0.1f, 0);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput(component.Info.description, -1.5f, 0.4f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
                Tween.LocalPosition(component.transform, new Vector3(savedPos, 5.01f, -1.5f), 0.1f, 0);
                component.coll.enabled = true;
            }

            public IEnumerator tradeSequence(SelectableCard component)
            {
                foreach (SelectableCard component2 in cardpickedfromdeck)
                {
                    component2.ExitBoard(0.3f, new Vector3(0f, 0f, 6f));
                }



                Singleton<ViewManager>.Instance.SwitchToView(View.TradingTopDown);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Ah, but your spell book is full..", -0.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
                Tween.LocalPosition(component.transform, new Vector3(-1.8f, 5.75f, -2.15f), 0.13f, 0f, Tween.EaseInOut);
                if (!SavedVars.LearnedMechanics.Contains("spelltrade"))
                {
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Either discard this one...", -0.25f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
                }
                yield return new WaitForSeconds(0.15f);
                Tween.LocalPosition(Singleton<DeckSpellBook>.Instance.transform, new Vector3(0.75f, 5.65f, -1.75f), 0.35f, 0.15f, Tween.EaseIn);
                yield return new WaitForSeconds(0.35f);
                if (!SavedVars.LearnedMechanics.Contains("spelltrade"))
                {
                    SavedVars.LearnedMechanics += "spelltrade;";
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Or, remove one of your spells..", -0.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
                }

                GameObject spellCards = Singleton<DeckSpellBook>.Instance.transform.Find("selectableSpells").gameObject;

                component.coll.enabled = true;
                component.Initialize(component.Info, new Action<SelectableCard>(this.tradeCard), null, false, null);
                toTake = component;
                for (int i = 0; i < spellCards.transform.childCount; i++)
                {
                    SelectableCard component2 = spellCards.transform.GetChild(i).gameObject.GetComponent<SelectableCard>();

                    component2.Initialize(component2.Info, new Action<SelectableCard>(this.tradeCard), null, false, null);
                }

                yield break;
            }

            public SelectableCard toTake;

            public void tradeCard(SelectableCard component)
            {
                bool isReplace = component != toTake;
                if (!isReplace)
                {

                    Tween.LocalPosition(Singleton<DeckSpellBook>.Instance.transform, new Vector3(0.75f, 5.65f, -7f), 0.35f, 0f, Tween.EaseInOut);
                    base.StartCoroutine(tookCard(toTake, false));
                    return;
                }
                component.ExitBoard(0.3f, new Vector3(0f, 0f, -6f));
                RunState.Run.playerDeck.AddCard(toTake.Info);
                RunState.Run.playerDeck.RemoveCard(component.Info);
                Tween.LocalPosition(Singleton<DeckSpellBook>.Instance.transform, new Vector3(0.75f, 5.65f, -7f), 0.55f, 0.35f, Tween.EaseInOut);
                base.StartCoroutine(tookCard(toTake, false, true));
            }

            public static IEnumerator tookCard(SelectableCard component, bool didTake = true, bool didDidTake = false)
            {
                component.coll.enabled = false;
                component.SetFaceDown(true);
                component.gameObject.GetComponent<BoxCollider>().size = new Vector3(0, 0, 0);
                if (didDidTake) { yield return new WaitForSeconds(0.7f); }
                if (didTake)
                    Tween.LocalPosition(component.transform, new Vector3(0, 5.65f, -2f), 0.1f, 0);
                yield return new WaitForSeconds(0.5f);
                Tween.LocalPosition(component.transform, new Vector3(0, 15f, 5f), 0.35f, 0);
                yield return new WaitForSeconds(0.36f);
                if (Singleton<DeckSpellBook>.Instance != null)
                    GameObject.Destroy(Singleton<DeckSpellBook>.Instance.gameObject);
                component.ExitBoard(0.3f, new Vector3(0f, 0f, -6f));
                Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, true);
                if (Singleton<GameFlowManager>.Instance != null)
                    Singleton<GameFlowManager>.Instance.TransitionToGameState(GameState.Map, null);
                SaveManager.SaveToFile(true);
            }

            public IEnumerator sequencer(SpellCardChoice tradeCardsData)
            {
                //Singleton<MagnificusGameFlowManager>.Instance.StartCoroutine((Singleton<CardDrawPiles>.Instance as CardDrawPiles3D).Pile.SpawnCards(RunState.Run.playerDeck.Cards.Count, 1f));
                Singleton<ViewManager>.Instance.SwitchToView(View.Choices, false, true);
                yield return new WaitForSeconds(1f);

                if (RunState.Run.playerDeck.Cards.FindAll((CardInfo x) => x.HasTrait(Trait.EatsWarrens)).Count > 0)
                {
                    Singleton<ViewManager>.Instance.Controller.SwitchToControlMode(ViewController.ControlMode.CardChoice);
                    Singleton<ViewManager>.Instance.Controller.LockState = ViewLockState.Unlocked;
                    ViewManager instance = Singleton<ViewManager>.Instance;
                    instance.ViewChanged = (Action<View, View>)Delegate.Combine(instance.ViewChanged, new Action<View, View>(ViewChanged));

                    GameObject spellBook = new GameObject("DeckSpellBook");
                    spellBook.gameObject.AddComponent<MagnificusMod.DeckSpellBook>();
                    spellBook.transform.parent = GameObject.Find("GameTable").transform;
                    spellBook.transform.localPosition = new Vector3(4.5f, 27.5f, 3f);
                    spellBook.transform.localScale = new Vector3(0.75f, 0.75f, 0.75f);
                    spellBook.transform.localRotation = Quaternion.Euler(65, 358, 0);

                    spellBook.GetComponent<DeckSpellBook>().initializeItems();
                    Singleton<MagnificusGameFlowManager>.Instance.StartCoroutine(spellBook.GetComponent<DeckSpellBook>().initialize(new Vector3(0f, 5.65f, 3.5f), 0.1f, false));
                    spellBook.GetComponent<DeckSpellBook>().refreshSpellBookCards(RunState.Run.playerDeck.Cards.FindAll((CardInfo x) => x.HasTrait(Trait.EatsWarrens)));
                }

                //float pauseTime = 0.25f;
                List<CardInfo> spellCards = new List<CardInfo>();
                foreach (CardInfo carde in CardLoader.allData)
                {
                    if (carde.HasTrait(Trait.EatsWarrens) && carde.HasCardMetaCategory(Plugin.SpellPool))
                    {
                        spellCards.Add(CardLoader.GetCardByName(carde.name));
                    }
                }
                List<CardInfo> selectedCards = new List<CardInfo>();
                for (int i = 0; i < 3; i++)
                {
                    int selected = Random.RandomRangeInt(0, spellCards.Count);
                    if (spellCards.Count < 1)
                    {
                        spellCards.Add(CardLoader.GetCardByName("mag_frostspell"));
                        selected = 0;
                    }
                    selectedCards.Add(spellCards[selected]);
                    spellCards.Remove(spellCards[selected]);
                }

                CardInfo card = CardLoader.GetCardByName("JuniorSage");//Singleton<SelectableCardArray>.Instance.TweenInCard(component.transform, new Vector3(-1.5f + a, 5.03f, -1.5f), 0, true);
                for (int i = 0; i < 3; i++)
                {
                    float a = 1.5f;
                    a *= i;

                    GameObject gameObject = GameObject.Instantiate<GameObject>(Singleton<SelectableCardArray>.Instance.selectableCardPrefab);
                    gameObject.transform.SetParent(base.transform);
                    SelectableCard component = gameObject.GetComponent<SelectableCard>();
                    component.Initialize(selectedCards[i], new Action<SelectableCard>(Singleton<SelectableCardArray>.Instance.OnCardSelected), null, false, new Action<SelectableCard>(Singleton<SelectableCardArray>.Instance.OnCardInspected));
                    component.SetEnabled(false);
                    component.Anim.PlayQuickRiffleSound();
                    component.Initialize(selectedCards[i], new Action<SelectableCard>(this.cardpickingupscropt), null, false, null);

                    component.GetComponent<Collider>().enabled = true;
                    Singleton<SelectableCardArray>.Instance.displayedCards.Add(component);

                    component.SetFaceDown(true);
                    component.FaceDown = true;
                    component.SetCardback(Tools.getImage("magcardback.png"));
                    yield return new WaitForSeconds(0.1f);
                    Singleton<SelectableCardArray>.Instance.TweenInCard(component.transform, new Vector3(-1.5f + a, 5.03f, -1.5f), 0, true);
                    this.cardpickedfromdeck.Add(component);
                    this.cd++;

                    component.CursorEntered = (Action<MainInputInteractable>)Delegate.Combine(component.CursorEntered, new Action<MainInputInteractable>(delegate (MainInputInteractable m)
                    {
                        if (component.FaceDown)
                        {
                            Tween.LocalRotation(component.transform, new Vector3(90, 3, 0), 0.1f, 0);
                        }
                        else
                        {
                            Tween.LocalPosition(component.transform.Find("Quad").Find("CardBase"), new Vector3(0, 0, -0.1f), 0.1f, 0);
                        }
                    }));

                    component.CursorExited = (Action<MainInputInteractable>)Delegate.Combine(component.CursorExited, new Action<MainInputInteractable>(delegate (MainInputInteractable m)
                    {
                        Tween.LocalRotation(component.transform, new Vector3(90, 0, 0), 0.1f, 0);
                        Tween.LocalPosition(component.transform.Find("Quad").Find("CardBase"), Vector3.zero, 0.1f, 0);
                    }));

                }
                yield break;
            }

            private void ViewChanged(View newView, View oldView)
            {
                if (Singleton<DeckSpellBook>.Instance == null) return;
                if (newView != View.MapDeckReview)
                {
                    Tween.LocalPosition(Singleton<DeckSpellBook>.Instance.transform, new Vector3(0f, 5.65f, 3.5f), 0.3f, 0);
                }
                else
                {
                    Tween.LocalPosition(Singleton<DeckSpellBook>.Instance.transform, new Vector3(0f, 5.65f, 1.75f), 0.3f, 0);
                }
            }


            public int i = 0;

            public int cd = 0;

            public bool dead = false;

            public List<SelectableCard> cardpicked = new List<SelectableCard>();

            public List<SelectableCard> cardpickedfromdeck = new List<SelectableCard>();

            public List<SelectableCard> created = new List<SelectableCard>();

        }
    }
}
