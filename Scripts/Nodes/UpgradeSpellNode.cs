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
    public class UpgradeSpellNode {

        public class UpgradeSpellEvent : SpecialNodeData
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

            public string name = "upgradespellnode";
        }

        public class espearaspell : CardChoicesSequencer
        {
            public ConfirmStoneButton confirmStone { get; set; }

            public void upgradeSpell(SelectableCard component)
            {
                base.StartCoroutine(this.upgradeSpellIE(component));
            }
            public IEnumerator upgradeSpellIE(SelectableCard component)
            {
                this.cardpickedfromdeck.Remove(component);
                GameObject table = GameObject.Find("GameTable");
                Tween.Position(component.transform, new Vector3(table.transform.position.x, 14.75f, -1f + table.transform.position.z), 0.15f, 0.1f, null, Tween.LoopType.None, null, null, true);
                yield return new WaitForSeconds(0.2f);
                GameObject.Instantiate(Resources.Load("prefabs\\specialnodesequences\\ConfirmStoneButton")).name = "TESTSTONE";
                GameObject.Find("TESTSTONE").AddComponent<BoxCollider>().size = new Vector3(1.4f, 0.2f, 2.1f);
                GameObject.Find("TESTSTONE").transform.Find("Anim").Find("model").Find("ConfirmButton").Find("Quad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Tools.getImage("wand_button.png");
                this.confirmStone = GameObject.Find("TESTSTONE").GetComponentInChildren<ConfirmStoneButton>();
                confirmStone.currentHighlightedColor = new Color(0.85f, 0.35f, 0f, 1);
                confirmStone.currentInteractableColor = new Color(1f, 0.5f, 0, 1);
                Tween.Position(GameObject.Find("TESTSTONE").transform, new Vector3(table.transform.position.x, 14.75f, -2.6f + table.transform.position.z), 0.15f, 0.1f, null, Tween.LoopType.None, null, null, true);
                foreach (SelectableCard VARIABLE in this.cardpickedfromdeck)
                {
                    VARIABLE.ExitBoard(0.3f, new Vector3(-1f, -1f, 6f));
                }
                component.gameObject.GetComponent<BoxCollider>().enabled = true;
                component.Initialize(component.Info, new Action<SelectableCard>(this.tookCardWingMan), null, false, null);
                this.confirmStone.Enter();
                yield return this.confirmStone.WaitUntilConfirmation();
                component.coll.enabled = false;
                this.confirmStone.Unpress();
                component.SetCardback(Tools.getImage("magcardback.png"));
                component.Anim.SetFaceDown(true);
                yield return new WaitForSeconds(0.03f);
                CardModificationInfo componentInfoShite = new CardModificationInfo();
                componentInfoShite.healthAdjustment = 1;
                componentInfoShite.nameReplacement = "~" + component.Info.DisplayedNameLocalized + "~";
                if (component.Info.name == "mag_potion") { componentInfoShite.healthAdjustment = 2; }
                if (component.Info.name == "mag_magnusspell") { componentInfoShite.bloodCostAdjustment = 1; }
                RunState.Run.playerDeck.ModifyCard(component.Info, componentInfoShite);
                component.SetInfo(component.Info);
                component.gameObject.GetComponent<TerrainLayout>().ApplyAppearance();
                component.RenderCard();
                component.FaceDown = true;
                AudioController.Instance.PlaySound2D("wizard_cast", MixerGroup.None, 0.5f, 0f, null, null, null, null, false);
                yield return new WaitForSeconds(0.5f);
                AudioController.Instance.PlaySound2D("dueldisk_snap_shut", MixerGroup.None, 0.5f, 0f, null, null, null, null, false);
                upgraded = true;
                component.Anim.SetFaceDown(false);
                component.FaceDown = false;
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Now your spell will last forever..", -2.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
                this.confirmStone.Disable();
                component.coll.enabled = true;
                Tween.Position(GameObject.Find("TESTSTONE").transform, new Vector3(table.transform.position.x - 10f, 30.75f, -2.6f + table.transform.position.z), 0.15f, 0.1f, null, Tween.LoopType.None, null, null, true);
                GameObject.Find("TESTSTONE").GetComponent<BoxCollider>().size = new Vector3(0f, 0f, 0f);

                yield break;
            }
            public IEnumerator sequencer(UpgradeSpellEvent tradeCardsData)
            {
                Singleton<ViewManager>.Instance.SwitchToView(View.Default);
                CustomTextDisplayerStuff.switchToSpeakerStyle(1);
                this.cardpickedfromdeck = new List<SelectableCard>();
                upgraded = false;
                if (SaveManager.saveFile.ascensionActive && MagnificusMod.Generation.challenges.Contains("FadingMox"))
                {
                    Singleton<MagnificusLifeManager>.Instance.playerLife = KayceeStorage.FleetingLife;
                }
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
                yield return new WaitForSeconds(0.52f);
                GameObject.Find("GameTable").transform.Find("Espeara").transform.localRotation = Quaternion.Euler(1, 270, 0);
                GameObject.Find("GameTable").transform.Find("Espeara").gameObject.AddComponent<SineWaveRotation>();
                GameObject.Find("GameTable").transform.Find("Espeara").gameObject.GetComponent<SineWaveRotation>().originalRotation = new Vector3(1, 270, 0);
                GameObject.Find("GameTable").transform.Find("Espeara").gameObject.GetComponent<SineWaveRotation>().xMagnitude = -2f;
                GameObject.Find("GameTable").transform.Find("Espeara").gameObject.GetComponent<SineWaveRotation>().speed = 1;
                switch (RunState.Run.regionTier)
                {
                    case 2:
                        if (!SavedVars.LearnedMechanics.Contains("beatamber") && !SavedVars.LearnedMechanics.Contains("amberf2"))
                        {
                            SavedVars.LearnedMechanics += "amberf2;";
                            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Oh.. Greetings... I don't believe we've been introduced..", -1f, 0.5f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("I've been force- er.. asked to train my spellcasting here.", -1f, 0.5f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Why don't you give me your [c:g1]favourite spell[c:]?", -1f, 0.5f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                        }
                        else if (!SavedVars.LearnedMechanics.Contains("beatamber") && SavedVars.LearnedMechanics.Contains("amberf2"))
                        {
                            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Hm? Oh, hello again.. We still haven't been formally introduced.", -1f, 0.5f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("I'll need one of your [c:g1]spells[c:] for my training..", -1f, 0.5f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                        }
                        else if (!SavedVars.LearnedMechanics.Contains("amberf2"))
                        {
                            SavedVars.LearnedMechanics += "amberf2;";
                            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Oh.. Hello there.", -1f, 0.5f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("The master asked me to practice my spellcasting..", -1f, 0.5f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Why don't you give me some of your [c:g1]spells[c:]?", -1f, 0.5f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                        }
                        else
                        {
                            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Oh.. Spellcasting. Right..", -1f, 0.5f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Give me your [c:g1]favourite spell[c:].", -1f, 0.5f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                        }
                        break;
                    case 3:
                        if (!SavedVars.LearnedMechanics.Contains("amberf3"))
                        {
                            SavedVars.LearnedMechanics += "amberf3;";
                            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("What? Oh.. This must be.. [c:g3]his[c:] area..", -1f, 0.5f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Well, anyway.. The master asked me to train my spellcasting.", -1f, 0.5f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Why don't you give me some of your [c:g1]spells[c:]?", -1f, 0.5f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                        }
                        else
                        {
                            if (Generation.challenges.Contains("MasterBosses"))
                            {
                                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Hmm..?", -1f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Goo, null, true);
                                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Here already? We haven't even battled..", -1f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Goo, null, true);
                                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Well anyways, just hand over a [c:g1]spell[c:].", -1f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Goo, null, true);
                            }
                            else
                            {
                                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Greetings..", -1f, 0.5f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Give me your [c:g1]favourite spell[c:].", -1f, 0.5f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                            }
                        }
                        break;
                    case 1:
                        if (!SavedVars.LearnedMechanics.Contains("amberf1"))
                        {
                            SavedVars.LearnedMechanics += "amberf1;";
                            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Eurgh.. This place is disgusting..", -1f, 0.5f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Seems like I'm forced to train spellcasting in here.", -1f, 0.5f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Give me a [c:g1]spell[c:] of yours, and make it quick.", -1f, 0.5f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                        }
                        else
                        {
                            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Greetings..", -1f, 0.5f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Give me one of your [c:g1]spells[c:]", -1f, 0.5f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                        }
                        break;
                }
                Singleton<ViewManager>.Instance.SwitchToView(View.MapDefault, false, true);
                yield return new WaitForSeconds(0.5f);
                this.card = 0;
                List<CardInfo> deck = new List<CardInfo>();
                foreach (CardInfo card in RunState.Run.playerDeck.Cards)
                {
                    deck.Add(card);
                }
                int modCount = 0;
                deck.RemoveAll((CardInfo x) => !x.HasTrait(Trait.EatsWarrens) || x.mods.Count > modCount || x.name == "mag_goldspell");
                int dength = deck.Count;
                if (dength > 0)
                {
                    GameObject theDeck = Singleton<DeckReviewSequencer>.Instance.gameObject;
                    theDeck.transform.parent = GameObject.Find("GameTable").transform;
                    theDeck.transform.localPosition = new Vector3(0, 5.01f, -2f);
                    theDeck.transform.localScale = new Vector3(1, 1, 1);
                    Singleton<MagnificusGameFlowManager>.Instance.StartCoroutine(Singleton<DeckReviewSequencer>.Instance.cardArray.SelectCardFrom(deck, null, new Action<SelectableCard>(this.upgradeSpell)));
                    for (int i = 0; i < theDeck.transform.childCount; i++)
                    {
                        this.cardpickedfromdeck.Add(theDeck.transform.GetChild(i).gameObject.GetComponent<SelectableCard>());
                    }
                }
                else
                {
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Oh.. You don't have any spells?", -1f, 0.5f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("I guess I could give you one of my upgraded ones.. Hopefully they're good.", -1f, 0.5f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    Singleton<ViewManager>.Instance.SwitchToView(View.Choices);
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
                        CardInfo spell = spellCards[selected];
                        CardModificationInfo upgradeSpell = new CardModificationInfo();
                        upgradeSpell.nameReplacement = "~" + spell.displayedName + "~";
                        upgradeSpell.healthAdjustment = 1;
                        spell.mods.Add(upgradeSpell);
                        selectedCards.Add(spell);
                        spellCards.Remove(spellCards[selected]);
                    }
                    yield return new WaitForSeconds(0.2f);
                    for (int i = 0; i < 3; i++)
                    {
                        float a = 1.5f;
                        a *= i;
                        yield return new WaitForSeconds(Time.deltaTime);
                        yield return new WaitForSeconds(Time.deltaTime);
                        GameObject gameObject = GameObject.Instantiate<GameObject>(Singleton<SelectableCardArray>.Instance.selectableCardPrefab);
                        gameObject.transform.SetParent(base.transform);
                        SelectableCard component = gameObject.GetComponent<SelectableCard>();
                        component.Anim.SetFaceDown(true);
                        component.Initialize(selectedCards[i], new Action<SelectableCard>(Singleton<SelectableCardArray>.Instance.OnCardSelected), null, false, new Action<SelectableCard>(Singleton<SelectableCardArray>.Instance.OnCardInspected));
                        component.SetEnabled(false);
                        component.Anim.PlayQuickRiffleSound();
                        component.Initialize(selectedCards[i], new Action<SelectableCard>(this.cardpickingupscropt), null, false, null);
                        yield return new WaitForSeconds(Time.deltaTime);
                        component.GetComponent<Collider>().enabled = true;
                        Singleton<SelectableCardArray>.Instance.displayedCards.Add(component);
                        component.Anim.SetFaceDown(true);
                        component.SetCardback(Tools.getImage("magcardback.png"));
                        yield return new WaitForSeconds(0.1f);
                        Singleton<SelectableCardArray>.Instance.TweenInCard(component.transform, new Vector3(-1.5f + a, 5.03f, -1.5f), 0, true);
                        yield return new WaitForSeconds(Time.deltaTime * 0f);
                        this.cardpickedfromdeck.Add(component);
                        yield return new WaitForSeconds(Time.deltaTime);
                        this.cd++;
                        gameObject = null;
                        component = null;
                    }
                }
                yield break;
            }
            public static IEnumerator NodeOutroSequence()
            {
                GameObject npc = GameObject.Find("Espeara");
                Tween.LocalPosition(npc.transform, new Vector3(0, -37f, 36f), 3.75f, 0.375f);
                Tween.Rotation(npc.transform, Quaternion.Euler(0, 0, 0), 4f, 0.375f);
                yield return new WaitForSeconds(4.5f);
                npc.SetActive(false);
                yield break;
            }

            public void cardpickingupscropt(SelectableCard component)
            {
                if (component.Anim.FaceDown)
                {
                    component.Anim.SetFaceDown(false);
                    if (!string.IsNullOrEmpty(component.Info.description) && !ProgressionData.IntroducedCard(component.Info))
                    {
                        ProgressionData.SetCardIntroduced(component.Info);
                    }
                }
                else
                {
                    upgraded = true;
                    RunState.Run.playerDeck.AddCard(component.Info);
                    cardpickedfromdeck.Remove(component);
                    foreach (SelectableCard component2 in cardpickedfromdeck)
                    {
                        if (component2 != component)
                        {
                            component2.ExitBoard(0.3f, new Vector3(0f, 0f, 6f));
                        }

                    }
                    base.StartCoroutine(tookCard(component));
                }

            }

            public void tookCardWingMan(SelectableCard component)
            {
                base.StartCoroutine(tookCard(component));
            }

            public IEnumerator tookCard(SelectableCard component)
            {
                if (!component.FaceDown)
                    if (!upgraded)
                    {
                        Destroy(GameObject.Find("TESTSTONE"));
                        component.ExitBoard(0.3f, new Vector3(0f, 0f, 6f));
                        yield return new WaitForSeconds(0.25f);
                        Singleton<ViewManager>.Instance.SwitchToView(View.MapDefault, false, true);
                        this.cardpickedfromdeck = new List<SelectableCard>();
                        List<CardInfo> deck = new List<CardInfo>();
                        foreach (CardInfo card in RunState.Run.playerDeck.Cards)
                        {
                            deck.Add(card);
                        }
                        deck.RemoveAll((CardInfo x) => !x.HasTrait(Trait.EatsWarrens) || x.mods.Count > 0);
                        GameObject theDeck = Singleton<DeckReviewSequencer>.Instance.gameObject;
                        theDeck.transform.parent = GameObject.Find("GameTable").transform;
                        theDeck.transform.localPosition = new Vector3(0, 5.01f, -2f);
                        theDeck.transform.localScale = new Vector3(1, 1, 1);
                        Singleton<MagnificusGameFlowManager>.Instance.StartCoroutine(Singleton<DeckReviewSequencer>.Instance.cardArray.SelectCardFrom(deck, null, new Action<SelectableCard>(this.upgradeSpell)));
                        for (int i = 0; i < theDeck.transform.childCount; i++)
                        {
                            this.cardpickedfromdeck.Add(theDeck.transform.GetChild(i).gameObject.GetComponent<SelectableCard>());
                        }
                        yield break;
                    }
                component.Anim.SetFaceDown(true);
                Tween.LocalPosition(component.transform, new Vector3(0, 5.65f, -2f), 0.1f, 0);
                yield return new WaitForSeconds(0.5f);
                Tween.LocalPosition(component.transform, new Vector3(0, 15f, 5f), 0.35f, 0);
                yield return new WaitForSeconds(0.36f);
                component.ExitBoard(0.3f, new Vector3(0f, 0f, -6f));
                Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, true);
                CustomTextDisplayerStuff.switchToSpeakerStyle(0);
                yield return NodeOutroSequence();
                bool flag3 = Singleton<GameFlowManager>.Instance != null;
                if (flag3)
                {
                    Singleton<GameFlowManager>.Instance.TransitionToGameState(GameState.Map, null);
                }
                SaveManager.SaveToFile(true);
                yield break;
            }

            public static bool upgraded = false;


            public int i = 0;

            public int card = 0;

            public int cd = 0;

            public int selectingoptions = 3;

            public List<SelectableCard> cardpicked = new List<SelectableCard>();

            public List<SelectableCard> cardpickedfromdeck = new List<SelectableCard>();

            public List<SelectableCard> created = new List<SelectableCard>();
        }

    }
}
