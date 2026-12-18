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
using Random = UnityEngine.Random;
using SavedVars = MagnificusMod.SaveVariables;
using Pixelplacement;

namespace MagnificusMod
{
    public class BleachNode {
	public class BleachEvent : SpecialNodeData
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

	    public string name = "bleachnpaint";
	}

	public class bleachnpaint : CardChoicesSequencer
	{
	    public bool bleached = false;
	    public ConfirmStoneButton confirmStone { get; set; }

	    public void removeselectablecardfromdeck(SelectableCard component)
	    {
		base.StartCoroutine(this.removeselectablecardfromdeckie(component, true));
	    }

	    public void cardpickingupscropt(SelectableCard component)
	    {
		//bool flag = component.Info.HasModFromCardMerge();
		if (component.Anim.FaceDown)
		{
		    return;
		}
		if (bleached)
		{
		    component.ExitBoard(0.3f, new Vector3(-1f, -1f, 6f));
		    this.confirmStone.Exit();
		    Destroy(GameObject.Find("pottery"));
		    Destroy(GameObject.Find("TESTSTONE"));
		    Singleton<GameFlowManager>.Instance.TransitionToGameState(GameState.Map, null);
		}
		else
		{
		    Tween.LocalPosition(GameObject.Find("pottery").transform, new Vector3(-2, 5, 1), 0.25f, 0);
		    this.cd = 0;
		    component.ExitBoard(0.3f, new Vector3(-1f, -1f, 6f));
		    GameObject.Find("TESTSTONE").GetComponent<BoxCollider>().size = new Vector3(0f, 0f, 0f);
		    GameObject.Find("TESTSTONE").SetActive(false);
		    GameObject.Find("Player").GetComponentInChildren<ViewManager>().SwitchToView(View.Choices, false, false);
		    List<CardInfo> list = new List<CardInfo>(RunState.DeckList);
		    list.RemoveAll((CardInfo x) => x.SpecialAbilities.Contains(SpecialTriggeredAbility.RandomCard) || x.traits.Contains(Trait.Pelt) || x.traits.Contains(Trait.EatsWarrens) || x.name.Contains("edaxio"));
		    list.RemoveAll((CardInfo x) => x.Abilities.Count < 1);
		    GameObject theDeck = Singleton<DeckReviewSequencer>.Instance.gameObject;
		    theDeck.transform.parent = GameObject.Find("GameTable").transform;
		    theDeck.transform.localScale = new Vector3(1, 1, 1);
		    theDeck.transform.localPosition = new Vector3(0, 5.01f, -2f);
		    Singleton<MagnificusGameFlowManager>.Instance.StartCoroutine(Singleton<DeckReviewSequencer>.Instance.cardArray.SelectCardFrom(list, null, new Action<SelectableCard>(this.removeselectablecardfromdeck)));
		    for (int i = 0; i < theDeck.transform.childCount; i++)
		    {
			this.cardpickedfromdeck.Add(theDeck.transform.GetChild(i).gameObject.GetComponent<SelectableCard>());
		    }
		}
	    }

	    public IEnumerator removeselectablecardfromdeckie(SelectableCard component, bool run)
	    {
		this.cardpickedfromdeck.Remove(component);
		this.cd = 0;
		GameObject table = GameObject.Find("GameTable");
		Tween.Position(component.transform, new Vector3(table.transform.position.x, 14.75f, -1f + table.transform.position.z), 0.15f, 0.1f, null, Tween.LoopType.None, null, null, true);
		Tween.LocalPosition(GameObject.Find("pottery").transform, new Vector3(-1.5f, 5f, -0.75f), 0.15f, 0.1f);
		yield return new WaitForSeconds(0.2f);
		GameObject.Instantiate(Resources.Load("prefabs\\specialnodesequences\\ConfirmStoneButton")).name = "TESTSTONE";
		GameObject.Find("TESTSTONE").AddComponent<BoxCollider>().size = new Vector3(1.4f, 0.2f, 2.1f);
		GameObject.Find("TESTSTONE").transform.Find("Anim").Find("model").Find("ConfirmButton").Find("Quad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = (Resources.Load("art/cards/copycard_button") as Texture2D);
		GameObject.Find("TESTSTONE").transform.Find("Anim").Find("model").Find("ConfirmButton").Find("Quad").gameObject.GetComponent<MeshRenderer>().material.color = new Color(1, 1, 1, 1);
		this.confirmStone = GameObject.Find("TESTSTONE").GetComponentInChildren<ConfirmStoneButton>();
		confirmStone.currentHighlightedColor = new Color(0.85f, 0.85f, 0.85f, 1);
		confirmStone.currentInteractableColor = new Color(1f, 1, 1, 1);
		GameObject.Find("TESTSTONE").transform.position = new Vector3(table.transform.position.x, 25.75f, -2.6f + table.transform.position.z);
		Tween.Position(GameObject.Find("TESTSTONE").transform, new Vector3(table.transform.position.x, 14.75f, -2.6f + table.transform.position.z), 0.15f, 0.1f, null, Tween.LoopType.None, null, null, true);
		foreach (SelectableCard VARIABLE in this.cardpickedfromdeck)
		{
		    VARIABLE.ExitBoard(0.3f, new Vector3(-1f, -1f, 6f));
		}
		component.gameObject.GetComponent<BoxCollider>().enabled = true;
		component.Initialize(component.Info, new Action<SelectableCard>(this.cardpickingupscropt), null, false, null);
		this.confirmStone.Enter();
		yield return this.confirmStone.WaitUntilConfirmation();
		bool failBleach = false;
		this.confirmStone.Unpress();
		component.SetCardback(Tools.getImage("magcardback.png"));
		component.Anim.SetFaceDown(true);
		yield return new WaitForSeconds(0.03f);
		CardModificationInfo componentInfoShite = new CardModificationInfo();

		if (component.Info.Abilities.Count > 0)
		{
		    List<Ability> toNegate = component.Info.Abilities;
		    componentInfoShite.negateAbilities = toNegate.Count == 1 ? toNegate : new List<Ability> { toNegate[UnityEngine.Random.Range(0, toNegate.Count)] };

		    bool unbleachableAbility = false;
		    foreach (Ability negate in componentInfoShite.negateAbilities)
		    {
			if (AbilitiesUtil.GetInfo(negate).powerLevel < 0) { unbleachableAbility = true; break; }
		    }
		    if (unbleachableAbility && Generation.challenges.Contains("WeakBleach") && SaveManager.saveFile.ascensionActive)
		    {
			failBleach = true;
			componentInfoShite.negateAbilities = new List<Ability>();
		    }
		}

		//componentInfoShite.fromCardMerge = true;
		RunState.Run.playerDeck.ModifyCard(component.Info, componentInfoShite);

		AbilityInfo bleachedAbility = (!failBleach) ? AbilitiesUtil.GetInfo(componentInfoShite.negateAbilities[0]) : AbilitiesUtil.GetInfo(Ability.Flying);
		component.SetInfo(component.Info);
		component.Anim.FaceDown = true;
		AudioController.Instance.PlaySound2D("magnificus_brush_splatter_bleach", MixerGroup.None, 0.5f, 0f, null, null, null, null, false);
		yield return new WaitForSeconds(0.5f);
		AudioController.Instance.PlaySound2D("magnificus_brush_splatter_color", MixerGroup.None, 0.5f, 0f, null, null, null, null, false);
		component.Anim.SetFaceDown(false);
		component.coll.enabled = false;
		bleached = true;

		this.confirmStone.Disable();
		Tween.Position(GameObject.Find("TESTSTONE").transform, new Vector3(table.transform.position.x - 10f, 30.75f, -2.6f + table.transform.position.z), 0.15f, 0.1f, null, Tween.LoopType.None, null, null, true);

		component.Anim.FaceDown = false;
		GameObject.Find("TESTSTONE").GetComponent<BoxCollider>().size = new Vector3(0f, 0f, 0f);

		yield return new WaitForSeconds(0.25f);
		if (!failBleach)
		{
		    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput(String.Format("Your {0} is now free of its {1}...", component.Info.displayedName, bleachedAbility.rulebookName), -2.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
		    yield return new WaitForSeconds(0.25f);
		    if (bleachedAbility.powerLevel < 0)
		    {
			component.Anim.StrongNegationEffect();
			yield return new WaitForSeconds(0.55f);
			yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Hmm.. The essence of that sigil does not resonate with your card..", -0.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);

		    }
		    else
		    {
			component.Anim.PlaySacrificeParticles();
			bool hasAttackIcon = component.Info.specialStatIcon != SpecialStatIcon.None && StatIconInfo.GetIconInfo(component.Info.specialStatIcon).appliesToAttack;
			bool hasHealthIcon = component.Info.specialStatIcon != SpecialStatIcon.None && StatIconInfo.GetIconInfo(component.Info.specialStatIcon).appliesToHealth;


			bool boostAttack = component.Info.Attack <= component.Info.Health + Random.RandomRangeInt(-1, 1) && !hasAttackIcon;
			bool boostHealth = (component.Info.Health <= component.Info.Attack + Random.RandomRangeInt(-1, 1) || !boostAttack) && !hasHealthIcon;

			int attack = (boostAttack) ? Convert.ToInt32(Math.Ceiling(bleachedAbility.powerLevel / 2.5f)) : 0;
			int health = (boostHealth) ? Convert.ToInt32(Math.Ceiling((bleachedAbility.powerLevel + 1.0f) / 2.0f)) : 0;
			health -= Convert.ToInt32(Math.Floor(attack * 1.5f));
			if (health < 0) { health = 0; }

			string describe = "power";
			if (boostHealth && !boostAttack) { describe = "gourd"; }
			else if (!boostHealth && boostAttack) { describe = "strength"; }

			CardModificationInfo statMod = new CardModificationInfo(attack, health);
			RunState.Run.playerDeck.ModifyCard(component.Info, statMod);
			component.SetInfo(component.Info);
			yield return new WaitForSeconds(0.525f);
			yield return Singleton<TextDisplayer>.Instance.ShowUntilInput((health == 0 && attack == 0) ? ".. It appears nothing was gained" : String.Format("The essence of the sigil has imbued the card with more {0}.", describe), -0.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);

		    }
		}
		else
		{
		    ChallengeActivationUI.TryShowActivation(KayceeFixes.ChallengeManagement.WeakBleach);
		    if (!KayceeStorage.DialogueEvent2)
		    {
			yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Hmph.. My bleach.. failed?", -2.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
			yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Was this your doing, challenger?", -2.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
			KayceeStorage.DialogueEvent2 = true;
		    }
		    else
		    {
			yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Hmph..", -2.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
		    }
		}
		component.coll.enabled = true;

		yield break;
	    }

	    public IEnumerator sequencer(BleachEvent tradeCardsData)
	    {
		bleached = false;
		this.cd = 0;
		GameObject.Find("Player").GetComponentInChildren<ViewManager>().SwitchToView(View.Choices, false, false);
		yield return new WaitForSeconds(1f);
		List<CardInfo> listOfCards = new List<CardInfo>(RunState.DeckList);
		listOfCards.RemoveAll((CardInfo x) => x.SpecialAbilities.Contains(SpecialTriggeredAbility.RandomCard) || x.traits.Contains(Trait.Pelt) || x.traits.Contains(Trait.EatsWarrens) || x.name.Contains("edaxio"));
		listOfCards.RemoveAll((CardInfo x) => (x.Abilities.Count < 1 || x.Abilities.Count == 1 && x.Abilities[0] == Ability.None));
		GameObject pot = Instantiate(Resources.Load("prefabs/items/BleachPotItem") as GameObject);
		pot.name = "pottery";
		pot.GetComponent<Animator>().enabled = false;
		pot.transform.parent = base.transform;
		pot.transform.localPosition = new Vector3(-2f, 5, 1);
		GameObject theDeck = Singleton<DeckReviewSequencer>.Instance.gameObject;
		theDeck.transform.parent = GameObject.Find("GameTable").transform;
		theDeck.transform.localScale = new Vector3(1, 1, 1);
		theDeck.transform.localPosition = new Vector3(0, 5.01f, -2f);
		Singleton<MagnificusGameFlowManager>.Instance.StartCoroutine(Singleton<DeckReviewSequencer>.Instance.cardArray.SelectCardFrom(listOfCards, null, new Action<SelectableCard>(this.removeselectablecardfromdeck)));
		for (int i = 0; i < theDeck.transform.childCount; i++)
		{
		    this.cardpickedfromdeck.Add(theDeck.transform.GetChild(i).gameObject.GetComponent<SelectableCard>());
		}

		if (SavedVars.LearnedMechanics.Contains("bleaching"))
		{
		    base.StartCoroutine(Singleton<TextDisplayer>.Instance.ShowUntilInput("Select a card to imbue with a lost sigils strength..", -0.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true));
		}
		else
		{
		    SavedVars.LearnedMechanics += "bleaching;";
		    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Here I will allow you to [c:g1]bleach[c:] a card of one of its sigils..", -2.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
		    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("When bleached, the card will imbue the power of its lost sigil,", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
		    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("and get much [c:g2]stronger[c:] depending on the sigils raw strength.", -0.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);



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
