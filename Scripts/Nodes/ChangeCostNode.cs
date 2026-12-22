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
                if (component.Anim.FaceDown)
		    return;
		if (this.done)
		{
		    GameObject.Find("TESTSTONE").GetComponent<BoxCollider>().size = new Vector3(0f, 0f, 0f);
		    GameObject.Find("TESTSTONE").SetActive(false);
		    GameObject.Destroy(GameObject.Find("costPillar"));
		    component.ExitBoard(0.3f, new Vector3(-1f, -1f, 6f));
		    Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, true);
		    this.confirmStone.Exit();
		    if (Singleton<GameFlowManager>.Instance != null)
			Singleton<GameFlowManager>.Instance.TransitionToGameState(GameState.Map, null);
		    SaveManager.SaveToFile(true);
		}
		else
		{
		    Singleton<ViewManager>.Instance.SwitchToView(View.Choices, false, true);
		    component.ExitBoard(0.3f, new Vector3(-1f, -1f, 6f));
		    GameObject.Find("TESTSTONE").GetComponent<BoxCollider>().size = new Vector3(0f, 0f, 0f);
		    Tween.LocalPosition(GameObject.Find("costPillar").transform, new Vector3(0, 4.2f, 1.6f), 0.3f, 0.1f, Tween.EaseOut);
		    Tween.LocalRotation(GameObject.Find("costPillar").transform, new Vector3(0, 0, 0), 0.25f, 0.1f, Tween.EaseIn);
		    updateCostPillar(new List<GemType>());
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

            public IEnumerator removeselectablecardfromdeckie(SelectableCard component)
            {
                this.cardpickedfromdeck.Remove(component);
                this.cd = 0;
                GameObject table = GameObject.Find("GameTable");
                Tween.LocalPosition(component.transform, new Vector3(0f, 1.15f, 1.5f), 0.25f, 0.1f, Tween.EaseIn, Tween.LoopType.None, null, null, true);
		Tween.LocalPosition(GameObject.Find("costPillar").transform, new Vector3(0, 4.2f, 0), 0.3f, 0.1f, Tween.EaseOut);
		Tween.LocalRotation(GameObject.Find("costPillar").transform, new Vector3(-15f, 0, 0), 0.25f, 0.1f, Tween.EaseIn);
                Tween.LocalRotation(component.transform, new Vector3(75f, 0, 0), 0.2f, 0.1f, Tween.EaseIn, Tween.LoopType.None, null, null, true);
                yield return new WaitForSeconds(0.355f);
		component.transform.SetParent(GameObject.Find("costPillar").transform.Find("Anim").Find("Rotator"));
		component.transform.localPosition = new Vector3(0f, 6.7f, 0f);
		component.transform.localRotation = Quaternion.Euler(90f, 0, 0);
                GameObject.Instantiate(Resources.Load("prefabs\\specialnodesequences\\ConfirmStoneButton")).name = "TESTSTONE";
                GameObject.Find("TESTSTONE").AddComponent<BoxCollider>().size = new Vector3(1.4f, 0.2f, 2.1f);
                this.confirmStone = GameObject.Find("TESTSTONE").GetComponentInChildren<ConfirmStoneButton>();
                GameObject.Find("TESTSTONE").transform.position = new Vector3(table.transform.position.x, 25.75f, -2.3f + table.transform.position.z);
                Tween.Position(GameObject.Find("TESTSTONE").transform, new Vector3(table.transform.position.x, 14.75f, -2f + table.transform.position.z), 0.35f, 0.1f, null, Tween.LoopType.None, null, null, true);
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
		updateCostPillar(component.Info.gemsCost);
                yield return this.confirmStone.WaitUntilConfirmation();
                CardModificationInfo cardModificationInfo = new CardModificationInfo();
                List<GemType> noCost = new List<GemType>();
                //bool flag = component.Info.name == "mag_BellMage" && component.Info.HasModFromCardMerge();
                //if (flag)
                //{
		//List<Texture> nothin = new List<Texture>();
		//component.Info.gemsCost = noCost;
		//component.Info.decals = nothin;
		//cardModificationInfo.bloodCostAdjustment = 1;
		//nothin = null;
                //}
		// Very old arg stuff
                if (component.Info.gemsCost.Count > 0)
                {
		    List<GemType> newCost = new List<GemType>();
		    foreach (GemType gem in component.Info.GemsCost) {
			newCost.Add(getChangedCost(gem));
		    }
                    cardModificationInfo.nullifyGemsCost = true;
		    cardModificationInfo.addGemCost = newCost;
                }
                component.Anim.SetFaceDown(true, false);
                yield return new WaitForSeconds(0.25f);
                component.Anim.FaceDown = true;
                AudioController.Instance.PlaySound2D("magnificus_brush_splatter_bleach", MixerGroup.None, 0.5f, 0f, null, null, null, null, false);
		Transform rotator = GameObject.Find("costPillar").transform.Find("Anim").Find("Rotator").transform;
		GameObject smoke = GameObject.Find("costPillar").transform.Find("Smoke").gameObject;
		smoke.SetActive(true);
		smoke.GetComponent<ParticleSystem>().Play();
		Tween.LocalRotation(rotator, new Vector3(0, 180, 0), 0.65f, 0f, Tween.EaseIn);
		Tween.LocalRotation(rotator, new Vector3(0, 359, 0), 0.65f, 0.655f, Tween.EaseOut);
		Tween.LocalRotation(rotator, new Vector3(0, 177, 0), 0.35f, 1.35f, Tween.EaseIn);
		Tween.LocalRotation(rotator, new Vector3(0, 180, 0), 0.01f, 1.7f, Tween.EaseIn);
		Tween.LocalRotation(rotator, new Vector3(0, 359, 0), 0.35f, 1.75f, Tween.EaseOut);
		Tween.LocalRotation(rotator, new Vector3(0, 175, 0), 0.15f, 2f, Tween.EaseWobble);
		Tween.LocalRotation(rotator, new Vector3(0, 340, 0), 0.15f, 2.15f, Tween.EaseWobble);
		Tween.LocalRotation(rotator, new Vector3(0, 0, 0), 0.1f, 2.3f, Tween.EaseOut);
                RunState.Run.playerDeck.ModifyCard(component.Info, cardModificationInfo);
                component.SetInfo(component.Info);
                yield return new WaitForSeconds(1.6f);
                AudioController.Instance.PlaySound2D("magnificus_brush_splatter_color", MixerGroup.None, 0.5f, 0f, null, null, null, null, false);
                yield return new WaitForSeconds(0.6f);
		smoke.GetComponent<ParticleSystem>().Stop();
                yield return new WaitForSeconds(0.85f);
                component.Anim.SetFaceDown(false, false);
                this.done = true;
                component.Anim.FaceDown = false;
                yield return new WaitForSeconds(0.25f);
                base.StartCoroutine(Singleton<TextDisplayer>.Instance.ShowUntilInput("One door opens, another closes.", -2.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true));
                this.confirmStone.Disable();
                yield break;
            }

	    private GemType getChangedCost(GemType color) {
		switch (color) {
		    case GemType.Green:
			return GemType.Blue;
		    case GemType.Blue:
			return GemType.Orange;
		    case GemType.Orange:
			return GemType.Green;
		}
		return GemType.Green;
	    }

	    private void updateCostPillar(List<GemType> color) {
		foreach (Transform child in GameObject.Find("costPillar").transform.Find("Anim").Find("Rotator")) {
		    if (!child.gameObject.name.Contains("MoxPref"))
			continue;
		    bool enabled = false;
		    if (child.gameObject.name.Contains("emerald")  && color.Contains(GemType.Orange))
			enabled = true;				  
		    if (child.gameObject.name.Contains("ruby")     && color.Contains(GemType.Blue))
			enabled = true;				  
		    if (child.gameObject.name.Contains("sapphire") && color.Contains(GemType.Green))
			enabled = true;
		    float xScale = child.gameObject.name.Contains("sapphire") ? 1.8f : 1.6f;
		    child.Find("Gem").gameObject.GetComponent<MeshRenderer>().material.mainTextureScale = new Vector2(enabled ? 1f : xScale, 1f);
		}
	    }

            public IEnumerator sequencer(CostChangeEvent tradeCardsData)
            {
                this.done = false;

		GameObject pillar = GameObject.Instantiate((GameObject)Resources.Load("prefabs/finalemagnificus/MarbleColumn"));
		pillar.name = "costPillar";
		pillar.transform.parent = base.transform;
		pillar.transform.localPosition = new Vector3(0f, 4.2f, 1.65f);
		pillar.transform.localScale = new Vector3(0.4f, 0.2f, 0.4f);

		GameObject smoke = GameObject.Instantiate(GameObject.Find("MagnificusEnvironment").transform.Find("MarbleColumn_Opponent").Find("Smoke").gameObject);
		smoke.name = "Smoke";
		smoke.transform.parent = pillar.transform;
		smoke.transform.localScale = new Vector3(0.15f, 0.15f, 0.15f);
		smoke.transform.localPosition = Vector3.up * 3f;
		smoke.GetComponent<ParticleSystem>().playOnAwake = false;
		smoke.GetComponent<ParticleSystem>().startSize = 1f;
		smoke.GetComponent<ParticleSystem>().startSpeed = 1f;
		smoke.SetActive(false);

		GameObject emerald = GameObject.Instantiate(GameObject.Find("emeraldMoxPref"));
		emerald.transform.parent = pillar.transform.Find("Anim").Find("Rotator");
		emerald.transform.localPosition = new Vector3(0f, 6.7f, -1.35f);
		emerald.transform.localScale = new Vector3(0.15f, 0.2f, 0.15f);
		emerald.transform.localRotation = Quaternion.Euler(45f, 0, 0);
		emerald.transform.Find("Gem").gameObject.GetComponent<MeshRenderer>().material.color = new Color(0.25f, 1f, 0.25f, 1);

		GameObject ruby = GameObject.Instantiate(GameObject.Find("rubyMoxPref"));
		ruby.transform.parent = pillar.transform.Find("Anim").Find("Rotator");
		ruby.transform.localPosition = new Vector3(1.35f, 7.25f, 0.5f);
		ruby.transform.localScale = new Vector3(0.16f, 0.35f, 0.2f);
		ruby.transform.Find("Gem").gameObject.GetComponent<MeshRenderer>().material.color = new Color(1f, 0.5f, 0, 1f);

		GameObject sapphire = GameObject.Instantiate(GameObject.Find("sapphireMoxPref"));
		sapphire.transform.parent = pillar.transform.Find("Anim").Find("Rotator");
		sapphire.transform.localPosition = new Vector3(-1.35f, 7.25f, 0.5f);
		sapphire.transform.localScale = new Vector3(0.175f, 0.25f, 0.175f);
		sapphire.transform.Find("Gem").gameObject.GetComponent<MeshRenderer>().material.color = new Color(0.25f, 0.25f, 1f, 1f);

		updateCostPillar(new List<GemType>());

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
                if (!SavedVars.LearnedMechanics.Contains("costchange"))
                {
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("You must learn the power of change.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Open your mind to new possibilities, at the expense of what you know.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    SavedVars.LearnedMechanics += "costchange;";
                }
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Select a card, one which will have its mind altered.", -2.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
                if (listOfCards.Count < 1)
                { 
		    // yoohoo
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Your cards are too narrow-minded...", -2.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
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
