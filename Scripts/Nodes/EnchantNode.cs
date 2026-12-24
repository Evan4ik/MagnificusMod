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


	//When nothing is sacrificed
	public static List<Ability> weak = new List<Ability> {
	    Ability.ExplodeOnDeath,
	    Ability.Reach,
	    Ability.GuardDog,
	    Ability.Submerge,
	    Ability.Strafe,
	    Ability.MoveBeside,
	    Ability.WhackAMole,
	    SigilCode.MoxCycling.ability,
	    Ability.Flying,
	    Ability.StrafePush,
	    //special
	    Ability.EdaxioTorso,
	    Ability.GemDependant,
	};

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
	    // special
	    Ability.EdaxioLegs,
	    SigilCode.FadingA.ability,
	};

	// When sacrificing a card with mods on it.
	// This is mixed together with the cards color pool
	// (where weaker sigils are removed)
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

            public List<Ability> selected = new List<Ability>();
            public ConfirmStoneButton confirmStone { get; set; }

            public ConfirmStoneButton confirmStoneTwo { get; set; }

            public string sacrificingWho = "idk";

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
                    Destroy(base.transform.Find("TESTSTONE").gameObject);
                    Destroy(base.transform.Find("TESTTWO").gameObject);
		    confirmStone = null;
		    confirmStoneTwo = null;
                    component.ExitBoard(0.3f, new Vector3(-1f, -1f, 6f));
                    Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, true);
                    //base.StartCoroutine(LeshyAnimationController.Instance.TakeOffMask());
                    bool flag3 = Singleton<GameFlowManager>.Instance != null;
                    if (flag3)
                    {
                        Singleton<GameFlowManager>.Instance.TransitionToGameState(GameState.Map, null);
                    }
                    SaveManager.SaveToFile(true);
                }
                else
                {
                    Singleton<ViewManager>.Instance.SwitchToView(View.MapDefault);
                    Tween.LocalPosition(fireSlot.transform, new Vector3(0.6001f, 5f, 2.46f), 0.3f, 0.2f, null, Tween.LoopType.None, null, null, true);
                    Tween.LocalPosition(GameObject.Find("TBruins").transform, new Vector3(0, 0, 0), 0.3f, 0.2f, null, Tween.LoopType.None, null, null, true);
                    component.ExitBoard(0.3f, new Vector3(-1f, -1f, 6f));
                    if (!doneSacrifice)
                    {
                        GameObject.Find("TESTSTONE").GetComponent<BoxCollider>().size = new Vector3(0f, 0f, 0f);
                        GameObject.Find("TESTSTONE").SetActive(false);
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

		int rareValue = 0;

		List<CardModificationInfo> mods = new List<CardModificationInfo>(component.Info.Mods);
		mods.RemoveAll((CardModificationInfo x) => x.singletonId == "FromKaycee");

                if (mods.Count > 0) { rareValue = 1; } // subrare
                if (mods.Count > 2) { rareValue = 2; }
                if (component.Info.metaCategories.Contains(CardMetaCategory.Rare)) { rareValue = 2; } // Actual rare
		if (component.Info.name == "mag_duncemage") { rareValue = -5; }


                generateAbilities(component.Info.GemsCost, rareValue, component.Info.DisplayedNameLocalized);

                //bool displeased = SaveManager.saveFile.ascensionActive && MagnificusMod.Generation.challenges.Contains("DyingBreath");
                //if (displeased) ChallengeActivationUI.TryShowActivation(KayceeFixes.ChallengeManagement.DyingBreath);

                RunState.Run.playerDeck.RemoveCard(component.Info);

                component.Anim.PlayDeathAnimation();
                confirmStone.Exit();
                confirmStoneTwo.Exit();
                GameObject.Find("TESTSTONE").SetActive(false);
                yield return new WaitForSeconds(0.65f);
                cardpickingupscropt(component);
                yield break;

            }
            public IEnumerator removeselectablecardfromdeckie(SelectableCard component)
            {
                GameObject fireSlot = GameObject.Find("enchantmentSlot");
                this.cardpickedfromdeck.Remove(component);
                this.cd = 0;
                Tween.LocalPosition(fireSlot.transform, new Vector3(0.32f, 5, -0.75f), 0.2f, 0.2f, null, Tween.LoopType.None, null, null, true);
                Tween.LocalPosition(GameObject.Find("TBruins").transform, new Vector3(-0.2195F, 0, -3f), 0.2f, 0.2f, null, Tween.LoopType.None, null, null, true);
                Tween.LocalPosition(component.transform, new Vector3(0.3f, 0.01f, 0.25f), 0.4f, 0.2f, null, Tween.LoopType.None, null, null, true);
                yield return new WaitForSeconds(0.2f);
                bool tutorialDone = SavedVars.LearnedMechanics.Contains("enchantment");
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
                    float onex = component.Info.HasTrait(Trait.EatsWarrens) ? 0.25f : -0.4f;
                    GameObject.Find("TESTSTONE").transform.localPosition = new Vector3(onex, 10, -2.3f);
                    Tween.LocalPosition(GameObject.Find("TESTSTONE").transform, new Vector3(onex, 5, -2.3f), 0.15f, 0.25f);
                    this.confirmStone.SetEnabled(true);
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
                    float twox = 1;
                    if (doneSacrifice) { twox = 0.28f; }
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
                    SavedVars.LearnedMechanics += "enchantment;";
                    SavedVars.LearnedMechanics += "sacrificesigils;";
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Your " + component.Info.DisplayedNameLocalized + " sits on the enchanted grounds...\nYou could either leave it there, to enchant it..", -0.25f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Or you can slaughter it to improve the enchantment, dictated by the [c:g1]Ethereal Sigils[c:].", -1.0f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("The choice is yours.", -0.25f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);// The choice is yours. <-- random kid

                }
                else if (!SavedVars.LearnedMechanics.Contains("sacrificesigils;"))
                {
                    SavedVars.LearnedMechanics += "sacrificesigils;";
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("[c:g1]Ethereal Sigils[c:] hover around the grounds.", -1.0f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("You may use them to predict a possible outcome..", -1.0f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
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
                component.gameObject.GetComponent<BoxCollider>().enabled = true;

                yield break;
            }

            public IEnumerator sequencer(EnchantEvent tradeCardsData)
            {
                doneSacrifice = false;
                Singleton<ViewManager>.Instance.SwitchToView(View.MapDefault);
                GameObject ruins = GameObject.Instantiate(new GameObject());
                ruins.transform.parent = base.transform;
                ruins.name = "TBruins";
                ruins.transform.localPosition = new Vector3(0, 0, 0);
                GameObject arch1 = GameObject.Instantiate(GameObject.Find("AncientRuins_ArchBroken"));
                arch1.transform.parent = ruins.transform;
                arch1.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
                arch1.transform.localPosition = new Vector3(0.4f, 5f, 3.82f);
                GameObject collumn = GameObject.Instantiate(GameObject.Find("AncientRuins_FullColumn"));
                collumn.transform.parent = ruins.transform;
                collumn.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
                collumn.transform.localPosition = new Vector3(1.5f, 5f, 1.28f);
                collumn.transform.localRotation = Quaternion.Euler(270.1519f, 296.6658f, -0.0019f);
                GameObject fireSlot = GameObject.Instantiate(Singleton<CardStatBoostSequencer>.Instance.selectionSlot.gameObject);
                fireSlot.name = "enchantmentSlot";
                fireSlot.transform.parent = base.transform;
                fireSlot.AddComponent<Light>().intensity = 0;
                fireSlot.GetComponent<Light>().range = 35;
                this.timesDone = 0;
                fireSlot.transform.localPosition = new Vector3(0.6001f, 5f, 2.46f);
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
                    float xMod = (i < 2) ? -0.75f : -1.0f;
                    xMod += (i % 2 != 0) ? 1 : 0;
                    if (i == 3) xMod += 0.5f;
                    iconInstance.transform.localPosition = new Vector3(xMod, 1.5f, (i < 2) ? 0.45f : -1);
                    iconInstance.transform.localRotation = Quaternion.Euler((i < 2) ? 35 : 55, (i % 2 != 0) ? 10 : 350, 0);
                }
                abilityIconsParent.AddComponent<SineWaveMovement>().speed = 0.5f;
                abilityIconsParent.GetComponent<SineWaveMovement>().originalPosition = new Vector3(0.15f, 0f, 0f);
                abilityIconsParent.GetComponent<SineWaveMovement>().xMagnitude = 0.025f;
                abilityIconsParent.GetComponent<SineWaveMovement>().yMagnitude = 0.05f;
                generateAbilities(new List<GemType>());
                base.StartCoroutine(Singleton<TextDisplayer>.Instance.ShowUntilInput("The [c:g1]Sacrifical Grounds[c:] stand before you.\nLegends tell of cards growing exponentially in power here, under the right circumstances..", -2.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true));
                yield return new WaitForSeconds(1.25f);
                this.card = 0;
                List<CardInfo> deck = new List<CardInfo>();
                foreach (CardInfo card in RunState.Run.playerDeck.Cards)
                {
                    deck.Add(card);
                }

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
                if (deck.Count < 1)
                {
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput(".. However, it appears that you don't have anything to offer to the enchanted grounds..", -2.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
                    Destroy(fireSlot);
                    Destroy(ruins);
                    Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, true);
                    Singleton<GameFlowManager>.Instance.TransitionToGameState(GameState.Map, null);
                }
                yield break;
            }

            public void generateAbilities(List<GemType> gems, int rareValue = -1, string cardName = "")
            {
                List<Ability> tier = new List<Ability>();

		bool doStupid = false;
		if (rareValue <= -5) { // dunce sequence!
		    doStupid = true;
		    rareValue = 0;
		}

                //bool displeased = SaveManager.saveFile.ascensionActive && MagnificusMod.Generation.challenges.Contains("DyingBreath");

		if (gems.Count < 1 && rareValue >= 0) gems.AddRange(new List<GemType> { GemType.Orange, GemType.Green, GemType.Blue } ); // Chaos!
		if (gems.Contains(GemType.Orange)) tier.AddRange(orange);
		if (gems.Contains(GemType.Green) ) tier.AddRange(green);
		if (gems.Contains(GemType.Blue)  ) tier.AddRange(blue);

                List<Ability> guaranteed = new List<Ability>();
		if (rareValue < 0) { 
		    tier = new List<Ability>(weak);
		} else if (rareValue == 1) {// subrare
		    tier.RemoveAll((Ability x) => AbilitiesUtil.GetInfo(x).powerLevel <= 1);
		    tier.AddRange(subrare);
		    guaranteed = new List<Ability>(subrare);
		} else if (rareValue >= 2) {// real rare
		    tier.RemoveAll((Ability x) => AbilitiesUtil.GetInfo(x).powerLevel <= 3);
		    tier.AddRange(rare);
		    guaranteed = new List<Ability>(rare);
		}
		if (doStupid) {
		    tier.RemoveAll((Ability x) => AbilitiesUtil.GetInfo(x).powerLevel > 1);
		    tier.AddRange(weak);
		    guaranteed = new List<Ability>(weak);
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
                for (int i = 0; i < abilityIconsParent.transform.childCount; i++)
                {
                    abilityIconsParent.transform.GetChild(i).gameObject.GetComponent<AbilityIconInteractable>().AssignAbility(selected[i], CardLoader.GetCardByName("JuniorSage"), null);
                    abilityIconsParent.transform.GetChild(i).gameObject.GetComponent<AbilityIconInteractable>().Ability = selected[i];
                    abilityIconsParent.transform.GetChild(i).gameObject.SetActive(true);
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

		if (rareValue == 1) {
		    color.a = 1f;
		    rareAdd = " advanced";
		} else if (rareValue > 1) {
		    color = new Color(1f, 1f, 0f, 1f);
		    description = "{0}'s{1} legendary knowledge of [c:G]mysticality[c:] has been passed down.";
		}
		if (doStupid)
		    description = "It appears the {0} has [c:bR]NO[c:] intelligent thoughts!";


                fireSlot.transform.Find("Quad").gameObject.GetComponent<MeshRenderer>().material.color = color;
                fireSlot.transform.Find("FireAnim").gameObject.GetComponent<MeshRenderer>().material.color = color;
                fireSlot.GetComponent<Light>().color = color;
                fireSlot.GetComponent<Light>().intensity = 2;

		base.StartCoroutine(Singleton<TextDisplayer>.Instance.ShowUntilInput(String.Format(description, cardName, rareAdd), -0.25f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true));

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
		    if (info.BloodCost < 1 && info.BonesCost < 1 && info.EnergyCost < 1) {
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
