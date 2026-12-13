using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using APIPlugin;
using InscryptionAPI.Card;
using InscryptionCommunityPatch.Card;
using InscryptionAPI.Card;
using InscryptionCommunityPatch.Card;
using DiskCardGame;
using UnityEngine;
using SavedVars = MagnificusMod.SaveVariables;
using Pixelplacement;

namespace MagnificusMod
{
    public class CauldronNode {

        public class CauldronEvent : SpecialNodeData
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

            public string name = "cauldron";
        }

        public class cauldron : CardChoicesSequencer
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
                CustomTextDisplayerStuff.switchToSpeakerStyle(0);
                GameObject npc = GameObject.Find("LonelyMage");
                Tween.LocalScale(npc.transform.GetChild(2).GetChild(0).GetChild(0).GetChild(1).Find("LeftEye"), new Vector3(1, 1, 0), 3, 1f);
                Tween.LocalScale(npc.transform.GetChild(2).GetChild(0).GetChild(0).GetChild(2).Find("RightEye"), new Vector3(-1, 0, -1), 3, 1f);
                Tween.LocalPosition(npc.transform, new Vector3(0, -7, 15), 1, 4);

                for (int i = 0; i < 100; i++)
                {
                    npc.GetComponent<Animator>().speed = 1 - (i / 100f);
                    yield return new WaitForSeconds(0.01f);
                }
                yield return new WaitForSeconds(4.5f);
                CustomTextDisplayerStuff.switchToSpeakerStyle(0);
                npc.SetActive(false);

                Singleton<GameFlowManager>.Instance.TransitionToGameState(GameState.Map, null);

                GameObject.Destroy(GameObject.Find("EventCauldron"));
                yield break;
            }

            public void tradeCard(SelectableCard component)
            {
                Singleton<ViewManager>.Instance.SwitchToView(View.Default);
                component.ExitBoard(0.3f, new Vector3(0f, 0f, -6f));
                //potion.ExitBoard(0.3f, new Vector3(0f, 0f, -6f));
                RunState.Run.playerDeck.RemoveCard(component.Info);
                Tween.LocalPosition(Singleton<DeckSpellBook>.Instance.transform, new Vector3(0.75f, 5.65f, -7f), 0.55f, 0.35f, Tween.EaseInOut);
                base.StartCoroutine(this.NodeOutroSequence());
            }

            public void cardpickingupscropt(SelectableCard component)
            {
                if (doing) { return; }
                if (done)
                {
                    this.confirmStone.Exit();
                    Destroy(GameObject.Find("TESTSTONE"));


                    choice2.gameObject.GetComponent<SineWaveMovement>().enabled = false;
                    choice2.ExitBoard(0.3f, new Vector3(-1f, -1f, 6f));



                    base.StartCoroutine(this.NodeOutroSequence());
                }
                else
                {
                    cardsChosen = 0;
                    if (choice1 != null)
                    {
                        choice1.gameObject.GetComponent<SineWaveMovement>().enabled = false;
                        choice1.ExitBoard(0.3f, new Vector3(-1f, -1f, 6f));
                    }

                    choice2.gameObject.GetComponent<SineWaveMovement>().enabled = false;
                    choice2.ExitBoard(0.3f, new Vector3(-1f, -1f, 6f));

                    Destroy(GameObject.Find("TESTSTONE"));

                    int num = RunState.Run.playerDeck.Cards.Count;
                    Singleton<ViewManager>.Instance.SwitchToView(View.MapDefault, false, true);
                    base.StartCoroutine(spawnCards());
                }
            }

            //public SelectableCard potion;


            public IEnumerator spawnCards()
            {


                List<CardInfo> deck = new List<CardInfo>();

                string text = File.ReadAllText(SaveManager.SaveFolderPath + "MagnificusModSave.gwsave");
                string[] array3 = text.Split(new char[]
                {
                                    'R'
                });
                array3 = array3[1].Split(new char[]
                {
                                    ','
                });
                for (int j = 0; j < int.Parse(array3[0]); j++)
                {
                    CardInfo cardByName = CardLoader.GetCardByName("MoxRuby");
                    deck.Add(cardByName);
                }
                for (int k = 0; k < int.Parse(array3[1]); k++)
                {
                    CardInfo cardByName2 = CardLoader.GetCardByName("MoxEmerald");
                    deck.Add(cardByName2);
                }
                for (int l = 0; l < int.Parse(array3[2]); l++)
                {
                    CardInfo cardByName3 = CardLoader.GetCardByName("MoxSapphire");
                    deck.Add(cardByName3);
                }

                deck.RemoveAll((CardInfo x) => x.Abilities.Count > 1);

                Tween.LocalPosition(GameObject.Find("EventCauldron").transform, new Vector3(0, 5.88f, 2.5f), 0.5f, 0);

                GameObject theDeck = Singleton<DeckReviewSequencer>.Instance.gameObject;
                theDeck.transform.parent = GameObject.Find("GameTable").transform;
                theDeck.transform.localPosition = new Vector3(0, 5.01f, -1f);
                theDeck.transform.localScale = new Vector3(1, 1, 1);
                Singleton<DeckReviewSequencer>.Instance.cardArray.InitializeGamepadGrid();
                yield return Singleton<DeckReviewSequencer>.Instance.cardArray.SpawnAndPlaceCards(deck, null, 2, false, true);
                yield return new WaitForSeconds(0.15f);
                Singleton<DeckReviewSequencer>.Instance.cardArray.SetCardsEnabled(true);
                Singleton<DeckReviewSequencer>.Instance.cardArray.selectedCard = null;
                for (int i = 0; i < theDeck.transform.childCount; i++)
                {
                    this.cardpickedfromdeck.Add(theDeck.transform.GetChild(i).gameObject.GetComponent<SelectableCard>());
                    theDeck.transform.GetChild(i).gameObject.GetComponent<SelectableCard>().CursorEntered = null;
                }
                yield return new WaitUntil(() => Singleton<DeckReviewSequencer>.Instance.cardArray.selectedCard != null);
                if (Singleton<DeckReviewSequencer>.Instance.cardArray.selectedCard != null)
                {
                    Singleton<DeckReviewSequencer>.Instance.cardArray.displayedCards.Remove(Singleton<DeckReviewSequencer>.Instance.cardArray.selectedCard);
                    Singleton<DeckReviewSequencer>.Instance.cardArray.selectedCard.SetLocalPosition(Vector3.zero, 30f, false);
                }
                if (Singleton<DeckReviewSequencer>.Instance.cardArray.selectedCard != null)
                {
                    deck.Remove(Singleton<DeckReviewSequencer>.Instance.cardArray.selectedCard.Info);
                    new Action<SelectableCard>(this.removeselectablecardfromdeck)(Singleton<DeckReviewSequencer>.Instance.cardArray.selectedCard);
                }
                Singleton<DeckReviewSequencer>.Instance.cardArray.selectedCard = null;
                for (int i = 0; i < theDeck.transform.childCount; i++)
                {
                    theDeck.transform.GetChild(i).gameObject.GetComponent<SelectableCard>().CursorEntered = null;
                }
                yield return new WaitUntil(() => Singleton<DeckReviewSequencer>.Instance.cardArray.selectedCard != null);
                Singleton<DeckReviewSequencer>.Instance.cardArray.SetCardsEnabled(false);
                if (Singleton<DeckReviewSequencer>.Instance.cardArray.selectedCard != null)
                {
                    Singleton<DeckReviewSequencer>.Instance.cardArray.displayedCards.Remove(Singleton<DeckReviewSequencer>.Instance.cardArray.selectedCard);
                    Singleton<DeckReviewSequencer>.Instance.cardArray.selectedCard.SetLocalPosition(Vector3.zero, 30f, false);
                }
                yield return Singleton<DeckReviewSequencer>.Instance.cardArray.CleanUpCards();
                if (Singleton<DeckReviewSequencer>.Instance.cardArray.selectedCard != null)
                {
                    deck.Remove(Singleton<DeckReviewSequencer>.Instance.cardArray.selectedCard.Info);
                    new Action<SelectableCard>(this.removeselectablecardfromdeck)(Singleton<DeckReviewSequencer>.Instance.cardArray.selectedCard);
                }
                yield break;
            }

            public static SelectableCard choice1;
            public static SelectableCard choice2;

            public IEnumerator removeselectablecardfromdeckie(SelectableCard component, bool run)
            {
                if (cardsChosen < 1)
                {
                    cardsChosen++;
                    choice1 = component;
                    component.gameObject.GetComponent<BoxCollider>().size = new Vector3(0, 0, 0);
                    Tween.LocalPosition(component.transform, new Vector3(0, 2.6f, 1), 0.25f, 0);
                    yield return new WaitForSeconds(0.25f);
                    Tween.Rotation(component.transform, Quaternion.Euler(0, 0, 0), 0.15f, 0);
                    yield return new WaitForSeconds(0.15f);
                    Tween.LocalPosition(component.transform, new Vector3(0, 2.6f, 3.75f), 0.25f, 0);
                    yield return new WaitForSeconds(0.25f);
                    Tween.LocalScale(component.transform, new Vector3(0.75f, 0.75f, 0.75f), 0.1f, 0.1f);
                    Tween.LocalPosition(component.transform, new Vector3(0, 0f, 3.75f), 0.15f, 0);
                    yield return new WaitForSeconds(0.25f);
                    component.transform.parent = GameObject.Find("EventCauldron").transform;
                    Tween.LocalPosition(component.transform, new Vector3(-0.26f, 1f, -0.28f), 0.35f, 0);
                    component.transform.rotation = Quaternion.Euler(10, 22.5f, 357.25f);
                    yield return new WaitForSeconds(0.35f);
                    component.gameObject.AddComponent<SineWaveMovement>().originalPosition = new Vector3(-0.26f, 0.8f, -0.28f);
                    component.gameObject.GetComponent<SineWaveMovement>().speed = 0.5f;
                    component.gameObject.GetComponent<SineWaveMovement>().yMagnitude = 0.2f;
                    yield break;
                }
                else
                {
                    choice2 = component;
                    Tween.LocalPosition(component.transform, new Vector3(0, 2.6f, 1), 0.25f, 0);
                    yield return new WaitForSeconds(0.25f);
                    Tween.Rotation(component.transform, Quaternion.Euler(0, 0, 0), 0.15f, 0);
                    yield return new WaitForSeconds(0.15f);
                    Tween.LocalPosition(component.transform, new Vector3(0, 2.6f, 3.75f), 0.25f, 0);
                    yield return new WaitForSeconds(0.25f);
                    Tween.LocalScale(component.transform, new Vector3(0.75f, 0.75f, 0.75f), 0.1f, 0.1f);
                    Tween.LocalPosition(component.transform, new Vector3(0, 0f, 3.75f), 0.15f, 0);
                    yield return new WaitForSeconds(0.25f);
                    component.transform.parent = GameObject.Find("EventCauldron").transform;
                    Tween.LocalPosition(component.transform, new Vector3(0.14f, 1.13f, 0.25f), 0.25f, 0);
                    component.transform.rotation = Quaternion.Euler(9.9f, 337.5f, 356.1f);
                    yield return new WaitForSeconds(0.25f);
                    component.gameObject.AddComponent<SineWaveMovement>().originalPosition = new Vector3(0.14f, 0.93f, 0.25f);
                    component.gameObject.GetComponent<SineWaveMovement>().speed = 0.5f;
                    component.gameObject.GetComponent<SineWaveMovement>().yMagnitude = 0.2f;
                    Tween.LocalPosition(GameObject.Find("EventCauldron").transform, new Vector3(0f, 5.88f, -0.5f), 0.75f, 0);
                    component.gameObject.GetComponent<BoxCollider>().enabled = true;
                    component.Initialize(component.Info, new Action<SelectableCard>(this.cardpickingupscropt), null, false, null);
                }
                GameObject.Instantiate(Resources.Load("prefabs\\specialnodesequences\\ConfirmStoneButton")).name = "TESTSTONE";
                GameObject.Find("TESTSTONE").AddComponent<BoxCollider>().size = new Vector3(1.4f, 0.2f, 2.1f);
                this.confirmStone = GameObject.Find("TESTSTONE").GetComponentInChildren<ConfirmStoneButton>();
                GameObject.Find("TESTSTONE").transform.Find("Anim").Find("model").Find("ConfirmButton").Find("Quad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Tools.getImage("wand_button.png");
                GameObject.Find("TESTSTONE").transform.parent = GameObject.Find("GameTable").transform;
                Tween.LocalPosition(GameObject.Find("TESTSTONE").transform, new Vector3(0, 5.03f, -2.6f), 0.15f, 0.1f, null, Tween.LoopType.None, null, null, true);
                this.confirmStone.Enter();
                yield return this.confirmStone.WaitUntilConfirmation();
                component.gameObject.GetComponent<BoxCollider>().enabled = false;
                choice1.gameObject.GetComponent<SineWaveMovement>().enabled = false;
                Tween.LocalPosition(choice1.transform, new Vector3(-0.26f, -0.25f, -0.28f), 0.3f, 0);
                choice2.gameObject.GetComponent<SineWaveMovement>().enabled = false;
                Tween.LocalPosition(choice2.transform, new Vector3(0.14f, -0.25f, 0.25f), 0.3f, 0);
                yield return new WaitForSeconds(0.3f);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("NOW ITS TIME FOR ME TO PRACTICE MY MIXING MAGICKS!!", -0.5f, 0f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);

                Tween.LocalRotation(GameObject.Find("EventCauldron").transform, Quaternion.Euler(0, 180, 10), 0.2f, 0);
                Tween.Shake(GameObject.Find("EventCauldron").transform, GameObject.Find("EventCauldron").transform.localPosition, new Vector3(0.3f, 0f, 0.25f), 1.5f, 0.1f);
                AudioController.Instance.PlaySound2D("card_attack_creature", MixerGroup.None, 0.5f, 0f, null, null, null, null, false);
                AudioController.Instance.PlaySound2D("card_attack_damage", MixerGroup.None, 0.5f, 0f, null, null, null, null, false);
                yield return new WaitForSeconds(0.5f);
                AudioController.Instance.PlaySound2D("sacrifice_mark", MixerGroup.None, 0.5f, 0f, null, null, null, null, false);
                AudioController.Instance.PlaySound2D("card_attack_directly", MixerGroup.None, 0.5f, 0f, null, null, null, null, false);
                yield return new WaitForSeconds(0.5f);
                AudioController.Instance.PlaySound2D("wizard_projectileimpact", MixerGroup.None, 0.5f, 0f, null, null, null, null, false);
                Tween.LocalRotation(GameObject.Find("EventCauldron").transform, Quaternion.Euler(0, 180, 350), 0.2f, 0);
                Tween.Shake(GameObject.Find("EventCauldron").transform, GameObject.Find("EventCauldron").transform.localPosition, new Vector3(0.25f, 0f, 0.3f), 1.5f, 0.1f);
                yield return new WaitForSeconds(0.3f);
                AudioController.Instance.PlaySound2D("camera_pickup", MixerGroup.None, 0.5f, 0f, null, null, null, null, false);
                yield return new WaitForSeconds(0.3f);
                AudioController.Instance.PlaySound2D("giant_arm_retracting", MixerGroup.None, 0.5f, 0f, null, null, null, null, false);
                yield return new WaitForSeconds(0.4f);
                AudioController.Instance.PlaySound2D("wizard_cast", MixerGroup.None, 0.5f, 0f, null, null, null, null, false);
                yield return new WaitForSeconds(0.3f);
                AudioController.Instance.PlaySound2D("dueldisk_card_played", MixerGroup.None, 0.5f, 0f, null, null, null, null, false);
                yield return new WaitForSeconds(0.3f);
                Tween.LocalRotation(GameObject.Find("EventCauldron").transform, Quaternion.Euler(0, 180, 0), 0.2f, 0);
                yield return new WaitForSeconds(0.6f);
                Tween.LocalPosition(component.transform, new Vector3(0, -0.25f, 0.15f), 0.1f, 0);
                Tween.LocalRotation(component.transform, Quaternion.Euler(0, 180, 0), 0.1f, 0);

                if (choice2.Info.HasAbility(Ability.GainGemOrange)) { MagCurrentNode.editSideDeck(-1, 0, 0); }
                else if (choice2.Info.HasAbility(Ability.GainGemGreen)) { MagCurrentNode.editSideDeck(0, -1, 0); }
                else if (choice2.Info.HasAbility(Ability.GainGemBlue)) { MagCurrentNode.editSideDeck(0, 0, -1); }

                File.WriteAllText(SaveManager.SaveFolderPath + "MagnificusModSave.gwsave", SaveManager.ToJSON(MagCurrentNode.GetNodeStuff(false, true)));

                CardInfo potion = CardLoader.GetCardByName(choice1.Info.name);
                CardModificationInfo potionMod = new CardModificationInfo();

                string nameReplacement = "";

                if (choice1.Info.HasAbility(Ability.GainGemGreen) || choice2.Info.HasAbility(Ability.GainGemGreen) && (choice1.Info.HasAbility(Ability.GainGemOrange) || choice2.Info.HasAbility(Ability.GainGemOrange))) { nameReplacement = "Goranj"; }
                if (choice1.Info.HasAbility(Ability.GainGemOrange) || choice2.Info.HasAbility(Ability.GainGemOrange) && (choice1.Info.HasAbility(Ability.GainGemBlue) || choice2.Info.HasAbility(Ability.GainGemBlue))) { nameReplacement = "Orlu"; }
                if (choice1.Info.HasAbility(Ability.GainGemBlue) || choice2.Info.HasAbility(Ability.GainGemBlue) && (choice1.Info.HasAbility(Ability.GainGemGreen) || choice2.Info.HasAbility(Ability.GainGemGreen))) { nameReplacement = "Bleene"; }

                if (choice1.Info.name == choice2.Info.name)
                    nameReplacement = choice1.Info.DisplayedNameEnglish.Split(' ')[0];

                potionMod.nameReplacement = nameReplacement + " Mix";
                potionMod.abilities = choice2.Info.abilities;
                component.SetInfo(potion);
                component.Info.mods.Add(potionMod);
                component.Info.SetPortrait(MagCurrentNode.getMixPortrait(nameReplacement));
                component.RenderCard();


                int amts = 0;
                foreach (string modName in SaveManager.saveFile.grimoraData.deck.cardIdModInfos.Keys)
                {
                    if (modName == choice1.Info.name)
                        amts++;
                }
                SaveManager.saveFile.grimoraData.deck.cardIdModInfos[choice1.Info.name + "#" + amts] = new List<CardModificationInfo>() { potionMod }; // Shitty hack but I dont know where else to store this information without it being needlessly complex

                GameObject.Destroy(choice1.gameObject);

                Tween.LocalPosition(component.transform, new Vector3(0, 2.2f, 0.15f), 0.5f, 0);
                Singleton<ViewManager>.Instance.SwitchToView(View.Default);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("IT IS DONE!!! GO TAKE IT!!", -0.5f, 0f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                if (!SavedVars.LearnedMechanics.Contains("stimmyf3n;"))
                {
                    SavedVars.LearnedMechanics += "stimmyf3n;";
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("GO!!", -0.5f, 0f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("[c:g2]GET OUT OF HERE!![c:]", -0.5f, 0f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                }
                CustomTextDisplayerStuff.switchToSpeakerStyle(0);
                done = true;
                component.gameObject.GetComponent<BoxCollider>().enabled = true;
                yield break;
            }

            public IEnumerator sequencer(CauldronEvent tradeCardsData)
            {
                doing = false;
                done = false;
                if (SaveManager.saveFile.ascensionActive && MagnificusMod.Generation.challenges.Contains("FadingMox"))
                {
                    Singleton<MagnificusLifeManager>.Instance.playerLife = KayceeStorage.FleetingLife;
                }
                GameObject cauldron = Instantiate(GameObject.Find("cauldron"));
                cauldron.name = "EventCauldron";
                cauldron.transform.localScale = new Vector3(0.75f, 0.75f, 0.75f);
                cauldron.transform.parent = GameObject.Find("GameTable").transform;
                cauldron.transform.localPosition = new Vector3(0, 5.88f, 0);
                cauldron.transform.localRotation = Quaternion.Euler(0, 180, 0);
                Singleton<ViewManager>.Instance.SwitchToView(View.Default);
                yield return new WaitForSeconds(1.55f);
                CustomTextDisplayerStuff.switchToSpeakerStyle(2);
                Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, true);
                GameObject.Find("GameTable").transform.Find("LonelyMage").transform.localPosition = new Vector3(0f, 1f, 7.5f);
                GameObject.Find("GameTable").transform.Find("LonelyMage").gameObject.SetActive(true);
                GameObject.Find("GameTable").transform.Find("LonelyMage").transform.GetChild(2).GetChild(0).GetChild(0).GetChild(1).Find("LeftEye").localScale = new Vector3(1, 1, 1);
                GameObject.Find("GameTable").transform.Find("LonelyMage").transform.GetChild(2).GetChild(0).GetChild(0).GetChild(2).Find("RightEye").localScale = new Vector3(-1, -1, -1);
                GameObject.Find("GameTable").transform.Find("LonelyMage").GetComponent<Animator>().speed = 1;

                yield return new WaitForSeconds(2f);

                if (RunState.Run.regionTier == 3)
                {
                    if (!SavedVars.LearnedMechanics.Contains("stimmyf3n"))
                    {
                        yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("W-What? Am I finally free?", -0.5f, 0f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                        yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("A break from that endless darkness?", -1f, 0f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                        yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Nevermind.. It's just alchemy..", -1f, 0f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                        yield return new WaitForSeconds(0.26f);
                        if (SavedVars.LearnedMechanics.Contains("beatlonely"))
                        { yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Oh, Hi Challenger!!", -1f, 0f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null); }
                        else { yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Wow, someone new!!", -1f, 0f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null); }
                        yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Just give me two mox cards of yours and we'll mix them together!!", -1f, 0f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                        yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Come on!! It will be fun!!", -1f, 0f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                        yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("And stimulating..", -1f, 0f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                        yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("So stimulating", -1f, 0f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    }
                    else
                    {
                        yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Hello there challenger!!", -1f, 0f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                        yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("You know how this works now", -1f, 0f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                        yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Just give me two mox and we'll mix em together!!", -1f, 0f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    }
                }
                else
                {
                    if (!SavedVars.LearnedMechanics.Contains("stimmyf2n"))
                    {
                        yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Woah.. What.. Is this place?", -0.5f, 0f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                        yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("So bright..", -1f, 0f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                        yield return new WaitForSeconds(0.26f);
                        yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Oh, Hi there!!", -1f, 0f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                        yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Let's make some mox mixes!!", -1f, 0f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                        yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Just hand over two mox cards and we'll be done with it..", -1f, 0f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                        yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Come on!! It will be fun!!", -1f, 0f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                        SavedVars.LearnedMechanics += "stimmyf2n;";
                    }
                    else
                    {
                        yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Hello there challenger!!", -1f, 0f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                        yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("You know how this works now", -1f, 0f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                        yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Just give me two mox and we'll mix em together!!", -1f, 0f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    }
                }
                yield return new WaitForSeconds(1f);
                Singleton<ViewManager>.Instance.SwitchToView(View.MapDefault, false, true);
                yield return new WaitForSeconds(0.5f);
                cardsChosen = 0;
                yield return this.spawnCards();
                yield break;
            }

            public int cardsChosen = 0;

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
