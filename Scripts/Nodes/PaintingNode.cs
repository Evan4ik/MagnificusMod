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
    public class PaintingNode {

        public class PaintingEvent : SpecialNodeData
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

            public string name = "painting";
        }


        public class painting : CardChoicesSequencer
        {
            public ConfirmStoneButton confirmStone { get; set; }
            public ConfirmStoneButton confirmedStone { get; set; }
            public void pickUpEdaxio(SelectableCard component)
            {
                onCard = true;
                base.StartCoroutine(draw());
            }

            public static bool onCard = false;
            float size = 2f;
            public IEnumerator draw()
            {
                if (canTakeIt)
                {
                    RunState.Run.playerDeck.AddCard(GameObject.Find("cardel").GetComponent<SelectableCard>().Info);
                    RunState.Run.playerDeck.ModifyCard(GameObject.Find("cardel").GetComponent<SelectableCard>().Info, GameObject.Find("cardel").GetComponent<SelectableCard>().Info.mods[0]);
                    GameObject.Find("Splotches").transform.parent = GameObject.Find("cardel").transform;
                    GameObject.Find("cardel").GetComponent<SelectableCard>().ExitBoard(0.5f, new Vector3(0, 0.5f, 0));
                    yield return new WaitForSeconds(0.5f);
                    Destroy(GameObject.Find("PaintingEvent"));
                    Destroy(GameObject.Find("Splotches"));
                    Destroy(GameObject.Find("TESTSTONE"));
                    Destroy(GameObject.Find("CONFIRMSTONE"));
                    Destroy(base.transform.Find("easel").gameObject);
                    Singleton<GameFlowManager>.Instance.TransitionToGameState(GameState.Map, null);
                }
                if (confirmed) { yield break; }
                while (Input.GetMouseButton(0) && onCard && splotches.Count < 501)
                {
                    paintSplotch.transform.localScale = new Vector3(size * 0.1f, size * 0.1f, size * 0.1f);
                    GameObject splotch = Instantiate(paintSplotch);

                    splotch.name = "splotch";
                    splotch.transform.parent = GameObject.Find("Splotches").transform;
                    if (size < 2)
                    {
                        splotch.GetComponent<SpriteRenderer>().sprite = Tools.getSprite("smallpaint.png");
                    }
                    int colorId = 0;
                    switch (selectedColor)
                    {
                        case "gem":
                            splotch.GetComponent<SpriteRenderer>().color = color;
                            break;
                        case "black":
                            colorId = 2;
                            splotch.GetComponent<SpriteRenderer>().color = new Color(0, 0, 0, 1);
                            break;
                        case "white":
                            colorId = 1;
                            splotch.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 1);
                            break;
                    }
                    GameObject cursor = GameObject.Find("Cursor");
                    splotch.transform.localRotation = Quaternion.Euler(0, 0, UnityEngine.Random.RandomRangeInt(0, 180));
                    splotch.transform.localPosition = new Vector3(cursor.transform.position.x, cursor.transform.position.y + 6.1f, -2.61f - (0.01f * colorId));
                    splotchData.Add(Math.Round(splotch.transform.localPosition.x, 2) + ";" + Math.Round(splotch.transform.localPosition.y, 2) + ";" + size + ";" + colorId);
                    splotches.Add(splotch);
                    yield return new WaitForSeconds(0.025f);
                }
                if (splotches.Count >= 501 && !playedPaintWarning)
                {
                    playedPaintWarning = true;
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Hmm.. You're out of paint.", -0.25f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("You can bleach your drawing.. or consider it finished.", -0.25f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
                }
                if (GameObject.Find("CONFIRMSTONE").transform.position.y > 18)
                {
                    base.StartCoroutine(enableConfirm(true));
                }
                yield break;
            }

            public IEnumerator enableConfirm(bool enable)
            {
                this.confirmedStone.SetEnabled(enable);
                GameObject.Find("CONFIRMSTONE").GetComponent<BoxCollider>().enabled = false;
                float pos = enable ? 14.72f : 18.72f;
                float antiPos = !enable ? 14.72f : 18.72f;
                if (pos < 15)
                {
                    GameObject.Find("CONFIRMSTONE").transform.position = new Vector3(GameObject.Find("GameTable").transform.position.x, antiPos, -4f + GameObject.Find("GameTable").transform.position.z);
                }
                Tween.Position(GameObject.Find("CONFIRMSTONE").transform, new Vector3(GameObject.Find("GameTable").transform.position.x, pos, -4f + GameObject.Find("GameTable").transform.position.z), 0.25f, 0);
                yield return new WaitForSeconds(0.251f);
                GameObject.Find("CONFIRMSTONE").GetComponent<BoxCollider>().enabled = true;
                if (pos > 15)
                {
                    GameObject.Find("CONFIRMSTONE").transform.position = new Vector3(GameObject.Find("GameTable").transform.position.x, pos, -5f + GameObject.Find("GameTable").transform.position.z);
                }
                yield break;
            }

            public Color color = new Color(1, 1, 1, 1);
            public string selectedColor = "gem";
            public List<string> splotchData = new List<string>();
            public bool playedPaintWarning = false;
            public SelectableCard component;
            public IEnumerator sequencer(PaintingEvent tradeCardsData)
            {
                Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, true);
                GameObject sequencer = Instantiate(new GameObject());
                sequencer.name = "PaintingEvent";
                sequencer.transform.parent = base.transform;
                sequencer.transform.localPosition = new Vector3(0, 0, 0);
                if (SaveManager.saveFile.ascensionActive && MagnificusMod.Generation.challenges.Contains("FadingMox"))
                {
                    Singleton<MagnificusLifeManager>.Instance.playerLife = KayceeStorage.FleetingLife;
                }
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("A neccesary part of each student's training is the art of creation..", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                splotchData = new List<string>();
                confirmed = false;
                canTakeIt = false;
                playedPaintWarning = false;

                List<Color> random = new List<Color>();
                foreach (CardInfo card in RunState.Run.playerDeck.Cards)
                {
                    if (card.gemsCost.Count > 0)
                    {
                        switch (card.gemsCost[0])
                        {
                            case GemType.Blue:
                                random.Add(new Color(0, 0.5f, 1, 1));
                                break;
                            case GemType.Green:
                                random.Add(new Color(0, 1, 0.1f, 1));
                                break;
                            case GemType.Orange:
                                random.Add(new Color(1, 0.5f, 0, 1));
                                break;
                        }
                    }
                }
                if (random.Count > 0)
                {
                    color = random[UnityEngine.Random.RandomRangeInt(0, random.Count)];
                }
                else
                {
                    color = new Color(0, 1, 0.1f, 1);
                }


                CardModificationInfo mod = new CardModificationInfo();
                mod.decalIds = splotchData;
                Dictionary<Color, GemType> allColors = new Dictionary<Color, GemType> { { new Color(1, 0.5f, 0, 1), GemType.Orange }, { new Color(0, 0.5f, 1, 1), GemType.Blue }, { new Color(0, 1, 0.1f, 1), GemType.Green } };

                mod.bountyHunterInfo = new BountyHunterInfo();
                mod.bountyHunterInfo.tier = (int)allColors[color];

                GameObject gameObject = GameObject.Instantiate<GameObject>(Singleton<SelectableCardArray>.Instance.selectableCardPrefab);
                gameObject.transform.SetParent(base.transform);
                component = gameObject.GetComponent<SelectableCard>();
                component.SetInfo(CardLoader.GetCardByName("mag_portraitmage"));
                component.renderInfo.hiddenAttack = true;
                component.renderInfo.hiddenHealth = true;
                component.Info.mods.Add(mod);
                component.SetEnabled(false);
                Singleton<SelectableCardArray>.Instance.displayedCards.Add(component);
                Singleton<SelectableCardArray>.Instance.TweenInCard(component.transform, new Vector3(0, 7.55f, -2.16f), 0, false);
                component.gameObject.transform.rotation = Quaternion.Euler(0, 0, 0);
                component.Anim.PlayQuickRiffleSound();
                component.gameObject.GetComponent<BoxCollider>().enabled = false;
                component.Initialize(component.Info, new Action<SelectableCard>(this.pickUpEdaxio), null, false, null);
                gameObject.name = "cardel";

                yield return new WaitForSeconds(Time.deltaTime);
                yield return new WaitForSeconds(Time.deltaTime * 0f);
                this.cardpickedfromdeck.Add(component);
                yield return new WaitForSeconds(Time.deltaTime);
                Tween.LocalPosition(component.gameObject.transform, new Vector3(0f, 6.55f, -1.16f), 0.2f, 0);

                GameObject easel = Instantiate(GameObject.Find("CopyCardSequencer").transform.Find("EaselWithSlot").gameObject);
                easel.transform.GetChild(1).gameObject.SetActive(false);
                easel.transform.GetChild(2).gameObject.SetActive(false);
                easel.transform.name = "easel";
                easel.transform.parent = base.transform;
                easel.transform.localPosition = new Vector3(0f, 6.42f, -0.67f);
                easel.transform.GetChild(0).localRotation = Quaternion.Euler(0, 180, 0);
                easel.transform.GetChild(0).GetChild(0).Find("main").gameObject.SetActive(false);
                easel.transform.localRotation = Quaternion.Euler(0, 355.75f, 0);
                easel.SetActive(true);
                yield return new WaitForSeconds(1.0f);
                Singleton<ViewManager>.Instance.SwitchToView(View.Choices);
                yield return new WaitForSeconds(0.5f);

                List<CardInfo> deck = new List<CardInfo>();

                List<CardInfo> killedCards = CardLoader.GetUnlockedCards(CardMetaCategory.ChoiceNode, CardTemple.Wizard);
                killedCards.RemoveAll((CardInfo x) => x.HasTrait(Trait.EatsWarrens) || x.SpecialStatIcon != SpecialStatIcon.None);
		
		List<CardInfo> attack = new List<CardInfo>(killedCards);
		attack.RemoveAll((CardInfo x) => x.Attack < 1 || !x.gemsCost.Contains(allColors[color]));
		if (attack.Count > 0) {
		    CardInfo attackCard = attack[UnityEngine.Random.RandomRangeInt(0, attack.Count)];
		    Debug.Log("Attack card: " + attackCard.name);
		    deck.Add(attackCard);
		    killedCards.Remove(attackCard);

		    List<CardInfo> health = new List<CardInfo>(killedCards);
		    health.RemoveAll((CardInfo x) => x.Health < 2 || x.Attack >= attackCard.Attack || !x.gemsCost.Contains(allColors[color]));
		    if (health.Count > 0) {
			CardInfo healthCard = health[UnityEngine.Random.RandomRangeInt(0, health.Count)];
			deck.Add(healthCard);
			killedCards.Remove(healthCard);
			Debug.Log("Health card: " + healthCard.name);
		    }
		} 
		if (killedCards.Count > 0) 
		    deck.Add(killedCards[UnityEngine.Random.RandomRangeInt(0, killedCards.Count)]);
		
                cardChoice = new List<SelectableCard>();
                for (int i = 0; i < 3; i++)
                {
                    if (deck.Count < 1)
                    {
                        foreach (CardInfo deckCard in presetCards)
                        {
                            deck.Add(deckCard);
                        }
                    }
                    GameObject cardObject = GameObject.Instantiate<GameObject>(Singleton<SelectableCardArray>.Instance.selectableCardPrefab);
                    cardObject.transform.SetParent(base.transform);
                    SelectableCard component2 = cardObject.GetComponent<SelectableCard>();
                    int rand = UnityEngine.Random.RandomRangeInt(0, deck.Count);

                    component2.Initialize(deck[rand], new Action<SelectableCard>(Singleton<SelectableCardArray>.Instance.OnCardSelected), null, false, new Action<SelectableCard>(Singleton<SelectableCardArray>.Instance.OnCardInspected));
                    component2.SetEnabled(false);
                    Singleton<SelectableCardArray>.Instance.displayedCards.Add(component2);
                    Singleton<SelectableCardArray>.Instance.TweenInCard(component2.transform, new Vector3(-1.8f + (1.8f * i), 5.1f, -2.9f), 0f, false);
                    if (i == 0) { component2.transform.localRotation = Quaternion.Euler(90, 15, 0); }
                    else if (i == 2) { component2.transform.localRotation = Quaternion.Euler(90, -15, 0); }
                    component2.Anim.PlayQuickRiffleSound();
                    component2.Initialize(deck[rand], new Action<SelectableCard>(this.imbueStats), null, false, null);
                    component2.GetComponent<Collider>().enabled = true;
                    cardChoice.Add(component2);
                    deck.RemoveAt(rand);
                }

                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Let's start with a card to base your own on.. Something to draw inspiration from.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                yield break;
            }
            public IEnumerator paintSequence()
            {
                Tween.LocalPosition(component.gameObject.transform, new Vector3(0f, 6.55f, -2.6f), 0.5f, 0);
                Tween.LocalPosition(base.transform.Find("easel"), new Vector3(0f, 6.42f, -2.1f), 0.5f, 0);
                Singleton<ViewManager>.Instance.SwitchToView(View.Default);
                yield return new WaitForSeconds(0.65f);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Now, you may begin on the portrait and bring it to life.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);

                paintSplotch = Instantiate(new GameObject());
                paintSplotch.AddComponent<SpriteRenderer>().sprite = Tools.getSprite("paint.png");
                paintSplotch.name = "paintSplotch";
                paintSplotch.transform.parent = base.transform;

                paintSplotch.GetComponent<SpriteRenderer>().color = color;
                paintSplotch.transform.position = new Vector3(0, 0, 0);
                paintSplotch.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);

                GameObject splotchid = Instantiate(new GameObject());
                splotchid.name = "Splotches";
                splotchid.transform.parent = base.transform;
                splotchid.transform.localPosition = new Vector3(0, 0, 0);

                splotches = new List<GameObject>();

                GameObject.Instantiate(Resources.Load("prefabs\\specialnodesequences\\ConfirmStoneButton")).name = "TESTSTONE";
                GameObject.Find("TESTSTONE").AddComponent<BoxCollider>().size = new Vector3(1.4f, 0.2f, 2.1f);
                GameObject.Find("TESTSTONE").transform.Find("Anim").Find("model").Find("ConfirmButton").Find("Quad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = (Resources.Load("art/cards/copycard_button") as Texture2D);
                GameObject.Find("TESTSTONE").transform.Find("Anim").Find("model").Find("ConfirmButton").Find("Quad").gameObject.GetComponent<MeshRenderer>().material.color = new Color(1, 1, 1, 1);
                GameObject.Find("TESTSTONE").transform.Find("Anim").Find("model").localScale = new Vector3(0.01f, 0.01f, 0.01f);
                GameObject.Find("TESTSTONE").transform.Find("Anim").Find("model").Find("ConfirmButton").gameObject.GetComponent<BoxCollider>().size = new Vector3(75, 50, 75);
                this.confirmStone = GameObject.Find("TESTSTONE").GetComponentInChildren<ConfirmStoneButton>();
                confirmStone.currentHighlightedColor = new Color(0.85f, 0.85f, 0.85f, 1);
                confirmStone.currentInteractableColor = new Color(1f, 1, 1, 1);
                GameObject.Find("TESTSTONE").transform.localRotation = Quaternion.Euler(335f, 315f, 0);
                this.confirmStone = GameObject.Find("TESTSTONE").GetComponentInChildren<ConfirmStoneButton>();
                GameObject.Find("TESTSTONE").transform.position = new Vector3(GameObject.Find("GameTable").transform.position.x - 2, 14.8f, -2.6f + GameObject.Find("GameTable").transform.position.z);
                GameObject.Find("TESTSTONE").transform.localScale = new Vector3(0.75f, 2f, 0.75f);
                bool deleting = false;
                this.confirmStone.confirmView = View.Default;
                this.confirmStone.ResetAnimTriggers();
                this.confirmStone.anim.gameObject.SetActive(true);
                this.confirmStone.SetButtonInteractable();
                this.confirmStone.cursorType = CursorType.Pickup;

                GameObject pot = Instantiate(Resources.Load("prefabs/items/BleachPotItem") as GameObject);
                pot.name = "pottery";
                pot.GetComponent<Animator>().enabled = false;
                pot.transform.parent = base.transform;
                pot.transform.localPosition = new Vector3(-2, 5, -2.6f);

                component.CursorExited = (Action<MainInputInteractable>)Delegate.Combine(component.CursorExited, new Action<MainInputInteractable>(delegate (MainInputInteractable i)
                {
                    onCard = false;
                }));
                confirmStone.CursorSelectStarted = (Action<MainInputInteractable>)Delegate.Combine(confirmStone.CursorSelectStarted, new Action<MainInputInteractable>(delegate (MainInputInteractable i)
                {
                    if (!deleting)
                    {
                        base.StartCoroutine(enableConfirm(false));
                        deleting = true;
                        this.confirmStone.ShowPressed();
                        base.StartCoroutine(bleachShake());
                        AudioController.Instance.PlaySound2D("magnificus_brush_splatter_bleach", MixerGroup.None, 0.5f, 0f, null, null, null, null, false);
                        for (int j = 0; j < splotches.Count; j++)
                        {
                            DestroyImmediate(splotches[j]);
                        }
                        this.confirmStone.ResetAnimTriggers();
                        splotches = new List<GameObject>();
                        splotchData = new List<string>();
                        playedPaintWarning = false;
                        deleting = false;
                    }
                }));

                Singleton<Part3ItemsManager>.Instance.hammerSlot.InitializeHammer();
                GameObject smallBrush = Instantiate(Singleton<Part3ItemsManager>.Instance.hammerSlot.gameObject);
                smallBrush.transform.parent = base.transform;
                smallBrush.transform.localPosition = new Vector3(1.8f, 5.1f, -4.3f);
                smallBrush.transform.GetChild(0).GetChild(0).GetChild(0).gameObject.SetActive(false);
                smallBrush.name = "Brush";
                smallBrush.GetComponent<BoxCollider>().center = new Vector3(-0.5f, 0, 0);
                smallBrush.GetComponent<BoxCollider>().size = new Vector3(1f, 0.5f, 2.75f);
                GameObject brushModel = Instantiate(GameObject.Find("MagnificusBrush"));
                brushModel.name = "brushsmall";
                brushModel.transform.parent = smallBrush.transform.GetChild(0).GetChild(0);
                brushModel.transform.localPosition = new Vector3(0, 0, 0);
                brushModel.transform.localRotation = Quaternion.Euler(90, 0, 0);
                brushModel.transform.localScale = new Vector3(0.5f, 0.7f, 0.5f);
                brushModel.SetActive(false);
                GameObject brushModel2 = Instantiate(brushModel);
                brushModel2.name = "brushbig";
                brushModel2.transform.parent = smallBrush.transform.GetChild(0).GetChild(0);
                brushModel2.transform.localScale = new Vector3(1f, 1f, 1f);
                brushModel2.transform.localPosition = new Vector3(0, 0, 0);
                brushModel2.transform.localRotation = Quaternion.Euler(90, 0, 0);
                brushModel2.SetActive(true);
                if (smallBrush.transform.childCount > 1)
                {
                    smallBrush.transform.GetChild(1).gameObject.SetActive(false);
                }

                smallBrush.GetComponent<ConsumableItemSlot>().CursorEntered = (Action<MainInputInteractable>)Delegate.Combine(smallBrush.GetComponent<ConsumableItemSlot>().CursorEntered, new Action<MainInputInteractable>(delegate (MainInputInteractable i)
                {
                    Tween.LocalPosition(smallBrush.transform.GetChild(0).GetChild(0).Find("brushsmall"), new Vector3(0, -0.1f, 0f), 0.1f, 0);
                    Tween.LocalRotation(smallBrush.transform.GetChild(0).GetChild(0).Find("brushsmall"), new Vector3(90, -15f, 0f), 0.1f, 0);
                    Tween.LocalPosition(smallBrush.transform.GetChild(0).GetChild(0).Find("brushbig"), new Vector3(0, -0.1f, 0f), 0.1f, 0);
                    Tween.LocalRotation(smallBrush.transform.GetChild(0).GetChild(0).Find("brushbig"), new Vector3(90, -15f, 0f), 0.1f, 0);
                }));

                smallBrush.GetComponent<ConsumableItemSlot>().CursorExited = (Action<MainInputInteractable>)Delegate.Combine(smallBrush.GetComponent<ConsumableItemSlot>().CursorExited, new Action<MainInputInteractable>(delegate (MainInputInteractable i)
                {
                    Tween.LocalPosition(smallBrush.transform.GetChild(0).GetChild(0).Find("brushsmall"), new Vector3(0, 0f, 0f), 0.1f, 0);
                    Tween.LocalRotation(smallBrush.transform.GetChild(0).GetChild(0).Find("brushsmall"), new Vector3(90, 0f, 0f), 0.1f, 0);
                    Tween.LocalPosition(smallBrush.transform.GetChild(0).GetChild(0).Find("brushbig"), new Vector3(0, 0f, 0f), 0.1f, 0);
                    Tween.LocalRotation(smallBrush.transform.GetChild(0).GetChild(0).Find("brushbig"), new Vector3(90, 0f, 0f), 0.1f, 0);
                }));

                smallBrush.GetComponent<ConsumableItemSlot>().CursorSelectStarted = (Action<MainInputInteractable>)Delegate.Combine(smallBrush.GetComponent<ConsumableItemSlot>().CursorSelectStarted, new Action<MainInputInteractable>(delegate (MainInputInteractable i)
                {
                    AudioController.Instance.PlaySound2D("wardrobe_slider", MixerGroup.None, 0.5f, 0f, null, null, null, null, false);
                    bool selectedSmall = smallBrush.transform.GetChild(0).GetChild(0).Find("brushsmall").gameObject.activeSelf ? true : false;
                    smallBrush.transform.GetChild(0).GetChild(0).Find("brushsmall").gameObject.SetActive(!selectedSmall);
                    smallBrush.transform.GetChild(0).GetChild(0).Find("brushbig").gameObject.SetActive(selectedSmall);
                    smallBrush.SetActive(false);
                    smallBrush.SetActive(true);
                    size = selectedSmall ? 2f : 1f;
                }));

                GameObject brushColors = Instantiate(Singleton<Part3ItemsManager>.Instance.hammerSlot.gameObject);
                brushColors.transform.parent = base.transform;
                brushColors.transform.localPosition = new Vector3(3.7f, 5.1f, 1.2f);
                brushColors.transform.localRotation = Quaternion.Euler(0, 333, 0);
                brushColors.transform.GetChild(0).GetChild(0).GetChild(0).gameObject.SetActive(false);
                brushColors.name = "BrushColors";
                brushColors.GetComponent<BoxCollider>().center = new Vector3(-0.5f, 0, 0);
                brushColors.GetComponent<BoxCollider>().size = new Vector3(1f, 0.5f, 2.75f);
                GameObject BlackBrush = Instantiate(pot.transform.GetChild(0).GetChild(1).gameObject);
                BlackBrush.name = "brush.black";
                BlackBrush.transform.parent = brushColors.transform.GetChild(0).GetChild(0);
                BlackBrush.transform.localRotation = Quaternion.Euler(0, 0, 0);
                BlackBrush.transform.localPosition = new Vector3(0, 0, 0);
                BlackBrush.GetComponent<MeshRenderer>().material.mainTexture = Tools.getImage("blackbrush.png");
                BlackBrush.SetActive(false);
                GameObject WhiteBrush = Instantiate(pot.transform.GetChild(0).GetChild(1).gameObject);
                WhiteBrush.name = "brush.white";
                WhiteBrush.transform.parent = brushColors.transform.GetChild(0).GetChild(0);
                WhiteBrush.transform.localPosition = new Vector3(0, 0, 0);
                WhiteBrush.transform.localRotation = Quaternion.Euler(0, 0, 0);
                WhiteBrush.SetActive(false);
                GameObject GemBrush = Instantiate(pot.transform.GetChild(0).GetChild(1).gameObject);
                GemBrush.name = "brush.gem";
                GemBrush.transform.parent = brushColors.transform.GetChild(0).GetChild(0);
                GemBrush.transform.localPosition = new Vector3(0, 0, 0);
                GemBrush.transform.localRotation = Quaternion.Euler(0, 0, 0);
		GemBrush.GetComponent<MeshRenderer>().material.color = color;
                GemBrush.SetActive(true);
                if (brushColors.transform.childCount > 1)
                {
                    brushColors.transform.GetChild(1).gameObject.SetActive(false);
                }

                brushColors.GetComponent<ConsumableItemSlot>().CursorEntered = (Action<MainInputInteractable>)Delegate.Combine(brushColors.GetComponent<ConsumableItemSlot>().CursorEntered, new Action<MainInputInteractable>(delegate (MainInputInteractable i)
                {
                    Tween.LocalPosition(brushColors.transform.GetChild(0).GetChild(0).Find("brush.black"), new Vector3(0, -0.1f, 0f), 0.1f, 0);
                    Tween.LocalRotation(brushColors.transform.GetChild(0).GetChild(0).Find("brush.black"), new Vector3(0, -15f, 0f), 0.1f, 0);
                    Tween.LocalPosition(brushColors.transform.GetChild(0).GetChild(0).Find("brush.white"), new Vector3(0, -0.1f, 0f), 0.1f, 0);
                    Tween.LocalRotation(brushColors.transform.GetChild(0).GetChild(0).Find("brush.white"), new Vector3(0, -15f, 0f), 0.1f, 0);
                    Tween.LocalPosition(brushColors.transform.GetChild(0).GetChild(0).Find("brush.gem"),   new Vector3(0, -0.1f, 0f), 0.1f, 0);
                    Tween.LocalRotation(brushColors.transform.GetChild(0).GetChild(0).Find("brush.gem"),   new Vector3(0, -15f, 0f), 0.1f, 0);
                }));

                brushColors.GetComponent<ConsumableItemSlot>().CursorExited = (Action<MainInputInteractable>)Delegate.Combine(brushColors.GetComponent<ConsumableItemSlot>().CursorExited, new Action<MainInputInteractable>(delegate (MainInputInteractable i)
                {
                    Tween.LocalPosition(brushColors.transform.GetChild(0).GetChild(0).Find("brush.black"), new Vector3(0, 0, 0f), 0.1f, 0);
                    Tween.LocalRotation(brushColors.transform.GetChild(0).GetChild(0).Find("brush.black"), new Vector3(0, 0f, 0f), 0.1f, 0);
                    Tween.LocalPosition(brushColors.transform.GetChild(0).GetChild(0).Find("brush.white"), new Vector3(0, 0f, 0f), 0.1f, 0);
                    Tween.LocalRotation(brushColors.transform.GetChild(0).GetChild(0).Find("brush.white"), new Vector3(0, 0f, 0f), 0.1f, 0);
                    Tween.LocalPosition(brushColors.transform.GetChild(0).GetChild(0).Find("brush.gem"),   new Vector3(0, 0f, 0f), 0.1f, 0);
                    Tween.LocalRotation(brushColors.transform.GetChild(0).GetChild(0).Find("brush.gem"),   new Vector3(0, 0f, 0f), 0.1f, 0);
                }));

                brushColors.GetComponent<ConsumableItemSlot>().CursorSelectStarted = (Action<MainInputInteractable>)Delegate.Combine(brushColors.GetComponent<ConsumableItemSlot>().CursorSelectStarted, new Action<MainInputInteractable>(delegate (MainInputInteractable j)
                {
                    AudioController.Instance.PlaySound2D("wardrobe_slider", MixerGroup.None, 0.5f, 0f, null, null, null, null, false);
                    string brushType = "gem";
                    List<string> brushTypes = new List<string> { "black", "white", "gem" };
                    for (int i = 1; i < brushColors.transform.GetChild(0).GetChild(0).childCount; i++)
                    {
                        if (brushColors.transform.GetChild(0).GetChild(0).GetChild(i).gameObject.activeSelf)
                        {
                            brushType = brushColors.transform.GetChild(0).GetChild(0).GetChild(i).gameObject.name.Split('.')[1];
                        }
                    }
                    string nextType = "black";
                    if (brushType != "gem") { nextType = brushTypes[brushTypes.IndexOf(brushType) + 1]; }
                    brushColors.transform.GetChild(0).GetChild(0).Find("brush." + brushType).gameObject.SetActive(false);
                    brushColors.transform.GetChild(0).GetChild(0).Find("brush." + nextType).gameObject.SetActive(true);
                    brushColors.SetActive(false);
                    brushColors.SetActive(true);
                    selectedColor = nextType;
                }));

                if (!SavedVars.LearnedMechanics.Contains("cardpainting"))
                {
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("You can use the bleach on the left to wipe your work..", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("You are currently holding a [c:g1]replica brush[c:].. If you feel you need a smaller one, you can grab the one on the right.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Use that brush in the back to change your color.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    SavedVars.LearnedMechanics += "cardpainting;";
                }

                GameObject.Instantiate(Resources.Load("prefabs\\specialnodesequences\\ConfirmStoneButton")).name = "CONFIRMSTONE";
                GameObject.Find("CONFIRMSTONE").AddComponent<BoxCollider>().size = new Vector3(1.4f, 0.2f, 2.1f);
                GameObject.Find("CONFIRMSTONE").transform.Find("Anim").Find("model").Find("ConfirmButton").Find("Quad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = (Resources.Load("art/cards/copycard_button") as Texture2D);
                GameObject.Find("CONFIRMSTONE").transform.Find("Anim").Find("model").Find("ConfirmButton").Find("Quad").gameObject.GetComponent<MeshRenderer>().material.color = new Color(0, 1, 0.5f, 1);
                this.confirmedStone = GameObject.Find("CONFIRMSTONE").GetComponentInChildren<ConfirmStoneButton>();
                confirmedStone.currentHighlightedColor = new Color(0.5f, 1f, 0.5f, 1);
                confirmedStone.currentInteractableColor = new Color(0.2f, 1, 0.2f, 1);
                this.confirmedStone = GameObject.Find("CONFIRMSTONE").GetComponentInChildren<ConfirmStoneButton>();
                GameObject.Find("CONFIRMSTONE").transform.position = new Vector3(GameObject.Find("GameTable").transform.position.x, 18.72f, -5f + GameObject.Find("GameTable").transform.position.z);

                this.confirmedStone.confirmView = View.Default;
                this.confirmedStone.Enter();
                this.confirmedStone.SetEnabled(false);
                yield return this.confirmedStone.WaitUntilConfirmation();
                confirmed = true;
                Tween.LocalPosition(smallBrush.transform, new Vector3(7.8f, 10.8f, -4.3f), 0.2f, 0);
                Tween.LocalPosition(brushColors.transform, new Vector3(7.7f, 10.8f, 1.2f), 0.2f, 0);
                Tween.LocalPosition(GameObject.Find("TESTSTONE").transform, new Vector3(GameObject.Find("GameTable").transform.position.x - 6, 20.52f, -2.6f + GameObject.Find("GameTable").transform.position.z), 0.2f, 0);
                Tween.LocalPosition(GameObject.Find("pottery").transform, new Vector3(-6, 10.8f, -2.6f), 0.2f, 0);

                component.Info.mods[0].decalIds = splotchData;

                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("My pupil's portraits never fail to amuse me..", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);

                Tween.LocalPosition(GameObject.Find("CONFIRMSTONE").transform, new Vector3(GameObject.Find("GameTable").transform.position.x - 2, 20.52f, -5f + GameObject.Find("GameTable").transform.position.z), 0.2f, 0.5f);
                GameObject.Destroy(smallBrush);
                GameObject.Destroy(brushColors);
                GameObject.Destroy(GameObject.Find("pottery"));
                yield return endTheNode();

                yield break;
            }

            public void imbueStats(SelectableCard card)
            {
                component.Info.mods[0].attackAdjustment = card.Info.Attack;
                component.Info.mods[0].healthAdjustment = card.Info.Health;
                component.renderInfo.attack = card.Info.Attack;
                component.renderInfo.health = card.Info.Health;
                component.renderInfo.hiddenAttack = false;
                component.renderInfo.hiddenHealth = false;
                component.renderInfo.healthTextColor = new Color(0, 0, 0, 1);
                component.RenderCard();


                component.gameObject.GetComponent<BoxCollider>().enabled = true;
                AudioController.Instance.PlaySound2D("magnificus_brush_splatter_color", MixerGroup.None, 0.5f, 0f, null, null, null, null, false);
                card.SetCardback(Tools.getImage("magcardback.png"));
                card.Anim.PlayTransformAnimation();
                base.StartCoroutine(startSigilCards(card.Info));
                base.StartCoroutine(clearCrads(card));
            }

            public void imbueSigils(SelectableCard card)
            {
                component.Info.mods[0].abilities = card.Info.Abilities;

                int statsTally = 0;
                foreach (Ability modability in card.Info.Abilities)
                {
		    Debug.Log(AbilitiesUtil.GetInfo(modability));
                    statsTally += AbilitiesUtil.GetInfo(modability).powerLevel;
                }

                statsTally += card.Info.Attack * 2;
                statsTally += card.Info.Health;
		Debug.Log(statsTally);


                GemType gCost = (GemType)component.Info.mods[0].bountyHunterInfo.tier;
                if (statsTally <= 3) {
		    component.Info.mods[0].addGemCost = new List<GemType>();
		    color = new Color(0.75f, 0.5f, 1f, 1);
		}
                else if (statsTally >= 7) { component.Info.mods[0].addGemCost = new List<GemType> { gCost, gCost }; }
                else { component.Info.mods[0].addGemCost = new List<GemType> { gCost }; }
		

                //component.Info.gemsCost = component.Info.mods[0].addGemCost;
                component.renderInfo.temporaryMods = new List<CardModificationInfo> { component.Info.mods[0] };
                component.RenderCard();
                AudioController.Instance.PlaySound2D("magnificus_brush_splatter_color", MixerGroup.None, 0.5f, 0f, null, null, null, null, false);
                card.SetCardback(Tools.getImage("magcardback.png"));
                card.Anim.PlayTransformAnimation();
                SaveManager.SaveToFile();
                base.StartCoroutine(clearCrads(card));
                base.StartCoroutine(paintSequence());
            }

            public IEnumerator clearCrads(SelectableCard card)
            {
                foreach (SelectableCard crad in cardChoice)
                {
                    if (crad == card)
                    {
                        base.StartCoroutine(killThisOne(crad));
                        continue;
                    }
                    Tween.LocalPosition(crad.transform, new Vector3(crad.transform.position.x, 5.1f, 2.9f), 0.5f, 0.75f);
                }
                yield break;
            }

            public IEnumerator endTheNode()
            {
                //yield return new WaitForSeconds(0.5f);
                Singleton<ViewManager>.Instance.SwitchToView(View.Default);
                canTakeIt = true;
                yield break;
            }

            public IEnumerator killThisOne(SelectableCard crad)
            {
                yield return new WaitForSeconds(0.55f);
                crad.Anim.PlayDeathAnimation();
                Tween.LocalPosition(crad.transform, new Vector3(crad.transform.position.x, 5.1f, 2.9f), 0.5f, 0.25f);
                yield break;
            }

            public IEnumerator startSigilCards(CardInfo exclude)
            {
                yield return new WaitForSeconds(1f);
                List<CardInfo> deck = new List<CardInfo>();

                List<CardInfo> killedCards = CardLoader.GetUnlockedCards(CardMetaCategory.ChoiceNode, CardTemple.Wizard);

                for (int i = 0; i < killedCards.Count; i++)
                {
                    int inDex = Random.RandomRangeInt(0, killedCards.Count);

                    CardInfo card = killedCards[inDex];

                    killedCards.RemoveAt(inDex);
                    deck.Add(card);
                }

                deck.RemoveAll((CardInfo x) => x.HasTrait(Trait.EatsWarrens) || x.abilities.Count <= 0 || x.HasAbility(Ability.PreventAttack));
                cardChoice = new List<SelectableCard>();
                for (int i = 0; i < 3; i++)
                {
                    if (deck.Count < 1)
                    {
                        foreach (CardInfo deckCard in presetCards)
                        {
                            deck.Add(deckCard);
                        }
                    }
                    GameObject cardObject = GameObject.Instantiate<GameObject>(Singleton<SelectableCardArray>.Instance.selectableCardPrefab);
                    cardObject.transform.SetParent(base.transform);
                    SelectableCard component2 = cardObject.GetComponent<SelectableCard>();
                    int rand = UnityEngine.Random.RandomRangeInt(0, deck.Count);

                    component2.Initialize(deck[rand], new Action<SelectableCard>(Singleton<SelectableCardArray>.Instance.OnCardSelected), null, false, new Action<SelectableCard>(Singleton<SelectableCardArray>.Instance.OnCardInspected));
                    component2.SetEnabled(false);
                    Singleton<SelectableCardArray>.Instance.displayedCards.Add(component2);
                    Singleton<SelectableCardArray>.Instance.TweenInCard(component2.transform, new Vector3(-1.8f + (1.8f * i), 5.1f, -2.9f), 0f, false);
                    if (i == 0) { component2.transform.localRotation = Quaternion.Euler(90, 15, 0); }
                    else if (i == 2) { component2.transform.localRotation = Quaternion.Euler(90, -15, 0); }
                    component2.Anim.PlayQuickRiffleSound();
                    component2.Initialize(deck[rand], new Action<SelectableCard>(this.imbueSigils), null, false, null);
                    component2.GetComponent<Collider>().enabled = true;
                    cardChoice.Add(component2);
                    deck.RemoveAt(rand);
                }
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Now, the [c:g1]sigils[c:].", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);

                yield break;
            }

            public IEnumerator bleachShake()
            {

                Tween.Shake(GameObject.Find("pottery").transform, GameObject.Find("pottery").transform.localPosition, new Vector3(0.16f, 0f, 0.16f), 0.3f, 0);
                yield return new WaitForSeconds(0.31f);
                GameObject.Find("pottery").transform.localPosition = new Vector3(-2, 5, -2.6f);
                yield break;
            }

            public int selectedCard = -1;

            public List<CardInfo> presetCards = new List<CardInfo> { CardLoader.GetCardByName("MuscleMage"), CardLoader.GetCardByName("FlyingMage"), CardLoader.GetCardByName("mag_BOSSstimmage"), CardLoader.GetCardByName("RubyGolem"), CardLoader.GetCardByName("mag_scarecrow") };

            public bool canTakeIt = false;

            public GameObject paintSplotch;

            public int i = 0;

            public bool confirmed = false;

            public int card = 0;

            public int cd = 0;

            public int selectingoptions = 3;

            public List<SelectableCard> cardChoice = new List<SelectableCard>();

            public List<GameObject> splotches = new List<GameObject>();

            public List<SelectableCard> cardpicked = new List<SelectableCard>();

            public List<SelectableCard> cardpickedfromdeck = new List<SelectableCard>();

            public List<SelectableCard> created = new List<SelectableCard>();
        }
    }
}
