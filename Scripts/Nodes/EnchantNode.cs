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

	public static List<List<Ability>> tier1 = new List<List<Ability>> {
	    new List<Ability> { // Positive
		Ability.Flying,
		Ability.Reach,
		SigilCode.GemGuardianFix.ability,
		Ability.DebuffEnemy,
		SigilCode.MagDropRubyOnDeath.ability,
		SigilCode.MagDropEmeraldOnDeath.ability,
		SigilCode.MoxStrafe.ability,
		Ability.DrawRandomCardOnDeath,
	    },
	    new List<Ability> { // Negative
		Ability.ExplodeOnDeath,
		Ability.BuffEnemy,
		Ability.ExplodeGems,
		Ability.Submerge,
		Ability.MoveBeside,
		Ability.StrafePush,
		Ability.EdaxioTorso,
		Ability.GuardDog,
		SigilCode.LifeUpOmega.ability,
	    }
	};

	public static List<List<Ability>> tier2 = new List<List<Ability>> {
	    new List<Ability> { // Positive
		Ability.Sharp,
		Ability.Sniper,
		Ability.Flying,
		Ability.Deathtouch,
		Ability.Reach,
		SigilCode.GemGuardianFix.ability,
		Ability.DebuffEnemy,
		SigilCode.MagDropRubyOnDeath.ability,
		SigilCode.MagDropEmeraldOnDeath.ability,
		Ability.DrawRandomCardOnDeath,
			      },
	    new List<Ability> { // Negative
		Ability.ExplodeOnDeath,
		Ability.EdaxioLegs,
		SigilCode.MoxCycling.ability,
		Ability.GemDependant,
		SigilCode.FamiliarA.ability,
		SigilCode.RandomPower.ability,
		Ability.EdaxioTorso,
		Ability.RandomAbility,
		SigilCode.LifeUpOmega.ability,
		SigilCode.SummonRunes.ability,
		SigilCode.FadingA.ability,
		Ability.Submerge,
		Ability.GuardDog,
	    }
	};

	public static List<List<Ability>> tier3 = new List<List<Ability>>
	{
	    new List<Ability> { // Positive
		Ability.Sharp,
		Ability.Sniper,
		SigilCode.GemGuardianFix.ability,
		Ability.BuffGems,
		SigilCode.MagDropEmeraldOnDeath.ability,
		SigilCode.MagDropSapphireOnDeath.ability,
		SigilCode.BlueMageDraw.ability,
		Ability.EdaxioHead,
		SigilCode.FecundityCycle.ability,
		SigilCode.BoneMarrow.ability,
		Ability.Deathtouch,
		Ability.BuffNeighbours,
		SigilCode.ImprovedSteelTrap.ability,
		Ability.DrawRabbits,
		Ability.DrawRandomCardOnDeath,
	    },
	    new List<Ability> { // Curse
		Ability.EdaxioLegs,
		Ability.SwapStats,
		SigilCode.GemAbsorber.ability,
		SigilCode.RandomPower.ability,
		Ability.RandomAbility,
		Ability.GemDependant,
		SigilCode.FamiliarA.ability,
		SigilCode.NullifySigils.ability,
		SigilCode.SummonRunes.ability,
		SigilCode.FadingA.ability,
	    }
	};
	public static List<List<Ability>> tier4 = new List<List<Ability>>
	{
	    new List<Ability> { // Positive
		Ability.Sniper,
		SigilCode.BlueMageDraw.ability,
		SigilCode.OrluHit.ability,
		Ability.Deathtouch,
		Ability.EdaxioHead,
		SigilCode.FecundityCycle.ability,
		Ability.BuffGems,
		SigilCode.AstralProjection.ability,
		SigilCode.FrostyA.ability,
		SigilCode.MoxSelect.ability,
		SigilCode.WispOnHit.ability,
		Ability.GainAttackOnKill,
		SigilCode.ImprovedSteelTrap.ability,
		Ability.DrawRabbits,
	    },
	    new List<Ability> { // Negative
		SigilCode.MidasTouchA.ability,
		Ability.EdaxioArms,
		SigilCode.GemAbsorber.ability,
		Ability.Sacrificial,
		SigilCode.MagDropSpear.ability,
		SigilCode.GoobertDebuff.ability,
		SigilCode.RandomPower.ability,
		SigilCode.WhirlwindSpell.ability,
		Ability.SwapStats,
		SigilCode.NullifySigils.ability,
		SigilCode.SummonRunes.ability,
	    }
	};

	public static List<List<Ability>> tier5 = new List<List<Ability>>
	{
	    new List<Ability> { // Positive
		Ability.SplitStrike,
		SigilCode.LifeSteal.ability,
		Ability.Tutor,
		SigilCode.OrluHit.ability,
		SigilCode.FrostyA.ability,
		SigilCode.FecundityCycle.ability,
		SigilCode.AstralProjection.ability,
		SigilCode.MoxSelect.ability,
		SigilCode.PlatingWork.ability,
		Ability.GainAttackOnKill,
		SigilCode.WispOnHit.ability
	    },
	    new List<Ability> { // Negative
		SigilCode.MidasTouchA.ability,
		Ability.Sacrificial,
		SigilCode.MagDropSpear.ability,
		SigilCode.GoobertDebuff.ability,
		SigilCode.WhirlwindSpell.ability,
		SigilCode.RandomPower.ability,
		SigilCode.GemAbsorber.ability,
		SigilCode.NullifySigils.ability,
	    }
	};

        public class EnchantEvent : SpecialNodeData//SpellCardChoice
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

            public IEnumerator waitforsacrifice(SelectableCard component)
            {
                sacrificingWho = component.Info.name;
                yield return confirmStone.WaitUntilConfirmation();
                if (sacrificingWho != component.Info.name)
                {
                    yield break;
                }
                doneSacrifice = true;
                sacValue++;
                foreach (Ability ability in component.Info.abilities)
                {
                    if (AbilitiesUtil.GetInfo(ability).powerLevel > 0) { sacValue++; }
                    if (AbilitiesUtil.GetInfo(ability).powerLevel >= 4) { sacValue++; }
                }
                if (component.Info.Attack > 1) { sacValue++; }

                if (component.Info.Health > 1) { sacValue++; }

                if (component.Info.metaCategories.Contains(CardMetaCategory.Rare)) { sacValue += 2; }

                if (component.Info.ModAbilities.Count > 0) { sacValue++; }

                if (component.Info.name == "mag_obelisk") { sacValue += 2; }

                GameObject fireSlot = GameObject.Find("enchantmentSlot");

                generateAbilities(sacValue);

                //bool displeased = SaveManager.saveFile.ascensionActive && MagnificusMod.Generation.challenges.Contains("DyingBreath");
		bool displeased = false;
                fireSlot.GetComponent<Light>().intensity = 2;

                Color color = new Color(1, 1, 1, 1);
                string description = "";

                //if (displeased) ChallengeActivationUI.TryShowActivation(KayceeFixes.ChallengeManagement.DyingBreath);
                if (sacValue > 5) sacValue = 5;
                switch (sacValue)
                {
                    case 2:
                        description = !displeased ? "seem to be slightly improved." : "are unsatisfied..";
                        color = !displeased ? new Color(0.65f, 1f, 1f, 1) : new Color(1, 0.175f, 0.175f, 1);
                        break;
                    case 3:
                        description = !displeased ? "dimly light up with sacrifical energy." : "are displeased..";
                        color = !displeased ? new Color(0.45f, 1f, 1f, 1) : new Color(1f, 0.125f, 0.125f, 1);
                        break;
                    case 4:
                        description = !displeased ? "light up with supernatural energy." : "are angered..";
                        color = !displeased ? new Color(0.25f, 1f, 1f, 1) : new Color(1f, 0.075f, 0.075f, 1);
                        break;
                    case 5:
                        description = !displeased ? "are absolutely bursting with sacrifical energy." : "are furious.";
                        color = !displeased ? new Color(0f, 1f, 1f, 1) : new Color(1f, 0f, 0f, 1);
                        break;
                }

                base.StartCoroutine(Singleton<TextDisplayer>.Instance.ShowUntilInput(string.Format("The Enchanted Grounds {0}", description), -0.25f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true));
                fireSlot.transform.Find("Quad").gameObject.GetComponent<MeshRenderer>().material.color = color;
                fireSlot.transform.Find("FireAnim").gameObject.GetComponent<MeshRenderer>().material.color = color;
                fireSlot.GetComponent<Light>().color = color;

                List<CardModificationInfo> mods = component.Info.mods;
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
		if (component.Info.Attack < 1) { bannedAbilities.AddRange(new List<Ability> { Ability.Sniper, Ability.Flying, Ability.SplitStrike, SigilCode.OrluHit.ability, SigilCode.FrostyA.ability, SigilCode.MidasTouchA.ability, Ability.SwapStats }); }
                if (component.Info.Health < 2) { bannedAbilities.AddRange(new List<Ability> { Ability.SwapStats }); }
		bannedAbilities.AddRange(component.Info.Abilities);

                List<Ability> modifySelected = new List<Ability>(selected);
                for (int i = 0; i < modifySelected.Count; i++)
                {
                    if (bannedAbilities.Contains(modifySelected[i])) { modifySelected.RemoveAt(i); i--; }
                }
                if (modifySelected.Count < 1) { modifySelected = selected; }
                int abilityIdx = SeededRandom.Range(0, modifySelected.Count, SaveManager.SaveFile.GetCurrentRandomSeed());
                Ability selectedAbility = modifySelected[abilityIdx];
                abilityIdx = selected.IndexOf(selectedAbility);
                bool isCurse = (abilityIdx > 1 || SaveManager.saveFile.ascensionActive && MagnificusMod.Generation.challenges.Contains("DyingBreath"));
                int hpChange = 0;
                int atkChange = 0;
                bool nullifyCost = false;

                int curHp = component.Info.Health;
                int curAtk = component.Info.Attack;

                if (selectedAbility == Ability.EdaxioLegs && curHp > 1 || selectedAbility == Ability.EdaxioTorso && curAtk < 1 && curHp > 1)
                {
                    selectedAbility = Ability.None;

                    curHp -= 1;
                    atkChange = curHp;
                    curHp = -curHp;
                    hpChange = curHp;
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Your " + component.Info.DisplayedNameLocalized + " has been burdened with Glass Cannon!", -0.25f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
                }
                else if (selectedAbility == Ability.EdaxioTorso && curAtk > 0 || selectedAbility == Ability.EdaxioLegs && curHp < 2 && curAtk > 0)
                {
                    selectedAbility = Ability.None;

                    curAtk -= 1;
                    hpChange = curAtk;
                    curAtk = -curAtk;
                    atkChange = curAtk;
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Your " + component.Info.DisplayedNameLocalized + " has been burdened with Tank!", -0.25f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
                }
                else if (selectedAbility == Ability.EdaxioHead || selectedAbility == Ability.EdaxioLegs || selectedAbility == Ability.EdaxioTorso)
                {
                    selectedAbility = Ability.None;
                    bool doHp = (Random.RandomRangeInt(0, 100) > 45 || component.Info.name == "ForceMage");
                    hpChange = doHp ? 2 : 0;
                    atkChange = !doHp ? 1 : 0;
		    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Your " + component.Info.DisplayedNameLocalized + " has been blessed!", -0.25f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
                }
                else if (selectedAbility == Ability.EdaxioArms)
                {
                    selectedAbility = Ability.None;

                    curHp -= 1;
                    atkChange = curHp + 1;
                    curHp = -curHp;
                    hpChange = curHp;
		    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Your " + component.Info.DisplayedNameLocalized + " has been burdened with Glass Cannon!", -0.25f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
                }
                else if (selectedAbility == Ability.GemDependant || selectedAbility == SigilCode.FamiliarA.ability)
                {
                    if (component.Info.HasAbility(Ability.GemDependant) && selectedAbility == Ability.GemDependant) { selectedAbility = SigilCode.FamiliarA.ability; }
                    else if (component.Info.HasAbility(SigilCode.FamiliarA.ability) && selectedAbility == SigilCode.FamiliarA.ability) { selectedAbility = Ability.GemDependant; }
                    if (sacValue > 1)
                    {
                        hpChange = 2;
                        atkChange = (component.Info.name != "ForceMage") ? 1 : 0;
                    }
		    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Your " + component.Info.DisplayedNameLocalized + " has been burdened!", -0.25f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);

                }
                else if (selectedAbility == Ability.Sacrificial)
                {
                    nullifyCost = true;
                    if (component.Info.HasAbility(SigilCode.FamiliarA.ability)) { selectedAbility = Ability.GemDependant; }
                    else if (component.Info.HasAbility(Ability.GemDependant)) { selectedAbility = SigilCode.FamiliarA.ability; }
                    else
                    {
                        if (Random.RandomRangeInt(0, 100) > 50) { selectedAbility = Ability.GemDependant; }
                        else { selectedAbility = SigilCode.FamiliarA.ability; }
                    }
		    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Your " + component.Info.DisplayedNameLocalized + " is now free.. But more unstable..", -0.25f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);

                }
                else if (selectedAbility == SigilCode.LifeUpOmega.ability)
                {
		    if (sacValue > 2)
			hpChange = 2;
		    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Your " + component.Info.DisplayedNameLocalized + " is dabbling with necromancy!", -0.25f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);

                }
                else if (selectedAbility == SigilCode.FadingA.ability)
                {
		    hpChange = 2;
		    atkChange = 1;
		    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Your " + component.Info.DisplayedNameLocalized + "'s life is shorter, yet richer!", -0.25f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
                }
                else
                {
                    string abilityName = AbilitiesUtil.GetInfo(selectedAbility).rulebookName;
		    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput(String.Format("Your " + component.Info.DisplayedNameLocalized + " has been {0} with {1}!", (!isCurse) ? "blessed" : "burdened", abilityName), -0.25f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
                }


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
                component.SetCardback(Tools.getImage("magcardback.png"));
                component.Anim.PlayTransformAnimation();
		if (component.Info.SpecialStatIcon != SpecialStatIcon.None) {
		    if (component.Info.baseAttack <= 0)
			atkChange = 0;
		    else if (component.Info.baseHealth <= 0)
			hpChange = 0;
		}
                this.ApplyMod(component.Info, atkChange, hpChange, selectedAbility, nullifyCost);
                component.SetInfo(component.Info);
                component.gameObject.GetComponent<BoxCollider>().enabled = true;

                yield break;
            }

            public IEnumerator sequencer(EnchantEvent tradeCardsData)
            {
                doneSacrifice = false;
                sacValue = 1;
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
                Texture2D slot = Tools.getImage("fireSlot.png");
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
                abilityIconsParent.GetComponent<SineWaveMovement>().xMagnitude = 0.025f;
                abilityIconsParent.GetComponent<SineWaveMovement>().yMagnitude = 0.05f;
                generateAbilities(0);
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

            public void generateAbilities(int sacValue)
            {
                List<List<Ability>> tier = new List<List<Ability>>(tier1);

                if (sacValue > 5) sacValue = 5;
                bool displeased = SaveManager.saveFile.ascensionActive && MagnificusMod.Generation.challenges.Contains("DyingBreath");

                switch (sacValue)
                {
                    case 1:
                        tier = new List<List<Ability>>(tier1);
                        break;
                    case 2:
                        tier = new List<List<Ability>>(tier2);
                        break;
                    case 3:
                        tier = new List<List<Ability>>(tier3);
                        break;
                    case 4:
                        tier = new List<List<Ability>>(tier4);
                        break;
                    case 5:
                        tier = new List<List<Ability>>(tier5);
                        break;
                }
                List<Ability> bannedAbilities = new List<Ability>();

                selected = new List<Ability>();

                for (int i = 0; i < 4; i++)
                {
                    int pool = (i < 2 && !displeased) ? 0 : 1;
                    int card = SeededRandom.Range(0, tier[pool].Count, SaveManager.SaveFile.GetCurrentRandomSeed());
                    selected.Add(tier[pool][card]);
                    tier[pool].RemoveAt(card);
                }
                GameObject abilityIconsParent = GameObject.Find("abilityIconsParent");
                for (int i = 0; i < abilityIconsParent.transform.childCount; i++)
                {
                    abilityIconsParent.transform.GetChild(i).gameObject.GetComponent<AbilityIconInteractable>().AssignAbility(selected[i], CardLoader.GetCardByName("JuniorSage"), null);
                    abilityIconsParent.transform.GetChild(i).gameObject.GetComponent<AbilityIconInteractable>().Ability = selected[i];
                    abilityIconsParent.transform.GetChild(i).gameObject.SetActive(true);
                }
            }

            public int i = 0;

            public int cd = 0;

            public int selectingoptions = 3;

            public int timesDone = 0;

            public int sacValue = 1;

            public bool dead = false;

            public List<SelectableCard> cardpicked = new List<SelectableCard>();

            public List<SelectableCard> cardpickedfromdeck = new List<SelectableCard>();

            public List<SelectableCard> created = new List<SelectableCard>();

            public int card;

        }

    }
}
