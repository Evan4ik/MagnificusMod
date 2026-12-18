using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using APIPlugin;
using DiskCardGame;
using InscryptionAPI.Card;
using InscryptionCommunityPatch.Card;
using UnityEngine;
using Pixelplacement;
using SavedVars = MagnificusMod.SaveVariables;

namespace MagnificusMod
{
    public class MagDeck {

        public class CustomNodeDeck : SpecialNodeData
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

            public string name = "magdeck";
        }

        public class magdeck : CardChoicesSequencer
        {
            public ConfirmStoneButton confirmStone { get; set; }

            public IEnumerator sequencer(CustomNodeDeck tradeCardsData)
            {
                yield return new WaitForSeconds(0.75f);

                if (RunState.Run.playerDeck.Cards.FindAll((CardInfo x) => x.HasTrait(Trait.EatsWarrens)).Count > 0)
                {
                    GameObject spellBook = new GameObject("DeckSpellBook");
                    spellBook.gameObject.AddComponent<MagnificusMod.DeckSpellBook>();
                    spellBook.transform.parent = GameObject.Find("GameTable").transform;
                    spellBook.transform.localPosition = new Vector3(4.5f, 27.5f, 3f);
                    spellBook.transform.localScale = new Vector3(0.75f, 0.75f, 0.75f);
                    spellBook.transform.localRotation = Quaternion.Euler(0, 35, 0);

                    spellBook.GetComponent<DeckSpellBook>().initializeItems();
                    Singleton<MagnificusGameFlowManager>.Instance.StartCoroutine(spellBook.GetComponent<DeckSpellBook>().initialize(new Vector3(4.5f, 7.5f, 3f), 1.1f));
                    spellBook.GetComponent<DeckSpellBook>().refreshSpellBookCards(RunState.Run.playerDeck.Cards.FindAll((CardInfo x) => x.HasTrait(Trait.EatsWarrens)));
                }

                if (!(KayceeStorage.IsKaycee && MagnificusMod.Generation.challenges.Contains("FadingMox")))
                {
                    GameObject lifeCounter = GameObject.Find("GameTable").transform.Find("LifePainting").gameObject;
                    lifeCounter.transform.Find("Frame").Find("CanvasQuad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Tools.getImage("lifepainting" + RunState.Run.playerLives + ".png");
                    lifeCounter.SetActive(true);
                    lifeCounter.GetComponent<SineWaveMovement>().enabled = false;
                    lifeCounter.GetComponent<SineWaveMovement>().originalPosition = new Vector3(7.75f, 6.72f, 0.8f);
                    lifeCounter.transform.localRotation = Quaternion.Euler(0, 65, 0);
                    Tween.LocalPosition(lifeCounter.transform, new Vector3(7.75f, 6.72f, 0.8f), 0.15f, 0);
                }
                else
                {
                    GameObject playerLife = GameObject.Instantiate(Singleton<MagnificusLifeManager>.Instance.transform.Find("PlayerLife").gameObject);
                    playerLife.transform.parent = GameObject.Find("GameTable").transform;
                    playerLife.name = "fakeLife";
                    playerLife.SetActive(true);
                    playerLife.transform.localRotation = Quaternion.Euler(0, 65, 0);
                    playerLife.transform.localScale = Vector3.one * 0.15f;
                    playerLife.transform.localPosition = new Vector3(7.8f, 20.28f, 1.35f);
                    playerLife.transform.Find("Digit3").gameObject.GetComponent<SineWaveMovement>().originalPosition = new Vector3(11, 0, 0);
                    Tween.LocalPosition(playerLife.transform, new Vector3(7.8f, 7.28f, 1.35f), 0.15f, 0);
                    playerLife.GetComponent<LifeTotalCounter3D>().ShowValue(KayceeStorage.FleetingLife, true);
                }
                GameObject theDeck = Singleton<DeckReviewSequencer>.Instance.gameObject;
                Singleton<ViewController>.Instance.LockState = ViewLockState.Unlocked;
                //Singleton<ViewController>.Instance.back = ViewLockState.Unlocked;
                Singleton<ViewController>.Instance.controlMode = ViewController.ControlMode.MapNoDeckReview;
                theDeck.transform.parent = GameObject.Find("GameTable").transform;
                theDeck.transform.localPosition = new Vector3(0, 5.01f, 1.5f);
                theDeck.transform.localScale = new Vector3(1, 1, 1);

                List<CardInfo> cards = new List<CardInfo>(RunState.Run.playerDeck.Cards);
                cards.RemoveAll((CardInfo x) => x.HasTrait(Trait.EatsWarrens));

                Singleton<MagnificusGameFlowManager>.Instance.StartCoroutine(Singleton<DeckReviewSequencer>.Instance.cardArray.DisplayUntilCancelled(cards, null, () => Singleton<ViewManager>.Instance.CurrentView != View.MapDeckReview && Singleton<ViewManager>.Instance.CurrentView != View.Candles, null, null));

                Singleton<ViewManager>.Instance.Controller.LockState = ViewLockState.Unlocked;
                float pauseTime = CardPile.GetPauseBetweenCardTime(RunState.Run.playerDeck.Cards.Count);
                pauseTime *= RunState.Run.playerDeck.Cards.Count;
                yield return new WaitForSeconds(pauseTime + 0.15f);
                if (!(KayceeStorage.IsKaycee && MagnificusMod.Generation.challenges.Contains("FadingMox"))) { GameObject.Find("GameTable").transform.Find("LifePainting").gameObject.GetComponent<SineWaveMovement>().enabled = true; }
                Singleton<ViewController>.Instance.LockState = ViewLockState.Unlocked;
                Singleton<ViewController>.Instance.SwitchToControlMode(ViewController.ControlMode.MapNoDeckReview);
                yield break;
            }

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
