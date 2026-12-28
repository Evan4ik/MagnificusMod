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
    public class ShopNode
    {
        public class ShopEvent : SpecialNodeData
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

            public string name = "cardshop";
        }

	public class cardshop : CardChoicesSequencer
	{
	    CardPile deckPile2;
	    GameObject deckObject;

	    CardPile sideDeckPile;
	    GameObject sideDeckObject;

	    bool clickEnabled = false;

	    public IEnumerator sequencer(ShopEvent tradeCardsData)
	    {

		clickEnabled = false;

		if (config.isometricMode == true)
		{
		    Singleton<FirstPersonController>.Instance.enabled = false;
		    Tween.LocalPosition(Singleton<FirstPersonController>.Instance.transform, new Vector3(Singleton<FirstPersonController>.Instance.transform.localPosition.x, 9.72f, Singleton<FirstPersonController>.Instance.transform.localPosition.z), 0.3f, 0);

		}
		Singleton<ViewManager>.Instance.SwitchToView(View.BoardCentered, false, true);



		if (!SavedVars.LearnedMechanics.Contains("shoptutorial"))
		    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("You step foot into a small store.." + ((RunState.Run.regionTier > 0) ? " A brief respite from your winding travels." : "."), -0.5f, 0.15f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);


		GameObject shopObjects = GameObject.Instantiate<GameObject>(new GameObject());
		shopObjects.transform.parent = base.transform;
		shopObjects.name = "shopObjects";
		shopObjects.transform.localPosition = new Vector3(0, 0, 0);
		GameObject table = GameObject.Find("GameTable");
		deckObject = Instantiate(Singleton<CardPile>.Instance.gameObject);
		deckPile2 = deckObject.GetComponent<CardPile>();
		deckObject.transform.parent = shopObjects.transform;
		deckObject.transform.localPosition = new Vector3(3.05f, 5.01f, 0.55f);

		deckPile2.cardbackPrefab.gameObject.transform.Find("StaticCard").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Tools.getImage("magcardback.png");
		deckPile2.cardbackPrefab.gameObject.transform.Find("StaticCard").gameObject.SetActive(true);
		deckPile2.cardbackPrefab.gameObject.transform.Find("BendableCard").gameObject.SetActive(false);//THIS IS IT
		Singleton<MagnificusGameFlowManager>.Instance.StartCoroutine(deckPile2.SpawnCards(RunState.Run.playerDeck.Cards.Count, 0f));//this
		deckPile2.CursorSelectStarted = (Action<MainInputInteractable>)Delegate.Combine(deckPile2.CursorSelectStarted, new Action<MainInputInteractable>(delegate (MainInputInteractable i)
		{
		    this.deckAction(false);
		}));
		//GlitchOutAssetEffect.GlitchModel(GameObject.Find("MagnificusAnim").transform, false, true);
		//ChallengeActivationUI.TryShowActivation(KayceeFixes.ChallengeManagement.MasterBosses);

		if (!SavedVars.LearnedMechanics.Contains("shoptutorial"))
		    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Your [c:g1]deck[c:] is stored in this pile.. ", -0.5f, 0.15f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);


		sideDeckObject = Instantiate(Singleton<CardPile>.Instance.gameObject);
		sideDeckPile = sideDeckObject.GetComponent<CardPile>();
		sideDeckObject.transform.parent = shopObjects.transform;
		sideDeckObject.transform.localPosition = new Vector3(3.05f, 5.01f, -1.3f);
		sideDeckObject.name = "ShopDeck1";
		deckObject.name = "ShopDeck2";

		GameObject sidePrefab = Instantiate(sideDeckPile.cardbackPrefab.gameObject);
		sidePrefab.transform.Find("StaticCard").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Tools.getImage("moxcardback.png");
		sideDeckPile.cardbackPrefab = sidePrefab;
		sideDeckPile.cardbackPrefab.gameObject.transform.Find("StaticCard").gameObject.SetActive(true);
		sideDeckPile.cardbackPrefab.gameObject.transform.Find("BendableCard").gameObject.SetActive(false);//THIS IS IT
		Singleton<MagnificusGameFlowManager>.Instance.StartCoroutine(sideDeckPile.SpawnCards(10, 0f));//this
		sideDeckPile.CursorSelectStarted = (Action<MainInputInteractable>)Delegate.Combine(sideDeckPile.CursorSelectStarted, new Action<MainInputInteractable>(delegate (MainInputInteractable i)
		{
		    this.deckAction(true);
		}));

		if (!SavedVars.LearnedMechanics.Contains("shoptutorial"))
		{
		    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput(".. And your [c:g1]side deck[c:] is stored here, where you can adjust it as you see fit. ", -1f, 0.2f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
		}

		if (Generation.challenges.Contains("RandomSidedeck") && SaveManager.saveFile.ascensionActive)
		{
		    GlitchOutAssetEffect.GlitchModel(sideDeckObject.transform, false, true);
		    ChallengeActivationUI.TryShowActivation(KayceeFixes.ChallengeManagement.RandomSidedeck);
		    if (!SavedVars.LearnedMechanics.Contains("shoptutorial"))
		    {
			yield return new WaitForSeconds(0.5f);
			yield return Singleton<TextDisplayer>.Instance.ShowUntilInput(".. Hmmph, I guess it was not meant to be..", -0.25f, 0.2f, Emotion.Anger, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
		    }
		}


		yield return new WaitForSeconds(1f);

		if (!SavedVars.LearnedMechanics.Contains("shoptutorial"))
		    SavedVars.LearnedMechanics += "shoptutorial;";

		createCard("MoxSapphire", shopObjects.transform, new Vector3(-2.5f, 5.01f, 0.5f), 5, true, "Cardpack sapphire", "cardpack_sapphire.png");
		createCard("MoxRuby", shopObjects.transform, new Vector3(-1f, 5.01f, 0.5f), 5, true, "Cardpack ruby", "cardpack_ruby.png");
		createCard("MoxEmerald", shopObjects.transform, new Vector3(0.5f, 5.01f, 0.5f), 5, true, "Cardpack emerald", "cardpack_emerald.png");

		List<string> masterMox = new List<string>
		{
		    "MoxDualGO",
		    "MoxDualOB",
		    "MoxDualBG"
		};
		int masterDex = RunState.Run.regionTier != 0 && RunState.Run.regionTier < 4 ? RunState.Run.regionTier - 1 : Random.RandomRangeInt(0, masterMox.Count);
		if (RunState.Run.regionTier == 0 && MagSave.layout.Contains("2")) masterDex = 2;
		else if (RunState.Run.regionTier == 0 && MagSave.layout.Contains("3")) masterDex = 1;
		else if (RunState.Run.regionTier == 4 || RunState.Run.regionTier == 0 && MagSave.layout.Contains("1")) masterDex = 0;

		float x4 = -0.25f;
		if (RunState.Run.regionTier > 0 && RunState.Run.regionTier != 4 && !Generation.minimap || RunState.Run.regionTier > 0 && RunState.Run.regionTier != 4 && SavedVars.HasMap == true && SavedVars.HasMapIcons == false) { x4 = 0.5f; }

		createCard(masterMox[masterDex], shopObjects.transform, new Vector3(x4, 5.01f, -1.5f), 7, false);

		createCard("Squirrel", shopObjects.transform, new Vector3(1.82f, 5.01f, -0.62f), 0, false, "n", "exitshop.png", "exitShop");

		float x8 = -1.85f;
		if (RunState.Run.regionTier > 0 && RunState.Run.regionTier != 4 && !Generation.minimap || RunState.Run.regionTier > 0 && RunState.Run.regionTier != 4 && SavedVars.HasMap == true && SavedVars.HasMapIcons == false) { x8 = -1f; }
		createCard("mag_magnusspell", shopObjects.transform, new Vector3(x8, 5.01f, -1.5f), 4, false, "Ethereal Gems");

		if (RunState.Run.regionTier > 0 && RunState.Run.regionTier != 4 && SavedVars.HasMap == true && SavedVars.HasMapIcons == false)
		{
		    createCard("Squirrel", shopObjects.transform, new Vector3(-2.5f, 5.01f, -1.5f), 4, false, "Fill In Minimap", "minimap.png");
		}

		createCard("Squirrel", GameObject.Find("GameTable").transform, new Vector3(2.24f, 4.01f, 0.5999f), 0, false, "n", "backarrow.png", "sidedeckBack");
		yield return new WaitForSeconds(0.25f);
		shopObjects.transform.localPosition = new Vector3(0, 0, 0);
		clickEnabled = true;

		if (Generation.challenges.Contains("Tuition") && SaveManager.saveFile.ascensionActive && !SavedVars.LearnedMechanics.Contains("tuitiontutorial") && RunState.Run.currency < 0)
		{
		    SavedVars.LearnedMechanics += "tuitiontutorial;";
		    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Ahh.. Hmm.. Curious.", -0.5f, 0.15f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
		    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("It seems like you actually owe [c:g2]ME[c:] crystals!", -0.5f, 0.15f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
		    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Hah, perhaps it is only fair... For me to charge for my education.", -0.5f, 0.15f, Emotion.Anger, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
		}

		if (RunState.Run.currency >= 0) {
		    Singleton<TextDisplayer>.Instance.ShowMessage(string.Format("[c:g3]~ {0} Crystal{1} ~[c:]", RunState.Run.currency, (RunState.Run.currency != 1) ? "s" : ""), Emotion.Laughter, TextDisplayer.LetterAnimation.WavyJitter);
		} else {
		    ChallengeActivationUI.TryShowActivation(KayceeFixes.ChallengeManagement.Tuition);
		    Singleton<TextDisplayer>.Instance.ShowMessage(string.Format("[c:bR]~ You owe me {0} Crystal{1}! ~[c:]", Math.Abs(RunState.Run.currency), (RunState.Run.currency != 1) ? "s" : ""), Emotion.Laughter, TextDisplayer.LetterAnimation.WavyJitter);
		}

		yield break;
	    }

	    public void AddPricetag(SelectableCard card, int priceIndex, float tweenDelay)
	    {
		GameObject gameObject = GameObject.Instantiate<GameObject>(Singleton<BuyPeltsSequencer>.Instance.pricetagPrefab);
		gameObject.transform.SetParent(card.transform);
		gameObject.transform.localPosition = new Vector3(-0.4f + UnityEngine.Random.value * 0.1f, 0.95f, -0.085f);
		gameObject.transform.localEulerAngles = new Vector3(-90f, -90f, 90f);
		gameObject.name = "pricetag";
		gameObject.GetComponentInChildren<Renderer>().material.mainTexture = Singleton<BuyPeltsSequencer>.Instance.pricetagTextures[priceIndex];
		Tween.LocalRotation(gameObject.transform, new Vector3(290f + Random.RandomRangeInt(5, -5), 90f, 270f), 0.25f, tweenDelay, Tween.EaseOut, Tween.LoopType.None, null, null, true);
	    }

	    public void createCard(string cardName, Transform parent, Vector3 position, int price, bool faceDown = true, string displayName = "", string image = "", string nameOverride = "")
	    {
		CardInfo dinfo = CardLoader.GetCardByName(cardName);
		if (image != "" && !faceDown)
		{
		    dinfo.SetPortrait(Tools.getImage(image));
		}

		GameObject gameObject = GameObject.Instantiate<GameObject>(Singleton<SelectableCardArray>.Instance.selectableCardPrefab);
		gameObject.transform.SetParent(parent);
		SelectableCard component = gameObject.GetComponent<SelectableCard>();
		component.SetEnabled(false);
		if (displayName == "n")
		{
		    dinfo.displayedName = "";
		    component.renderInfo.hiddenAttack = true;
		    component.renderInfo.hiddenHealth = true;
		    component.renderInfo.baseTextureOverride = Tools.getImage((!config.oldCardDesigns) ? "finalecardbacknobars.png" : "spellcardback.png");
		    if (!config.oldCardDesigns)
		    {
			component.gameObject.GetComponentInChildren<MagCardFrame>().setCardBars(false);
			component.gameObject.GetComponentInChildren<MagCardFrame>().setTheme("spell");
		    }
		}
		else if (displayName != "") { dinfo.displayedName = displayName; }
		if (image != "" && faceDown)
		{
		    component.SetCardback(Tools.getImage(image));
		    if (!config.oldCardDesigns) component.gameObject.GetComponentInChildren<MagCardFrame>().gameObject.SetActive(false);
		}
		Singleton<SelectableCardArray>.Instance.TweenInCard(component.transform, position, 0f, false);
		component.Anim.PlayQuickRiffleSound();
		component.Initialize(dinfo, new Action<SelectableCard>(this.action), null, false, null);
		component.GetComponent<Collider>().enabled = true;
		this.created.Add(component);
		if (price > 0) { this.AddPricetag(component, price, 0.25f); }
		component.Anim.SetFaceDown(faceDown, true);
		if (nameOverride != "") { component.name = nameOverride; }


		component.CursorEntered = (Action<MainInputInteractable>)Delegate.Combine(component.CursorEntered, new Action<MainInputInteractable>(delegate (MainInputInteractable m)
		{
		    Tween.LocalRotation(component.transform, new Vector3(90, 3, 0), 0.1f, 0);
		}));

		component.CursorExited = (Action<MainInputInteractable>)Delegate.Combine(component.CursorExited, new Action<MainInputInteractable>(delegate (MainInputInteractable m)
		{
		    Tween.LocalRotation(component.transform, new Vector3(90, 0, 0), 0.1f, 0);
		}));

	    }

	    public IEnumerator cardpackOpen(SelectableCard component, string type)
	    {
		Singleton<ViewController>.Instance.LockState = ViewLockState.Locked;
		yield return new WaitForSeconds(0.76f);
		Vector3 packpos = component.gameObject.transform.localPosition;
		AudioController.Instance.PlaySound2D("gbc_pack_open", MixerGroup.None, 0.5f, 0f, null, null, null, null, false);
		for (int i = 0; i < 3; i++)
		{
		    packpos.x = 0.1f;
		    Tween.LocalPosition(component.gameObject.transform, packpos, 0.2f, 0);
		    yield return new WaitForSeconds(0.11f);
		    packpos.x = 0.3f;
		    Tween.LocalPosition(component.gameObject.transform, packpos, 0.1f, 0);
		    if (i == 2)
		    {
			component.SetCardback(Tools.getImage("cardpack_" + type + "1.png"));
		    }
		    yield return new WaitForSeconds(0.11f);
		}
		packpos.x = 0.2f;
		cardPackCards = new List<SelectableCard>();
		Tween.LocalPosition(component.gameObject.transform, packpos, 0.1f, 0);
		packpos.y -= 5;
		yield return new WaitForSeconds(0.2f);
		for (int i = 0; i < 5; i++)
		{
		    GameObject gameObject = GameObject.Instantiate<GameObject>(Singleton<SelectableCardArray>.Instance.selectableCardPrefab);
		    gameObject.transform.SetParent(base.transform);
		    SelectableCard component2 = gameObject.GetComponent<SelectableCard>();
		    GemType gemType = GemType.Green;
		    switch (type)
		    {
			case "ruby":
			    gemType = GemType.Orange;
			    break;
			case "emerald":
			    gemType = GemType.Green;
			    break;
			case "sapphire":
			    gemType = GemType.Blue;
			    break;
		    }
		    int random = Random.RandomRangeInt(0, 100);

		    List<CardInfo> list = (i < 3) ? CardLoader.GetUnlockedCards((i == 1 && random < 89 || i != 1) ? CardMetaCategory.ChoiceNode : CardMetaCategory.Rare, CardTemple.Wizard).FindAll((CardInfo x) => x.gemsCost.Count > 0 && x.gemsCost[0] == gemType && (x.gemsCost.Count == 1 || x.gemsCost.Count > 1 && x.gemsCost[0] == x.gemsCost[1])) : CardLoader.GetUnlockedCards((i == 1 && random < 89 || i != 1) ? CardMetaCategory.ChoiceNode : CardMetaCategory.Rare, CardTemple.Wizard);
		    CardInfo packCard = list.Count <= 0 ? CardLoader.GetCardByName("Geck") : CardLoader.Clone(list[SeededRandom.Range(0, list.Count, Environment.TickCount)]);

		    component2.Initialize(packCard, new Action<SelectableCard>(Singleton<SelectableCardArray>.Instance.OnCardSelected), null, false, new Action<SelectableCard>(Singleton<SelectableCardArray>.Instance.OnCardInspected));
		    component2.SetEnabled(false);
		    Singleton<SelectableCardArray>.Instance.displayedCards.Add(component2);
		    if (i < 3)
		    {
			Singleton<SelectableCardArray>.Instance.TweenInCard(component2.transform, new Vector3(-1.5f + (1.5f * i), 5.01f, 0.5f), 0.2f);
		    }
		    else
		    {
			Singleton<SelectableCardArray>.Instance.TweenInCard(component2.transform, new Vector3(-0.75f + (1.5f * (i - 3)), 5.01f, -1.45f), 0.2f);
		    }
		    component2.Anim.PlayQuickRiffleSound();
		    component2.Initialize(packCard, new Action<SelectableCard>(this.getdeckcard), null, false, null);
		    component2.GetComponent<Collider>().enabled = true;
		    cardPackCards.Add(component2);
		    yield return new WaitForSeconds(0.1f);
		}
		Tween.LocalPosition(component.gameObject.transform, packpos, 0.1f, 0);
		yield return new WaitForSeconds(0.11f);
		switch (type)
		{
		    case "emerald":
			component.gameObject.transform.localPosition = new Vector3(0.5f, 5.01f, 0.5f);
			break;
		    case "ruby":
			component.gameObject.transform.localPosition = new Vector3(-1f, 5.01f, 0.5f);
			break;
		    case "sapphire":
			component.gameObject.transform.localPosition = new Vector3(-2.5f, 5.01f, 0.5f);
			break;
		}
		component.SetCardback(Tools.getImage("cardpack_" + type + ".png"));
		component.gameObject.transform.Find("pricetag").gameObject.SetActive(true);
		yield break;
	    }

	    public void getdeckcard(SelectableCard component)
	    {
		openingCardPack = false;
		RunState.Run.playerDeck.AddCard(component.Info);
		component.ExitBoard(0.25f, new Vector3(0, 1, 1));
		base.StartCoroutine(removeOtherCardPackCards());
		Tween.LocalPosition(GameObject.Find("shopObjects").transform, new Vector3(0, 0, 0), 0.01f, 0.25f);
	    }

	    public IEnumerator removeOtherCardPackCards()
	    {
		yield return new WaitForSeconds(0.25f);
		Singleton<ViewController>.Instance.LockState = ViewLockState.Unlocked;
		foreach (SelectableCard info in cardPackCards)
		{
		    info.ExitBoard(0f, new Vector3(0, 0, 0));
		}
		yield break;
	    }

	    public void action(SelectableCard component)
	    {
		if (openingCardPack || !clickEnabled)
		{
		    return;
		}

		int oldCurrency = RunState.Run.currency;

		if (component.Info.displayedName.Contains("Cardpack"))
		{
		    if (RunState.Run.currency >= 5)
		    {
			Vector3 packpos = component.gameObject.transform.localPosition;
			GameObject.Find("shopObjects").transform.localPosition = new Vector3(0f, -9f, 0f);
			packpos.y += 9f;
			component.gameObject.transform.localPosition = packpos;
			string type = component.Info.DisplayedNameEnglish.Split(' ')[1];
			Tween.LocalPosition(component.gameObject.transform, new Vector3(0.2f, 5.11f + 9f, -0.55f), 0.75f, 0f);
			component.gameObject.transform.Find("pricetag").gameObject.SetActive(false);
			openingCardPack = true;
			base.StartCoroutine(cardpackOpen(component, type));
			RunState.Run.currency -= 5;
			SavedVars.AS_Purchases++;
		    }
		}
		else if (component.Info.name == "MoxSapphire" && component.Info.mods.Count < 1)
		{
		    component.Anim.PlayTransformAnimation();
		    List<CardInfo> list3 = new List<CardInfo>();
		    MagCurrentNode.editSideDeck(1, 0, -1);
		    component.SetInfo(CardLoader.GetCardByName("MoxRuby"));
		    //if (SaveManager.saveFile.ascensionActive && MagnificusMod.Generation.challenges.Contains("IronMaiden")) { component.Info.mods.Add(new CardModificationInfo(0, 1)); }
		    return;
		}
		else if (component.Info.name == "MoxRuby" && component.Info.mods.Count < 1)
		{
		    component.Anim.PlayTransformAnimation();
		    List<CardInfo> list4 = new List<CardInfo>();
		    MagCurrentNode.editSideDeck(-1, 1, 0);
		    component.SetInfo(CardLoader.GetCardByName("MoxEmerald"));
		    //if (SaveManager.saveFile.ascensionActive && MagnificusMod.Generation.challenges.Contains("IronMaiden")) { component.Info.mods.Add(new CardModificationInfo(0, 1)); }
		    return;
		}
		else if (component.Info.name == "MoxEmerald" && component.Info.mods.Count < 1)
		{
		    component.Anim.PlayTransformAnimation();
		    List<CardInfo> list5 = new List<CardInfo>();
		    MagCurrentNode.editSideDeck(0, -1, 1);
		    component.SetInfo(CardLoader.GetCardByName("MoxSapphire"));
		    //if (SaveManager.saveFile.ascensionActive && MagnificusMod.Generation.challenges.Contains("IronMaiden")) { component.Info.mods.Add(new CardModificationInfo(0, 1)); }
		    return;
		}
		else if (component.gameObject.name == "sidedeckBack")
		{
		    Singleton<ViewManager>.Instance.SwitchToView(View.BoardCentered, false, true);
		    GameObject.Find("sidedeckBack").transform.position = new Vector3(342.24f, 13.73f, -339.4001f);
		    GameObject.Find("shopObjects").transform.position = new Vector3(GameObject.Find("GameTable").transform.position.x, 9.72f, GameObject.Find("GameTable").transform.position.z);
		    foreach (SelectableCard selectableCard in this.MoxDeck)
		    {
			selectableCard.ExitBoard(0.3f, new Vector3(-1f, -1f, 6f));
		    }
		    foreach (SelectableCard selectableCard2 in this.Deck)
		    {
			selectableCard2.ExitBoard(0.3f, new Vector3(-1f, -1f, 6f));
		    }
		    File.WriteAllText(SaveManager.SaveFolderPath + "MagnificusModSave.gwsave", SaveManager.ToJSON(MagCurrentNode.GetNodeStuff(false, true)));
		    return;
		}
		else if (component.Info.name.Contains("MoxDual"))
		{
		    if (RunState.Run.currency >= 7)
		    {
			SavedVars.AS_Purchases++;
			RunState.Run.currency -= 7;
			component.ExitBoard(0.3f, new Vector3(-1f, -1f, 6f));
			RunState.Run.playerDeck.AddCard(CardLoader.GetCardByName(component.Info.name));
			SaveManager.SaveToFile();
		    }
		    else
		    {
			component.Anim.StrongNegationEffect();
		    }


		}
		else if (component.Info.name == "mag_magnusspell")
		{
		    if (RunState.Run.playerDeck.Cards.FindAll((CardInfo x) => x.HasTrait(Trait.EatsWarrens)).Count >= ((SaveManager.saveFile.ascensionActive && Generation.challenges.Contains("SmallSpellbook")) ? 2 : 4))
		    {
			base.StartCoroutine(fullSpellBook());
			return;
		    }
		    if (RunState.Run.currency >= 4)
		    {
			RunState.Run.currency -= 4;
			SavedVars.AS_Purchases++;
			RunState.Run.playerDeck.AddCard(CardLoader.GetCardByName("mag_magnusspell"));
			Singleton<ItemsManager>.Instance.UpdateItems(false);
			component.ExitBoard(0.3f, new Vector3(-1f, -1f, 6f));
		    }
		    else
		    {
			component.Anim.StrongNegationEffect();
		    }
		}
		else if (component.Info.displayedName == "Fill In Minimap")
		{
		    if (RunState.Run.currency >= 4)
		    {
			GameObject.DestroyImmediate(GameObject.Find("MapParent"));
			Generation.minimap = true;
			SavedVars.AS_Purchases++;
			SavedVars.HasMapIcons = true;
			SavedVars.ExploredRooms = "all";
			SaveManager.SaveToFile();
			Generation.CreateMiniMap(true);
			RunState.Run.currency -= 4;
			component.ExitBoard(0.3f, new Vector3(-1f, -1f, 6f));
		    }
		    else
		    {
			component.Anim.StrongNegationEffect();
		    }
		}
		else if (component.gameObject.name == "exitShop")
		{
		    if (Singleton<GameFlowManager>.Instance != null)
		    {
			Singleton<TextDisplayer>.Instance.Clear();
			foreach (SelectableCard selectableCard3 in this.created)
			{
			    selectableCard3.ExitBoard(0.3f, new Vector3(-1f, -1f, 6f));
			}
			GameObject gameObject3 = GameObject.Find("Player");
			NavigationZone3D shopZone = GameObject.Find("Player").GetComponentInChildren<FirstPersonController>().currentZone;
			if (GameObject.Find("Player").GetComponentInChildren<FirstPersonController>().currentZone.transform.Find("nodeIcon") != null)
			{
			    float nodeDelay = config.isometricMode ? 0.75f : 0f;
			    base.StartCoroutine(showNodeIcon(nodeDelay, GameObject.Find("Player").GetComponentInChildren<FirstPersonController>().currentZone));
			}
			if (RunState.Run.regionTier == 0)
			{
			    GameObject.Find("Player").GetComponentInChildren<FirstPersonController>().currentZone = GameObject.Find("x4 y7").GetComponent<NavigationZone3D>();
			    MagCurrentNode.SaveNode("x4 y7");
			}
			else
			{
			    string currentNode = GameObject.Find("Player").GetComponentInChildren<FirstPersonController>().currentZone.gameObject.name;
			    string[] y = currentNode.Split('y');
			    int y1 = int.Parse(y[1]);
			    y1 -= 1;
			    string newCords = y[0] + "y" + y1;
			    GameObject.Find("Player").GetComponentInChildren<FirstPersonController>().currentZone = GameObject.Find(newCords).GetComponent<NavigationZone3D>();
			    SavedVars.ExploredRooms = Generation.exploredRooms;
			    MagCurrentNode.SaveNode(newCords);
			}
			float delay = config.isometricMode ? 0.4f : 0.1f;
			Tween.Position(GameObject.Find("GameTable").transform, new Vector3(GameObject.Find("GameTable").transform.position.x, -110f, GameObject.Find("GameTable").transform.position.z), 0.15f, delay, null, Tween.LoopType.None, null, null, true);
			GameObject.Destroy(GameObject.Find("shopObjects"));
			SaveManager.SaveToFile(false);
			GameObject.Find("Player").GetComponentInChildren<FirstPersonController>().LookAtDirection(LookDirection.North, false);
			if (config.isometricMode == false)
			{
			    Singleton<ViewManager>.Instance.SwitchToView(View.FirstPerson, false, true);
			    GameObject.Find("Player").GetComponentInChildren<FirstPersonController>().LookAtDirection(LookDirection.North, false);
			    GameObject.Find("Player").GetComponentInChildren<FirstPersonController>().enabled = true;
			    GameObject.Find("Player").GetComponentInChildren<ViewController>().allowedViews = new List<View>();
			    Tween.FieldOfView(GameObject.Find("PixelCameraParent").transform.Find("Pixel Camera").gameObject.GetComponent<Camera>(), 65f, 0.5f, 0);
			    GameObject.Find("Player").transform.Find("PixelCameraParent").transform.localPosition = new Vector3(0, 7, -6.86f);
			}
			else
			{
			    Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, true);
			    shopZone.events.Add(Generation.shop);
			    base.StartCoroutine(Generation.unIsometricTransition());
			}
			File.WriteAllText(SaveManager.SaveFolderPath + "MagnificusModSave.gwsave", SaveManager.ToJSON(MagCurrentNode.GetNodeStuff(false, true)));
			if (RunState.Run.regionTier == 2)
			{
			    GameObject.Find("lanterns").transform.position = new Vector3(0, 0, 0);
			}
			return;
		    }

		}

		if (RunState.Run.currency != oldCurrency)
		    Singleton<TextDisplayer>.Instance.ShowMessage(string.Format("[c:g3]~ {0} Crystal{1} ~[c:]", RunState.Run.currency, (RunState.Run.currency != 1) ? "s" : ""), Emotion.Laughter, TextDisplayer.LetterAnimation.WavyJitter);

	    }

	    public IEnumerator fullSpellBook()
	    {
		yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Ah, but your [c:g1]spell book[c:] is full...", -0.15f, 0.15f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
		Singleton<TextDisplayer>.Instance.ShowMessage(string.Format("[c:g3]~ {0} Crystal{1} ~[c:]", RunState.Run.currency, (RunState.Run.currency != 1) ? "s" : ""), Emotion.Laughter, TextDisplayer.LetterAnimation.WavyJitter);

	    }

	    public IEnumerator showNodeIcon(float delay, NavigationZone3D currentZone)
	    {
		currentZone.transform.Find("nodeIcon").transform.localScale = new Vector3(0, 0, 0);
		yield return new WaitForSeconds(delay);
		currentZone.transform.Find("nodeIcon").transform.localScale = new Vector3(0.25f, 0.25f, 0.25f);
		currentZone.transform.Find("nodeIcon").transform.position = new Vector3(currentZone.transform.position.x, 13f, currentZone.transform.position.z);
	    }
	    public void deckAction(bool side)
	    {
		if (!clickEnabled) { return; }
		Singleton<ViewManager>.Instance.SwitchToView(View.MapDeckReview, false, true);
		if (!side)
		{
		    this.Deck = new List<SelectableCard>();
		    GameObject.Find("sidedeckBack").transform.localPosition = new Vector3(4.45f, 5.01f, 1);
		    GameObject.Find("shopObjects").transform.position = new Vector3(0f, -9f, 0f);


		    List<CardInfo> cards = new List<CardInfo>(RunState.Run.playerDeck.Cards);
		    cards.RemoveAll((CardInfo x) => x.HasTrait(Trait.EatsWarrens));


		    GameObject theDeck = Singleton<DeckReviewSequencer>.Instance.gameObject;
		    theDeck.transform.parent = GameObject.Find("GameTable").transform;
		    theDeck.transform.localPosition = new Vector3(-0.35f, 5.01f, 1.15f);

		    Singleton<MagnificusGameFlowManager>.Instance.StartCoroutine(Singleton<DeckReviewSequencer>.Instance.cardArray.DisplayUntilCancelled(cards, null, () => GameObject.Find("shopObjects").transform.position.y >= 0, null, null));

		    /*for (int i = 0; i < theDeck.transform.childCount; i++)
		      {
		      this.Deck.Add(theDeck.transform.GetChild(i).gameObject.GetComponent<SelectableCard>());
		      }*/
		}
		else
		{
		    this.MoxDeck = new List<SelectableCard>();
		    GameObject.Find("sidedeckBack").transform.localPosition = new Vector3(4.45f, 5.01f, 1);
		    GameObject.Find("shopObjects").transform.position = new Vector3(0f, -9f, 0f);
		    MagCurrentNode.GetSideDeck();

		    List<CardInfo> cards = new List<CardInfo>();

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
			cards.Add(cardByName);
		    }
		    for (int k = 0; k < int.Parse(array3[1]); k++)
		    {
			CardInfo cardByName2 = CardLoader.GetCardByName("MoxEmerald");
			cards.Add(cardByName2);
		    }
		    for (int l = 0; l < int.Parse(array3[2]); l++)
		    {
			CardInfo cardByName3 = CardLoader.GetCardByName("MoxSapphire");
			cards.Add(cardByName3);
		    }

		    int[] amts = { 0, 0, 0 };
		    string[] mixCards = SavedVars.MixCards != null ?  SavedVars.MixCards.Split(';') : new string[0];
		    foreach (CardInfo card in cards)
		    {
			int idx = 0;
			if (card.name == "MoxEmerald") { idx = 1; }
			else if (card.name == "MoxSapphire") { idx = 2; }

			//if (SaveManager.saveFile.ascensionActive && MagnificusMod.Generation.challenges.Contains("IronMaiden")) { card.mods.Add(new CardModificationInfo(0, 1)); }
			string mixMox = "";
			foreach (string mix in mixCards) {
			    if (!mix.Contains(card.name + "#" + amts[idx])) continue;
			    mixMox = mix;
			    break;
			}
			if (mixMox == "")
			    continue;

			CardPileFixes.AddMixMod(mixMox, card);
			amts[idx]++;
		    }

		    for (int i = 0; i < cards.Count; i++)
		    {
			GameObject gameObject = GameObject.Instantiate<GameObject>(Singleton<SelectableCardArray>.Instance.selectableCardPrefab);
			gameObject.transform.SetParent(GameObject.Find("GameTable").transform);
			SelectableCard component2 = gameObject.GetComponent<SelectableCard>();
			component2.Initialize(cards[i], new Action<SelectableCard>(this.action), null, false);
			component2.SetEnabled(false);
			component2.SetInfo(cards[i]);
			Singleton<SelectableCardArray>.Instance.displayedCards.Add(component2);//component2.transform.position = new Vector3(1.3f * num4 - 2.5f - num4 / 5 * 6.5f, 5.01f, 0.5f + num4 / 5 * 2);

			float layer = i % 5;

			component2.transform.localPosition = new Vector3(-3.35f + (1.5f * layer), 5.25f, (i < 5) ? 2.15f : 0f);
			component2.Anim.PlayQuickRiffleSound();

			component2.SetCardback(Tools.getImage("magcardback.png"));

			Tween.LocalPosition(component2.transform, new Vector3(component2.transform.localPosition.x, 5.01f + (0.02f * layer), component2.transform.localPosition.z), 0.1f, (i / 35.0f));

			component2.GetComponent<Collider>().enabled = true;

			component2.CursorEntered = (Action<MainInputInteractable>)Delegate.Combine(component2.CursorEntered, new Action<MainInputInteractable>(delegate (MainInputInteractable m)
			{
			    if (!component2.FaceDown)
			    Tween.LocalPosition(component2.transform.Find("Quad").Find("CardBase"), new Vector3(0, 0, -0.1f), 0.1f, 0);
			}));

			component2.CursorExited = (Action<MainInputInteractable>)Delegate.Combine(component2.CursorExited, new Action<MainInputInteractable>(delegate (MainInputInteractable m)
			{
			    Tween.LocalPosition(component2.transform.Find("Quad").Find("CardBase"), Vector3.zero, 0.1f, 0);
			}));

			this.MoxDeck.Add(component2);
		    }
		}
	    }

	    public List<SelectableCard> MoxDeck = new List<SelectableCard>();

	    public static bool openingCardPack = false;

	    public List<SelectableCard> Deck = new List<SelectableCard>();

	    public List<SelectableCard> cardPackCards = new List<SelectableCard>();

	    public List<SelectableCard> created = new List<SelectableCard>();
	}
    }
}
