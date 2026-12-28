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
    public class UpgradeSpellNode {

        public class UpgradeSpellEvent : SpecialNodeData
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

            public string name = "upgradespellnode";
        }

        public class espearaspell : CardChoicesSequencer
        {
            public ConfirmStoneButton confirmStone { get; set; }

            public void upgradeSpell(SelectableCard component)
            {
                base.StartCoroutine(this.upgradeSpellIE(component));
            }
            public IEnumerator upgradeSpellIE(SelectableCard component)
            {
                this.cardpickedfromdeck.Remove(component);
                GameObject table = GameObject.Find("GameTable");
		GameObject spellBook = table.transform.Find("SpellBookEspeara").gameObject;
		Tween.LocalPosition(spellBook.transform, new Vector3(0.2f, 5f, 0.76f), 0.2f, 0f, Tween.EaseIn);
                Tween.LocalPosition(component.transform, new Vector3(0f, 0.24f, 1.5f), 0.18f, 0f, null, Tween.LoopType.None, null, null, true);
                yield return new WaitForSeconds(0.25f);
                GameObject.Instantiate(Resources.Load("prefabs\\specialnodesequences\\ConfirmStoneButton")).name = "TESTSTONE";
                GameObject.Find("TESTSTONE").AddComponent<BoxCollider>().size = new Vector3(1.4f, 0.2f, 2.1f);
                GameObject.Find("TESTSTONE").transform.Find("Anim").Find("model").Find("ConfirmButton").Find("Quad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Tools.getImage("wand_button.png");
                this.confirmStone = GameObject.Find("TESTSTONE").GetComponentInChildren<ConfirmStoneButton>();
                confirmStone.currentHighlightedColor = new Color(0.85f, 0.35f, 0f, 1);
                confirmStone.currentInteractableColor = new Color(1f, 0.5f, 0, 1);
                Tween.Position(GameObject.Find("TESTSTONE").transform, new Vector3(table.transform.position.x, 14.75f, -2.6f + table.transform.position.z), 0.15f, 0.1f, null, Tween.LoopType.None, null, null, true);
                foreach (SelectableCard VARIABLE in this.cardpickedfromdeck)
                {
                    VARIABLE.ExitBoard(0.3f, new Vector3(-1f, -1f, 6f));
                }
                component.gameObject.GetComponent<BoxCollider>().enabled = true;
                component.Initialize(component.Info, new Action<SelectableCard>(this.tookCardWingMan), null, false, null);
                this.confirmStone.Enter();
                yield return this.confirmStone.WaitUntilConfirmation();
                component.coll.enabled = false;
                yield return new WaitForSeconds(0.03f);

                component.SetCardback(Tools.getImage("magcardback.png"));
                component.Anim.SetFaceDown(true);
                component.FaceDown = true;

                yield return new WaitForSeconds(0.25f);

                CardModificationInfo componentInfoShite = new CardModificationInfo();
                componentInfoShite.healthAdjustment = 1;
                componentInfoShite.nameReplacement = "~" + component.Info.DisplayedNameLocalized + "~";
                if (component.Info.name == "mag_potion") { componentInfoShite.healthAdjustment = 2; }
                if (component.Info.name == "mag_magnusspell") { componentInfoShite.bloodCostAdjustment = 1; }
                RunState.Run.playerDeck.ModifyCard(component.Info, componentInfoShite);
                component.SetInfo(component.Info);
                component.RenderCard();

                Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, true);
		component.transform.SetParent(spellBook.transform);
		Tween.LocalRotation(component.transform, new Vector3(79f, 270f, 270f), 0.05f, 0.01f);
		Tween.LocalPosition(spellBook.transform, new Vector3(0.2f, 7.3f, 2.76f), 0.75f, 0f, Tween.EaseIn);
		Tween.LocalRotation(spellBook.transform, new Vector3(300f, 180f, 16.3f), 0.5f, 0.25f, Tween.EaseIn);
                this.confirmStone.Disable();
                Tween.LocalPosition(GameObject.Find("TESTSTONE").transform, new Vector3(GameObject.Find("GameTable").transform.position.x - 6, 20.52f, -2.6f + GameObject.Find("GameTable").transform.position.z), 0.2f, 0);
                yield return new WaitForSeconds(1.05f);

		Destroy(GameObject.Find("TESTSTONE"));

                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput(".. Let's see if this incantation will work.", -2.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
		GameObject light = new GameObject("EnchantLight");
		light.transform.parent = table.transform;
		light.transform.localPosition = new Vector3(0f, 15f, 16f);
		light.AddComponent<Light>().color = new Color(0.02f, 0.57f, 1f, 1f);
		light.GetComponent<Light>().range = 185f;
		light.GetComponent<Light>().intensity = 0;
		light.GetComponent<Light>().renderMode = UnityEngine.LightRenderMode.ForcePixel;
		light.GetComponent<Light>().shadows = UnityEngine.LightShadows.Soft;
		
                yield return new WaitForSeconds(0.25f);
		string enchantment = "[c:g3]~~[c:] Blessed, Enchanted By Flame [c:g3]~~[c:]";
		int random = Random.RandomRangeInt(0, 100);
		if (random < 33)
		    enchantment = "[c:g3]~~[c:] Blessed, Enchanted By Fire [c:g3]~~[c:]";
		else if (random < 66)
		    enchantment = "[c:g3]~~[c:] Blessed, Enchanted By Ember [c:g3]~~[c:]";
		base.StartCoroutine(lerpLight(light.GetComponent<Light>(), 1f));
		// 1
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput(enchantment, -0.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.WavyJitter);
                AudioController.Instance.PlaySound2D("wizard_cast", MixerGroup.None, 0.5f, 0f, null, null, null, null, false);

		base.StartCoroutine(lerpLight(light.GetComponent<Light>(), 3f));
		base.StartCoroutine(AddRune(true));

		enchantment = "[c:g3]~~[c:] By Moon, By Star, By Sacred Light [c:g3]~~[c:]";
		random = Random.RandomRangeInt(0, 100);
		if (random < 33)
		    enchantment = "[c:g3]~~[c:] By Sun, By Star, By Magick Light [c:g3]~~[c:]";
		else if (random < 66)
		    enchantment = "[c:g3]~~[c:] By Hell, By Infernal Light [c:g3]~~[c:]";

		// 2
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput(enchantment, -1.0f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.WavyJitter);
                AudioController.Instance.PlaySound2D("wizard_cast", MixerGroup.None, 0.5f, 0f, null, null, null, null, false);
		base.StartCoroutine(lerpLight(light.GetComponent<Light>(), 4f));
		base.StartCoroutine(AddRune(false));

		enchantment = "[c:g3]~~[c:] Be Charged With Power! Eternal And Pure! [c:g3]~~[c:]";
		random = Random.RandomRangeInt(0, 100);
		if (random < 33)
		    enchantment = "[c:g3]~~[c:] Be Complete! Everlasting and Strong! [c:g3]~~[c:]";
		else if (random < 66)
		    enchantment = "[c:g3]~~[c:] Be Fulfilled! Until the World's End! [c:g3]~~[c:]";
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput(enchantment, -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.WavyJitter);

		// 3
		base.StartCoroutine(lerpLight(light.GetComponent<Light>(), 5f));
                AudioController.Instance.PlaySound2D("dueldisk_card_played", MixerGroup.None, 0.5f, 0f, null, null, null, null, false);

		// 4
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("[c:g3]As I will, So Shall It Be.[c:]", -2.0f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.WavyJitter);
                AudioController.Instance.PlaySound2D("dueldisk_card_played", MixerGroup.None, 0.5f, 0f, null, null, null, null, false);
		base.StartCoroutine(lerpLight(light.GetComponent<Light>(), 6f));
		Tween.LocalPosition(GameObject.Find("EspearaRunes1").transform, new Vector3(-0.16f, 6.5f, 7f),  0.65f, 0f, Tween.EaseIn);
		Tween.LocalPosition(GameObject.Find("EspearaRunes2").transform, new Vector3(0.23f, 6.5f, 5.2f), 0.65f, 0f, Tween.EaseIn);
		Tween.LocalScale(GameObject.Find("EspearaRunes1").transform, Vector3.zero,0.5f,  0.15f, Tween.EaseOut);
		Tween.LocalScale(GameObject.Find("EspearaRunes2").transform, Vector3.zero,0.5f,  0.15f, Tween.EaseOut);
                yield return new WaitForSeconds(0.65f);
                AudioController.Instance.PlaySound2D("dueldisk_snap_shut", MixerGroup.None, 0.5f, 0f, null, null, null, null, false);
                yield return new WaitForSeconds(0.25f);

		// End
		yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Phew.", -1.0f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
                //Singleton<ViewManager>.Instance.SwitchToView(View.MapDefault, false, true);
		base.StartCoroutine(lerpLight(light.GetComponent<Light>(), 0f));
		GameObject.Destroy(GameObject.Find("EspearaRunes1"));
		GameObject.Destroy(GameObject.Find("EspearaRunes2"));
                upgraded = true;
                component.Anim.SetFaceDown(false);
                component.FaceDown = false;

		Tween.LocalPosition(spellBook.transform, new Vector3(0.2f, 5f, 0.76f), 0.5f, 0.25f, Tween.EaseOut);
		Tween.LocalRotation(spellBook.transform, new Vector3(0f, 0f, 16.3f),   0.5f, 0f, Tween.EaseIn);
                yield return new WaitForSeconds(0.85f);
		component.transform.SetParent(base.transform);
		Tween.LocalPosition(component.transform, new Vector3(0f, 6.4f, -1.55f), 0.5f, 0.01f, Tween.EaseOut);
		Tween.LocalRotation(component.transform, new Vector3(30f, 0, 0), 0.5f, 0.01f, Tween.EaseOut);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Now your spell will last forever..", -0.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
		if (component.Info.name == "mag_magnusspell") 
		    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Of course.. This one is great, but it cannot be free.", -0.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
		else if (component.Info.name == "mag_gnomespell") 
		    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Ah.. trusty [c:g1]Hubert[c:].", -0.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
		else if (component.Info.name == "mag_tarflamespell") 
		    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("This one would be my.. personal favourite.", -0.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
                component.gameObject.GetComponent<BoxCollider>().enabled = true;
		GameObject.Destroy(GameObject.Find("EnchantLight"));
                yield break;
            }

	    public IEnumerator lerpLight(Light light, float target) {
		for (int i = 0; i < 50; i++) {
		    if (light == null)
			yield break;
		    light.intensity = Mathf.Lerp(light.intensity, target, 0.08f);
		    yield return new WaitForSeconds(0.01f);
		}
	    }

	    public IEnumerator AddRune(bool first) {
		GameObject runes = new GameObject(first ? "EspearaRunes1" : "EspearaRunes2");
		runes.transform.parent = GameObject.Find("GameTable").transform;
		runes.transform.localPosition = new Vector3(first ? -3.8f : 3.8f, first ? 6.5f : 8.0f, 3.5f);
		runes.AddComponent<SpriteRenderer>().sprite = WallTextures.runes[Random.RandomRangeInt(0, WallTextures.runes.Count)];
		runes.transform.localScale = Vector3.zero;
		Vector3 targetPos = Vector3.one * 1.25f;
		Vector3 targetRot = new Vector3(0, first ? 110 : 50, 0);
		Tween.LocalRotation(runes.transform, targetRot, 0.25f, 0.0f, first ? Tween.EaseIn : Tween.EaseOut);
		for (int i = 0; i < 25; i++) {
		    runes.transform.localScale = Vector3.Lerp(runes.transform.localScale, targetPos, 0.126f);
		    yield return new WaitForSeconds(0.01f);
		}
	    }

            public IEnumerator sequencer(UpgradeSpellEvent tradeCardsData)
            {
                Singleton<ViewManager>.Instance.SwitchToView(View.Default);
                CustomTextDisplayerStuff.switchToSpeakerStyle(1);
                this.cardpickedfromdeck = new List<SelectableCard>();
                upgraded = false;
		GameObject spellBookOpen = GameObject.Instantiate(Resources.Load("prefabs/rulebook/RuleBook") as GameObject);
		spellBookOpen.name = "SpellBookEspeara";
		spellBookOpen.transform.parent = GameObject.Find("GameTable").transform;
		GameObject.Destroy(spellBookOpen.GetComponentInChildren<RulebookPageFlipper>().transform.Find("BookPage_1").gameObject);
		GameObject.Destroy(spellBookOpen.GetComponentInChildren<RulebookPageFlipper>().transform.Find("BookPage_2").gameObject);

		GameObject bookOpen = spellBookOpen.GetComponentInChildren<RulebookPageFlipper>().transform.Find("BookOpen").gameObject;
		bookOpen.layer = 0;

		for (int i = 0; i < bookOpen.transform.childCount; i++)
		{
		    bookOpen.transform.GetChild(i).gameObject.layer = 0;
		}

		spellBookOpen.transform.localPosition = new Vector3(0.2f, 5f, 4.75f);
		spellBookOpen.transform.localScale = new Vector3(0.7f, 1f, 1.2f);
		spellBookOpen.transform.localRotation = Quaternion.Euler(0f, 0f, 16.3f);
                yield return new WaitForSeconds(1.55f);
                GameObject.Find("GameTable").transform.Find("Espeara").transform.localPosition = new Vector3(0, -10f, 36f);
                GameObject.Find("GameTable").transform.Find("Espeara").transform.localScale = new Vector3(5, 0, 5);
                GameObject.Find("GameTable").transform.Find("Espeara").transform.localRotation = Quaternion.Euler(1, 270, 320);
                GameObject.Find("GameTable").transform.Find("Espeara").gameObject.SetActive(true);
                Tween.LocalScale(GameObject.Find("GameTable").transform.Find("Espeara"), new Vector3(5, 6.5f, 5), 0.75f, 0f);
                Tween.LocalScale(GameObject.Find("GameTable").transform.Find("Espeara"), new Vector3(5, 5, 5), 0.2f, 0.751f);
                Tween.LocalRotation(GameObject.Find("GameTable").transform.Find("Espeara"), Quaternion.Euler(1, 270, 400), 0.3f, 0.351f);
                Tween.LocalRotation(GameObject.Find("GameTable").transform.Find("Espeara"), Quaternion.Euler(1, 270, 360), 0.5f, 0.651f);
                yield return new WaitForSeconds(0.25f);
                AudioController.Instance.PlaySound2D("pikespawn", MixerGroup.None, 0.5f, 0f, null, null, null, null, false);
                yield return new WaitForSeconds(0.52f);
                GameObject.Find("GameTable").transform.Find("Espeara").transform.localRotation = Quaternion.Euler(1, 270, 0);
                GameObject.Find("GameTable").transform.Find("Espeara").gameObject.AddComponent<SineWaveRotation>();
                GameObject.Find("GameTable").transform.Find("Espeara").gameObject.GetComponent<SineWaveRotation>().originalRotation = new Vector3(1, 270, 0);
                GameObject.Find("GameTable").transform.Find("Espeara").gameObject.GetComponent<SineWaveRotation>().xMagnitude = -2f;
                GameObject.Find("GameTable").transform.Find("Espeara").gameObject.GetComponent<SineWaveRotation>().speed = 1;
                CustomTextDisplayerStuff.switchToSpeakerStyle(1);
                switch (RunState.Run.regionTier)
                {
                    case 2:
                        if (!SavedVars.LearnedMechanics.Contains("beatamber") && !SavedVars.LearnedMechanics.Contains("amberf2"))
                        {
                            SavedVars.LearnedMechanics += "amberf2;";
                            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Oh.. Greetings... I don't believe we've been introduced..", -1f, 0.5f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("I've been force- er.. asked to train my spellcasting here.", -1f, 0.5f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Why don't you give me your [c:g1]favourite spell[c:]?", -1f, 0.5f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                        }
                        else if (!SavedVars.LearnedMechanics.Contains("beatamber") && SavedVars.LearnedMechanics.Contains("amberf2"))
                        {
                            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Hm? Oh, hello again.. We still haven't been formally introduced.", -1f, 0.5f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("I'll need one of your [c:g1]spells[c:] for my training..", -1f, 0.5f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                        }
                        else if (!SavedVars.LearnedMechanics.Contains("amberf2"))
                        {
                            SavedVars.LearnedMechanics += "amberf2;";
                            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Oh.. Hello there.", -1f, 0.5f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("The master asked me to practice my spellcasting..", -1f, 0.5f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Why don't you give me some of your [c:g1]spells[c:]?", -1f, 0.5f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                        }
                        else
                        {
                            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Oh.. Spellcasting. Right..", -1f, 0.5f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Give me your [c:g1]favourite spell[c:].", -1f, 0.5f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                        }
                        break;
                    case 3:
                        if (!SavedVars.LearnedMechanics.Contains("amberf3"))
                        {
                            SavedVars.LearnedMechanics += "amberf3;";
                            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("What? Oh.. This must be.. [c:g3]his[c:] area..", -1f, 0.5f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Well, anyway.. The master asked me to train my spellcasting.", -1f, 0.5f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Why don't you give me some of your [c:g1]spells[c:]?", -1f, 0.5f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                        }
                        else
                        {
                            if (Generation.challenges.Contains("MasterBosses"))
                            {
                                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Hmm..?", -1f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Goo, null, true);
                                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Here already? We haven't even battled..", -1f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Goo, null, true);
                                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Well anyways, just hand over a [c:g1]spell[c:].", -1f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Goo, null, true);
                            }
                            else
                            {
                                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Greetings..", -1f, 0.5f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Give me your [c:g1]favourite spell[c:].", -1f, 0.5f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                            }
                        }
                        break;
                    case 1:
                        if (!SavedVars.LearnedMechanics.Contains("amberf1"))
                        {
                            SavedVars.LearnedMechanics += "amberf1;";
                            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Eurgh.. This place is disgusting..", -1f, 0.5f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Seems like I'm forced to train spellcasting in here.", -1f, 0.5f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Give me a [c:g1]spell[c:] of yours, and make it quick.", -1f, 0.5f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                        }
                        else
                        {
                            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Greetings..", -1f, 0.5f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Give me one of your [c:g1]spells[c:]", -1f, 0.5f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                        }
                        break;
                }
                Singleton<ViewManager>.Instance.SwitchToView(View.MapDefault, false, true);
                yield return new WaitForSeconds(0.5f);
                this.card = 0;
                List<CardInfo> deck = new List<CardInfo>();
                foreach (CardInfo card in RunState.Run.playerDeck.Cards)
                {
                    deck.Add(card);
                }
                int modCount = 0;
                deck.RemoveAll((CardInfo x) => !x.HasTrait(Trait.EatsWarrens) || x.mods.Count > modCount || x.name == "mag_goldspell");
                int dength = deck.Count;
                if (dength > 0)
                {
                    GameObject theDeck = Singleton<DeckReviewSequencer>.Instance.gameObject;
                    theDeck.transform.parent = GameObject.Find("GameTable").transform;
                    theDeck.transform.localPosition = new Vector3(0, 5.01f, -2f);
                    theDeck.transform.localScale = new Vector3(1, 1, 1);
                    Singleton<MagnificusGameFlowManager>.Instance.StartCoroutine(Singleton<DeckReviewSequencer>.Instance.cardArray.SelectCardFrom(deck, null, new Action<SelectableCard>(this.upgradeSpell)));
                    for (int i = 0; i < theDeck.transform.childCount; i++)
                    {
                        this.cardpickedfromdeck.Add(theDeck.transform.GetChild(i).gameObject.GetComponent<SelectableCard>());
                    }
                }
                else
                {
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Oh.. You don't have any spells?", -1f, 0.5f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("I guess I could give you one of my upgraded ones.. Hopefully they're good.", -1f, 0.5f, Emotion.None, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    Singleton<ViewManager>.Instance.SwitchToView(View.Choices);
                    List<CardInfo> spellCards = new List<CardInfo>();
                    foreach (CardInfo carde in CardLoader.allData)
                    {
                        if (carde.HasTrait(Trait.EatsWarrens) && carde.HasCardMetaCategory(Plugin.SpellPool))
                        {
                            spellCards.Add(CardLoader.GetCardByName(carde.name));
                        }
                    }
                    List<CardInfo> selectedCards = new List<CardInfo>();
                    for (int i = 0; i < 3; i++)
                    {
                        int selected = Random.RandomRangeInt(0, spellCards.Count);
                        CardInfo spell = spellCards[selected];
                        CardModificationInfo upgradeSpell = new CardModificationInfo();
                        upgradeSpell.nameReplacement = "~" + spell.displayedName + "~";
                        upgradeSpell.healthAdjustment = 1;
                        spell.mods.Add(upgradeSpell);
                        selectedCards.Add(spell);
                        spellCards.Remove(spellCards[selected]);
                    }
                    yield return new WaitForSeconds(0.2f);
                    for (int i = 0; i < 3; i++)
                    {
                        float a = 1.5f;
                        a *= i;
                        yield return new WaitForSeconds(Time.deltaTime);
                        yield return new WaitForSeconds(Time.deltaTime);
                        GameObject gameObject = GameObject.Instantiate<GameObject>(Singleton<SelectableCardArray>.Instance.selectableCardPrefab);
                        gameObject.transform.SetParent(base.transform);
                        SelectableCard component = gameObject.GetComponent<SelectableCard>();
                        component.Anim.SetFaceDown(true);
                        component.Initialize(selectedCards[i], new Action<SelectableCard>(Singleton<SelectableCardArray>.Instance.OnCardSelected), null, false, new Action<SelectableCard>(Singleton<SelectableCardArray>.Instance.OnCardInspected));
                        component.SetEnabled(false);
                        component.Anim.PlayQuickRiffleSound();
                        component.Initialize(selectedCards[i], new Action<SelectableCard>(this.cardpickingupscropt), null, false, null);
                        yield return new WaitForSeconds(Time.deltaTime);
                        component.GetComponent<Collider>().enabled = true;
                        Singleton<SelectableCardArray>.Instance.displayedCards.Add(component);
                        component.Anim.SetFaceDown(true);
                        component.SetCardback(Tools.getImage("magcardback.png"));
                        yield return new WaitForSeconds(0.1f);
                        Singleton<SelectableCardArray>.Instance.TweenInCard(component.transform, new Vector3(-1.5f + a, 5.03f, -1.5f), 0, true);
                        yield return new WaitForSeconds(Time.deltaTime * 0f);
                        this.cardpickedfromdeck.Add(component);
                        yield return new WaitForSeconds(Time.deltaTime);
                        this.cd++;
                        gameObject = null;
                        component = null;
                    }
                }
                yield break;
            }
            public static IEnumerator NodeOutroSequence()
            {
                GameObject npc = GameObject.Find("Espeara");
                Tween.LocalPosition(npc.transform, new Vector3(0, -37f, 36f), 3.75f, 0.375f, Tween.EaseOut);
                Tween.Rotation(npc.transform, Quaternion.Euler(0, 0, 0), 4f, 0.375f);
                yield return new WaitForSeconds(4.5f);
                npc.SetActive(false);
                yield break;
            }

            public void cardpickingupscropt(SelectableCard component)
            {
                if (component.Anim.FaceDown)
                {
                    component.Anim.SetFaceDown(false);
                    if (!string.IsNullOrEmpty(component.Info.description) && !ProgressionData.IntroducedCard(component.Info))
                    {
                        ProgressionData.SetCardIntroduced(component.Info);
                    }
                }
                else
                {
                    upgraded = true;

                    if (RunState.Run.playerDeck.Cards.FindAll((CardInfo x) => x.HasTrait(Trait.EatsWarrens)).Count >= ((SaveManager.saveFile.ascensionActive && Generation.challenges.Contains("SmallSpellbook")) ? 2 : 4))
                    {
                        base.StartCoroutine(tradeSequence(component));
                        return;
                    }

                    RunState.Run.playerDeck.AddCard(component.Info);
                    cardpickedfromdeck.Remove(component);
                    foreach (SelectableCard component2 in cardpickedfromdeck)
                    {
                        if (component2 != component)
                        {
                            component2.ExitBoard(0.3f, new Vector3(0f, 0f, 6f));
                        }

                    }
                    base.StartCoroutine(tookCard(component));
                }

            }

            public IEnumerator tradeSequence(SelectableCard component)
            {
		cardpickedfromdeck.Remove(component);
                foreach (SelectableCard component2 in cardpickedfromdeck)
                {
                    component2.ExitBoard(0.3f, new Vector3(0f, 0f, 6f));
                }

		GameObject spellBook = new GameObject("DeckSpellBook");
		spellBook.gameObject.AddComponent<MagnificusMod.DeckSpellBook>();
		spellBook.transform.parent = GameObject.Find("GameTable").transform;
		spellBook.transform.localPosition = new Vector3(4.5f, 5.75f, 3f);
		spellBook.transform.localScale = new Vector3(0.75f, 0.75f, 0.75f);
		spellBook.transform.localRotation = Quaternion.Euler(65, 358, 0);

		spellBook.GetComponent<DeckSpellBook>().initializeItems();
		Singleton<MagnificusGameFlowManager>.Instance.StartCoroutine(spellBook.GetComponent<DeckSpellBook>().initialize(new Vector3(0f, 5.65f, 3.5f), 0.1f, false));
		spellBook.GetComponent<DeckSpellBook>().refreshSpellBookCards(RunState.Run.playerDeck.Cards.FindAll((CardInfo x) => x.HasTrait(Trait.EatsWarrens)));

                Singleton<ViewManager>.Instance.SwitchToView(View.TradingTopDown);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Hmm.. Your spell book is full of upgraded spells.", -0.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
                Tween.LocalPosition(component.transform, new Vector3(-1.8f, 5.75f, -2.15f), 0.13f, 0f, Tween.EaseInOut);
		yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Choose what to discard then.", -0.25f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
                yield return new WaitForSeconds(0.15f);
                Tween.LocalPosition(Singleton<DeckSpellBook>.Instance.transform, new Vector3(0.75f, 5.65f, -1.75f), 0.35f, 0.15f, Tween.EaseIn);
                yield return new WaitForSeconds(0.35f);

                GameObject spellCards = Singleton<DeckSpellBook>.Instance.transform.Find("selectableSpells").gameObject;

                component.coll.enabled = true;
                component.Initialize(component.Info, new Action<SelectableCard>(this.tradeCard), null, false, null);
                toTake = component;
                for (int i = 0; i < spellCards.transform.childCount; i++)
                {
                    SelectableCard component2 = spellCards.transform.GetChild(i).gameObject.GetComponent<SelectableCard>();

                    component2.Initialize(component2.Info, new Action<SelectableCard>(this.tradeCard), null, false, null);
                }

                yield break;
            }

            public SelectableCard toTake;

            public void tradeCard(SelectableCard component)
            {
		upgraded = true;
                bool isReplace = component != toTake;
                if (!isReplace)
                {

                    Tween.LocalPosition(Singleton<DeckSpellBook>.Instance.transform, new Vector3(0.75f, 5.65f, -7f), 0.35f, 0f, Tween.EaseInOut);
                    base.StartCoroutine(tookCard(toTake));
                    return;
                }
                component.ExitBoard(0.3f, new Vector3(0f, 0f, -6f));
                RunState.Run.playerDeck.AddCard(toTake.Info);
                RunState.Run.playerDeck.RemoveCard(component.Info);
                Tween.LocalPosition(Singleton<DeckSpellBook>.Instance.transform, new Vector3(0.75f, 5.65f, -7f), 0.55f, 0.35f, Tween.EaseInOut);
                base.StartCoroutine(tookCard(toTake));
            }

            public void tookCardWingMan(SelectableCard component)
            {
                base.StartCoroutine(tookCard(component));
            }

            public IEnumerator tookCard(SelectableCard component)
            {
                if (!component.FaceDown && !upgraded) {
		    component.ExitBoard(0.3f, new Vector3(0f, 0f, 6f));
		    Tween.LocalPosition(GameObject.Find("GameTable").transform.Find("SpellBookEspeara").transform, new Vector3(0.2f, 5f, 4.75f), 0.25f, 0f, Tween.EaseOut);
		    yield return new WaitForSeconds(0.25f);
		    Singleton<ViewManager>.Instance.SwitchToView(View.MapDefault, false, true);
		    this.cardpickedfromdeck = new List<SelectableCard>();
		    List<CardInfo> deck = new List<CardInfo>();
		    foreach (CardInfo card in RunState.Run.playerDeck.Cards)
		    {
			deck.Add(card);
		    }
		    deck.RemoveAll((CardInfo x) => !x.HasTrait(Trait.EatsWarrens) || x.mods.Count > 0);
		    GameObject theDeck = Singleton<DeckReviewSequencer>.Instance.gameObject;
		    theDeck.transform.parent = GameObject.Find("GameTable").transform;
		    theDeck.transform.localPosition = new Vector3(0, 5.01f, -2f);
		    theDeck.transform.localScale = new Vector3(1, 1, 1);
		    Singleton<MagnificusGameFlowManager>.Instance.StartCoroutine(Singleton<DeckReviewSequencer>.Instance.cardArray.SelectCardFrom(deck, null, new Action<SelectableCard>(this.upgradeSpell)));
		    for (int i = 0; i < theDeck.transform.childCount; i++)
		    {
			this.cardpickedfromdeck.Add(theDeck.transform.GetChild(i).gameObject.GetComponent<SelectableCard>());
		    }
		    yield break;
		}
                component.Anim.SetFaceDown(true);
                yield return new WaitForSeconds(0.5f);
                Tween.LocalPosition(component.transform, new Vector3(0, 15f, 5f), 0.35f, 0);
                yield return new WaitForSeconds(0.36f);
                component.ExitBoard(0.3f, new Vector3(0f, 0f, -6f));
                Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, true);
		yield return NodeOutroSequence();
                if (Singleton<DeckSpellBook>.Instance != null)
                    GameObject.Destroy(Singleton<DeckSpellBook>.Instance.gameObject);
                CustomTextDisplayerStuff.switchToSpeakerStyle(0);
                if (Singleton<GameFlowManager>.Instance != null)
                    Singleton<GameFlowManager>.Instance.TransitionToGameState(GameState.Map, null);
		Destroy(GameObject.Find("SpellBookEspeara"));
                SaveManager.SaveToFile(true);
                yield break;
            }

            public static bool upgraded = false;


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
