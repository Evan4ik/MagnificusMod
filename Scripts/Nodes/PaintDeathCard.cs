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
using MagSave = MagnificusMod.MagCurrentNode;
using Random = UnityEngine.Random;

namespace MagnificusMod
{
    public class PaintDeathCard {

        public class DeathCardEvent : SpecialNodeData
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

            public string name = "paintdeathcard";
        }

        public class paintdeathcard : CardChoicesSequencer
        {

            public ConfirmStoneButton confirmStone { get; set; }

            public ConfirmStoneButton confirmStoneTwo { get; set; }

            public string sacrificingWho = "idk";

            public bool doneSacrifice = false;
            public void imbueStats(SelectableCard card)
            {
                SelectableCard component = GameObject.Find("DeathCard").GetComponent<SelectableCard>();
                component.SetInfo(CardLoader.GetCardByName("mag_deathcardbase"));
                component.gameObject.name = "DeathCard";
                CardModificationInfo statsMod = new CardModificationInfo();
                component.Info.mods.Add(statsMod);
                component.Info.mods[0].attackAdjustment = card.Info.Attack;
                component.Info.mods[0].healthAdjustment = card.Info.Health;
                component.renderInfo.attack = card.Info.Attack;
                component.renderInfo.health = card.Info.Health;
                component.renderInfo.hiddenAttack = false;
                component.renderInfo.hiddenHealth = false;
                component.renderInfo.healthTextColor = new Color(0, 0, 0, 1);
                component.RenderCard();
                card.gameObject.GetComponent<BoxCollider>().size = new Vector3(0, 0, 0);
                card.gameObject.GetComponent<SineWaveMovement>().enabled = false;
                AudioController.Instance.PlaySound2D("magnificus_brush_splatter_color", MixerGroup.None, 0.5f, 0f, null, null, null, null, false);
                card.SetCardback(Tools.getImage("magcardback.png"));
                card.Anim.PlayTransformAnimation();
                statCard = card.Info;
                SaveManager.SaveToFile();
                base.StartCoroutine(startSigilCards(card.Info));
                base.StartCoroutine(clearCrads(card));
            }

            public void imbueSigils(SelectableCard card)
            {
                SelectableCard component = GameObject.Find("DeathCard").GetComponent<SelectableCard>();
                foreach (Ability ability in card.Info.abilities)
                {
                    component.Info.abilities.Add(ability);
                }
                foreach (Ability modability in card.Info.ModAbilities)
                {
                    component.Info.mods[0].abilities.Add(modability);
                }
                component.renderInfo.temporaryMods.Add(component.Info.mods[0]);
                component.RenderCard();
                AudioController.Instance.PlaySound2D("magnificus_brush_splatter_color", MixerGroup.None, 0.5f, 0f, null, null, null, null, false);
                card.SetCardback(Tools.getImage("magcardback.png"));
                card.Anim.PlayTransformAnimation();
                SaveManager.SaveToFile();
                base.StartCoroutine(clearCrads(card));
                base.StartCoroutine(this.namingSequence());
            }

            public IEnumerator namingSequence()
            {
                yield return new WaitForSeconds(1f);
                Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, true);
                yield return new WaitForSeconds(0.65f);
                Tween.Position(GameObject.Find("Player").transform, new Vector3(61.75f, 9.5f, -65), 0.7f, 0);
                Tween.LocalRotation(GameObject.Find("MagnificusAnim").transform, Quaternion.Euler(0, 320, 0), 1f, 0.5f);
                yield return new WaitForSeconds(0.7f);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("You have the honours of naming it.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                GameObject keyBoard = new GameObject("keyboar");
                keyBoard.AddComponent<KeyboardInputHandler>().maxInputLength = 16;
                keyBoard.GetComponent<KeyboardInputHandler>().allowPasteClipboard = false;
                keyboardInput = keyBoard.GetComponent<KeyboardInputHandler>();
                yield return this.EnterNameForCard(GameObject.Find("DeathCard").GetComponent<SelectableCard>(), GameObject.Find("DeathCard").GetComponent<SelectableCard>().Info.mods[0]);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Finished?", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("The [c:g1]cost[c:] and [c:g2]portrait[c:] I will handle myself..", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                Tween.Position(GameObject.Find("Player").transform, new Vector3(80f, 9.5f, -65), 1f, 0);
                Tween.Position(GameObject.Find("easel(Clone)").transform, new Vector3(80.575f, 11f, -93f), 0.75f, 0.5f);
                Tween.LocalRotation(GameObject.Find("easel(Clone)").transform, Quaternion.Euler(0, 210, 0), 1f, 0.5f);
                Tween.LocalRotation(GameObject.Find("MagnificusAnim").transform, Quaternion.Euler(0, 180, 0), 1f, 0.5f);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("It was nice meeting you, my student.", -1.5f, 0.5f, Emotion.Quiet, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("But this is where we say farewell..", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Just hold still for a second.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                MagnificusAnimationController magnificusAnimationController = GameObject.Find("MagnificusAnim").GetComponent<MagnificusAnimationController>();

                List<GemType> possibleGemTypes = new List<GemType> { GemType.Green };
                foreach (CardInfo card in RunState.Run.playerDeck.Cards)
                {
                    if (card.gemsCost.Count > 0)
                    {
                        possibleGemTypes.Add(card.gemsCost[0]);
                    }
                }
                SelectableCard component = GameObject.Find("DeathCard").GetComponent<SelectableCard>();
                component.Info.mods[0].addGemCost = new List<GemType> { possibleGemTypes[UnityEngine.Random.RandomRangeInt(0, possibleGemTypes.Count)] };
                component.Info.mods[0].buildACardPortraitInfo = new BuildACardPortraitInfo();
                component.Info.mods[0].buildACardPortraitInfo.spriteIndices = new int[3];
                component.Info.mods[0].buildACardPortraitInfo.spriteIndices[0] = ((int)RunState.Run.playerAvatarHead);
                component.Info.mods[0].buildACardPortraitInfo.spriteIndices[1] = ((int)RunState.Run.playerAvatarBody);
                component.Info.mods[0].buildACardPortraitInfo.spriteIndices[2] = ((int)RunState.Run.playerAvatarArms);
                component.Info.mods[0].decalIds.Add("MAGNIFICUSDEATHCARD");
                SaveManager.saveFile.part3Data.bountyHunterMods.Add(component.Info.mods[0]);
                if (!SavedVars.LearnedMechanics.Contains("died"))
                {
                    SavedVars.LearnedMechanics += "died;";
                }
                SaveManager.SaveToFile();
                yield return new WaitForSeconds(1.5f);
                magnificusAnimationController.SetHeadTrigger("brush_vertical_1");
                AudioController.Instance.PlaySound2D("magnificus_brush_splatter_color", MixerGroup.None, 0.125f, 0f, null, null, null, null, false);
                yield return new WaitForSeconds(1.25f);
                magnificusAnimationController.SetHeadTrigger("brush_vertical_2");
                AudioController.Instance.PlaySound2D("magnificus_brush_splatter_bleach", MixerGroup.None, 0.125f, 0f, null, null, null, null, false);
                yield return new WaitForSeconds(1.25f);
                magnificusAnimationController.SetHeadTrigger("brush_vertical_3");
                AudioController.Instance.PlaySound2D("magnificus_brush_splatter_color", MixerGroup.None, 0.125f, 0f, null, null, null, null, false);
                yield return new WaitForSeconds(1.25f);
                magnificusAnimationController.SetHeadTrigger("brush_vertical_4");
                AudioController.Instance.PlaySound2D("magnificus_brush_splatter_bleach", MixerGroup.None, 0.15f, 0f, null, null, null, null, false);
                yield return new WaitForSeconds(0.75f);
                magnificusAnimationController.SetHeadTrigger("brush_vertical_1");
                AudioController.Instance.PlaySound2D("magnificus_brush_splatter_bleach", MixerGroup.None, 0.15f, 0f, null, null, null, null, false);
                yield return new WaitForSeconds(0.75f);
                magnificusAnimationController.SetHeadTrigger("brush_vertical_2");
                AudioController.Instance.PlaySound2D("magnificus_brush_splatter_color", MixerGroup.None, 0.15f, 0f, null, null, null, null, false);
                yield return new WaitForSeconds(1.5f);
                magnificusAnimationController.SetHeadTrigger("brush_vertical_3");
                AudioController.Instance.PlaySound2D("magnificus_brush_splatter_color", MixerGroup.None, 0.15f, 0f, null, null, null, null, false);
                File.WriteAllText(SaveManager.SaveFolderPath + "MagnificusModSave.gwsave", SaveManager.ToJSON(MagSave.GetNodeStuff(true, true)));
                AudioController.Instance.StopAllLoops();
                Singleton<InteractionCursor>.Instance.SetHidden(true);
                Singleton<UIManager>.Instance.Effects.GetEffect<ScreenColorEffect>().SetColor(GameColors.Instance.nearBlack);
                Singleton<UIManager>.Instance.Effects.GetEffect<ScreenColorEffect>().SetIntensity(1f, float.MaxValue);
                yield return new WaitForSeconds(0.9f);
                Generation.ResetMagRun();
                yield break;
            }

            private KeyboardInputHandler keyboardInput = new KeyboardInputHandler();

            private IEnumerator EnterNameForCard(SelectableCard card, CardModificationInfo mod)
            {
                keyboardInput = keyboardInput.GetComponent<KeyboardInputHandler>();
                while (!this.keyboardInput.EnteredInput)
                {
                    string b = this.keyboardInput.KeyboardInput;
                    if (mod.nameReplacement != b)
                    {
                        AudioController.Instance.PlaySound3D("map_pen", MixerGroup.ExplorationSFX, card.transform.position, 0.6f, 0.5f, new AudioParams.Pitch(AudioParams.Pitch.Variation.VerySmall), null, new AudioParams.Randomization(true), null, false);
                    }
                    RunState.Run.deathcardName = (mod.nameReplacement = this.keyboardInput.KeyboardInput);
                    yield return this.RenderCardWithName(card, mod, Mathf.Sin(Time.time * 10f) > 0f);
                }
                base.StartCoroutine(this.RenderCardWithName(card, mod, false));
                yield break;
            }

            private IEnumerator RenderCardWithName(SelectableCard card, CardModificationInfo mod, bool withIBeam)
            {
                string str = withIBeam ? "I" : "<color=#00000000>I</color>";
                string preRenderName = mod.nameReplacement;
                mod.nameReplacement += str;
                card.RenderCard();
                card.SetInteractionEnabled(false);
                yield return new WaitForEndOfFrame();
                yield return new WaitForEndOfFrame();
                yield return new WaitForEndOfFrame();
                mod.nameReplacement = preRenderName;
                yield break;
            }

            public IEnumerator startSigilCards(CardInfo exclude)
            {
                yield return new WaitForSeconds(1f);
                List<CardInfo> deck = new List<CardInfo>();
                foreach (CardInfo card in RunState.Run.playerDeck.Cards)
                {
                    if (card != statCard)
                    {
                        deck.Add(card);
                    }
                }
                deck.RemoveAll((CardInfo x) => x.HasTrait(Trait.EatsWarrens) || x.name.Contains("edaxio"));
                cardChoice = new List<SelectableCard>();
                for (int i = 0; i < 3; i++)
                {
                    GameObject cardObject = GameObject.Instantiate<GameObject>(Singleton<SelectableCardArray>.Instance.selectableCardPrefab);
                    cardObject.transform.SetParent(base.transform);
                    SelectableCard component2 = cardObject.GetComponent<SelectableCard>();
                    int rand = UnityEngine.Random.RandomRangeInt(0, deck.Count);

                    component2.Initialize(deck[rand], new Action<SelectableCard>(Singleton<SelectableCardArray>.Instance.OnCardSelected), null, false, new Action<SelectableCard>(Singleton<SelectableCardArray>.Instance.OnCardInspected));
                    component2.SetEnabled(false);
                    Singleton<SelectableCardArray>.Instance.displayedCards.Add(component2);
                    Singleton<SelectableCardArray>.Instance.TweenInCard(component2.transform, new Vector3(-1.8f + (1.8f * i), 5.1f, -2.9f), 0f, false);
                    component2.transform.localRotation = Quaternion.Euler(90, 0, 0);
                    if (i == 0) { component2.transform.localRotation = Quaternion.Euler(90, 15, 0); }
                    else if (i == 2) { component2.transform.localRotation = Quaternion.Euler(90, -15, 0); }
                    component2.Anim.PlayQuickRiffleSound();
                    component2.Initialize(deck[rand], new Action<SelectableCard>(this.imbueSigils), null, false, null);
                    component2.GetComponent<Collider>().enabled = true;
                    cardChoice.Add(component2);
                    deck.RemoveAt(rand);
                    yield return new WaitForSeconds(0.1f);
                    component2.gameObject.AddComponent<SineWaveMovement>().originalPosition = new Vector3(-1.8f + (1.8f * i), 3.6f, -2.9f);
                    component2.gameObject.GetComponent<SineWaveMovement>().yMagnitude = 0.2f;
                    component2.gameObject.GetComponent<SineWaveMovement>().speed = 0.1f;
                }
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("The [c:g1]sigils[c:].", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);

                yield break;
            }

            public void cardpickingupscropt(SelectableCard component)
            {
                component.ExitBoard(0.3f, new Vector3(-1f, -1f, 6f));
                Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, true);
                //base.StartCoroutine(LeshyAnimationController.Instance.TakeOffMask());
                bool flag3 = Singleton<GameFlowManager>.Instance != null;

            }

            public void ApplyMod(CardInfo card, int attack, int health, Ability modAbility, bool nullify = false)
            {
                CardModificationInfo cardModificationInfo = new CardModificationInfo();
                cardModificationInfo.healthAdjustment = health;
                cardModificationInfo.attackAdjustment = attack;
                cardModificationInfo.abilities.Add(modAbility);
                if (nullify)
                {
                    cardModificationInfo.nullifyGemsCost = true;
                    cardModificationInfo.bloodCostAdjustment = -card.BloodCost;
                }
                RunState.Run.playerDeck.ModifyCard(card, cardModificationInfo);
            }


            public IEnumerator imbueStatsie(SelectableCard component)
            {
                GameObject fireSlot = GameObject.Find("enchantmentSlot");
                this.cardpickedfromdeck.Remove(component);
                this.cd = 0;
                Tween.LocalPosition(fireSlot.transform, new Vector3(0.32f, 5, -0.75f), 0.2f, 0.2f, null, Tween.LoopType.None, null, null, true);
                Tween.LocalPosition(GameObject.Find("TBruins").transform, new Vector3(-0.2195F, 0, -3f), 0.2f, 0.2f, null, Tween.LoopType.None, null, null, true);
                Tween.LocalPosition(component.transform, new Vector3(0.3f, 0.01f, 0.25f), 0.4f, 0.2f, null, Tween.LoopType.None, null, null, true);
                yield return new WaitForSeconds(0.2f);
                yield break;
            }

            public IEnumerator sequencer(DeathCardEvent tradeCardsData)
            {
                AudioController.Instance.Start();
                doneSacrifice = false;
                sacValue = 1;
                Singleton<ViewManager>.Instance.SwitchToView(View.Choices, false, true);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("I will base it off of cards in your deck.", -2.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("First, the stats.", -2.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);

                yield return new WaitForSeconds(1.25f);
                this.card = 0;
                List<CardInfo> deck = new List<CardInfo>();
                foreach (CardInfo card in RunState.Run.playerDeck.Cards)
                {
                    deck.Add(card);
                }
                deck.RemoveAll((CardInfo x) => x.HasTrait(Trait.EatsWarrens));
                for (int i = 0; i < 3; i++)
                {
                    GameObject cardObject = GameObject.Instantiate<GameObject>(Singleton<SelectableCardArray>.Instance.selectableCardPrefab);
                    cardObject.transform.SetParent(base.transform);
                    SelectableCard component2 = cardObject.GetComponent<SelectableCard>();
                    int rand = UnityEngine.Random.RandomRangeInt(0, deck.Count);

                    component2.Initialize(deck[rand], new Action<SelectableCard>(Singleton<SelectableCardArray>.Instance.OnCardSelected), null, false, new Action<SelectableCard>(Singleton<SelectableCardArray>.Instance.OnCardInspected));
                    component2.SetEnabled(false);
                    Singleton<SelectableCardArray>.Instance.displayedCards.Add(component2);
                    Singleton<SelectableCardArray>.Instance.TweenInCard(component2.transform, new Vector3(-1.8f + (1.8f * i), 5.1f, -2.9f), 0f, false);
                    component2.transform.localRotation = Quaternion.Euler(90, 0, 0);
                    if (i == 0) { component2.transform.localRotation = Quaternion.Euler(90, 15, 0); }
                    else if (i == 2) { component2.transform.localRotation = Quaternion.Euler(90, -15, 0); }
                    component2.Anim.PlayQuickRiffleSound();
                    component2.Initialize(deck[rand], new Action<SelectableCard>(this.imbueStats), null, false, null);
                    component2.GetComponent<Collider>().enabled = true;
                    cardChoice.Add(component2);
                    deck.RemoveAt(rand);
                    yield return new WaitForSeconds(0.1f);
                    component2.gameObject.AddComponent<SineWaveMovement>().originalPosition = new Vector3(-1.8f + (1.8f * i), 3.6f, -2.9f);
                    component2.gameObject.GetComponent<SineWaveMovement>().yMagnitude = 0.2f;
                    component2.gameObject.GetComponent<SineWaveMovement>().speed = 0.1f;
                }
                yield break;
            }

            public IEnumerator clearCrads(SelectableCard card)
            {
                foreach (SelectableCard crad in cardChoice)
                {
                    crad.gameObject.GetComponent<SineWaveMovement>().enabled = false;
                    if (crad == card)
                    {
                        base.StartCoroutine(killThisOne(crad));
                        continue;
                    }
                    Tween.LocalPosition(crad.transform, new Vector3(crad.transform.position.x, 5.1f, 2.9f), 0.5f, 0.75f);
                }
                yield break;
            }

            public IEnumerator killThisOne(SelectableCard crad)
            {
                yield return new WaitForSeconds(0.55f);
                crad.Anim.PlayDeathAnimation();
                Tween.LocalPosition(crad.transform, new Vector3(crad.transform.position.x, 5.1f, 2.9f), 0.5f, 0.25f);
                yield break;
            }

            public int i = 0;

            public int cd = 0;

            public int selectingoptions = 3;

            public int timesDone = 0;

            public int sacValue = 1;

            public bool dead = false;

            public CardInfo statCard;

            public List<SelectableCard> cardChoice = new List<SelectableCard>();

            public List<SelectableCard> cardpickedfromdeck = new List<SelectableCard>();

            public List<SelectableCard> created = new List<SelectableCard>();

            public int card;

        }
    }
}
