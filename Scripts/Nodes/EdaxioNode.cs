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
    public class EdaxioNode {

        public class EdaxioEvent : SpecialNodeData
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

            public string name = "magedaxio";
        }

        public class magedaxio : CardChoicesSequencer
        {
            public ConfirmStoneButton confirmStone { get; set; }

            public static bool took = false;

            public void pickUpEdaxio(SelectableCard component)
            {
                if (!took)
                {
                    took = true;
                    RunState.Run.playerDeck.AddCard(component.Info);
                    component.gameObject.GetComponent<SineWaveMovement>().enabled = false;
                    component.ExitBoard(0.3f, Vector3.zero);
                    Singleton<GameFlowManager>.Instance.TransitionToGameState(GameState.Map, null);
                }
            }
            public IEnumerator sequencer(EdaxioEvent tradeCardsData)
            {
                yield return new WaitForSeconds(0.5f);
                Tween.Position(GameObject.Find("Player").transform, new Vector3(GameObject.Find("Player").transform.position.x, 9.5f, GameObject.Find("Player").transform.position.z), 0.15f, 0);
                took = false;
                GameObject.Find("GameTable").transform.Find("light").gameObject.SetActive(false);
                Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, true);
                yield return new WaitForSeconds(0.75f);
                GameObject gameObject = GameObject.Instantiate<GameObject>(Singleton<SelectableCardArray>.Instance.selectableCardPrefab);
                gameObject.transform.SetParent(base.transform);
                SelectableCard component = gameObject.GetComponent<SelectableCard>();
                component.SetInfo(CardLoader.GetCardByName("mag_edaxiolegs"));
                if (RunState.Run.regionTier == 2)
                {
                    component.SetInfo(CardLoader.GetCardByName("mag_edaxiotorso"));
                }
                else if (RunState.Run.regionTier == 3)
                {
                    component.SetInfo(CardLoader.GetCardByName("mag_edaxioarms"));
                }
                else if (RunState.Run.regionTier == 4)
                {
                    component.SetInfo(CardLoader.GetCardByName("mag_edaxiohead"));
                }
                component.Initialize(component.Info, new Action<SelectableCard>(Singleton<SelectableCardArray>.Instance.OnCardSelected), null, false, new Action<SelectableCard>(Singleton<SelectableCardArray>.Instance.OnCardInspected));
                component.SetEnabled(false);
                Singleton<SelectableCardArray>.Instance.displayedCards.Add(component);
                Singleton<SelectableCardArray>.Instance.TweenInCard(component.transform, new Vector3(0.2601f, 9.91f, -2.6f), 0, false);
                component.gameObject.transform.rotation = Quaternion.Euler(45, 0, 0);
                component.GetComponent<Collider>().enabled = false;
                component.Anim.PlayQuickRiffleSound();
                component.Initialize(component.Info, new Action<SelectableCard>(this.pickUpEdaxio), null, false, null);
                yield return new WaitForSeconds(Time.deltaTime * 0f);
                this.cardpickedfromdeck.Add(component);
                yield return new WaitForSeconds(Time.deltaTime);
                Tween.LocalPosition(component.gameObject.transform, new Vector3(0.26f, 5.91f, -2.6f), 0.75f, 0);
                yield return new WaitForSeconds(0.8f);
                component.GetComponent<Collider>().enabled = true;
                component.gameObject.AddComponent<SineWaveMovement>();
                component.gameObject.GetComponent<SineWaveMovement>().originalPosition = new Vector3(0.26f, 6.41f, -2.6f);
                component.gameObject.GetComponent<SineWaveMovement>().speed = 0.7f;
                component.gameObject.GetComponent<SineWaveMovement>().yMagnitude = 0.5f;
                if (RunState.Run.regionTier == 4)
                {
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("So, you truly wish to release that tyrant..", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("I hope you understand the type of power you are dealing with..", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                }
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
