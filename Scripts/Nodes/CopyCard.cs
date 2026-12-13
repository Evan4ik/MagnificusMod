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
    public class CopyCardNode {

        public class CopyEvent : SpecialNodeData//SpellCardChoice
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

            public string name = "copycard";
        }

        public class copycard : CardChoicesSequencer
        {
            public ConfirmStoneButton confirmStone { get; set; }

            bool done = false;

            bool doing = false;
            public void removeselectablecardfromdeck(SelectableCard component)
            {
                base.StartCoroutine(this.removeselectablecardfromdeckie(component, true));
            }
            public IEnumerator WaitThenDisable(GameObject whotokill, float wait)
            {
                yield return new WaitForSeconds(wait);
                whotokill.SetActive(false);
                yield break;
            }

            public IEnumerator NodeOutroSequence()
            {

                GameObject npc = GameObject.Find("Goober");
                Tween.Rotation(npc.transform, Quaternion.Euler(0, 0, 0), 5f, 0);
                Vector3 npcPos = npc.transform.localPosition;
                npcPos.y = -8f;
                Tween.LocalPosition(npc.transform, npcPos, 5f, 0);
                yield return new WaitForSeconds(4.5f);
                npc.SetActive(false);
                Singleton<GameFlowManager>.Instance.TransitionToGameState(GameState.Map, null);
                copiedCard.gameObject.transform.localPosition = new Vector3(0.1396f, 1.2338f, 1.2726f);
                GameObject.Find("CopyCardSequencer").transform.Find("EaselWithCard").Find("Easel").Find("EaselAnim").GetChild(3).gameObject.name = "SelectableCard";
                GameObject.Find("CopyCardSequencer").transform.Find("EaselWithCard").Find("Easel").Find("EaselAnim").GetChild(3).gameObject.GetComponent<SelectableCard>().SetInfo(CardLoader.GetCardByName("JuniorSage"));
                GameObject.Find("CopyCardSequencer").transform.Find("EaselWithCard").Find("Easel").Find("EaselAnim").GetChild(3).gameObject.GetComponent<SelectableCard>().renderInfo.baseInfo.abilities = new List<Ability>();
                GameObject.Find("CopyCardSequencer").transform.Find("EaselWithCard").Find("Easel").Find("EaselAnim").GetChild(3).gameObject.GetComponent<SelectableCard>().renderInfo.baseInfo.displayedName = "";
                GameObject.Find("CopyCardSequencer").transform.Find("EaselWithCard").Find("Easel").Find("EaselAnim").GetChild(3).gameObject.GetComponent<SelectableCard>().renderInfo.hidePortrait = true;
                GameObject.Find("CopyCardSequencer").transform.Find("EaselWithCard").Find("Easel").Find("EaselAnim").GetChild(3).gameObject.GetComponent<SelectableCard>().renderInfo.hiddenAttack = true;
                GameObject.Find("CopyCardSequencer").transform.Find("EaselWithCard").Find("Easel").Find("EaselAnim").GetChild(3).gameObject.GetComponent<SelectableCard>().renderInfo.hiddenCost = true;
                GameObject.Find("CopyCardSequencer").transform.Find("EaselWithCard").Find("Easel").Find("EaselAnim").GetChild(3).gameObject.GetComponent<SelectableCard>().renderInfo.hiddenHealth = true;
                GameObject.Find("CopyCardSequencer").transform.Find("EaselWithCard").Find("Easel").Find("EaselAnim").GetChild(3).gameObject.GetComponent<SelectableCard>().RenderCard();

                yield break;
            }

            public void cardpickingupscropt(SelectableCard component)
            {
                if (doing) { return; }
                if (done)
                {
                    mainComponent.ExitBoard(0.3f, new Vector3(0, 0.5f, 0f));
                    Tween.LocalPosition(copiedCard.transform, new Vector3(16, 16, 0), 0.3f, 0);
                    this.confirmStone.Exit();
                    Destroy(GameObject.Find("TESTSTONE"));

                    base.StartCoroutine(this.WaitThenDisable(GameObject.Find("CopyCardSequencer").transform.Find("EaselWithSlot").gameObject, 0.45f));
                    base.StartCoroutine(this.WaitThenDisable(GameObject.Find("CopyCardSequencer").transform.Find("EaselWithCard").gameObject, 0.45f));
                    base.StartCoroutine(this.NodeOutroSequence());
                }
                else
                {
                    mainComponent.ExitBoard(0.3f, new Vector3(-1f, -1f, 6f));

                    Destroy(GameObject.Find("TESTSTONE"));
                    GameObject.Find("CopyCardSequencer").transform.Find("EaselWithSlot").gameObject.SetActive(false);
                    GameObject.Find("CopyCardSequencer").transform.Find("EaselWithCard").gameObject.SetActive(false);

                    int num = RunState.Run.playerDeck.Cards.Count;
                    bool flag4 = num > 12;
                    if (flag4)
                    {
                        num = 12;
                    }
                    Singleton<ViewManager>.Instance.SwitchToView(View.MapDefault, false, true);
                    List<CardInfo> deck = new List<CardInfo>();
                    foreach (CardInfo card in RunState.Run.playerDeck.Cards)
                    {
                        deck.Add(card);
                    }
                    deck.RemoveAll((CardInfo x) => x.HasTrait(Trait.EatsWarrens));

                    GameObject theDeck = Singleton<DeckReviewSequencer>.Instance.gameObject;
                    theDeck.transform.parent = GameObject.Find("GameTable").transform;
                    theDeck.transform.localPosition = new Vector3(0, 5.01f, -1f);
                    theDeck.transform.localScale = new Vector3(1, 1, 1);
                    Singleton<MagnificusGameFlowManager>.Instance.StartCoroutine(Singleton<DeckReviewSequencer>.Instance.cardArray.SelectCardFrom(deck, null, new Action<SelectableCard>(this.removeselectablecardfromdeck)));
                    for (int i = 0; i < theDeck.transform.childCount; i++)
                    {
                        this.cardpickedfromdeck.Add(theDeck.transform.GetChild(i).gameObject.GetComponent<SelectableCard>());
                    }
                }
            }

            public IEnumerator removeselectablecardfromdeckie(SelectableCard component, bool run)
            {
                doing = false;
                mainComponent = component;
                this.cardpickedfromdeck.Remove(component);
                this.cd = 0;
                GameObject table = GameObject.Find("GameTable");
                foreach (SelectableCard VARIABLE in this.cardpickedfromdeck)
                {
                    VARIABLE.ExitBoard(0.3f, new Vector3(-1f, -1f, 6f));
                    yield return new WaitForSeconds(0.075f);
                }
                GameObject.Find("CopyCardSequencer").transform.Find("EaselWithCard").localPosition = new Vector3(-2.07f, 6.55f, -0.39f);
                GameObject.Find("CopyCardSequencer").transform.Find("EaselWithCard").localRotation = Quaternion.Euler(0, 0, 0);
                GameObject.Find("CopyCardSequencer").transform.Find("EaselWithSlot").localPosition = new Vector3(1.69f, 6.55f, -0.39f);
                GameObject.Find("CopyCardSequencer").transform.Find("EaselWithSlot").localRotation = Quaternion.Euler(0, 0, 0);
                GameObject.Find("CopyCardSequencer").transform.Find("EaselWithSlot").gameObject.SetActive(true);
                GameObject.Find("EaselWithSlot").transform.Find("SelectionSlot").localPosition = new Vector3(-0.175f, 0.25f, -0.3f);
                GameObject.Find("EaselWithSlot").transform.Find("SelectionSlot").gameObject.GetComponent<SelectCardFromDeckSlot>().SetShown(true, true);
                GameObject.Find("CopyCardSequencer").transform.Find("EaselWithCard").gameObject.SetActive(true);
                if (GameObject.Find("CopyCardSequencer").transform.Find("EaselWithCard").Find("Easel").Find("EaselAnim").GetChild(3).gameObject.name == "SelectableCard")
                {
                    GameObject.Find("CopyCardSequencer").transform.Find("EaselWithCard").Find("Easel").Find("EaselAnim").Find("SelectableCard").Find("Quad").Find("CardBase").Find("RenderStatsLayer").Find("BendableCard").Find("Mesh").gameObject.GetComponent<SkinnedMeshRenderer>().materials[0].mainTexture = Tools.getImage("finalecardback.png");
                    GameObject.Find("CopyCardSequencer").transform.Find("EaselWithCard").Find("Easel").Find("EaselAnim").Find("SelectableCard").Find("Quad").Find("CardBase").Find("RenderStatsLayer").Find("BendableCard").Find("Mesh").gameObject.GetComponent<SkinnedMeshRenderer>().materials[1].mainTexture = Tools.getImage("finalecardbacknobars.png");
                }
                component.transform.parent = GameObject.Find("EaselWithSlot").transform.Find("SelectionSlot");
                component.transform.rotation = Quaternion.Euler(90, 0, 0);
                yield return new WaitForSeconds(0.25f);
                GameObject.Find("EaselWithSlot").transform.Find("SelectionSlot").gameObject.GetComponent<SelectCardFromDeckSlot>().SetShown(false);
                Tween.Rotation(component.transform, Quaternion.Euler(8.9117f, 36.0984f, 1.2628f), 0.15f, 0f);
                Tween.LocalPosition(component.transform, new Vector3(0, 0, 0), 0.15f, 0.1f, null, Tween.LoopType.None, null, null, true);
                yield return new WaitForSeconds(0.2f);
                GameObject.Instantiate(Resources.Load("prefabs\\specialnodesequences\\ConfirmStoneButton")).name = "TESTSTONE";
                this.confirmStone = GameObject.Find("TESTSTONE").GetComponentInChildren<ConfirmStoneButton>();
                confirmStone.currentHighlightedColor = new Color(0.3321f, 1f, 0.154f, 1);
                confirmStone.currentInteractableColor = new Color(0.3321f, 0.5472f, 0.154f, 1);
                GameObject.Find("TESTSTONE").transform.Find("Anim").Find("model").Find("ConfirmButton").Find("Quad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = (Resources.Load("art/cards/copycard_button") as Texture2D);
                GameObject.Find("TESTSTONE").AddComponent<BoxCollider>().size = new Vector3(1.4f, 0.2f, 2.1f);
                Tween.Position(GameObject.Find("TESTSTONE").transform, new Vector3(table.transform.position.x, 14.75f, -2.6f + table.transform.position.z), 0.15f, 0.1f, null, Tween.LoopType.None, null, null, true);
                component.gameObject.GetComponent<BoxCollider>().enabled = true;
                component.Initialize(component.Info, new Action<SelectableCard>(this.cardpickingupscropt), null, false, null);
                this.confirmStone.Enter();
                yield return this.confirmStone.WaitUntilConfirmation();
                Singleton<ViewManager>.Instance.SwitchToView(View.Default);
                doing = true;
                // 0.1298 6.49 3.43    215
                // 1.69 6.55 4.5499    112
                GameObject.Find("TESTSTONE").GetComponent<BoxCollider>().size = new Vector3(0f, 0f, 0f);
                Tween.LocalPosition(GameObject.Find("CopyCardSequencer").transform.Find("EaselWithCard"), new Vector3(0.1298f, 6.55f, 3.43f), 1f, 0);
                Tween.LocalRotation(GameObject.Find("CopyCardSequencer").transform.Find("EaselWithCard"), new Vector3(0, 215, 0), 1f, 0);
                Tween.LocalPosition(GameObject.Find("CopyCardSequencer").transform.Find("EaselWithSlot"), new Vector3(1.69f, 6.55f, 4.5499f), 1f, 0);
                Tween.LocalRotation(GameObject.Find("CopyCardSequencer").transform.Find("EaselWithSlot"), new Vector3(0, 112, 0), 1f, 0);
                yield return new WaitForSeconds(0.75f);
                if (component.Info.name != "mag_goobert")
                {
                    yield return GameObject.Find("TextDisplayer").GetComponent<TextDisplayer>().ShowUntilInput("LETS SEE HERE..", -1f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Goo, null, true);
                }
                else
                {
                    yield return GameObject.Find("TextDisplayer").GetComponent<TextDisplayer>().ShowUntilInput("HMM?", -1f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Goo, null, true);
                }
                GameObject.Find("CopyCardSequencer").transform.Find("EaselWithCard").Find("Easel").Find("EaselAnim").GetChild(3).gameObject.GetComponent<SelectableCard>().renderInfo.hidePortrait = false;
                GameObject.Find("CopyCardSequencer").transform.Find("EaselWithCard").Find("Easel").Find("EaselAnim").GetChild(3).gameObject.GetComponent<SelectableCard>().renderInfo.hiddenAttack = false;
                GameObject.Find("CopyCardSequencer").transform.Find("EaselWithCard").Find("Easel").Find("EaselAnim").GetChild(3).gameObject.GetComponent<SelectableCard>().renderInfo.hiddenCost = false;
                GameObject.Find("CopyCardSequencer").transform.Find("EaselWithCard").Find("Easel").Find("EaselAnim").GetChild(3).gameObject.GetComponent<SelectableCard>().renderInfo.hiddenHealth = false;
                CardModificationInfo mod = new CardModificationInfo();
                int random = Random.RandomRangeInt(0, 100);
                bool changedGemCost = false;
                bool gemfriend = false;
                for (int i = 0; i < 2 + Random.RandomRangeInt(0, 3); i++)
                {
                    random = Random.RandomRangeInt(0, 100);
                    if (random < 25)
                    {
                        random = Random.RandomRangeInt(0, 100);
                        if (random < 55 || component.Info.Attack < 1 && mod.attackAdjustment < 1)
                        {
                            mod.attackAdjustment += 1;
                        }
                        else if (component.Info.Attack > 1 || component.Info.Attack == 0 && mod.attackAdjustment > 0)
                        {
                            mod.attackAdjustment += -1;
                        }
                    }
                    else if (random < 45)
                    {
                        random = Random.RandomRangeInt(0, 100);
                        if (random < 60 || component.Info.Health < 2 && mod.healthAdjustment < 2)
                        {
                            mod.healthAdjustment += Random.RandomRangeInt(1, 2);
                        }
                        else if (component.Info.Health > 1 || component.Info.Health == 1 && mod.healthAdjustment > 0)
                        {
                            mod.healthAdjustment += -1;
                        }
                    }
                    else if (random < 65)
                    {
                        random = Random.RandomRangeInt(0, 100);
                        if (random < 55 && component.Info.abilities.Count > 0 || component.Info.abilities.Count + mod.abilities.Count >= 4)
                        {
                            mod.negateAbilities.Add(component.Info.abilities[Random.RandomRangeInt(0, component.Info.abilities.Count)]);
                        }
                        else
                        {
                            List<Ability> abilities = new List<Ability> { Ability.Sharp, Ability.Flying, Ability.Reach, SigilCode.GemGuardianFix.ability, Ability.BuffNeighbours, Ability.DebuffEnemy, SigilCode.MagDropRubyOnDeath.ability, SigilCode.MagDropEmeraldOnDeath.ability, Ability.ExplodeOnDeath, Ability.SwapStats, SigilCode.MoxCycling.ability, Ability.GemDependant, SigilCode.FamiliarA.ability, Ability.GuardDog, Ability.DrawRabbits, Ability.RandomAbility };
                            mod.abilities.Add(abilities[Random.RandomRangeInt(0, abilities.Count)]);
                            if (!changedGemCost && component.Info.gemsCost.Count > 0)
                            {
                                random = Random.RandomRangeInt(0, 100);
                                if (random > 85)
                                {
                                    changedGemCost = true;
                                    mod.nullifyGemsCost = true;
                                    int gem = Random.RandomRangeInt(0, 3);
                                    mod.addGemCost = new List<GemType> { (GemType)gem };
                                    if (component.Info.gemsCost.Count == 2)
                                    {
                                        int gem2 = Random.RandomRangeInt(0, 3);
                                        mod.addGemCost = new List<GemType> { (GemType)gem, (GemType)gem2 };
                                    }
                                }

                            }
                        }
                        if (component.Info.name == "GemFiend" && !gemfriend)
                        {
                            random = Random.RandomRangeInt(0, 100);
                            if (random > 45)
                            {
                                gemfriend = true;
                            }
                        }
                    }
                    random = Random.RandomRangeInt(0, 100);
                    if (random < 51)
                    {
                        AudioController.Instance.PlaySound2D("magnificus_brush_splatter_bleach", MixerGroup.None, 0.5f, 0f, null, null, null, null, false);
                    }
                    else
                    {
                        AudioController.Instance.PlaySound2D("magnificus_brush_splatter_color", MixerGroup.None, 0.5f, 0f, null, null, null, null, false);
                    }
                    yield return new WaitForSeconds(0.5f);
                }
                mainComponent = component;
                if (!gemfriend)
                {
                    RunState.Run.playerDeck.AddCard(component.Info);
                    RunState.Run.playerDeck.ModifyCard(component.Info, mod);
                    GameObject.Find("CopyCardSequencer").transform.Find("EaselWithCard").Find("Easel").gameObject.GetComponentInChildren<SelectableCard>().SetInfo(component.Info);
                    GameObject.Find("CopyCardSequencer").transform.Find("EaselWithCard").Find("Easel").gameObject.GetComponentInChildren<SelectableCard>().Initialize(component.Info, new Action<SelectableCard>(this.cardpickingupscropt), null, false, null);
                    copiedCard = GameObject.Find("CopyCardSequencer").transform.Find("EaselWithCard").Find("Easel").gameObject.GetComponentInChildren<SelectableCard>();
                }
                else
                {
                    CardInfo cardiff = new CardInfo();
                    cardiff = CardLoader.GetCardByName("mag_gemfriend");
                    RunState.Run.playerDeck.AddCard(cardiff);
                    GameObject.Find("CopyCardSequencer").transform.Find("EaselWithCard").Find("Easel").gameObject.GetComponentInChildren<SelectableCard>().SetInfo(cardiff);
                    GameObject.Find("CopyCardSequencer").transform.Find("EaselWithCard").Find("Easel").gameObject.GetComponentInChildren<SelectableCard>().Initialize(cardiff, new Action<SelectableCard>(this.cardpickingupscropt), null, false, null);
                    copiedCard = GameObject.Find("CopyCardSequencer").transform.Find("EaselWithCard").Find("Easel").gameObject.GetComponentInChildren<SelectableCard>();
                }
                yield return new WaitForSeconds(0.5f);
                doing = false;
                Tween.LocalPosition(GameObject.Find("CopyCardSequencer").transform.Find("EaselWithCard"), new Vector3(-2.07f, 6.55f, -0.39f), 0.4f, 0);
                Tween.LocalRotation(GameObject.Find("CopyCardSequencer").transform.Find("EaselWithCard"), new Vector3(0, 0, 0), 0.4f, 0);
                Tween.LocalPosition(GameObject.Find("CopyCardSequencer").transform.Find("EaselWithSlot"), new Vector3(1.69f, 6.55f, -0.39f), 0.4f, 0);
                Tween.LocalRotation(GameObject.Find("CopyCardSequencer").transform.Find("EaselWithSlot"), new Vector3(0, 0, 0), 0.4f, 0);
                random = Random.RandomRangeInt(0, 100);
                if (random < 22)
                {
                    yield return GameObject.Find("TextDisplayer").GetComponent<TextDisplayer>().ShowUntilInput("WHAT DO YOU THINK?", -1f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Goo, null, true);
                }
                else if (random < 44)
                {
                    yield return GameObject.Find("TextDisplayer").GetComponent<TextDisplayer>().ShowUntilInput("WELL?", -1f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Goo, null, true);
                }
                else if (random < 66)
                {
                    yield return GameObject.Find("TextDisplayer").GetComponent<TextDisplayer>().ShowUntilInput("WHAT WOULD THE MASTER THINK?", -1f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Goo, null, true);
                }
                else if (random < 88)
                {
                    yield return GameObject.Find("TextDisplayer").GetComponent<TextDisplayer>().ShowUntilInput("WOULD THE MASTER BE PROUD?", -1f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Goo, null, true);
                }
                else if (random < 101)
                {
                    yield return GameObject.Find("TextDisplayer").GetComponent<TextDisplayer>().ShowUntilInput("IS IT GOOD?", -1f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Goo, null, true);
                }
                done = true;
                CustomTextDisplayerStuff.setBaseTextDisplayerOn(false);
                yield break;
            }

            public IEnumerator sequencer(CopyEvent tradeCardsData)
            {
                doing = false;
                done = false;
                Singleton<ViewManager>.Instance.SwitchToView(View.Default);
                if (SaveManager.saveFile.ascensionActive && MagnificusMod.Generation.challenges.Contains("FadingMox"))
                {
                    Singleton<MagnificusLifeManager>.Instance.playerLife = KayceeStorage.FleetingLife;
                }
                yield return new WaitForSeconds(1.55f);
                CustomTextDisplayerStuff.setBaseTextDisplayerOn(true);
                GameObject.Find("GameTable").transform.Find("Goober").transform.localPosition = new Vector3(0, 6, 26);
                GameObject.Find("GameTable").transform.Find("Goober").transform.rotation = Quaternion.Euler(0, 180, 0);
                GameObject.Find("GameTable").transform.Find("Goober").gameObject.SetActive(true);
                yield return new WaitForSeconds(0.75f);
                Singleton<ViewManager>.Instance.SwitchToView(View.BossCloseup, false, true);
                base.StartCoroutine(GameObject.Find("TextDisplayer").GetComponent<TextDisplayer>().ShowThenClear("GRRAHH!!", 1.5f, 0f, Emotion.Anger, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Goo, null));
                yield return new WaitForSeconds(2f);
                Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, true);
                yield return GameObject.Find("TextDisplayer").GetComponent<TextDisplayer>().ShowUntilInput("GRREETINGS CHALLENGER!", -1f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Goo, null, true);
                if (RunState.Run.regionTier == 2)
                {
                    if (Generation.challenges.Contains("MasterBosses"))
                    {
                        yield return GameObject.Find("TextDisplayer").GetComponent<TextDisplayer>().ShowUntilInput("YOU'RE ALREADY HERE?", -1f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Goo, null, true);
                        yield return GameObject.Find("TextDisplayer").GetComponent<TextDisplayer>().ShowUntilInput("I DON'T REALLY RECALL US BATTLING..", -1f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Goo, null, true);
                        yield return GameObject.Find("TextDisplayer").GetComponent<TextDisplayer>().ShowUntilInput("WELL ANYWAYS.. WHAT CARD WHOULD I PRACTICE ON?", -1f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Goo, null, true);
                    }
                    else if (!SavedVars.LearnedMechanics.Contains("goobertf2"))
                    {
                        SavedVars.LearnedMechanics += "goobertf2;";
                        yield return GameObject.Find("TextDisplayer").GetComponent<TextDisplayer>().ShowUntilInput("IT WOULD SEEM THAT YOU HAVE DISGRACED ME!", -1f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Goo, null, true);
                        yield return GameObject.Find("TextDisplayer").GetComponent<TextDisplayer>().ShowUntilInput("BUT IT IS ALRIGHT, I FORGIVE YOU.", -1f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Goo, null, true);
                        yield return GameObject.Find("TextDisplayer").GetComponent<TextDisplayer>().ShowUntilInput("SAY, CHALLENGER, I WOULD LIKE TO PRACTICE MY [c:g2]ART[c:]..", -1f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Goo, null, true);
                        yield return GameObject.Find("TextDisplayer").GetComponent<TextDisplayer>().ShowUntilInput("ONE DAY I MIGHT EVEN BE AS GOOD AS THE MASTER!", -1f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Goo, null, true);
                        yield return GameObject.Find("TextDisplayer").GetComponent<TextDisplayer>().ShowUntilInput("YOU WOULDN'T MIND GIVING ME ONE OF YOUR THERE CARDS, RIGHT?", -1f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Goo, null, true);
                    }
                    else
                    {
                        yield return GameObject.Find("TextDisplayer").GetComponent<TextDisplayer>().ShowUntilInput("WHAT CARD SHOULD I PRACTICE ON?", -1f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Goo, null, true);
                    }
                }
                else if (RunState.Run.regionTier == 3)
                {

                    yield return GameObject.Find("TextDisplayer").GetComponent<TextDisplayer>().ShowUntilInput("I'LL NEED A CARD TO HONE MY SKILLS ON.", -1f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Goo, null, true);

                }
                else if (RunState.Run.regionTier == 1)
                {
                    if (!SavedVars.LearnedMechanics.Contains("goobertf1"))
                    {
                        SavedVars.LearnedMechanics += "goobertf1;";
                        yield return GameObject.Find("TextDisplayer").GetComponent<TextDisplayer>().ShowUntilInput("I DON'T THINK WE'VE MET BEFORE!", -1f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Goo, null, true);
                        yield return GameObject.Find("TextDisplayer").GetComponent<TextDisplayer>().ShowUntilInput("SAY, CHALLENGER, I WOULD LIKE TO PRACTICE MY [c:g2]ART[c:]..", -1f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Goo, null, true);
                        yield return GameObject.Find("TextDisplayer").GetComponent<TextDisplayer>().ShowUntilInput("ONE DAY I MIGHT EVEN BE AS GOOD AS THE MASTER!", -1f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Goo, null, true);
                        yield return GameObject.Find("TextDisplayer").GetComponent<TextDisplayer>().ShowUntilInput("YOU WOULDN'T MIND GIVING ME ONE OF YOUR THERE CARDS, RIGHT?", -1f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Goo, null, true);
                    }
                    else
                    {
                        yield return GameObject.Find("TextDisplayer").GetComponent<TextDisplayer>().ShowUntilInput("YOU ARENT SUPPOSED TO SEE ME UNTILL LATER, BUT..", -1f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Goo, null, true);
                        yield return GameObject.Find("TextDisplayer").GetComponent<TextDisplayer>().ShowUntilInput("YOU WOULDN'T MIND GIVING ME ONE OF YOUR THERE CARDS, RIGHT?", -1f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Goo, null, true);
                    }
                }
                Singleton<ViewManager>.Instance.SwitchToView(View.MapDefault, false, true);
                yield return new WaitForSeconds(0.5f);
                this.card = 0;
                List<CardInfo> deck = new List<CardInfo>();
                foreach (CardInfo card in RunState.Run.playerDeck.Cards)
                {
                    deck.Add(card);
                }
                deck.RemoveAll((CardInfo x) => x.HasTrait(Trait.EatsWarrens));
                GameObject theDeck = Singleton<DeckReviewSequencer>.Instance.gameObject;
                theDeck.transform.parent = GameObject.Find("GameTable").transform;
                theDeck.transform.localPosition = new Vector3(0, 5.01f, -1f);
                theDeck.transform.localScale = new Vector3(1, 1, 1);
                Singleton<MagnificusGameFlowManager>.Instance.StartCoroutine(Singleton<DeckReviewSequencer>.Instance.cardArray.SelectCardFrom(deck, null, new Action<SelectableCard>(this.removeselectablecardfromdeck)));
                for (int i = 0; i < theDeck.transform.childCount; i++)
                {
                    this.cardpickedfromdeck.Add(theDeck.transform.GetChild(i).gameObject.GetComponent<SelectableCard>());
                }
                yield break;
            }

            public SelectableCard mainComponent;
            public SelectableCard copiedCard;
            public int i = 0;

            public int card = 0;

            public int cd = 0;

            public List<List<int>> chosenOnes = new List<List<int>> { new List<int> { 0, 0, 0 }, new List<int> { 0, 0, 0 }, new List<int> { 0, 0, 0 } };
            public List<SelectableCard> cardpicked = new List<SelectableCard>();
            public List<List<CardInfo>> colours = new List<List<CardInfo>> { new List<CardInfo>(), new List<CardInfo>(), new List<CardInfo>() };
            public List<GameObject> createdGroups = new List<GameObject>();

            public List<SelectableCard> cardpickedfromdeck = new List<SelectableCard>();

            public List<SelectableCard> created = new List<SelectableCard>();
        }

    }
}
