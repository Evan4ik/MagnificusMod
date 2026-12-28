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
    public class EnchantNode {

	// MODDERS !!
	//
	// You can add custom modded abilities to these pools
	// using extended properties!
	//
	// Use the function SetExtendedProperty() from the API
	// on an AbilityInfo to add them in.
	//
	// for example: `newAbility.SetExtendedProperty("Enchant_weak", true);`
	//
	// See a list of all property and pool names below

	//When nothing is sacrificed
	// ExtendedProperty("Enchant_weak")
	public static List<Ability> weak = new List<Ability> {
	    Ability.ExplodeOnDeath,
	    Ability.Reach,
	    Ability.GuardDog,
	    Ability.Submerge,
	    Ability.Strafe,
	    Ability.MoveBeside,
	    Ability.Sharp,
	    SigilCode.MoxCycling.ability,
	    Ability.Flying,
	    Ability.StrafePush,
	    //special
	    Ability.EdaxioTorso,
	    Ability.GemDependant,
	};

	// ExtendedProperty("Enchant_orange")
	public static List<Ability> orange = new List<Ability> {
	    Ability.Flying,
	    Ability.Sniper,
	    Ability.Deathtouch,
	    SigilCode.RandomPower.ability,
	    SigilCode.GemAbsorber.ability,
	    Ability.ExplodeGems,
	    SigilCode.MagDropRubyOnDeath.ability,
	    SigilCode.SummonRunes.ability,
	    Ability.Sharp,
	    Ability.BuffGems,
	    SigilCode.FrostyA.ability,
	    // special
	    Ability.EdaxioLegs,
	    SigilCode.FadingA.ability,
	};

	// ExtendedProperty("Enchant_green")
	public static List<Ability> green = new List<Ability> {
	    SigilCode.GemGuardianFix.ability,
	    SigilCode.MagDropEmeraldOnDeath.ability,
	    Ability.DebuffEnemy,
	    Ability.BuffNeighbours,
	    SigilCode.ImprovedSteelTrap.ability,
	    SigilCode.GoobertDebuff.ability,
	    SigilCode.NullifySigils.ability,
	    SigilCode.WispOnHit.ability,
	    Ability.SwapStats,
	    Ability.DeathShield,
	    SigilCode.MagDropSpear.ability,
	    Ability.StrafePush,
	    //special
	    Ability.GemDependant,
	    SigilCode.LifeUpOmega.ability, // + 1 hp
	};

	// ExtendedProperty("Enchant_blue")
	public static List<Ability> blue = new List<Ability> {
	    SigilCode.MagDropSapphireOnDeath.ability,
	    SigilCode.BlueMageDraw.ability,
	    Ability.RandomAbility,
	    SigilCode.AstralProjection.ability,
	    SigilCode.MoxSelect.ability,
	    Ability.DrawRabbits,
	    SigilCode.MoxStrafe.ability,
	    Ability.DrawRandomCardOnDeath,
	    SigilCode.AddCardToDeck.ability,
	    Ability.CreateBells,
	    SigilCode.DrawMoxOnHit.ability,
	    // special
	    Ability.EdaxioLegs,
	    SigilCode.FadingA.ability,
	};

	// When sacrificing a card with mods on it.
	// This is mixed together with the cards color pool
	// (where weaker sigils are removed)
	// ExtendedProperty("Enchant_subrare")
	public static List<Ability> subrare = new List<Ability> {
	    SigilCode.FecundityCycle.ability,
	    Ability.GainAttackOnKill,
	    SigilCode.BoneMarrow.ability,
	    Ability.Tutor,
	    SigilCode.Stimulation.ability,
	    SigilCode.WhirlwindSpell.ability,
	    SigilCode.PlatingWork.ability,
	    SigilCode.Animator.ability,
	    SigilCode.DrawMoxFromSideDeck.ability,
	    SigilCode.LifeSteal.ability,
	    SigilCode.OrluHit.ability,
	    Ability.DeathShield,
	    SigilCode.MidasTouchA.ability,
	    //special
	    SigilCode.StrongPull.ability,  // Adds health
	    Ability.EdaxioHead,
	    Ability.EdaxioArms,
	    SigilCode.FamiliarA.ability,
	};

	// Rare card
	// This is mixed together with the cards color pool
	// (where weaker sigils are removed)
	// ExtendedProperty("Enchant_rare")
	public static List<Ability> rare = new List<Ability> {
	    Ability.SplitStrike,
	    SigilCode.DrawSpell.ability,
	    SigilCode.Chaos.ability,
	    SigilCode.MixMox.ability,
	    SigilCode.Stimulation.ability,
	    SigilCode.Gemification.ability,
	    SigilCode.MidasTouchA.ability,
	    SigilCode.FecundityCycle.ability,
	    SigilCode.OrluHit.ability,
	    SigilCode.BleeneDraw.ability,
	    Ability.SquirrelOrbit,
	    //special
	    Ability.DrawCopyOnDeath, // Add brittle if gem/free
	    Ability.EdaxioHead,
	    Ability.EdaxioArms,
	    SigilCode.FamiliarA.ability,
	};

	public enum RarityValue {
	    SuperWeak,
	    Weak,
	    Default,
	    SubRare,
	    Rare,
	}

        public class EnchantEvent : SpecialNodeData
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

            public string name = "enchant";
        }


        public class enchant : CardChoicesSequencer
        {
	    private List<List<Color>> bookColors = new List<List<Color>> {
		new List<Color> { new Color(0.5f, 1f, 0.3f, 1), new Color(0.95f, 1f, 0.9f, 1) },
		new List<Color> { new Color(1f, 0.6f, 0.2f, 1), new Color(1f, 0.95f, 0.9f, 1) },
		new List<Color> { new Color(0.3f, 0.4f, 1f, 1f), new Color(0.8f, 0.95f, 1f, 1f) },
	    };

            public List<Ability> selected = new List<Ability>();
            public ConfirmStoneButton confirmStone { get; set; }

            public ConfirmStoneButton confirmStoneTwo { get; set; }

            public string sacrificingWho = "idk";

	    private bool tutorialDone = true;
            public bool doneSacrifice = false;
            public void removeselectablecardfromdeck(SelectableCard component)
            {
                base.StartCoroutine(this.removeselectablecardfromdeckie(component));
            }

            public void cardpickingupscropt(SelectableCard component)
            {
                GameObject fireSlot = GameObject.Find("enchantmentSlot");
                if (timesDone > 0)
                {
                    Destroy(fireSlot);
                    Destroy(GameObject.Find("TBruins"));
                    confirmStone.Disable();
                    confirmStoneTwo.Disable();
		    if (base.transform.Find("TESTSTONE") != null)
			Destroy(base.transform.Find("TESTSTONE").gameObject);
		    if (base.transform.Find("TESTTWO") != null)
			Destroy(base.transform.Find("TESTTWO").gameObject);
		    confirmStone = null;
		    confirmStoneTwo = null;
                    component.ExitBoard(0.3f, new Vector3(-1f, -1f, 6f));
                    Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, true);
                    //base.StartCoroutine(LeshyAnimationController.Instance.TakeOffMask());
                    if (Singleton<GameFlowManager>.Instance != null)
                        Singleton<GameFlowManager>.Instance.TransitionToGameState(GameState.Map, null);
                    SaveManager.SaveToFile(true);
                }
                else
                {
                    Singleton<ViewManager>.Instance.SwitchToView(View.MapDefault);
                    Tween.LocalPosition(fireSlot.transform, new Vector3(0.2f, 5f, 2.46f), 0.3f, 0.2f, null, Tween.LoopType.None, null, null, true);
                    Tween.LocalPosition(GameObject.Find("TBruins").transform, new Vector3(-0.25f, 0, 0), 0.3f, 0.2f, null, Tween.LoopType.None, null, null, true);

                    component.ExitBoard(0.3f, new Vector3(-1f, -1f, 6f));
                    if (!doneSacrifice)
                    {
                        GameObject.Find("TESTSTONE").GetComponent<BoxCollider>().size = new Vector3(0f, 0f, 0f);
                        GameObject.Find("TESTSTONE").SetActive(false);

			int index = 0;
			foreach(Transform book in GameObject.Find("TBruins").transform.Find("flyingbooks")) {
			    Tween.Color(book.gameObject.GetComponent<MeshRenderer>().material, bookColors[index][1], 0.25f, 0f, Tween.EaseOut);
			    index++;
			}
                    }
                    GameObject.Find("TESTTWO").GetComponent<BoxCollider>().size = new Vector3(0f, 0f, 0f);
                    GameObject.Find("TESTTWO").SetActive(false);
                    List<CardInfo> deck = new List<CardInfo>(RunState.DeckList);
                    deck.RemoveAll((CardInfo x) => x.Abilities.Count >= 4 || x.HasTrait(Trait.EatsWarrens));
                    this.cardpickedfromdeck = new List<SelectableCard>();
                    GameObject theDeck = Singleton<DeckReviewSequencer>.Instance.gameObject;
                    theDeck.transform.parent = GameObject.Find("GameTable").transform;
                    theDeck.transform.localPosition = new Vector3(0, 5.01f, -1f);
                    theDeck.transform.localScale = new Vector3(1, 1, 1);
                    Singleton<MagnificusGameFlowManager>.Instance.StartCoroutine(Singleton<DeckReviewSequencer>.Instance.cardArray.SelectCardFrom(deck, null, new Action<SelectableCard>(this.removeselectablecardfromdeck)));
                    for (int i = 0; i < theDeck.transform.childCount; i++)
                    {
                        this.cardpickedfromdeck.Add(theDeck.transform.GetChild(i).gameObject.GetComponent<SelectableCard>());
                    }
                    if (deck.Count < 1)
                    {
                        base.StartCoroutine(getOutOfHere());
                    }
                }
            }

            public IEnumerator getOutOfHere()
            {
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput(".. It appears you have nothing else to offer..", -2.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
                SaveManager.SaveToFile();
                Destroy(GameObject.Find("enchantmentSlot"));
                Destroy(GameObject.Find("TBruins"));
                confirmStone.Disable();
                confirmStoneTwo.Disable();
                Destroy(base.transform.Find("TESTSTONE").gameObject);
                Destroy(base.transform.Find("TESTTWO").gameObject);
                Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, true);
                Singleton<GameFlowManager>.Instance.TransitionToGameState(GameState.Map, null);
                yield break;
            }

            public IEnumerator waitforsacrifice(SelectableCard component)
            {
                sacrificingWho = component.Info.name;
                yield return confirmStone.WaitUntilConfirmation();
                if (sacrificingWho != component.Info.name)
                {
                    yield break;
                }
                doneSacrifice = true;

		RarityValue rareValue = RarityValue.Default;

		List<CardModificationInfo> mods = new List<CardModificationInfo>(component.Info.Mods);
		mods.RemoveAll((CardModificationInfo x) => x.singletonId == "FromKaycee");

                if (mods.Count > 0) { rareValue = RarityValue.SubRare; }
                if (mods.Count > 2) { rareValue = RarityValue.Rare; }
                if (component.Info.metaCategories.Contains(CardMetaCategory.Rare)) { rareValue = RarityValue.Rare; } 
		if (component.Info.GetExtendedPropertyAsBool("EnchantSupid") == true) { rareValue = RarityValue.SuperWeak; }

                generateAbilities(component.Info.GemsCost, rareValue, component.Info.DisplayedNameLocalized, true);

                //bool displeased = SaveManager.saveFile.ascensionActive && MagnificusMod.Generation.challenges.Contains("DyingBreath");
                //if (displeased) ChallengeActivationUI.TryShowActivation(KayceeFixes.ChallengeManagement.DyingBreath);

                RunState.Run.playerDeck.RemoveCard(component.Info);

                component.Anim.PlaySacrificeParticles();
                component.Anim.PlayDeathAnimation();
                confirmStone.Exit();
                confirmStoneTwo.Exit();
                GameObject.Find("TESTSTONE").SetActive(false);
                yield return new WaitForSeconds(0.25f);
		component.transform.GetChild(0).gameObject.SetActive(true);
                yield return new WaitForSeconds(1.05f);
		component.transform.GetChild(0).gameObject.SetActive(false);
                yield return new WaitForSeconds(0.55f);
		if (!SavedVars.LearnedMechanics.Contains("newenchantment")) {
		    while (Singleton<TextDisplayer>.Instance.Displaying) // Hack because of generateAbilities using a coroutine instead of yield returning input.
			yield return new WaitForSeconds(0.35f);

		    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("And so it was.", -0.5f, 0.5f, Emotion.Curious, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
		    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput(String.Format("The learned {0}'s knowledge of its cost, all laid out.", component.Info.DisplayedNameLocalized), -0.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
		    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("One must decide, thinking carefully, who shall inherit it.", -0.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
		} else if (rareValue == RarityValue.SuperWeak) {
		    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput(String.Format("It appears the {0} has [c:bR]NO[c:] intelligent thoughts!", component.Info.DisplayedNameLocalized), -0.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
		}
                cardpickingupscropt(component);
                yield break;

            }
            public IEnumerator removeselectablecardfromdeckie(SelectableCard component)
            {
                GameObject fireSlot = GameObject.Find("enchantmentSlot");
                this.cardpickedfromdeck.Remove(component);
                this.cd = 0;
                Tween.LocalPosition(fireSlot.transform, new Vector3(0f, 5, -0.75f), 0.2f, 0.2f, null, Tween.LoopType.None, null, null, true);
                Tween.LocalPosition(GameObject.Find("TBruins").transform, new Vector3(-0.5f, 0, -3f), 0.2f, 0.2f, null, Tween.LoopType.None, null, null, true);
                Tween.LocalPosition(component.transform, new Vector3(0f, 0.01f, 0.25f), 0.4f, 0.2f, null, Tween.LoopType.None, null, null, true);
                yield return new WaitForSeconds(0.2f);
                //ProgressionData.SetMechanicLearned((MechanicsConcept)220);
                bool isTestStone = false;
                if (!doneSacrifice)
                {
                    try
                    {
                        if (!base.transform.Find("TESTSTONE").gameObject.activeSelf)
                        {
                            isTestStone = true;
                        }
                    }
                    catch { }
                    if (!isTestStone)
                    {
                        GameObject.Instantiate(Resources.Load("prefabs\\specialnodesequences\\ConfirmStoneButton")).name = "TESTSTONE";
                        GameObject.Find("TESTSTONE").AddComponent<BoxCollider>().size = new Vector3(1.4f, 0.2f, 2.1f);
                    }
                    else
                    {
                        base.transform.Find("TESTSTONE").gameObject.SetActive(true);

                    }//0.7 0.0377 0 1
                    this.confirmStone = GameObject.Find("TESTSTONE").GetComponentInChildren<ConfirmStoneButton>();
                    confirmStone.currentHighlightedColor = new Color(0.5717f, 0, 0, 1);
                    confirmStone.currentInteractableColor = new Color(1f, 0, 0, 1);
                    GameObject.Find("TESTSTONE").transform.parent = base.transform;
                    foreach (SelectableCard VARIABLE in this.cardpickedfromdeck)
                    {
                        VARIABLE.ExitBoard(0.3f, new Vector3(0.5662f, 4.999f, 2.12f));
                    }
                    this.confirmStone.Enter();
                    float onex = component.Info.HasTrait(Trait.EatsWarrens) ? 0f : -0.7f;
                    GameObject.Find("TESTSTONE").transform.localPosition = new Vector3(onex, 10, -2.3f);
                    Tween.LocalPosition(GameObject.Find("TESTSTONE").transform, new Vector3(onex, 5, -2.3f), 0.15f, 0.25f);
                    this.confirmStone.SetEnabled(true);

		    int index = 0;
		    foreach(Transform book in GameObject.Find("TBruins").transform.Find("flyingbooks")) {
			bool hasGem = component.Info.GemsCost.Contains((GemType)index) || component.Info.GemsCost.Count < 1;
			Tween.Color(book.gameObject.GetComponent<MeshRenderer>().material, bookColors[index][hasGem ? 0 : 1], 0.25f, 0f, Tween.EaseIn);
			index++;
		    }
                }
                isTestStone = false;
                try
                {
                    if (!base.transform.Find("TESTTWO").gameObject.activeSelf)
                    {
                        isTestStone = true;
                    }
                }
                catch { }
                if (!isTestStone)
                {
                    GameObject.Instantiate(Resources.Load("prefabs\\specialnodesequences\\ConfirmStoneButton")).name = "TESTTWO";
                    GameObject.Find("TESTTWO").AddComponent<BoxCollider>().size = new Vector3(1.4f, 0.2f, 2.1f);
                }
                else
                {
                    base.transform.Find("TESTTWO").gameObject.SetActive(true);

                }//0.7 0.0377 0 1
                GameObject.Find("TESTTWO").transform.Find("Anim").Find("model").Find("ConfirmButton").Find("Quad").gameObject.GetComponent<MeshRenderer>().material.color = new Color(1f, 0.66f, 0.134f, 1);
                GameObject.Find("TESTTWO").transform.Find("Anim").Find("model").Find("ConfirmButton").Find("Quad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = (Resources.Load("art/cards/statboost_button") as Texture2D);
                this.confirmStoneTwo = GameObject.Find("TESTTWO").GetComponentInChildren<ConfirmStoneButton>();
                confirmStoneTwo.currentHighlightedColor = new Color(0.6917f, 0.4838f, 0, 1);
                confirmStoneTwo.currentInteractableColor = new Color(1f, 0.5936f, 0, 1);
                GameObject.Find("TESTTWO").transform.parent = base.transform;
                foreach (SelectableCard VARIABLE in this.cardpickedfromdeck)
                {
                    VARIABLE.ExitBoard(0.3f, new Vector3(0.5662f, 4.999f, 2.12f));
                }
                if (!component.Info.HasTrait(Trait.EatsWarrens))
                {
                    this.confirmStoneTwo.Enter();
                    float twox = 0.7f;
                    if (doneSacrifice) { twox = 0f; }
                    GameObject.Find("TESTTWO").transform.localPosition = new Vector3(twox, 10, -2.3f);
                    Tween.LocalPosition(GameObject.Find("TESTTWO").transform, new Vector3(twox, 5, -2.3f), 0.15f, 0.25f);
                    this.confirmStoneTwo.SetEnabled(true);
                }
                else
                {
                    GameObject.Find("TESTTWO").transform.localPosition = new Vector3(0, -10, -2.3f);
                }
                if (!tutorialDone)
                {
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Fleeting wisdom, from past mages, hovers around.", -0.25f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("You may attempt to use it as is...", -1.0f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Or offer one of your own, and take in its knowledge.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("The choice is yours.", -0.25f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
		    tutorialDone = true;
                }
                component.gameObject.GetComponent<BoxCollider>().enabled = true;
                component.Initialize(component.Info, new Action<SelectableCard>(this.cardpickingupscropt), null, false, null);
                Coroutine otherStone = base.StartCoroutine(waitforsacrifice(component));
                yield return confirmStoneTwo.WaitUntilConfirmation();
                if (component == null) yield break;

                component.gameObject.GetComponent<BoxCollider>().enabled = true;
                CardModificationInfo cardModificationInfo = new CardModificationInfo();
                //cardModificationInfo.fromCardMerge = true;
                this.confirmStoneTwo.Unpress();
		StopCoroutine(otherStone);
                Tween.LocalPosition(this.confirmStoneTwo.transform.parent.parent.parent, new Vector3(10f, 30.75f, -2.6f), 0.15f, 0.1f, null, Tween.LoopType.None, null, null, true);
                Tween.LocalPosition(this.confirmStone.transform.parent.parent.parent, new Vector3(10f, 30.75f, -2.6f), 0.15f, 0.1f, null, Tween.LoopType.None, null, null, true);

                List<Ability> bannedAbilities = new List<Ability>();
		if (component.Info.Attack < 1) { bannedAbilities.AddRange(new List<Ability> { Ability.Sniper, Ability.Flying, Ability.SplitStrike, SigilCode.OrluHit.ability, SigilCode.FrostyA.ability, SigilCode.MidasTouchA.ability, Ability.SwapStats, Ability.EdaxioTorso }); }
                if (component.Info.Health < 2) { bannedAbilities.AddRange(new List<Ability> { Ability.SwapStats }); }
                if (component.Info.Health < 1) { bannedAbilities.AddRange(new List<Ability> { Ability.EdaxioLegs, Ability.EdaxioArms }); }
                if (component.Info.GemsCost.Count < 1 && component.Info.BloodCost < 1 && component.Info.BonesCost < 1 && component.Info.EnergyCost < 1) { bannedAbilities.AddRange(new List<Ability> { SigilCode.FamiliarA.ability }); }
		if (component.Info.Abilities.Count >= 3) { bannedAbilities.Add(Ability.DrawCopyOnDeath); }


		bannedAbilities.AddRange(component.Info.Abilities);

                List<Ability> modifySelected = new List<Ability>(selected);
		modifySelected.RemoveAll((Ability x) => bannedAbilities.Contains(x));
		bool special = false;
                if (modifySelected.Count < 1) {
		    modifySelected = new List<Ability> { Ability.GemDependant, SigilCode.FadingA.ability };
		    modifySelected.RemoveAll((Ability x) => bannedAbilities.Contains(x));
		    special = true;
		}

                Ability selectedAbility = modifySelected[SeededRandom.Range(0, modifySelected.Count, SaveManager.SaveFile.GetCurrentRandomSeed() + 1)];
                int abilityIdx = selected.IndexOf(selectedAbility);
                //bool isCurse = (abilityIdx > 1 || SaveManager.saveFile.ascensionActive && MagnificusMod.Generation.challenges.Contains("DyingBreath"));

                GameObject abilityIconsParent = GameObject.Find("abilityIconsParent");
                for (int i = 0; i < abilityIconsParent.transform.childCount; i++)
                {
                    if (i == abilityIdx)
                    {
                        Tween.LocalPosition(abilityIconsParent.transform.GetChild(i), new Vector3(-0.05f, 2f, 0.45f), 0.2f, 0, Tween.EaseInOutStrong);
                        continue;
                    }
                    Tween.LocalScale(abilityIconsParent.transform.GetChild(i), Vector3.zero, 0.25f, 0f, Tween.EaseIn);
                }
                timesDone++;

		string description = ApplyAbility(selectedAbility, component.Info);
		if (special)
		    description = "Your {0} was unable to harness any of the spilled wisdom!";
		string abilityName = AbilitiesUtil.GetInfo(selectedAbility).rulebookName;

                component.SetCardback(Tools.getImage("magcardback.png"));
                component.Anim.PlayTransformAnimation();

                component.SetInfo(component.Info);
		yield return Singleton<TextDisplayer>.Instance.ShowUntilInput(String.Format(description, component.Info.DisplayedNameLocalized, abilityName), -0.25f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
		if (!SavedVars.LearnedMechanics.Contains("newenchantment"))
                    SavedVars.LearnedMechanics += "newenchantment;";
                component.gameObject.GetComponent<BoxCollider>().enabled = true;

                yield break;
            }

            public IEnumerator sequencer(EnchantEvent tradeCardsData)
            {
                doneSacrifice = false;
                Singleton<ViewManager>.Instance.SwitchToView(View.MapDefault);
                GameObject ruins = new GameObject("TBruins");
                ruins.transform.parent = base.transform;
                ruins.transform.localPosition = new Vector3(-0.25f, 0, 0);

		GameObject flyingbooks = GameObject.Instantiate(GameObject.Find("floatingBook"));
		flyingbooks.name = "flyingbooks";
		flyingbooks.transform.parent = ruins.transform;
                flyingbooks.transform.localPosition = new Vector3(-0.2f, 5.2f, 2.8f);
                flyingbooks.transform.localScale = Vector3.one * 0.2f;
		flyingbooks.transform.rotation = Quaternion.Euler(0, 180, 0);

		foreach(Transform book in flyingbooks.transform)
		    book.gameObject.GetComponent<SineWaveMovement>().enabled = false;

		flyingbooks.transform.GetChild(0).gameObject.GetComponent<MeshRenderer>().material.color = bookColors[0][1]; // g
		flyingbooks.transform.GetChild(0).localPosition = new Vector3(8f, 1.6f, -8.3f);
		flyingbooks.transform.GetChild(0).localRotation = Quaternion.Euler(327f, 310f, 292f);

		flyingbooks.transform.GetChild(1).gameObject.GetComponent<MeshRenderer>().material.color = bookColors[1][1]; // o
		flyingbooks.transform.GetChild(1).localPosition = new Vector3(-11.8f, 3.9f, -6.3f);
		flyingbooks.transform.GetChild(1).localRotation = Quaternion.Euler(11.9f, 41.5f, 302f);

		flyingbooks.transform.GetChild(2).gameObject.GetComponent<MeshRenderer>().material.color = bookColors[2][1]; // b
		flyingbooks.transform.GetChild(2).localPosition = new Vector3(-3.3f, 5.5f, -8.8f);

		foreach(Transform book in flyingbooks.transform)
		    book.gameObject.GetComponent<SineWaveMovement>().enabled = true;

                GameObject fireSlot = GameObject.Instantiate(Singleton<CardStatBoostSequencer>.Instance.selectionSlot.gameObject);
                fireSlot.name = "enchantmentSlot";
                fireSlot.transform.parent = base.transform;
		GameObject light = new GameObject("SlotLight");
		light.transform.parent = fireSlot.transform;
		light.transform.localPosition = new Vector3(0, 4.5f, 0);
                light.AddComponent<Light>().intensity = 0;
                light.GetComponent<Light>().range = 35;
                this.timesDone = 0;
                fireSlot.transform.localPosition = new Vector3(0.2f, 5f, 2.46f);
                fireSlot.GetComponent<SelectCardFromDeckSlot>().Disable();
                Plugin p = new Plugin();
                Texture2D fire = Tools.getImage("sacrifice.png");
                Texture2D slot = Generation.slotTextures[0];
                fireSlot.transform.Find("Quad").gameObject.GetComponent<MeshRenderer>().material.color = new Color(1, 1, 1, 1);
                fireSlot.transform.Find("FireAnim").gameObject.GetComponent<MeshRenderer>().material.color = new Color(1, 1, 1, 1);
                fireSlot.SetActive(true);
                AnimatingSprite spritet = fireSlot.GetComponentInChildren<AnimatingSprite>();
                int num;
                for (int z = 0; z < spritet.textureFrames.Count; z = num + 1)
                {
                    spritet.textureFrames[z] = fire;
                    num = z;
                }
                fireSlot.GetComponentInChildren<SelectCardFromDeckSlot>().specificRenderers[0].material.mainTexture = slot;
                fireSlot.GetComponent<SelectCardFromDeckSlot>().SetColors(GameColors.Instance.brightBlue, GameColors.Instance.darkBlue, GameColors.Instance.seafoam);

                GameObject abilityIconsParent = new GameObject("abilityIconsParent");
                abilityIconsParent.transform.parent = fireSlot.transform;
                abilityIconsParent.transform.localPosition = Vector3.zero;

                GameObject abilityIconInstance = GameObject.Instantiate(GameObject.Find("CardElements").transform.Find("CardAbilityIcons_Part3").Find("DefaultIcons_1Ability").gameObject); abilityIconInstance.name = "sacrificeAbility0";
                abilityIconInstance.layer = 0;
                abilityIconInstance.SetActive(true);
                abilityIconInstance.transform.parent = abilityIconsParent.transform;
                abilityIconInstance.transform.localPosition = new Vector3(-0.75f, 1.5f, 0.45f);
                abilityIconInstance.transform.localRotation = Quaternion.Euler(35, 350, 0);
                abilityIconInstance.GetComponent<MeshRenderer>().material.color = new Color(1, 1, 1, 0.5f);
                abilityIconInstance.GetComponent<AbilityIconInteractable>().AssignAbility(Ability.BeesOnHit, CardLoader.GetCardByName("JuniorSage"), null);
                for (int i = 1; i < 4; i++)
                {
                    GameObject iconInstance = GameObject.Instantiate(abilityIconInstance);
                    iconInstance.name = "sacrificeAbility" + i;
                    iconInstance.transform.parent = abilityIconsParent.transform;
                    float xMod = (i < 2) ? -0.6f : -0.9f;
                    xMod += (i % 2 != 0) ? 1 : 0;
                    if (i == 3) xMod += 0.5f;
                    iconInstance.transform.localPosition = new Vector3(xMod, 1.5f, (i < 2) ? 0.45f : -1);
                    iconInstance.transform.localRotation = Quaternion.Euler((i < 2) ? 35 : 55, (i % 2 != 0) ? 10 : 350, 0);
                }
                abilityIconsParent.AddComponent<SineWaveMovement>().speed = 0.5f;
                abilityIconsParent.GetComponent<SineWaveMovement>().xMagnitude = 0.025f;
                abilityIconsParent.GetComponent<SineWaveMovement>().yMagnitude = 0.05f;
                generateAbilities(new List<GemType>());
                yield return new WaitForSeconds(1.25f);
                this.card = 0;
                List<CardInfo> deck = new List<CardInfo>(RunState.Run.playerDeck.Cards);
                deck.RemoveAll((CardInfo x) => x.Abilities.Count >= 4 || x.HasTrait(Trait.EatsWarrens));

                GameObject theDeck = Singleton<DeckReviewSequencer>.Instance.gameObject;
                theDeck.transform.parent = GameObject.Find("GameTable").transform;
                theDeck.transform.localPosition = new Vector3(0, 5.01f, -1f);
                theDeck.transform.localScale = new Vector3(1, 1, 1);
                Singleton<MagnificusGameFlowManager>.Instance.StartCoroutine(Singleton<DeckReviewSequencer>.Instance.cardArray.SelectCardFrom(deck, null, new Action<SelectableCard>(this.removeselectablecardfromdeck)));
                for (int i = 0; i < theDeck.transform.childCount; i++)
                {
                    this.cardpickedfromdeck.Add(theDeck.transform.GetChild(i).gameObject.GetComponent<SelectableCard>());
                }
		tutorialDone = SavedVars.LearnedMechanics.Contains("newenchantment");
		if (!tutorialDone) {
		    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Every student of mine trains carefully, absorbing as much knowledge as they can.", -0.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
		    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Knowledge, wisdom of their respective gem color, each hoping to attain true mastery!", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
		    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Here, a card's true inner skills, [c:g3]sigils[c:], can be shared amongst your deck.", -2.0f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
		    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Although, it must depart from its body in order to do so...", -1.0f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
		    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Gruesome, yes. But such is the price of progress.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
		} else {
		    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Offer a card to absorb the knowledge of another.", -0.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
		}
                if (deck.Count < 1)
                {
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput(".. Disappointing. Nobody is eligible.", -2.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
                    Destroy(fireSlot);
                    Destroy(ruins);
                    Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, true);
                    Singleton<GameFlowManager>.Instance.TransitionToGameState(GameState.Map, null);
                }
                yield break;
            }

            public void generateAbilities(List<GemType> gems, RarityValue rareValue = RarityValue.Weak, string cardName = "", bool doAnim = false)
            {
                List<Ability> tier = new List<Ability>();

		bool doStupid = false;
		if (rareValue == RarityValue.SuperWeak) { // dunce sequence!
		    doStupid = true;
		    rareValue = 0;
		}

		if (gems.Count < 1 && rareValue >= RarityValue.Default) gems.AddRange(new List<GemType> { GemType.Orange, GemType.Green, GemType.Blue } ); // Chaos!
		if (gems.Contains(GemType.Orange)) {
		    tier.AddRange(orange);
		    tier.AddRange(GetModdedAbilities("Enchant_orange"));
		}
		if (gems.Contains(GemType.Green) ) {
		    tier.AddRange(green);
		    tier.AddRange(GetModdedAbilities("Enchant_green"));
		}
		if (gems.Contains(GemType.Blue)  ) {
		    tier.AddRange(blue);
		    tier.AddRange(GetModdedAbilities("Enchant_blue"));
		}

                List<Ability> guaranteed = new List<Ability>();
		if (rareValue <= RarityValue.Weak) { 
		    tier = new List<Ability>(weak);
		    tier.AddRange(GetModdedAbilities("Enchant_weak"));
		} else if (rareValue == RarityValue.SubRare) {
		    tier.RemoveAll((Ability x) => AbilitiesUtil.GetInfo(x).powerLevel <= 1);
		    //tier.AddRange(subrare);
		    tier.AddRange(GetModdedAbilities("Enchant_subrare"));
		    guaranteed = new List<Ability>(subrare);
		    guaranteed.AddRange(GetModdedAbilities("Enchant_subrare"));
		} else if (rareValue >= RarityValue.Rare) {
		    tier.RemoveAll((Ability x) => AbilitiesUtil.GetInfo(x).powerLevel < 3);
		    tier.AddRange(rare);
		    tier.AddRange(GetModdedAbilities("Enchant_rare"));
		    guaranteed = new List<Ability>(rare);
		    guaranteed.AddRange(GetModdedAbilities("Enchant_rare"));
		}
		if (doStupid) {
		    tier.RemoveAll((Ability x) => AbilitiesUtil.GetInfo(x).powerLevel > 1);
		    tier.AddRange(weak);
		    tier.AddRange(GetModdedAbilities("Enchant_weak"));
		    guaranteed = new List<Ability>(weak);
		    guaranteed.AddRange(GetModdedAbilities("Enchant_weak"));
		}

		Debug.Log("Full tier");
		foreach(Ability ability in tier) 
		    Debug.Log(AbilitiesUtil.GetInfo(ability).rulebookName);

                selected = new List<Ability>();

                for (int i = 0; i < 4; i++)
                {
		    bool doGuaranteed = i >= 2 && guaranteed.Count > 0;
		    int poolCount = doGuaranteed ? guaranteed.Count : tier.Count;
                    int card = SeededRandom.Range(0, poolCount, SaveManager.SaveFile.GetCurrentRandomSeed());
		    Ability selectedA = doGuaranteed ? guaranteed[card] : tier[card];
                    selected.Add(selectedA);
		    tier.RemoveAll((Ability x) => x == selectedA); // this takes care of duplicates
		    guaranteed.RemoveAll((Ability x) => x == selectedA); // this takes care of duplicates
                }
                GameObject abilityIconsParent = GameObject.Find("abilityIconsParent");
		int index = 0;
		foreach(Transform abilityIcon in abilityIconsParent.transform)
                {
                    abilityIcon.gameObject.GetComponent<AbilityIconInteractable>().AssignAbility(selected[index], CardLoader.GetCardByName("JuniorSage"), null);
                    abilityIcon.gameObject.GetComponent<AbilityIconInteractable>().Ability = selected[index];
		    float opacity = 0.5f;
		    if (rareValue <= RarityValue.Weak)
			opacity = 0.35f;
		    else if (rareValue == RarityValue.SubRare)
			opacity = 0.65f;
		    else if (rareValue == RarityValue.Rare)
			opacity = 0.8f;
                    abilityIcon.gameObject.SetActive(true);
		    if (!doAnim) {
			abilityIcon.gameObject.GetComponent<MeshRenderer>().material.color = new Color(1f,1f,1f, opacity);
			index++;
			continue;
		    }
		    abilityIcon.gameObject.GetComponent<MeshRenderer>().material.color = new Color(1f,1f,1f, 0f);

                    float xMod = (index < 2) ? -0.6f : -0.9f;
                    xMod += (index % 2 != 0) ? 1 : 0;
                    if (index == 3) xMod += 0.5f;
                    Vector3 savePos = new Vector3(xMod, 1.5f, (index < 2) ? 0.45f : -1);
		    abilityIcon.localPosition = new Vector3(-0.15f, -0.35f, -0.6f);

		    Tween.LocalPosition(abilityIcon, savePos, 0.75f, 0.25f * (index + 1), Tween.EaseIn);
		    Tween.Color(abilityIcon.gameObject.GetComponent<MeshRenderer>().material, new Color(1f,1f,1f,opacity), 0.85f, 0.3f * (index + 1), Tween.EaseOut);
		    index++;
                }

                GameObject fireSlot = GameObject.Find("enchantmentSlot");

                Color color = new Color(1, 1, 1, 1);
                string description = "";
		string rareAdd = " ";

		if (gems.Contains(GemType.Green) && gems.Contains(GemType.Blue) && gems.Contains(GemType.Orange)) {
		    color = new Color(1f, 0.08f, 0.4f, 0.35f);
		    description = "The {0}'s{1} knowledge of [c:gray]disarray[c:] has been passed down.";
		} else if (gems.Contains(GemType.Green) && gems.Contains(GemType.Blue)) {
		    color = new Color(0f, 1f, 1f, 0.2f);
		    description = "The {0}'s{1} knowledge of [c:bSG]adaptability[c:] has been passed down.";
		} else if (gems.Contains(GemType.Orange) && gems.Contains(GemType.Blue)) {
		    color = new Color(1f, 0f, 1f, 0.5f);
		    description = "The {0}'s{1} knowledge of [c:R]prowess[c:] has been passed down.";
		} else if (gems.Contains(GemType.Orange) && gems.Contains(GemType.Green)) {
		    color = new Color(1f, 0.4f, 0f, 0.25f);
		    description = "The {0}'s{1} knowledge of [c:brnO]fortitude[c:] has been passed down.";
		} else if (gems.Contains(GemType.Green)) {
		    color = new Color(0f, 0.8f, 0.1f, 0.1f);
		    description = "The {0}'s{1} knowledge of [c:g1]endurance[c:] has been passed down.";
		} else if (gems.Contains(GemType.Blue)) {
		    color = new Color(0f, 0f, 0.8f, 0.2f);
		    description = "The {0}'s{1} knowledge of [c:g3]versatility[c:] has been passed down.";
		} else if (gems.Contains(GemType.Orange)) {
		    color = new Color(1f, 0.17f, 0f, 0.2f);
		    description = "The {0}'s{1} knowledge of [c:g2]battle[c:] has been passed down.";
		}

		if (rareValue == RarityValue.SubRare) {
		    color.a = 1f;
		    rareAdd = " advanced";
		} else if (rareValue == RarityValue.Rare) {
		    color = new Color(1f, 1f, 0f, 1f);
		    description = "{0}'s{1} legendary knowledge of [c:G]mysticality[c:] has been passed down.";
		}

                fireSlot.transform.Find("Quad").gameObject.GetComponent<MeshRenderer>().material.color = color;
                fireSlot.transform.Find("FireAnim").gameObject.GetComponent<MeshRenderer>().material.color = color;
                fireSlot.transform.Find("SlotLight").gameObject.GetComponent<Light>().color = color;
                fireSlot.transform.Find("SlotLight").gameObject.GetComponent<Light>().intensity = rareValue >= RarityValue.SubRare ? 3f : 1.5f;
		if (rareValue == RarityValue.Weak)
		    fireSlot.transform.Find("SlotLight").gameObject.GetComponent<Light>().intensity = 0f;

		base.StartCoroutine(Singleton<TextDisplayer>.Instance.ShowUntilInput(String.Format(description, cardName, rareAdd), -0.25f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true));

            }

	    private List<Ability> GetModdedAbilities(string pool) {
		List<AbilityInfo> moddedAbilities = AbilityManager.AllAbilityInfos.FindAll((AbilityInfo x) => x.GetExtendedProperty(pool) != null);
		return moddedAbilities.Select(item => item.ability).ToList();
	    }

	    private string ApplyAbility(Ability selectedAbility, CardInfo info)
	    {
                CardModificationInfo cardModificationInfo = new CardModificationInfo();
		int curHp = info.Health;
		int curAtk = info.Attack;

		int atkChange = 0;
		int hpChange = 0;

		string description = "Your {0} has absorbed the knowledge of [c:g2]{1}[c:] for itself!";

                if (selectedAbility == Ability.EdaxioLegs)
                {
                    selectedAbility = Ability.None;

		    hpChange = -(curHp - 1);
		    atkChange = curHp - 1;
		    description = "Your {0} is more fragile, yet more fierce.";
                }
                else if (selectedAbility == Ability.EdaxioTorso)
                {
                    selectedAbility = Ability.None;

		    hpChange = curAtk + 1;
		    atkChange = -curAtk;
		    description = "Your {0} has given up attack for defense!";
                }
                else if (selectedAbility == Ability.EdaxioHead)
                {
                    selectedAbility = Ability.None;
                    hpChange  = 1;
                    atkChange = 1;

		    description = "Your {0} has unlocked its inner potential!";
                }
                else if (selectedAbility == Ability.EdaxioArms)
                {
                    selectedAbility = Ability.None;

		    hpChange = -(curHp - 1);
		    atkChange = curHp;
		    description = "Your {0} is more fragile, yet much more fierce!";
                }
                else if (selectedAbility == Ability.GemDependant)
                {
                    atkChange = 1;
		    description = "Your {0} has grown dependant on gems to become stronger!";
                }
                else if (selectedAbility == SigilCode.FamiliarA.ability)
                {
                    cardModificationInfo.nullifyGemsCost = true;
                    cardModificationInfo.bloodCostAdjustment = -info.BloodCost;

		    description = "Your {0} is free of its cost, but dependant on company!";
                }
                else if (selectedAbility == SigilCode.LifeUpOmega.ability)
                {
		    hpChange = 1;
		    description = "Your {0} is dabbling in necromancy!";
                }
                else if (selectedAbility == SigilCode.FadingA.ability)
                {
		    hpChange = 3 - curHp;
		    if (hpChange <= 0)
			hpChange = 0;
		    atkChange = 1;
		    description = "Your {0}'s life is shorter, yet richer!";
                }
		else if (selectedAbility == SigilCode.StrongPull.ability)
		{
		    hpChange = 3 - curHp;
		    if (hpChange <= 0)
			hpChange = 0;
		    description = "Your {0} has gleamed the knowledge of orbital mechanics!";
		} else if (selectedAbility == Ability.DrawCopyOnDeath) {
		    if (info.BloodCost < 1 && info.BonesCost < 1 && info.EnergyCost < 1 && info.GemsCost.Count <= 1) {
			cardModificationInfo.abilities.Add(Ability.Brittle);
			description = "Your {0} has achieved immortality, at a price..";
		    } else {
			description = "Your {0} has achieved immortality!";
		    }
		}

		if (info.SpecialStatIcon != SpecialStatIcon.None) {
		    if (info.baseAttack <= 0)
			atkChange = 0;
		    else if (info.baseHealth <= 0)
			hpChange = 0;
		}

		cardModificationInfo.healthAdjustment = hpChange;
		cardModificationInfo.attackAdjustment = atkChange;
		cardModificationInfo.abilities.Add(selectedAbility);
                RunState.Run.playerDeck.ModifyCard(info, cardModificationInfo);

		return description;
	    }

            public int i = 0;

            public int cd = 0;

            public int selectingoptions = 3;

            public int timesDone = 0;

            public bool dead = false;

            public List<SelectableCard> cardpicked = new List<SelectableCard>();

            public List<SelectableCard> cardpickedfromdeck = new List<SelectableCard>();

            public List<SelectableCard> created = new List<SelectableCard>();

            public int card;

        }

    }
}
