using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using APIPlugin;
using InscryptionAPI.Card;
using InscryptionCommunityPatch.Card;
using BepInEx;
using DiskCardGame;
using HarmonyLib;
using Pixelplacement;
using UnityEngine;
using UnityEngine.UIElements;
using System.Reflection;
using UnityEngine.UI;
using Tools = MagnificusMod.Tools;
using Random = UnityEngine.Random;
using MagSave = MagnificusMod.MagCurrentNode;
using SavedVars = MagnificusMod.SaveVariables;
using KayceeStorage = MagnificusMod.KayceeStorage;
using MagNodes = MagnificusMod.MagNodes;
using WallTextures = MagnificusMod.WallTextures;

namespace MagnificusMod
{
    public class Generation
    {

        public static LookDirection lastView = LookDirection.North;

        public static bool allcardssummoned = false;
        public static int damageDoneThisTurn = 0;//ughhh

        public static NavigationEvent edaxioNode = new NavigationEvent();

        public static NavigationEvent shop = new NavigationEvent();

        public static NavigationEvent cardBattle = new NavigationEvent();

        public static NavigationEvent drafting = new NavigationEvent();
        public static NavigationEvent bleach = new NavigationEvent();
        public static NavigationEvent costChange = new NavigationEvent();
        public static NavigationEvent enchant = new NavigationEvent();
        public static NavigationEvent spellUpgrade = new NavigationEvent();
        public static NavigationEvent cauldronEvent = new NavigationEvent();
        public static NavigationEvent mergeCard = new NavigationEvent();
        public static NavigationEvent copyCard = new NavigationEvent();
        public static NavigationEvent removeCard = new NavigationEvent();
        public static NavigationEvent cardPainting = new NavigationEvent();

        public static NavigationEvent cardSelect = new NavigationEvent();
        public static NavigationEvent costSelect = new NavigationEvent();
        public static NavigationEvent spellSelect = new NavigationEvent();


        public static NavigationEvent towerWarp = new NavigationEvent();
        public static NavigationEvent towerWarpTwo = new NavigationEvent();
        public static NavigationEvent towerWarpThree = new NavigationEvent();
        public static NavigationEvent finalWarp = new NavigationEvent();

        public static NavigationEvent gameOver = new NavigationEvent();
        public static NavigationEvent edaxioTrapdoor = new NavigationEvent();
        public static NavigationEvent leshyCardDialogue = new NavigationEvent();
        public static NavigationEvent pedestalGuide = new NavigationEvent();
        public static NavigationEvent getMonocle = new NavigationEvent();
        public static NavigationEvent dummyFight = new NavigationEvent();

        public static NavigationEvent mirrorIn = new NavigationEvent();
        public static NavigationEvent mirrorClose = new NavigationEvent();
        public static NavigationEvent mirrorExit = new NavigationEvent();

        public static Texture2D edaxioTex;
        public static Texture2D shopTex;
        public static Texture2D cardTex;
        public static Texture2D costTex;
        public static Texture2D spellTex;
        public static Texture2D battleTex;
        public static Texture2D draftingTex;
        public static Texture2D bleachTex;
        public static Texture2D copyTex;
        public static Texture2D removeTex;
        public static Texture2D paintTex;
        public static Texture2D mergeTex;
        public static Texture2D costchngTex;
        public static Texture2D enchantTex;
        public static Texture2D spellUpgradeTex;
        public static Texture2D cauldronTex;


        public static NavigationEvent bleachBattle = new NavigationEvent();

        public static NavigationEvent gooBattle = new NavigationEvent();
        public static NavigationEvent pikeBattle = new NavigationEvent();
        public static NavigationEvent stimBattle = new NavigationEvent();

        public static List<NavigationEvent> nodeEvents = new List<NavigationEvent> { drafting, bleach, cardBattle, shop, edaxioNode, costChange, enchant, spellUpgrade, cauldronEvent, mergeCard, copyCard, removeCard, cardPainting, cardSelect, costSelect, spellSelect, gooBattle, pikeBattle, stimBattle, bleachBattle };
        public static List<NavigationEvent> transitionnodes = new List<NavigationEvent> { cardBattle, gooBattle, pikeBattle, stimBattle, cauldronEvent, cardPainting, copyCard, spellUpgrade, bleachBattle };


        public static NavigationEvent magBattle = new NavigationEvent();


        public static NavigationEvent deathCard = new NavigationEvent();

        public static Texture2D bleachbattleTex;
        public static Texture2D goobossTex;
        public static Texture2D pikebossTex;
        public static Texture2D stimbossTex;

        public static List<GameObject> nodes = new List<GameObject>();
        public static bool minimap = false;
	public static string exploredRooms = "";

        public static AssetBundle assetBundle;

        public static List<AudioClip> addedSfx = new List<AudioClip>();
        public static List<AudioClip> voiceClips = new List<AudioClip>();
        public static bool setupSfx = false;

        public static string[] challenges { get; set; }

        public static Sprite[] manaCostTextures = new Sprite[5];

	public static Sprite[] upgradedSpells = new Sprite[2];

        public static Texture2D[] slotTextures = new Texture2D[6];

        //bundlees

        public static AssetBundle fontmanager;

        public static AssetBundle goober;

        public static AssetBundle pike;

        public static AssetBundle stimothy;

        public static AssetBundle sword;

        public static AssetBundle dummy;

        public static AssetBundle picnic;

        public static AssetBundle espeara;

        public static AssetBundle towerwalls;

        public static AssetBundle cauldron;

        public static AssetBundle tablecloth;

        public static AssetBundle cardframe;
        public static void GetResources()
        {


            using (Stream manifestResourceStream = Tools.CurrentAssembly.GetManifestResourceStream("MagnificusMod.Resources.magmodmusic"))
            {
                assetBundle = AssetBundle.LoadFromStream(manifestResourceStream);
                addedSfx = new List<AudioClip>
                {
                    assetBundle.LoadAsset<AudioClip>("School_of_Magicks"),
                    assetBundle.LoadAsset<AudioClip>("Goo_Mage"),
                    assetBundle.LoadAsset<AudioClip>("TheArtOfMagicks"),
                    assetBundle.LoadAsset<AudioClip>("Pike_Mage"),
                    assetBundle.LoadAsset<AudioClip>("Lonely_Mage")
                };
            }

            using (Stream manifestResourceStream = Tools.CurrentAssembly.GetManifestResourceStream("MagnificusMod.Resources.magvoiceclips"))
            {
                assetBundle = AssetBundle.LoadFromStream(manifestResourceStream);
                voiceClips = new List<AudioClip>
                {
                    assetBundle.LoadAsset<AudioClip>("hoo"),
                    assetBundle.LoadAsset<AudioClip>("stimmyvoice_calm#1"),
                    assetBundle.LoadAsset<AudioClip>("stimmyvoice_calm#2"),
                    assetBundle.LoadAsset<AudioClip>("stimmyvoice_calm#3"),
                    assetBundle.LoadAsset<AudioClip>("ambervoice_calm#1"),
                    assetBundle.LoadAsset<AudioClip>("ambervoice_calm#2"),
                    assetBundle.LoadAsset<AudioClip>("ambervoice_calm#3"),
                    assetBundle.LoadAsset<AudioClip>("pikespawn"),
                };
            }

            using (var s = Assembly.GetExecutingAssembly().GetManifestResourceStream("MagnificusMod.Resources.maggoobertrise"))
            {
                goober = AssetBundle.LoadFromStream(s);
            }

            using (var s = Assembly.GetExecutingAssembly().GetManifestResourceStream("MagnificusMod.Resources.pike"))
            {
                pike = AssetBundle.LoadFromStream(s);
            }

            using (var s = Assembly.GetExecutingAssembly().GetManifestResourceStream("MagnificusMod.Resources.sword"))
            {
                sword = AssetBundle.LoadFromStream(s);
            }

            using (var s = Assembly.GetExecutingAssembly().GetManifestResourceStream("MagnificusMod.Resources.dummy"))
            {
                dummy = AssetBundle.LoadFromStream(s);
            }

            using (var s = Assembly.GetExecutingAssembly().GetManifestResourceStream("MagnificusMod.Resources.fonts"))
            {
                fontmanager = AssetBundle.LoadFromStream(s);
            }

            using (var s = Assembly.GetExecutingAssembly().GetManifestResourceStream("MagnificusMod.Resources.hubertpicnic"))
            {
                picnic = AssetBundle.LoadFromStream(s);
            }

            using (var s = Assembly.GetExecutingAssembly().GetManifestResourceStream("MagnificusMod.Resources.moxbundle"))
            {
                espeara = AssetBundle.LoadFromStream(s);
            }

            using (var s = Assembly.GetExecutingAssembly().GetManifestResourceStream("MagnificusMod.Resources.stimothy"))
            {
                stimothy = AssetBundle.LoadFromStream(s);
            }

            using (var s = Assembly.GetExecutingAssembly().GetManifestResourceStream("MagnificusMod.Resources.towerwalls"))
            {
                towerwalls = AssetBundle.LoadFromStream(s);
            }

            using (var s = Assembly.GetExecutingAssembly().GetManifestResourceStream("MagnificusMod.Resources.cauldron"))
            {
                cauldron = AssetBundle.LoadFromStream(s);
            }

            using (var s = Assembly.GetExecutingAssembly().GetManifestResourceStream("MagnificusMod.Resources.tablecloth"))
            {
                tablecloth = AssetBundle.LoadFromStream(s);
            }

            using (var s = Assembly.GetExecutingAssembly().GetManifestResourceStream("MagnificusMod.Resources.cardframe"))
            {
                cardframe = AssetBundle.LoadFromStream(s);
            }
        }

        public static string Directory;


        [HarmonyPatch(typeof(Part1GameFlowManager), "Awake")]
        public class cabinZonething0
        {
            public static void Prefix(ref Part1GameFlowManager __instance)
	    {
		WeightUtil.part1Prefab = GameObject.Find("CurrencyBowl").transform.Find("Weights").Find("Weight").gameObject;
		Singleton<CombatPhaseManager3D>.Instance.weightPrefab = GameObject.Find("CurrencyBowl").transform.Find("Weights").Find("Weight").gameObject;

	    }
	}

        [HarmonyAfter(new string[] { "cyantist.inscryption.api" })]
        [HarmonyPatch(typeof(MagnificusGameFlowManager), "Awake")]
        public class cabinZonething2
        {
            public static bool Prefix(ref MagnificusGameFlowManager __instance)
            {
                setupStuff setup = new setupStuff();

		// DEBUG CENSUS!!

		/*
		List<CardInfo> orangeCards = new List<CardInfo>(CardLoader.allData);
		orangeCards.RemoveAll((CardInfo x) => !x.gemsCost.Contains(GemType.Orange) || !x.metaCategories.Contains(CardMetaCategory.ChoiceNode));
		List<CardInfo> blueCards   = new List<CardInfo>(CardLoader.allData);
		blueCards.RemoveAll((CardInfo x) => !x.gemsCost.Contains(GemType.Blue) || !x.metaCategories.Contains(CardMetaCategory.ChoiceNode));
		List<CardInfo> greenCards  = new List<CardInfo>(CardLoader.allData);
		greenCards.RemoveAll((CardInfo x) => !x.gemsCost.Contains(GemType.Green) || !x.metaCategories.Contains(CardMetaCategory.ChoiceNode));
		List<CardInfo> manaCards  = new List<CardInfo>(CardLoader.allData);
		manaCards.RemoveAll((CardInfo x) => x.BloodCost < 1 || x.temple != CardTemple.Wizard || !x.metaCategories.Contains(CardMetaCategory.ChoiceNode));

		Debug.Log("Orange cards: " + orangeCards.Count);
		foreach(CardInfo card in orangeCards)
		    Debug.Log(card.name);
		Debug.Log("Blue cards: " +   blueCards.Count);
		foreach(CardInfo card in blueCards)
		    Debug.Log(card.name);
		Debug.Log("Green cards: " +  greenCards.Count);
		foreach(CardInfo card in greenCards)
		    Debug.Log(card.name);
		Debug.Log("mana cards: " +  manaCards.Count);
		foreach(CardInfo card in manaCards)
		    Debug.Log(card.name);
		*/

                SaveManager.saveFile.currentScene = "finale_magnificus";

                Dictionary<string, string> autocorrect = new Dictionary<string, string> { { "Wolf", "" }, { "Stinkbug_Talking", "" }, { "Bullfrog", "" }, { "mag_magepupil", "Pupil" }, { "mag_jrsage", "JuniorSage" }, { "mag_rubygolem", "RubyGolem" }, { "mag_hovermage", "FlyingMage" },
                {"mag_bluemage", "BlueMage"}, {"mag_sporebluemage", "BlueMage_Fused"}, {"mag_musclemage", "MuscleMage"}, {"mag_greenmage", "GreenMage"}, {"mag_forcemage", "ForceMage"}, {"mag_gemfiend", "GemFiend"}, {"mag_knightmage", "MageKnight"}, {"mag_orangemage", "OrangeMage"}, {"mag_practicemage", "PracticeMage"}, {"mag_stimmage", "StimMage"},
                    {"mag_mastergo", "MasterGoranj"}, {"mag_masterbg", "MasterBleene"}, {"mag_masterob", "MasterOrlu"}, {"mag_bleenemox", "DualMoxBG"}, {"mag_goranjmox", "DualMoxGO"}, {"mag_gemfrog", "mag_moxmage"}, {"mag_orlumox", "DualMoxOB"}, { "mag_rascal", "mag_astralprojector" }, { "mag_drake", "MasterGoranj" } };

		//Fix corrupted deck sometimes
                for (int i = 0; i < RunState.Run.playerDeck.cardIds.Count; i++)
                {
                    if (autocorrect.ContainsKey(RunState.Run.playerDeck.cardIds[i]))
                    {

                        string name = (RunState.Run.playerDeck.cardIds[i]);
                        RunState.Run.playerDeck.cardIds.Remove(name);

                        if (autocorrect[name] == "") { continue; }

                        RunState.Run.playerDeck.cardIds.Add(autocorrect[name]);

                        int count = RunState.Run.playerDeck.cardIds.Where(x => x.Equals(autocorrect[name])).Count();

                        string keyName = name;
                        if (count > 1) { keyName += "#" + (count - 1); }

                        i--;
                        if (!RunState.Run.playerDeck.cardIdModInfos.ContainsKey(keyName)) { continue; }

                        List<CardModificationInfo> modValues = RunState.Run.playerDeck.cardIdModInfos[keyName];
                        RunState.Run.playerDeck.cardIdModInfos.Remove(keyName);

                        RunState.Run.playerDeck.cardIdModInfos.Add(autocorrect[name] + "#" + (count - 1), modValues);
                    }

                }

		foreach (AbilityInfo ability in ScriptableObjectLoader<AbilityInfo>.AllData)
		{
		    if (ability.ability != Ability.GainGemBlue && ability.ability != Ability.GainGemGreen && ability.ability != Ability.GainGemOrange) { continue; }
		    ability.canStack = true;
		}

                IsometricStuff.moveDisabled = false;
                CardPileFixes.setUpSacrificeMarker = false;
                MenuButtonFixes.viewingDeck = false;

                if (SaveManager.saveFile.currentScene == "Part1_Cabin") { return false; }
                if (!setupSfx)
                {
                    foreach (AudioClip clip in addedSfx)
                    {
                        AudioController.Instance.Loops.Add(clip);
                    }
                    foreach (AudioClip clip in voiceClips)
                    {
                        AudioController.Instance.SFX.Add(clip);
                    }
                    setupSfx = true;
                }
                allcardssummoned = false;
                __instance.startInFirstPerson = false;

                //load all the stuff


                GameObject sacrificeMarker = GameObject.Instantiate(Resources.Load("prefabs/cards/SacrificeMarker") as GameObject);
                sacrificeMarker.name = "MagSacrificeMarker";

                //GameObject.Find("CardElements").transform.Find("CardAbilityIcons_Part3").Find("DefaultIcons_4Abilities").Find("Ability_4").gameObject.GetComponent<BoxCollider>().size = new Vector3(3, 3, 3);
                GameObject map = GameObject.Instantiate(new GameObject());
                map.name = "mapReal";
                map.AddComponent<GameMap>();
                map.AddComponent<TableRuleBook>();
                map.AddComponent<InscryptionAPI.Card.OpponentGemsManager>();
                map.AddComponent<ConduitCircuitManager>();
                map.SetActive(true);

                GameObject.Find("FirstPersonController").name = "Player";
                GameObject.Find("Player").GetComponentInChildren<FirstPersonController>().enabled = false;
                GameObject.Find("Player").GetComponentInChildren<ViewManager>().CurrentView = View.FirstPerson;
                GameObject.Find("Player").GetComponentInChildren<ViewManager>().enabled = false;
                GameObject.Find("Player").GetComponentInChildren<ViewController>().enabled = false;
                Singleton<FirstPersonController>.Instance.enabled = false;

                GameObject environment = GameObject.Find("Environment");
                environment.transform.position = new Vector3(-1000.1f, -1000.94f, -1000.8f);
                environment.name = "MagnificusEnvironment";//this goes above everything
                Generation.nodes = new List<GameObject>();

                //setup battle
                setup.setupBattleStuff();

                //setup table
                setup.setupTable();

                //setup nodes
                setup.setupNodes();

                //make the room deco objects
                setup.setupCustomObjects();

                //setup cardrenderer
                setup.setupCardDisplayers();

                GameObject.Destroy(GameObject.Find("DeckReviewCardArray"));
                GameObject.Instantiate(Resources.Load("prefabs/cards/DeckReviewCardArray_Part1")).name = "DeckReviewCardArray";
                //generate tower

                GameObject wall = GameObject.Instantiate<GameObject>(GameObject.Find("MagnificusSceneGround"));
                wall.name = "wall";
                wall.transform.parent = GameObject.Find("MagnificusEnvironment").transform;

                GameObject.DestroyImmediate(wall.transform.Find("Background").gameObject);
                GameObject.DestroyImmediate(wall.transform.Find("Floor_Mask").gameObject);

                wall.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.mainTextureScale = new Vector2(1f, 2f);
                GameObject.Find("Directional Light").GetComponent<Light>().intensity = 0f;
                GameObject.Find("Directional Light").GetComponent<Light>().range = 500;
                GameObject.Find("Directional Light").GetComponent<Light>().type = LightType.Point;
                GameObject.Find("Directional Light").GetComponent<Light>().shadows = LightShadows.Soft;
                GameObject.Find("Directional Light").transform.parent = Singleton<FirstPersonController>.Instance.transform;
                GameObject.Find("Directional Light").transform.localPosition = new Vector3(0, -9.5f, 0);
                wall.transform.localScale = new Vector3(20, 50f, 1f);
                wall.transform.rotation = Quaternion.Euler(new Vector3(0, 0, 0));
                wall.transform.position = new Vector3(-1000, -1000, -1000);

		WallTextures.SetupWallMaterials();

                MagSave.GetSideDeck();
                MagSave.getCleared();
                string layout = MagSave.GetLayout();
                //0,0,0 - north, 0,270,0 - west, 0,90,0 - east, 0,180,0 - south

                if (SaveManager.saveFile.ascensionActive)
                {
                    string chalenge = KayceeStorage.ActiveChallenges;
                    challenges = chalenge.Split(',');

		    if (challenges.Contains("TurnWipeout"))
		    {
			Transform bellModel = Singleton<MagnificusGameFlowManager>.Instance.combatBell.transform.Find("Anim").GetChild(1);
			for (int i = 0; i < 7; i++) {
			    bellModel = bellModel.transform.GetChild(0);
			}
			bellModel.gameObject.GetComponent<MeshRenderer>().materials[1].mainTexture = Tools.getImage("turnwipeoutbell.png");
			bellModel.gameObject.GetComponent<MeshRenderer>().materials[1].mainTextureScale = new Vector2(0.5f, 1);
			bellModel.transform.localRotation = Quaternion.Euler(0, 20, 0);

			GameObject currentTurn = GameObject.Instantiate(GameObject.Find("emeraldMoxPref").transform.Find("Gem").gameObject);
			currentTurn.transform.parent = bellModel.parent;
			currentTurn.transform.localRotation = Quaternion.Euler(297.5f, 22.3f, 0);
			currentTurn.transform.localScale = new Vector3(0.35f, 0.05f, 0.28f);
			currentTurn.transform.localPosition = new Vector3(-0.155f, -1, -0.45f);
			currentTurn.GetComponent<MeshRenderer>().material.mainTextureScale = new Vector2(1.6f, 1f);
			currentTurn.GetComponent<MeshRenderer>().material.color = new Color(1f, 0.6f, 0.6f, 1);
		    }
                }
                else
                {
                    challenges = new string[1];
                    challenges[0] = "none";
                }


                GameObject.Find("MagnificusAnim").transform.position = new Vector3(0, -90, 0);

                switch (RunState.Run.regionTier)
                {
                    case 0:
                        setTableClothColor(new Color(0.5f, 0, 0.16f, 1));
                        __instance.StartCoroutine(getMap("tower", true));
                        MapElements.makeLayer(2);
                        Singleton<FirstPersonController>.Instance.footstepSound = FirstPersonController.FootstepSound.Wood;
                        break;
                    case 1:
                        setTableClothColor(new Color(0f, 0.4f, 0f, 1));
                        __instance.StartCoroutine(getMap("goobert", true));
                        Singleton<FirstPersonController>.Instance.footstepSound = FirstPersonController.FootstepSound.Stone;
                        break;
                    case 2:
                        setTableClothColor(new Color(0.5f, 0.15f, 0, 1));
                        __instance.StartCoroutine(getMap("espeara", true));
                        Singleton<FirstPersonController>.Instance.footstepSound = FirstPersonController.FootstepSound.Stone;
                        break;
                    case 3:
                        setTableClothColor(new Color(0, 0.715f, 0.55f, 1));
                        __instance.StartCoroutine(getMap("lonely", true));
                        Singleton<FirstPersonController>.Instance.footstepSound = FirstPersonController.FootstepSound.Wood;
                        break;
                    case 4:
                        setTableClothColor(new Color(0.5f, 0, 0.4f, 1));
                        __instance.StartCoroutine(getMap("finale", true));
                        Singleton<FirstPersonController>.Instance.footstepSound = FirstPersonController.FootstepSound.Stone;
                        break;
                    case 972:

                        if (SaveManager.saveFile.ascensionActive)
                        {
                            AscensionMenuScreens.ReturningFromSuccessfulRun = false;
                            AscensionMenuScreens.ReturningFromFailedRun = true;
                            KayceeStorage.IsMagRun = false;
                            SaveManager.SaveToFile(false);
                            SceneLoader.Load("Ascension_Configure");
                            break;
                        }

                        __instance.StartCoroutine(getMap("depths", true));
                        Singleton<FirstPersonController>.Instance.footstepSound = FirstPersonController.FootstepSound.Grass;
                        break;
                }

		Singleton<FirstPersonController>.Instance.gameObject.AddComponent<NodeFootstepSound>().FootstepSound = Singleton<FirstPersonController>.Instance.footstepSound;
                Singleton<ViewManager>.Instance.SwitchToView(View.FirstPerson, false, true);
                string coords = MagSave.GetCoords();
                string y = coords.Split('y')[1];
                if (int.Parse(y) < 7 && RunState.Run.regionTier == 3)
                {
                    GameObject.Find("DungeonFloor").transform.Find("BrickGround").gameObject.SetActive(false);
                    if (!config.isometricMode) { Singleton<FirstPersonController>.Instance.GetComponentInChildren<Camera>().farClipPlane = 75f; }
                    GameObject.Find("Player").transform.Find("Directional Light").gameObject.GetComponent<Light>().intensity = 0;
                }
                Singleton<FirstPersonController>.Instance.currentZone = GameObject.Find(coords).GetComponent<NavigationZone3D>();
                GameObject.Find("Player").transform.position = new Vector3(GameObject.Find(coords).transform.position.x, 9.5f, GameObject.Find(coords).transform.position.z);
                if (config.isometricMode == true)
                {
                    Tween.LocalPosition(GameObject.Find("PixelCameraParent").transform, new Vector3(0, 45, -50), 1.7f, 0.5f);
                    Tween.LocalRotation(GameObject.Find("PixelCameraParent").transform, Quaternion.Euler(40f, 0, 0), 1.5f, 0.5f);
                    GameObject figure = GameObject.Instantiate(Resources.Load("prefabs/map/CompositeFigurine") as GameObject);
                    figure.transform.parent = GameObject.Find("GameEnvironment").transform;
                    figure.name = "figure";
                    figure.GetComponent<CompositeFigurine>().Generate(RunState.Run.playerAvatarHead, RunState.Run.playerAvatarArms, RunState.Run.playerAvatarBody);
                    figure.transform.localScale = new Vector3(20, 20, 20);
                    figure.transform.rotation = Quaternion.Euler(0, 0, 0);
                    figure.transform.parent = Singleton<FirstPersonController>.Instance.gameObject.transform;
                    figure.transform.localPosition = new Vector3(0, -10, 0);
                    GameObject transitionIcon = GameObject.Instantiate<GameObject>(GameObject.Find("nodeIconBase"));
                    transitionIcon.name = "transitionIcon";
                    transitionIcon.transform.parent = GameObject.Find("PixelCameraParent").transform;
                    transitionIcon.transform.localPosition = new Vector3(2, 13, 2);
                    transitionIcon.transform.Find("Frame").Find("CanvasQuad").localPosition = new Vector3(-0.321f, 0f, -0.013f);
                    transitionIcon.transform.localScale = new Vector3(0.13f, 0.13f, 0.13f);
                    GameObject figureThruWalls = GameObject.Instantiate(GameObject.Find("ChallengeActivationUI"));
                    figureThruWalls.transform.SetParent(GameObject.Find("OrthographicUICamera").transform);
                    GameObject.Destroy(figureThruWalls.GetComponentByName("DiskCardGame.ChallengeActivationUI"));
                    figureThruWalls.name = "WallFigure";
                    GameObject uiFigure = GameObject.Find("WallFigure").transform.Find("VisibleParent").gameObject;
                    uiFigure.SetActive(true);
                    uiFigure.transform.Find("Footer").gameObject.SetActive(false);
                    uiFigure.transform.Find("Header").Find("IconSprite").Find("Back").gameObject.SetActive(false);
                    uiFigure.transform.Find("Header").Find("IconSprite").Find("Activated").gameObject.SetActive(false);
                    GameObject.Destroy(uiFigure.transform.Find("Header").Find("IconSprite").gameObject.GetComponentByName("DiskCardGame.AscensionIconBlinkEffect"));
                    uiFigure.transform.Find("Header").Find("IconSprite").gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.5f);
                    uiFigure.transform.Find("Header").Find("IconSprite").gameObject.GetComponent<SpriteRenderer>().sprite = Tools.getSprite("walloverlay.png");
                    uiFigure.transform.Find("Header").Find("IconSprite").localScale = new Vector3(0.24f, 0.2f, 1);
                    GameObject.Destroy(uiFigure.transform.Find("Header").gameObject.GetComponent<ViewportRelativePosition>());
                    uiFigure.transform.Find("Header").Find("IconSprite").localPosition = new Vector3(1.79f, -1.03f, 0);
                    setUpClickToMove();
                    uiFigure.transform.position = new Vector3(0, 0, 0);
                }
                else
                {
                    float x = GameObject.Find("PixelCameraParent").transform.position.x;
                    float z = GameObject.Find("PixelCameraParent").transform.position.z;
                    GameObject.Find("PixelCameraParent").transform.position = new Vector3(x, 16.5f, z);
                    Tween.Position(GameObject.Find("PixelCameraParent").transform, new Vector3(x, 16.5f, z), 0.1f, 0.5f);
                    Tween.Rotation(GameObject.Find("PixelCameraParent").transform, Quaternion.Euler(0, 0, 0), 0.1f, 0.5f);
                }
                __instance.StartCoroutine(WAKEUP());
                GameObject.Find("GameTable").transform.position = new Vector3(0, -900, 0);
                GameObject.Find("DeckReviewCardArray").transform.parent = GameObject.Find("GameTable").transform;

                GameObject cardSelector = GameObject.Instantiate(Singleton<SelectableCardArray>.Instance.gameObject);
                cardSelector.name = "SelectableCardArray";
                cardSelector.transform.parent = __instance.duelDiskParent.gameObject.transform.Find("BoardManager").transform;

                if (cardSelector.GetComponent<SelectableCardPairArray>() != null)
                {
                    GameObject.DestroyImmediate(cardSelector.GetComponent<SelectableCardPairArray>());
                    cardSelector.AddComponent<SelectableCardArray>().selectableCardPrefab = Singleton<SelectableCardArray>.Instance.selectableCardPrefab;
                }


                __instance.duelDiskParent.gameObject.transform.Find("BoardManager").gameObject.GetComponent<BoardManager>().cardSelector = cardSelector.GetComponent<SelectableCardArray>();


                if (SavedVars.HasMap == true && RunState.Run.regionTier > 0 && RunState.Run.regionTier != 4)
                {
                    Minimap.CreateMiniMap();
                }

                return true;
            }
        }

        public static void setUpClickToMove()
        {
            GameObject clickToMove = new GameObject("clickToMove");
            clickToMove.transform.parent = GameObject.Find("Player").transform;
            clickToMove.transform.localPosition = new Vector3(0, 0, 1);
            List<string> directionsToCreate = new List<string> { "North", "South", "East", "West" };
            for (int i = 0; i < directionsToCreate.Count; i++)
            {
                GameObject dir = new GameObject("click" + directionsToCreate[i]);
                dir.transform.parent = clickToMove.transform;
                dir.AddComponent<MainInputInteractable>();
                dir.GetComponent<MainInputInteractable>().CursorEntered = (Action<MainInputInteractable>)Delegate.Combine(dir.GetComponent<MainInputInteractable>().CursorEntered, new Action<MainInputInteractable>(delegate (MainInputInteractable j)
                {
                    IsometricStuff.lastDir = j.gameObject.name.Split('k')[1];
                    if (checkIfShouldDisplayPointIcon(j.gameObject.name.Split('k')[1])) { Singleton<InteractionCursor>.Instance.ForceCursorType(CursorType.Point); }
                }));
                dir.GetComponent<MainInputInteractable>().CursorExited = (Action<MainInputInteractable>)Delegate.Combine(dir.GetComponent<MainInputInteractable>().CursorExited, new Action<MainInputInteractable>(delegate (MainInputInteractable j)
                {
                    IsometricStuff.lastDir = "none";
                    Singleton<InteractionCursor>.Instance.ClearForcedCursorType();
                }));
                dir.layer = 2;
                dir.AddComponent<BoxCollider>().size = new Vector3(9, 9, 9);
            }
            List<Vector3> directionPos = new List<Vector3> { new Vector3(0f, -9.3f, 20), new Vector3(20f, -9.3f, 0f), new Vector3(0f, -9.3f, -20), new Vector3(-20f, -9.3f, 0f) };
            if (config.gridActive)
            {
                GameObject clickGrid = new GameObject("clickGrid");
                clickGrid.transform.parent = GameObject.Find("Player").transform;
                clickGrid.transform.localPosition = new Vector3(0, 0, 0);
                IsometricStuff.gridTileObj = new List<GameObject>();
                IsometricStuff.gridMove = 0;
                for (int i = -1; i < 8; i++)
                {
                    GameObject gameObject = new GameObject("gridtile" + i);
                    gameObject.transform.parent = clickGrid.transform;
                    gameObject.transform.localScale = new Vector3(7.5f, 7.5f, 1);
                    if (i < directionPos.Count && i >= 0)
                    {
                        gameObject.transform.localPosition = directionPos[i];
                        gameObject.AddComponent<GridTile>().direction = LookDirection.North + i;
                    }
                    else if (i >= 0)
                    {
                        int j = i - 4;
                        int jPos = j % 2 == 0 ? 3 : 1;
                        if (j <= 1)
                        {
                            gameObject.transform.localPosition = new Vector3(directionPos[jPos].x, -9.3f, directionPos[0].z);
                            gameObject.AddComponent<GridTile>().checkFrom = new List<LookDirection> { LookDirection.North, LookDirection.North + jPos };
                            gameObject.GetComponent<GridTile>().checkOffset = true;
                        }
                        else
                        {
                            gameObject.transform.localPosition = new Vector3(directionPos[jPos].x, -9.3f, directionPos[2].z);
                            gameObject.AddComponent<GridTile>().checkFrom = new List<LookDirection> { LookDirection.South, LookDirection.North + jPos };
                            gameObject.GetComponent<GridTile>().checkOffset = true;
                        }
                    }
                    else
                    {
                        gameObject.transform.localPosition = new Vector3(0, -9.3f, 0);
                        gameObject.AddComponent<GridTile>().direction = LookDirection.North;
                    }
                    gameObject.transform.rotation = Quaternion.Euler(new Vector3(90, 0, 0));
                    GameObject gridTile = new GameObject("gridTile");
                    gridTile.transform.parent = gameObject.transform;
                    gridTile.AddComponent<SpriteRenderer>();
                    gridTile.GetComponent<SpriteRenderer>().sprite = WallTextures.gridTiles[1];
                    gridTile.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 0.5f);
                    if (i >= directionPos.Count) { gridTile.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 0.25f); }
                    gridTile.transform.localPosition = new Vector3(0, -0.1f, 0);
                    gridTile.transform.localRotation = Quaternion.Euler(0, 0, 0);
                    gridTile.transform.localScale = new Vector3(1, 1, 1);
                    IsometricStuff.gridTileObj.Add(gameObject);
                }
                for (int i = 8; i < 12; i++)
                {
                    GameObject gameObject = new GameObject("gridtile" + i);
                    gameObject.transform.parent = clickGrid.transform;
                    gameObject.transform.localScale = new Vector3(7.5f, 7.5f, 1);
                    int j = i - 8;
                    gameObject.transform.localPosition = new Vector3(directionPos[j].x * 2, -9.3f, directionPos[j].z * 2);
                    gameObject.AddComponent<GridTile>().direction = LookDirection.North + j;
                    gameObject.GetComponent<GridTile>().checkFrom = new List<LookDirection> { LookDirection.North + j, LookDirection.North + j };
                    gameObject.GetComponent<GridTile>().checkOffset = true;
                    gameObject.transform.rotation = Quaternion.Euler(new Vector3(90, 0, 0));
                    GameObject gridTile = new GameObject("gridTile");
                    gridTile.transform.parent = gameObject.transform;
                    gridTile.AddComponent<SpriteRenderer>();
                    gridTile.GetComponent<SpriteRenderer>().sprite = WallTextures.gridTiles[1];
                    gridTile.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 0.25f);
                    gridTile.transform.localPosition = new Vector3(0, -0.1f, 0);
                    gridTile.transform.localRotation = Quaternion.Euler(0, 0, 0);
                    gridTile.transform.localScale = new Vector3(1, 1, 1);
                    IsometricStuff.gridTileObj.Add(gameObject);
                }
            }
            Singleton<InteractionCursor>.Instance.ClearForcedCursorType();
            GameObject northMove = GameObject.Find("clickNorth");
            northMove.GetComponent<MainInputInteractable>().CursorSelectStarted = (Action<MainInputInteractable>)Delegate.Combine(northMove.GetComponent<MainInputInteractable>().CursorSelectStarted, new Action<MainInputInteractable>(delegate (MainInputInteractable i)
            {
                if (GameObject.Find("Player").transform.Find("figure").gameObject.activeSelf)
                {
                    Singleton<FirstPersonController>.Instance.SetZone(NavigationGrid.instance.GetZoneInDirection(Singleton<FirstPersonController>.Instance.LookDirection, Singleton<FirstPersonController>.Instance.currentZone) as NavigationZone3D, false);
                    Tween.LocalRotation(GameObject.Find("Player").transform.Find("figure").transform, Quaternion.Euler(0, 0, 0), 0.15f, 0);
                    if (MagnificusMod.Generation.minimap && RunState.Run.regionTier > 0)
                    {
                        GameObject playerIcon = GameObject.Find("layerMapNode");
                        Tween.Rotation(playerIcon.transform.Find("Header").Find("IconSprite"), Quaternion.Euler(0, 0, 0), 0.25f, 0);
                    }
                }
            }));
            northMove.transform.localScale = new Vector3(1.25f, 1, 1.35f);
            northMove.transform.localPosition = new Vector3(0f, 0, 9f);
            GameObject southMove = GameObject.Find("clickSouth");
            southMove.transform.localPosition = new Vector3(0f, 0f, -22.5f);
            southMove.transform.localScale = new Vector3(1.25f, 1f, 1.3f);
            southMove.GetComponent<MainInputInteractable>().CursorSelectStarted = (Action<MainInputInteractable>)Delegate.Combine(southMove.GetComponent<MainInputInteractable>().CursorSelectStarted, new Action<MainInputInteractable>(delegate (MainInputInteractable i)
            {
                if (GameObject.Find("Player").transform.Find("figure").gameObject.activeSelf)
                {
                    Singleton<FirstPersonController>.Instance.SetZone(NavigationGrid.instance.GetZoneInDirection(Singleton<FirstPersonController>.Instance.GetOppositeDirection(Singleton<FirstPersonController>.Instance.LookDirection), Singleton<FirstPersonController>.Instance.currentZone) as NavigationZone3D, false);
                    Tween.LocalRotation(GameObject.Find("Player").transform.Find("figure").transform, Quaternion.Euler(0, 180, 0), 0.15f, 0);
                }
            }));
            GameObject westMove = GameObject.Find("clickWest");
            westMove.transform.localPosition = new Vector3(-23f, 0, -8f);
            westMove.transform.localScale = new Vector3(1.35f, 1f, 1);
            westMove.GetComponent<MainInputInteractable>().CursorSelectStarted = (Action<MainInputInteractable>)Delegate.Combine(westMove.GetComponent<MainInputInteractable>().CursorSelectStarted, new Action<MainInputInteractable>(delegate (MainInputInteractable i)
            {
                if (GameObject.Find("Player").transform.Find("figure").gameObject.activeSelf)
                {
                    Singleton<FirstPersonController>.Instance.SetZone(NavigationGrid.instance.GetZoneInDirection(Singleton<FirstPersonController>.Instance.GetLeftOfDirection(Singleton<FirstPersonController>.Instance.LookDirection), Singleton<FirstPersonController>.Instance.currentZone) as NavigationZone3D, false);
                    Tween.LocalRotation(GameObject.Find("Player").transform.Find("figure").transform, Quaternion.Euler(0, 270, 0), 0.15f, 0);
                }
            }));
            GameObject eastMove = GameObject.Find("clickEast");
            eastMove.transform.localPosition = new Vector3(15f, 0, -8);
            eastMove.transform.localScale = new Vector3(1.35f, 1f, 1f);
            eastMove.GetComponent<MainInputInteractable>().CursorSelectStarted = (Action<MainInputInteractable>)Delegate.Combine(eastMove.GetComponent<MainInputInteractable>().CursorSelectStarted, new Action<MainInputInteractable>(delegate (MainInputInteractable i)
            {
                if (GameObject.Find("Player").transform.Find("figure").gameObject.activeSelf)
                {
                    Singleton<FirstPersonController>.Instance.SetZone(NavigationGrid.instance.GetZoneInDirection(Singleton<FirstPersonController>.Instance.GetRightOfDirection(Singleton<FirstPersonController>.Instance.LookDirection), Singleton<FirstPersonController>.Instance.currentZone) as NavigationZone3D, false);
                    Tween.LocalRotation(GameObject.Find("Player").transform.Find("figure").transform, Quaternion.Euler(0, 90, 0), 0.15f, 0);
                }
            }));
        }

        public static int getRotationFromDirection(string direction)
        {
            List<string> directionsToCreate = new List<string> { "North", "East", "South", "West" };
            return directionsToCreate.IndexOf(direction) * 90;
        }
        public static bool checkIfShouldDisplayPointIcon(string direction, NavigationZone3D overridezone = null)
        {
            bool nodeInDirectionExists = false;
            List<string> directions = new List<string> { "North", "East", "South", "West" };
            NavigationZone3D zone = overridezone != null ? overridezone : Singleton<FirstPersonController>.Instance.currentZone;
            if (NavigationGrid.instance.GetZoneInDirection((LookDirection)((int)(Singleton<FirstPersonController>.Instance.LookDirection + directions.IndexOf(direction)) % 4), zone) != null) { nodeInDirectionExists = true; }
            return nodeInDirectionExists && GameObject.Find("Player").transform.Find("figure").gameObject.activeSelf;
        }

        public static void SetBigOpponentSlotHitboxes(bool set, GameObject boardManager, bool setPlayer = false)
        {
            float y = set ? 47f : 1f;
            for (int i = 0; i < 4; i++)
            {
                float xOffset = 2.1f * i;
                boardManager.transform.Find("OpponentSlots").GetChild(i).gameObject.GetComponent<BoxCollider>().size = new Vector3(1.4f, y, 2.1f);
		if (set)
		    continue;
					
		GameObject slotObj = GameObject.Find("OpponentSlots").transform.GetChild(i).gameObject;
		if (slotObj.transform.childCount <= 5)
		    continue;
		GameObject model = slotObj.transform.GetChild(5).gameObject;
		Vector3 rot = model.transform.localRotation.eulerAngles;
		Vector3 tar_rot = rot;
		tar_rot.z = 0;
		Tween.LocalRotation(model.transform, rot, tar_rot, 0.1f, 0f, Tween.EaseOut);
            }
            if (setPlayer)
            {
                for (int i = 0; i < 4; i++)
                {
                    float xOffset = 2.2f * i;
                    if (set)
                    {
                        if (RunState.Run.regionTier == 4)
                        {
                            xOffset = 5.175f * i;
                            boardManager.transform.Find("PlayerSlots").GetChild(i).localScale = new Vector3(2.75f, 2.75f, 2.75f);
                            boardManager.transform.Find("PlayerSlots").GetChild(i).localPosition = new Vector3(-8.75f + xOffset, -8f, 22f);
                            continue;
                        }
                        boardManager.transform.Find("PlayerSlots").GetChild(i).localPosition = new Vector3(-4.1f + xOffset, -23.2f, 7.85f);
                        boardManager.transform.Find("PlayerSlots").GetChild(i).gameObject.GetComponent<BoxCollider>().size = new Vector3(1.4f, y + 0.5f, 2.1f);
                    }
                    else
                    {
                        xOffset = 1.48f * i;
                        boardManager.transform.Find("PlayerSlots").GetChild(i).localScale = new Vector3(1f, 1f, 1f);
                        boardManager.transform.Find("PlayerSlots").GetChild(i).localPosition = new Vector3(-2.88f + xOffset, 0.15f, 1.39f);
                        boardManager.transform.Find("PlayerSlots").GetChild(i).gameObject.GetComponent<BoxCollider>().size = new Vector3(1.4f, 0.2f, 2.1f);

			GameObject slotObj = GameObject.Find("PlayerSlots").transform.GetChild(i).gameObject;
			if (slotObj.transform.childCount <= 5)
			    continue;
			GameObject model = slotObj.transform.GetChild(5).gameObject;
			Vector3 rot = model.transform.localRotation.eulerAngles;
			Vector3 tar_rot = rot;
			tar_rot.z = 0;
			Tween.LocalRotation(model.transform, rot, tar_rot, 0.1f, 0f, Tween.EaseOut);
                    }
                }
            }
        }


        //coroutines
        private static IEnumerator WAKEUP()
        {

            AudioController.Instance.StopAllLoops();
            IsometricStuff.moveDisabled = false;
            Singleton<FirstPersonController>.Instance.enabled = false;
            yield return new WaitForSeconds(1f);
            if (RunState.Run.regionTier == 1 || RunState.Run.regionTier == 2 || RunState.Run.regionTier == 3)
            {
                GameObject.Find("walls").transform.position = new Vector3(0, 0, 9);
            }
            float x = GameObject.Find("PixelCameraParent").transform.position.x;
            float z = GameObject.Find("PixelCameraParent").transform.position.z;
            //Tween.Position(GameObject.Find("PixelCameraParent").transform, new Vector3(x, 16.5f, z), 1.7f, 0.5f);
            //Tween.Rotation(GameObject.Find("PixelCameraParent").transform, Quaternion.Euler(0, 0, 0), 1.5f, 0.5f);
            if (config.isometricMode == true)
            {
                Tween.LocalPosition(GameObject.Find("PixelCameraParent").transform, new Vector3(0, 45, -50), 1.7f, 0.5f);
                Tween.LocalRotation(GameObject.Find("PixelCameraParent").transform, Quaternion.Euler(40f, 0, 0), 1.5f, 0.5f);
            }
            else
            {
                Tween.Position(GameObject.Find("PixelCameraParent").transform, new Vector3(x, 16.5f, z), 1.7f, 0.5f);
                Tween.Rotation(GameObject.Find("PixelCameraParent").transform, Quaternion.Euler(0, 0, 0), 1.5f, 0.5f);
            }
            yield return new WaitForSeconds(1.5f);
            Singleton<FirstPersonController>.Instance.enabled = true;
            if (RunState.Run.regionTier < 4 && RunState.Run.regionTier > 0 || RunState.Run.regionTier == 0 && !MagSave.layout.Contains("4") && !MagSave.layout.Contains("5"))
            {
                AudioController.Instance.StopAllLoops();
                AudioController.Instance.SetLoopAndPlay("School_of_Magicks", 0, true, true);
                AudioController.Instance.SetLoopVolumeImmediate(0.45f);
            }
            else
            {
                AudioController.Instance.SetLoopAndPlay("wind_blow", 1, true, true);
                AudioController.Instance.SetLoopVolumeImmediate(0.5f, 1);
                AudioController.Instance.FadeInLoop(15f, 0.6f, new int[]
                {
                    1
                });
            }
            if (RunState.Run.regionTier == 0 && MagSave.layout.Contains("1") && !SaveManager.saveFile.ascensionActive)
            {
                SavedVars.NodesCleared = 0;
                SaveManager.saveFile.grimoraData.deck.cardIdModInfos = new Dictionary<string, List<CardModificationInfo>>();
                SavedVars.KilledCards = "";
                SavedVars.HasMap = true;
                SavedVars.HasMapIcons = false;
                SavedVars.ExploredRooms = "";
		SavedVars.MixCards = "";
		exploredRooms = "";
                Singleton<FirstPersonController>.Instance.enabled = false;
                SavedVars.KilledCards = "";
                if (!SavedVars.LearnedMechanics.Contains("introdialogue"))
                {
                    SavedVars.LearnedMechanics += "introdialogue;";
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Hmmm. It seems a new student is woven onto my canvas.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    Singleton<FirstPersonController>.Instance.enabled = true;
                    Singleton<FirstPersonController>.Instance.LookAtDirection(LookDirection.South);
                    Singleton<FirstPersonController>.Instance.enabled = false;
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("If you look behind yourself, you may see a [c:g1]shop[c:].", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("You may view your deck and rearange your side deck.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Though, do not be alarmed. You may find a shop later on your adventures.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    Singleton<FirstPersonController>.Instance.enabled = true;
                    Singleton<FirstPersonController>.Instance.LookAtDirection(LookDirection.North);
                    Singleton<FirstPersonController>.Instance.enabled = false;
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("If you are ready to proceed, you may step forth and enter into the unknown.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                }
                else if (!SavedVars.LearnedMechanics.Contains("beatgoobert"))
                {
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Hmm.. A young student appears,", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("So foolish, your predesscor didn't even manage to get past my [c:g1]Goo Mage[c:].", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Ah well.. Maybe you will manage such a feat.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    SaveManager.SaveToFile();
                }
                else if (!SavedVars.LearnedMechanics.Contains("beatamber"))
                {
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Another appears.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Maybe you will manage to get further than those before you.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("You young understudies still have much to learn.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    SaveManager.SaveToFile();
                }
                else if (!SavedVars.LearnedMechanics.Contains("beatlonely"))
                {
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Ah. I had expectations for my previous mage,", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("They even managed to get past my [c:g2]Pike Mage[c:].", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("A great feat, it seems now you must follow in their footsteps...", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    SaveManager.SaveToFile();
                }
                else if (!SavedVars.LearnedMechanics.Contains("finalintrodialogue"))
                {
                    SavedVars.LearnedMechanics += "finalintrodialogue;";
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("So, yet another steps up to be my student.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("You must learn yourself, to overcome my many obstacles and challenges.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("If you do succeed, I shall bestow upon you a great honour..", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    SaveManager.SaveToFile();
                }
                Singleton<FirstPersonController>.Instance.enabled = true;
            }
            else if (RunState.Run.regionTier == 0 && SaveManager.saveFile.ascensionActive && MagSave.layout.Contains("1"))
            {
                SavedVars.NodesCleared = 0;
                KayceeStorage.FleetingLife = 75;
                SavedVars.AscensionStats = new int[] { 0, 0, 0, 0, 0, 0, 0, 0 };
		KayceeStorage.ScreenState = CardTemple.Wizard;
                SavedVars.HasMap = true;
                SavedVars.HasMapIcons = false;
                SavedVars.ExploredRooms = "";
		SavedVars.MixCards = "";
		exploredRooms = "";
                if (challenges.Contains("FadingMox"))
                    RunState.Run.playerLives = 1;
                if (challenges.Contains("Tuition"))
                    RunState.Run.currency = -10;
                SaveManager.saveFile.grimoraData.deck.cardIdModInfos = new Dictionary<string, List<CardModificationInfo>>();
                SavedVars.KilledCards = "";
                if (!KayceeStorage.DialogueEvent1)
                {
                    KayceeStorage.DialogueEvent1 = true;
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Hmm.. Something feels off..", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Have you [c:g1]modded[c:] my game, challenger?", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Hmph! How disrespectful!", -1.5f, 0.5f, Emotion.Anger, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Was my game not enough for you?", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Alas, I have no choice but to allow it..", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);

                }
            }
            else if (RunState.Run.regionTier == 0 && !MagSave.layout.Contains("1") && !MagSave.layout.Contains("4") && !MagSave.layout.Contains("5"))
            {
                yield return fadeText("~ Tower of Magicks ~");
            }
            if (SaveManager.saveFile.ascensionActive) { KayceeStorage.IsKaycee = true; KayceeStorage.IsMagRun = true; } else { KayceeStorage.IsKaycee = false; }
            if (!KayceeStorage.IsMagRun && SaveManager.saveFile.ascensionActive) { KayceeStorage.IsMagRun = true; }
            SaveManager.SaveToFile();
            yield break;
        }

        public static IEnumerator gameoversequence()
        {
            yield return new WaitForSeconds(0.5f);
            if (!SavedVars.LearnedMechanics.Contains("died"))
                SavedVars.LearnedMechanics += "died;";
            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Greetings, challenger.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("It appears that all of your mox has been erased.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
            switch (RunState.Run.currentNodeId)
            {
                case 0:
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Curiosity killed the cat..", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    break;
                case 1:
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("It's a shame you got defeated so early..", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    break;
                case 2:
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("It's a shame you got defeated so easily.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    break;
                case 3:
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("It's a shame you got defeated so far in.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    break;
                case 4:
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("I had such high hopes, but you lost it all..", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    break;
                case 101:
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("It seems my slime mage got the best of you. How dissapointing.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    break;
                case 102:
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("It looks like my pike mage tactically took you out..", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    break;
                case 103:
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Looks like that lonely mage got to you..", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    break;
                case 104:
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("I had such high hopes, but you lost it all..", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    break;
            }
            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Though it does not matter.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("I do not have any more use for you.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
            Tween.Position(GameObject.Find("MagnificusAnim").transform, new Vector3(87f, 9.72f, -12), 1.25f, 0);
            Tween.Rotation(GameObject.Find("MagnificusAnim").transform, Quaternion.Euler(0, 215f, 0), 1.25f, 0);
            Tween.Position(GameObject.Find("door").transform, new Vector3(GameObject.Find("door").transform.position.x, 14.72f, GameObject.Find("door").transform.position.z), 3f, 0);
            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Please, take your leave.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
            while (GameObject.Find("door").transform.position.y < 14.70f)
            {
                yield return new WaitForSeconds(0.5f);
            }
            yield return new WaitForSeconds(0.5f);
            Tween.Position(GameObject.Find("Player").transform, new Vector3(80, 9.5f, -5f), 5f, 0);
            for (int i = 0; i < 501; i++)
            {
                float modify = 0.0035f * i;
                Singleton<UIManager>.Instance.Effects.GetEffect<ScreenColorEffect>().SetColor(GameColors.Instance.brightNearWhite);
                Singleton<UIManager>.Instance.Effects.GetEffect<ScreenColorEffect>().SetIntensity(modify, float.MaxValue);
                yield return new WaitForSeconds(0.01f);
            }
            yield return new WaitForSeconds(0.5f);
            File.WriteAllText(SaveManager.SaveFolderPath + "MagnificusModSave.gwsave", SaveManager.ToJSON(MagSave.GetNodeStuff(true, true)));
            AudioController.Instance.StopAllLoops();
            Singleton<UIManager>.Instance.Effects.GetEffect<ScreenColorEffect>().SetColor(GameColors.Instance.nearBlack);
            Singleton<UIManager>.Instance.Effects.GetEffect<ScreenColorEffect>().SetIntensity(1f, float.MaxValue);
            yield return new WaitForSeconds(0.5f);
            ResetMagRun();
        }


        public static void updateDuelDiskGems(bool reset = false)
        {
            MagnificusResourcesManager resourceManager = Singleton<MagnificusResourcesManager>.Instance;
            List<GemType> gems = new List<GemType> { GemType.Green, GemType.Orange, GemType.Blue };
            foreach (GemType gem in gems) resourceManager.SetGemLit(gem, lit: reset ? false : resourceManager.HasGem(gem));
        }

        public static IEnumerator isometricTransition(Texture icon, bool doPainting = true)
        {
            Singleton<UIManager>.Instance.SetControlsHintShown(false, true);
            Singleton<InteractionCursor>.Instance.ClearForcedCursorType();
            GameObject.Find("deckLight").GetComponent<Light>().enabled = false;
            GameObject.Find("Player").transform.Find("figure").gameObject.SetActive(true);
            GameObject.Find("WallFigure").transform.Find("VisibleParent").transform.localPosition = new Vector3(0, 0, -1);
            if (doPainting)
            {
                GameObject.Find("transitionIcon").transform.localPosition = new Vector3(-0.25f, 5f, 2.55f);
                GameObject.Find("transitionIcon").transform.Find("Frame").Find("CanvasQuad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = icon;
                GameObject.Find("transitionIcon").transform.localRotation = Quaternion.Euler(0, 0, 0);
                Tween.LocalPosition(GameObject.Find("transitionIcon").transform, new Vector3(-0.25f, -1.5f, 2f), 0.3f, 0);
                Tween.LocalPosition(GameObject.Find("transitionIcon").transform, new Vector3(-0.25f, -5.5f, 2f), 0.65f, 0.3f);
                Tween.LocalPosition(GameObject.Find("transitionIcon").transform, new Vector3(-0.25f, -16f, 2f), 0.3f, 0.95f);
            }
            Singleton<ViewController>.Instance.LockState = ViewLockState.Locked;
            yield return new WaitForSeconds(0.15f);
            GameObject.Find("WallFigure").transform.Find("VisibleParent").Find("Header").Find("IconSprite").gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0f);
            GameObject.Find("Player").transform.Find("figure").gameObject.SetActive(false);
            GameObject.Find("Player").transform.Find("clickToMove").gameObject.SetActive(false);
            if (config.gridActive) { GameObject.Find("Player").transform.Find("clickGrid").gameObject.SetActive(false); }
            yield return new WaitForSeconds(0.3f);
            GameObject.Find("Player").transform.localRotation = Quaternion.Euler(0, 0, 0);
            yield return new WaitForSeconds(0.45f);
            foreach (GameObject gameObject in MagnificusMod.Generation.nodes)
            {
                if (gameObject == null) { continue; }
                if (gameObject.name.Contains("nodeIcon"))
                {
                    float oldRot = gameObject.transform.eulerAngles.y;
                    float xRot = gameObject.transform.eulerAngles.x;
                    float zRot = gameObject.transform.eulerAngles.z;
                    gameObject.transform.LookAt(2f * gameObject.transform.position - GameObject.Find("Player").GetComponent<FirstPersonController>().currentZone.gameObject.transform.position);
                    float newRot = gameObject.transform.eulerAngles.y;
                    gameObject.transform.localRotation = Quaternion.Euler(0, newRot, zRot);
                    //gameObject.transform.localPosition = new Vector3(1f, 22.72f, 0);
                }
            }
	    if (RunState.Run.regionTier != 1)
		GameObject.Find("GameTable").transform.Find("light").Find("deckLight").gameObject.GetComponent<Light>().enabled = true;
            Singleton<ViewController>.Instance.LockState = ViewLockState.Unlocked;
            Singleton<FirstPersonController>.Instance.enabled = false;
            yield break;
        }
        public static IEnumerator unIsometricTransition(float delay = 0f, bool doPainting = true)
        {

            if (Singleton<RuleBookController>.Instance.rigParent.activeSelf)
            {
                Singleton<RuleBookController>.Instance.SetShown(false, false);
            }

	    IsometricStuff.rotating = true;
            Singleton<FirstPersonController>.Instance.enabled = false;
            GameObject.Find("Player").GetComponentInChildren<ViewController>().allowedViews = new List<View>();
            Singleton<FirstPersonController>.Instance.enabled = false;
            yield return new WaitForSeconds(delay);
            if (Singleton<ViewManager>.Instance.CurrentView == View.Candles) { yield break; }
            if (doPainting)
            {
                GameObject.Find("transitionIcon").transform.localPosition = new Vector3(-0.25f, -12.5f, 2.55f);
                GameObject.Find("transitionIcon").transform.localRotation = Quaternion.Euler(0, 0, 0);
                Tween.LocalPosition(GameObject.Find("transitionIcon").transform, new Vector3(-0.25f, -4.5f, 2f), 0.3f, 0);
                Tween.LocalPosition(GameObject.Find("transitionIcon").transform, new Vector3(-0.25f, -1f, 2f), 0.65f, 0.3f);
                Tween.LocalPosition(GameObject.Find("transitionIcon").transform, new Vector3(-0.25f, 5f, 2f), 0.3f, 0.95f);
                yield return new WaitForSeconds(0.15f);
                Tween.FieldOfView(GameObject.Find("PixelCameraParent").transform.Find("Pixel Camera").gameObject.GetComponent<Camera>(), 65f, 0.25f, 0.3f);
            }
            else
            {
                Tween.LocalPosition(GameObject.Find("PixelCameraParent").transform, new Vector3(0, 45, -50), 0.25f, 0.5f);
                Tween.LocalRotation(GameObject.Find("PixelCameraParent").transform, Quaternion.Euler(40, 0, 0), 0.25f, 0.5f);
                Tween.FieldOfView(GameObject.Find("PixelCameraParent").transform.Find("Pixel Camera").gameObject.GetComponent<Camera>(), 65f, 0.25f, 0.5f);
            }
            GameObject.Find("GameTable").transform.Find("light").Find("deckLight").gameObject.GetComponent<Light>().enabled = false;
            Singleton<ViewController>.Instance.LockState = ViewLockState.Locked;
            yield return new WaitForSeconds(0.3f);
            if (Singleton<ViewManager>.Instance.CurrentView == View.Candles) { yield break; }
            GameObject.Find("Player").GetComponentInChildren<ViewController>().allowedViews = new List<View>();
            GameObject.Find("Player").GetComponentInChildren<ViewManager>().CurrentView = View.FirstPerson;
            foreach (GameObject gameObject in MagnificusMod.Generation.nodes)
            {
                if (gameObject == null) { continue; }
                if (gameObject.name.Contains("nodeIcon"))
                {
                    gameObject.transform.localRotation = Quaternion.Euler(30, (float)Singleton<FirstPersonController>.Instance.LookDirection * 90, 0);
                }
            }
            yield return new WaitForSeconds(0.1f);
            GameObject.Find("Player").transform.localRotation = Quaternion.Euler(0, (float)lastView * 90, 0);
            Singleton<FirstPersonController>.Instance.enabled = true;
            GameObject.Find("PixelCameraParent").transform.localPosition = new Vector3(0, 45, -50);
            GameObject.Find("PixelCameraParent").transform.localRotation = Quaternion.Euler(40, 0, 0);
            IsometricStuff.moveDisabled = false;
            if (doPainting)
                yield return new WaitForSeconds(0.45f);
            lastView = LookDirection.North;
            Tween.LocalPosition(GameObject.Find("PixelCameraParent").transform, new Vector3(0, 45, -50), 0f, 0.15f);
            GameObject.Find("Player").transform.Find("figure").gameObject.SetActive(true);
            GameObject.Find("Player").transform.Find("clickToMove").gameObject.SetActive(true);
            Singleton<ViewController>.Instance.LockState = ViewLockState.Unlocked;
            GameObject.Find("GameTable").transform.Find("light").Find("deckLight").gameObject.GetComponent<Light>().enabled = true;
            if (config.gridActive) { GameObject.Find("Player").transform.Find("clickGrid").gameObject.SetActive(true); }
	    yield return new WaitForSeconds(0.25f);
	    IsometricStuff.rotating = false;
            yield break;
        }

        public static void ResetMagRun()
        {
            SaveManager.saveFile.pastRuns.Add(SaveManager.saveFile.currentRun);
            SaveManager.saveFile.currentRun = new RunState();
            SaveManager.saveFile.currentRun.Initialize();
            SaveManager.saveFile.currentRun.InitializeStarterDeckAndItems();
            SaveManager.saveFile.currentScene = "finale_magnificus";
            SaveManager.saveFile.currentRun.maxPlayerLives = 3;
            SaveManager.saveFile.currentRun.playerLives = 3;
            minimap = true;
            SavedVars.HasMap = true;
            SavedVars.HasMapIcons = false;
	    SavedVars.ExploredRooms = "";
	    SavedVars.MixCards = "";

            KayceeStorage.IsKaycee = false;
            AscensionSaveData.Data.currentRun = null;
            SaveManager.SaveFile.NewPart1Run();
            SaveManager.saveFile.currentRun.playerDeck.InitializeAsPlayerDeck();

            SaveManager.SaveFile.deathCardMods = DefaultDeathCards.CreateDefaultCardMods();

            MagSave.SaveLayout("1");
            RunState.Run.regionTier = 0;
            SaveManager.SaveToFile(false);


            SceneLoader.Load("finale_magnificus");
        }

        public static IEnumerator fadeText(string message)
        {
            Singleton<TextDisplayer>.Instance.ShowMessage(message, Emotion.Laughter, TextDisplayer.LetterAnimation.WavyJitter);
            Singleton<TextDisplayer>.Instance.SetTextColor(new Color(1, 1, 1, 0.5f));
            AudioController.Instance.PlaySound2D("dueldisk_snap_shut", MixerGroup.ExplorationSFX, 0.25f, 0f);
            for (float i = 0.01f; i < 0.51f; i += 0.01f)
            {
                Singleton<TextDisplayer>.Instance.SetTextColor(new Color(1, 1, 1, 0.5f + i));
                yield return new WaitForSeconds(0.01f);
            }

            yield return new WaitForSeconds(0.5f);
            for (float i = 0.01f; i < 1.01f; i += 0.01f)
            {
                if (!Singleton<TextDisplayer>.Instance.textMesh.text.ToLower().Contains(message.ToLower())) { Singleton<TextDisplayer>.Instance.SetTextColor(new Color(1, 1, 1, 1f)); yield break; }
                Singleton<TextDisplayer>.Instance.SetTextColor(new Color(1, 1, 1, 1f - i));
                yield return new WaitForSeconds(0.01f);
            }
            yield return new WaitForSeconds(0.5f);

            if (!Singleton<TextDisplayer>.Instance.textMesh.text.ToLower().Contains(message.ToLower())) { Singleton<TextDisplayer>.Instance.SetTextColor(new Color(1, 1, 1, 1f)); yield break; }

            Singleton<TextDisplayer>.Instance.Clear();
            yield break;
        }

        public static IEnumerator setBg()
        {
            yield return new WaitForSeconds(6f);
            GameObject.Find("DungeonFloor").transform.GetChild(0).gameObject.SetActive(false);
            GameObject.Find("DungeonFloor").transform.GetChild(2).gameObject.SetActive(false);
            Singleton<FirstPersonController>.Instance.GetComponentInChildren<Camera>().backgroundColor = new Color(0.9333f, 0.9569f, 0.7765f, 1f);
            for (int i = 0; i < 120; i++)
            {
                GameObject.Find("DungeonFloor").transform.GetChild(1).gameObject.GetComponent<MeshRenderer>().material.color = new Color(0.9333f - i / 100f, 0.9569f - i / 100f, 0.7765f - i / 120f, 1f);
                Singleton<FirstPersonController>.Instance.GetComponentInChildren<Camera>().backgroundColor = new Color(0.9333f - i / 100f, 0.9569f - i / 100f, 0.7765f - i / 120f, 1f);
                yield return new WaitForSeconds(0.025f);
            }
            GameObject.Find("DungeonFloor").transform.GetChild(1).gameObject.GetComponent<MeshRenderer>().material.color = new Color(0, 0, 0, 1f);
            Singleton<FirstPersonController>.Instance.GetComponentInChildren<Camera>().backgroundColor = new Color(0f, 0f, 0f, 1f);
            GameObject bgStars = GameObject.Instantiate(GameObject.Find("wall"));
            GameObject starParent = new GameObject("bgStarParent");
            GameObject moon = GameObject.Instantiate(GameObject.Find("THE MOOON"));
            moon.transform.parent = starParent.transform;
            moon.transform.localScale = new Vector3(1000, 1000, 1000);
            moon.transform.localPosition = new Vector3(0.575f, 26.5f, 60.75f);
            starParent.transform.position = new Vector3(80, 130f, -32f);
            bgStars.transform.parent = starParent.transform;
            bgStars.name = "bgStars";
            bgStars.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Tools.getImage("stars.png");
            bgStars.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.shaderKeywords = new string[0];
            bgStars.transform.Find("BrickGround").gameObject.AddComponent<UVScroller>();
            bgStars.transform.Find("BrickGround").gameObject.GetComponent<UVScroller>().XscrollSpeed = 0.025f;
            bgStars.transform.localPosition = new Vector3(0.1f, 0f, 212.75f);
            bgStars.transform.rotation = Quaternion.Euler(325, 0, 0);
            bgStars.transform.localScale = new Vector3(200, 150, 1);
            GameObject stars2 = GameObject.Instantiate(bgStars);
            stars2.transform.parent = starParent.transform;
            stars2.transform.localPosition = new Vector3(-101.95f, 0f, 201.5f);
            stars2.transform.rotation = Quaternion.Euler(325, 290f, 0);
            GameObject stars3 = GameObject.Instantiate(bgStars);
            stars3.transform.parent = starParent.transform;
            stars3.transform.localPosition = new Vector3(106f, 0f, 136.75f);
            stars3.transform.rotation = Quaternion.Euler(325, 70f, 0);
            Tween.Position(starParent.transform, new Vector3(80, 7, -32f), 7.5f, 0);
            yield break;
        }

        public static IEnumerator deathCardEvent()
        {
            GameObject.Find("Player").GetComponentInChildren<FirstPersonController>().enabled = false;
            yield return new WaitForSeconds(2.5f);
            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Welcome back.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);

            PaintDeathCard.DeathCardEvent triggeringNodeData2 = new PaintDeathCard.DeathCardEvent();
            GameObject.Find("Player").GetComponentInChildren<FirstPersonController>().LookAtDirection(LookDirection.South, false);
            GameObject.Find("Player").GetComponentInChildren<FirstPersonController>().enabled = false;
            GameObject.Find("Player").GetComponentInChildren<FirstPersonController>().LookAtDirection(LookDirection.South, false);
            GameObject.Find("Player").GetComponentInChildren<ViewManager>().enabled = true;
            GameObject.Find("Player").GetComponentInChildren<ViewController>().enabled = true;
            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("You're the first in a while to get this far.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("I will now bestow upon you, the highest honour I can possibly give.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("To be painted, and immortalised forever, as a card.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);

            //GameObject.Find("Player").GetComponentInChildren<ViewManager>().SwitchToView(View.Choices, false, false);
            //GameObject.Find("GameTable").transform.position = new Vector3(GameObject.Find("Player").GetComponentInChildren<FirstPersonController>().currentZone.transform.position.x, -9.72f, GameObject.Find("Player").GetComponentInChildren<FirstPersonController>().currentZone.transform.position.z);
            //Tween.Position(GameObject.Find("GameTable").transform, new Vector3(GameObject.Find("Player").GetComponentInChildren<FirstPersonController>().currentZone.transform.position.x, 9.72f, GameObject.Find("Player").GetComponentInChildren<FirstPersonController>().currentZone.transform.position.z), 0.5f, 0.1f, null, Tween.LoopType.None, null, null, true);
            yield return Singleton<MagnificusGameFlowManager>.Instance.TransitionTo(GameState.SpecialCardSequence, triggeringNodeData2, true, true);
            NavigationZone3D currentZone2 = GameObject.Find("Player").GetComponentInChildren<FirstPersonController>().currentZone;
            string name2 = currentZone2.name;
            GameObject.Find("GameTable").transform.position = new Vector3(80, 10.5f, -60.5f);
            GameObject.Find("GameTable").transform.localRotation = Quaternion.Euler(0, 180, 0);
            GameObject.Find("GameTable").transform.Find("tbPillar").gameObject.SetActive(false);
            Tween.Rotation(GameObject.Find("Player").transform, Quaternion.Euler(0, 180, 0), 0.25f, 1);
            yield break;
        }

        public static IEnumerator FinalBossTime()
        {
            yield return new WaitForSeconds(0.25f);
            bool isPainting = false;
            if (!SaveManager.saveFile.ascensionActive || SaveManager.saveFile.ascensionActive && !Generation.challenges.Contains("MasterBosses"))
            {
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("So you finally arrive..", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Hopefully you have prepared yourself well enough to face the Scrybe of Magicks.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("This will be your final exam.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Let us dance.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
            }
            else if (Generation.challenges.Contains("MasterBosses"))
            {
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("[c:g2]You[c:] are finally here.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("I hope you realise that this is truly it.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("You may have removed my student's battles,", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("You may have tampered with my entire game..", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                Singleton<ViewManager>.Instance.OffsetFOV(-1.5f, 0.15f, true);
                Singleton<UIManager>.Instance.Effects.GetEffect<EyelidMaskEffect>().SetIntensity(0.5f, 0.15f);
                yield return Singleton<TextDisplayer>.Instance.ShowThenClear("But you'll [c:g2]NEVER[c:] delete me, the Scrybe of Magicks!", 1f, 0f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                Singleton<ViewManager>.Instance.OffsetFOV(0f, 0.15f, true);
                Singleton<UIManager>.Instance.Effects.GetEffect<EyelidMaskEffect>().SetIntensity(0f, 0.15f);
                GlitchOutAssetEffect.GlitchModel(GameObject.Find("MagnificusAnim").transform, false, true);
                ChallengeActivationUI.TryShowActivation(KayceeFixes.ChallengeManagement.MasterBosses);
                CustomTextDisplayerStuff.setBaseTextDisplayerOn(true);
                GameObject.DestroyImmediate(Singleton<TextDisplayer>.Instance.gameObject);
                GameObject.Find("TextDisplayer").GetComponent<TextDisplayer>().alternateSpeakerStyles[1].color = new Color(1, 1, 1, 1);
                GameObject.Find("TextDisplayer").GetComponent<TextDisplayer>().alternateSpeakerStyles[1].voiceSoundIdPrefix = "bonelord";
                GameObject.Find("TextDisplayer").GetComponent<TextDisplayer>().defaultStyle = GameObject.Find("TextDisplayer").GetComponent<TextDisplayer>().alternateSpeakerStyles[1];
                yield return new WaitForSeconds(2.5f);
                GameObject bossPainting = GameObject.Instantiate(GameObject.Find("GameTable").transform.Find("LifePainting").gameObject);
                bossPainting.name = "MagnificusAnim";
                bossPainting.SetActive(true);
                bossPainting.transform.position = new Vector3(80.3f, 35, 0);
                bossPainting.transform.localRotation = Quaternion.Euler(0, 0, 0);
                bossPainting.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
                bossPainting.transform.Find("Frame").Find("CanvasQuad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Tools.getImage("magnusboss.png");
                bossPainting.transform.Find("Frame").Find("Glow_Edge_Right").gameObject.SetActive(true);
                bossPainting.transform.Find("Frame").Find("Glow_Edge_Left").gameObject.SetActive(true);
                bossPainting.transform.Find("Frame").Find("Glow_Edge_Right").gameObject.GetComponent<MeshRenderer>().material.color = new Color(1, 1, 1, 1f);
                bossPainting.transform.Find("Frame").Find("Glow_Edge_Left").gameObject.GetComponent<MeshRenderer>().material.color = new Color(1, 1, 1, 1f);
                bossPainting.GetComponent<SineWaveMovement>().originalPosition = new Vector3(0f, 5.5f, 13.5f);
                bossPainting.GetComponent<SineWaveMovement>().enabled = false;
                Tween.Position(bossPainting.transform, new Vector3(80.3f, 17f, 0f), 3.5f, 0f);
                yield return new WaitForSeconds(3.5f);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("It is time.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.PirateSkull, null);
                isPainting = true;
            }
            yield return new WaitForSeconds(0.15f);
            GameObject PlayerColum = GameObject.Find("MarbleColumn_Player");
            PlayerColum.transform.position = new Vector3(80, 15.5f, -25);

            GameObject MagnificusColum = GameObject.Find("MarbleColumn_Opponent");
            MagnificusColum.transform.position = new Vector3(80.5f, 15.5f, 0);
            MagnificusColum.transform.localScale = new Vector3(1.5f, 1, 1.5f);
            MagnificusColum.transform.Find("Shadow").gameObject.SetActive(false);

            Tween.Position(MagnificusColum.transform, new Vector3(80.5f, 25, 0), 6, 0);
            MagnificusColum.transform.Find("Smoke").gameObject.SetActive(true);
            if (!isPainting)
            {
                Tween.Position(GameObject.Find("MagnificusAnim").transform, new Vector3(80.575f, 19, 0), 6, 0);
                Tween.Position(MagnificusColum.transform, new Vector3(80.5f, 31, 12), 6, 6);
                Tween.Position(GameObject.Find("MagnificusAnim").transform, new Vector3(80.575f, 25, 12), 6, 6);
            }
            else
            {
                Tween.Position(GameObject.Find("MagnificusAnim").transform, new Vector3(80.3f, 23, 0), 6, 0);
                Tween.Position(MagnificusColum.transform, new Vector3(80.5f, 31, 12), 6, 6);
                Tween.Position(GameObject.Find("MagnificusAnim").transform, new Vector3(80.3f, 28, 12), 6, 6);
            }

            Tween.Position(PlayerColum.transform, new Vector3(80f, 25f, -25f), 6, 0);
            Tween.Position(GameObject.Find("Player").transform, new Vector3(80f, 15.9f, -20f), 6, 0);
            Tween.Position(PlayerColum.transform, new Vector3(80f, 27.5f, -38f), 6, 6);
            Tween.Position(GameObject.Find("Player").transform, new Vector3(80f, 22f, -32f), 6, 6);
            Singleton<MagnificusGameFlowManager>.Instance.StartCoroutine(Generation.setBg());
            yield return new WaitForSeconds(12f);

            for (int i = 0; i < 4; i++)
            {
                float xOffset = 5.175f * i;

                Singleton<MagnificusGameFlowManager>.Instance.duelDiskParent.transform.Find("BoardManager").Find("OpponentSlots").GetChild(i).localScale = new Vector3(2.75f, 2.75f, 2.75f);
                Singleton<MagnificusGameFlowManager>.Instance.duelDiskParent.transform.Find("BoardManager").Find("OpponentSlots").GetChild(i).localPosition = new Vector3(-8.75f + xOffset, -25f, -1973.65f);
                Singleton<MagnificusGameFlowManager>.Instance.duelDiskParent.transform.Find("BoardManager").Find("OpponentSlots").GetChild(i).gameObject.GetComponent<BoxCollider>().size = new Vector3(1.4f, 1f, 2.1f);
            }

            GameObject.Find("gooBottle").SetActive(false);
            GameObject.Find("tbPillar").transform.Find("Shadow").gameObject.SetActive(false);
            GameObject.Find("GameTable").transform.position = new Vector3(GameObject.Find("Player").GetComponentInChildren<FirstPersonController>().currentZone.transform.position.x, 22f, GameObject.Find("Player").GetComponentInChildren<FirstPersonController>().currentZone.transform.position.z - 12);
            GameObject.Find("tbPillar").transform.localPosition = new Vector3(0, -12.5f, 18.5f);
            GameObject.Find("tbPillar").transform.localScale = new Vector3(4, 1, 4);

            MagnificusColum.transform.Find("Smoke").gameObject.SetActive(false);

            if (!Singleton<MagnificusGameFlowManager>.Instance.cardbattleParent.activeSelf)
            {
                Singleton<MagnificusGameFlowManager>.Instance.cardbattleParent.SetActive(true);
                //instance.combatBell.anim.StopPlayback();
            }

            //Tween.LocalPosition(GameObject.Find("Hand").transform, new Vector3(4.3555f, -11.0099f, 2.0401f), 0f, 0f);
            BossBattleNodeData bossBattleNodeData = new BossBattleNodeData();
            bossBattleNodeData.specialBattleId = "MagnificusSequencer";
            if (isPainting) { bossBattleNodeData.specialBattleId = "MagnusSequencer"; }
            Singleton<MagnificusGameFlowManager>.Instance.StartCoroutine(Singleton<MagnificusGameFlowManager>.Instance.TransitionTo(GameState.CardBattle, bossBattleNodeData, true, true));

            GameObject.Find("Player").GetComponentInChildren<ViewManager>().SwitchToView(View.Default, true, false);
            NavigationZone3D currentZone2 = GameObject.Find("Player").GetComponentInChildren<FirstPersonController>().currentZone;
            string name2 = currentZone2.name;

            GameObject.Find("Player").GetComponentInChildren<ViewManager>().SwitchToView(View.Default, true, false);

            Singleton<ViewController>.Instance.SwitchToControlMode(ViewController.ControlMode.WizardBattleDefault);
            Singleton<ViewManager>.Instance.SwitchToView(View.Default);
            Singleton<MagnificusGameFlowManager>.Instance.duelDiskParent.SetActive(true);
            Singleton<Part3ItemsManager>.Instance.gameObject.transform.parent = Singleton<MagnificusGameFlowManager>.Instance.duelDiskParent.transform;
            Singleton<Part3ItemsManager>.Instance.gameObject.transform.localPosition = new Vector3(3.74f, 0.5f, 5.1599f);
            Singleton<Part3ItemsManager>.Instance.gameObject.SetActive(false);
            Singleton<MagnificusGameFlowManager>.Instance.StartCoroutine(startHammer());
            Singleton<MagnificusGameFlowManager>.Instance.playerHand.SetActive(true);
            Singleton<MagnificusGameFlowManager>.Instance.combatBell.transform.Find("Anim").localPosition = new Vector3(0, 0, 0);
            GameObject.Find("Hand").transform.Find("Anim").Find("HandModel_Female").localPosition = new Vector3(4.349f, -11.0045f, 2.0401f);
            GameObject.Find("Hand").transform.Find("Anim").Find("HandModel_Male").localPosition = new Vector3(4.349f, -11.0045f, 2.5801f);
            Singleton<MagnificusGameFlowManager>.Instance.combatBell.transform.localPosition = new Vector3(-9.95f, 9.75f, 6.4f);
            Singleton<MagnificusGameFlowManager>.Instance.combatBell.transform.Find("Anim").gameObject.SetActive(true);
            Singleton<MagnificusGameFlowManager>.Instance.combatBell.gameObject.SetActive(true);
            Singleton<MagnificusGameFlowManager>.Instance.combatBell.SetBesideBoard(false, true);

	    if (Generation.challenges.Contains("TurnWipeout"))
	    { 
		Transform bellModel = Singleton<MagnificusGameFlowManager>.Instance.combatBell.transform.Find("Anim").GetChild(1);
		for (int i = 0; i < 7; i++) {
		    bellModel = bellModel.transform.GetChild(0);
		}
		bellModel.transform.localRotation = Quaternion.Euler(0, 103, 0);
		bellModel.gameObject.GetComponent<MeshRenderer>().materials[1].mainTexture = Tools.getImage("turnwipeoutbellboss.png");
	    }

            Singleton<MagnificusDuelDisk>.Instance.basePosition = new Vector3(0.89f, 4.5f, -2.8576f);
            Singleton<MagnificusDuelDisk>.Instance.gameObject.transform.Find("Anim").gameObject.GetComponent<Animator>().speed = 999;
            Singleton<MagnificusGameFlowManager>.Instance.duelDiskParent.transform.localPosition = new Vector3(0.89f, 4.5f, -2.8576f);
            Singleton<MagnificusGameFlowManager>.Instance.playerHand.transform.localPosition = new Vector3(1.42f, 3.12f, -5.47f);
            GameObject.Find("3DPortraitSlots").transform.localPosition = new Vector3(0f, -2.5f, 18f);
            GameObject.Find("3DPortraitSlots").transform.localScale = new Vector3(0.65f, 0.65f, 0.65f);
            Singleton<ViewManager>.Instance.SwitchToView(View.WizardBattleSlots, false, false);
            Singleton<MagnificusGameFlowManager>.Instance.cardbattleParent.gameObject.transform.Find("Part1Scales").gameObject.SetActive(true);
            Singleton<MagnificusCardDrawPiles>.Instance.Awake();

            Tween.Rotation(GameObject.Find("Player").transform, Quaternion.Euler(0, 0, 0), 0.25f, 1);
            yield break;
        }

        public static IEnumerator leshyDialogue()
        {
            if (!SavedVars.LearnedMechanics.Contains("secretfight") && !SaveManager.saveFile.ascensionActive)
            {
                SavedVars.LearnedMechanics += "secretfight;";
                Singleton<FirstPersonController>.Instance.enabled = false;
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Hmph.. I did not intend for you to get out here..", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("I have forseen it though. Despite my best attempts you persist.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("We shall duel here..", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                Tween.LocalPosition(GameObject.Find("x7 y14").transform.Find("nodeIcon"), new Vector3(0, 22f, 0), 3.0f, 0);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Though, lets up the stakes.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("If you lose here, your entire [c:g1]life painting[c:] will get bleached..", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Step forth if you dare.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                while (GameObject.Find("x7 y14").transform.Find("nodeIcon").localPosition.y > 23f)
                {
                    yield return new WaitForSeconds(0.1f);
                }
                Singleton<FirstPersonController>.Instance.enabled = true;
                yield break;
            }
            else
            {
                Singleton<FirstPersonController>.Instance.enabled = false;
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("You persist again?", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                Tween.LocalPosition(GameObject.Find("x7 y14").transform.Find("nodeIcon"), new Vector3(0, 22f, 0), 3.0f, 0);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("I see..", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("We shall duel again!", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                while (GameObject.Find("x7 y14").transform.Find("nodeIcon").localPosition.y > 23f)
                {
                    yield return new WaitForSeconds(0.1f);
                }
                Singleton<FirstPersonController>.Instance.enabled = true;
                yield break;
            }
        }

        public static IEnumerator magnificusPreFinalDialogue()
        {
            Singleton<FirstPersonController>.Instance.LookAtDirection(LookDirection.North);
            Singleton<FirstPersonController>.Instance.enabled = false;
            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Ah.. Finally, you arrive.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
            Tween.LocalRotation(GameObject.Find("MagnificusAnim").transform, new Vector3(0, 180, 0), 1f, 0);
            yield return new WaitForSeconds(1f);
            if (!SaveManager.saveFile.ascensionActive || !MagnificusMod.Generation.challenges.Contains("MasterBosses") && SaveManager.saveFile.ascensionActive)
            {
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("I've been watching you from up here, for your entire journey.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("You've come a long way, challenger.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Unfortunately, that will all come to an end here.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("One last duel, to decide your fate..", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
            }
            else if (MagnificusMod.Generation.challenges.Contains("MasterBosses"))
            {
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("It is time to put an end to this.. [c:g1]foolery[c:] of yours.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("If you consider these cheats fair, then I might as well use some cheats of my own.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Normally, I would have you expelled right on the spot.. But I'm feeling generous.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Let us duel.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
            }
            yield return transition("finale", "spin");
            yield break;

        }

        public static IEnumerator pedestalDialogue()
        {
            if (!SavedVars.LearnedMechanics.Contains("pedestal;"))
            {
                SavedVars.LearnedMechanics += "pedestal;";
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Whats the matter? Stumped?", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Try searching around the dungeon.. There may be certain [c:g1]markings[c:] you missed..", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                SaveManager.SaveToFile();
                yield break;
            }
        }

        public static IEnumerator getMap(string which, bool loading = false)
        {
            List<List<string>> map = new List<List<string>>();
            switch (which)
            {
                case "tower":
                    int level = 1;
                    bool dOoor = true;

                    map =
                    new List<List<string>> {
                        new List<string>{ " ", " ", " ", "CRT", "TO2", "CRT", " ", " ", " " },
                        new List<string>{ " ", "CRT1", "-",  "-",   "TO2",   "CRTG",    "CC",  "CRT1", " " },
                        new List<string>{ " ", "CRTG", "TO2",  "-",   "-",   "TO1",    "-",  "CRT", " " },
                        new List<string>{ "-", "TO1", "-",  "-",   "-",   "-",    "-",  "-", "-" },
                        new List<string>{ "-", "-", "-",  "-",   "T1",   "-",    "-",  "-", "TO1" },
                        new List<string>{ "-", "TO2", "-",  "-",   "TR1",   "-",    "-",  "-", "CRT" },
                        new List<string>{ " ", "-", "-",  "-",   "-",   "-",    "-",  "-", " " },
                        new List<string>{ " ", "CRT", "TO1",  "-",   "-",   "-",    "TO2",  "-", " " },
                        new List<string>{ " ", " ", " ", "TO2", "S", "TO1", " ", " ", " " },
                        new List<string>{ " ", " ", " ",     " ", " ", " ", " ", " ", " " }
                    };
                    string towerLevel = MagSave.layout;
                    if (towerLevel.Contains("2"))
                    {
                        level = 2;
                        dOoor = false;

                        map = new List<List<string>> {
                        new List<string>{ " ", " ", " ", "CRT", "CRT", "CRT", " ", " ", " " },
                        new List<string>{ " ", "-", "TO2",  "PK",   "A1N",   "PK",    "TO2",  "-", " " },
                        new List<string>{ " ", "SWR", "-",  "-",   "DMY",   "-",    "-",  "SWR", " " },
                        new List<string>{ "-", "-", "-",  "-",   "-",   "-",    "-",  "-", "CRT" },
                        new List<string>{ "-", "-", "-",  "-",   "T2",   "-",    "-",  "-", "TO2" },
                        new List<string>{ "-", "-", "-",  "-",   "TR2",   "-",    "-",  "-", "-" },
                        new List<string>{ " ", "TO2", "-",  "-",   "-",   "-",    "-",  "-", " " },
                        new List<string>{ " ", "CRT", "CRT",  "TO2",   "-",   "-",    "-",  "-", " " },
                        new List<string>{ " ", " ", " ", "-", "S", "-", " ", " ", " " },
                        new List<string>{ " ",     " ", " ",   " ", " ", " ", "-", "-", " " }
                    };
                    }
                    else if (towerLevel.Contains("3"))
                    {
                        level = 3;
                        dOoor = false;

                        map = new List<List<string>> {
                        new List<string>{ " ", " ", " ", "-", "-", "-", " ", " ", " " },
                        new List<string>{ " ", "-", "-",  "-",   "-",   "-", "-",  "-", " " },
                        new List<string>{ " ", "-", "-",  "-",   "-",   "-",    "-",  "-", " " },
                        new List<string>{ "-", "-", "-",  "-",   "-",   "-",    "-",  "-", "-" },
                        new List<string>{ "-", "-", "-",  "-",   "T3",   "-",    "-",  "-", "-" },
                        new List<string>{ "-", "-", "-",  "-",   "TR3",   "-",    "-",  "-", " " },
                        new List<string>{ " ", "-", "-",  "-",   "-",   "-",    "-",  "-", " " },
                        new List<string>{ " ", "-", "-",  "-",   "-",   "-",    "-",  "-", " " },
                        new List<string>{ " ", " ", " ", "-", "S", "-", " ", " ", " " },
                        new List<string>{ " ",     " ", " ",   " ", " ", " ", "-", "-", " " } };
                    }
                    else if (towerLevel.Contains("4") || towerLevel.Contains("5"))
                    {
                        level = 4;
                        map = new List<List<string>> {
                        new List<string>{ " ", " ", " ", "CRT", "TO2", "CRT", " ", " ", " " },
                        new List<string>{ " ", "TO2", "-",  "-",   "-",   "TO2",    "-",  "CRT1", " " },
                        new List<string>{ " ", "CRT", "TO2",  "-",   "-",   "-",    "-",  "CRT", " " },
                        new List<string>{ "-", "-", "-",  "-",   "DEATH",   "-",    "-",  "-", "-" },
                        new List<string>{ "-", "-", "-",  "TO4",   "TO5",   "CRT",    "-",  "-", "-" },
                        new List<string>{ "-", "-", "-",  "-",   "-",   "-",    "-",  "-", "-" },
                        new List<string>{ " ", "TR4", "TR4",  "TR4",   "TR4",   "TR4",    "TR4",  "TR4", " " },
                        new List<string>{ " ", "TO2", "-",  "TO2",   "-",   "TO2",    "-",  "TO2", " " },
                        new List<string>{ " ", " ", " ", "-", "-", "-", " ", " ", " " },
                        new List<string>{ " ",     " ", " ",   " ", " ", " ", "-", "-", " " }
                    };
                    }

                    List<List<string>> battleRoom = new List<List<string>>
                    {
                        new List<string> { "WnC", "WnN", "WnN","WnN","WnN","WnN","WnC" },
                        new List<string> { "WnE",  "-",   "-",  "-",  "-",  "-", "WnW" },
                        new List<string> { "WnE",  "-",   "-",  "-",  "-",  "-", "WnW" },
                        new List<string> { "WnE",  "-",   "-",  "-",  "-",  "-", "WnW" },
                        new List<string> { "WnE",  "-",   "-",  "-",  "-",  "-", "WnW" },
                        new List<string> { "WnE",  "-",   "-",  "-",  "-",  "-", "WnW" },
                        new List<string> { "WnC", "WnS","WnS", "WnS","WnS","WnS", "WnC" }
                    };

                    MapElements.makeBattleRoom(battleRoom);

                    GameObject environment = GameObject.Instantiate(new GameObject());
                    environment.name = "GameEnvironment";
                    GameObject walls = GameObject.Instantiate(new GameObject()); walls.name = "walls";
                    walls.transform.parent = environment.transform;
                    GameObject scenery = GameObject.Instantiate(new GameObject()); scenery.name = "scenery";
                    scenery.transform.parent = environment.transform;

                    GameObject.Find("battleRoom").transform.parent = environment.transform;
                    GameObject.Find("battleRoom").SetActive(false);

                    GameObject floor = GameObject.Instantiate(GameObject.Find("wall"));
                    floor.name = "floor";
                    floor.transform.rotation = Quaternion.Euler(90, 0, 90);
                    floor.transform.parent = environment.transform;
                    floor.transform.position = new Vector3(80, 0, -80);
                    floor.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.mainTextureScale = new Vector2(1, 1);
                    floor.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.mainTextureOffset = new Vector2(0, 0);
                    floor.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Tools.getImage("temple_floor.png");
                    floor.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().lightmapIndex = 0;
                    //floor.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.shaderKeywords = new string[0];
                    floor.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.SetTexture("_BumpMap", Tools.getImage("temple_floor_nrm.png"));
                    floor.transform.localScale = new Vector3(350, 250, 1);

                    GameObject roof = GameObject.Instantiate(GameObject.Find("wall"));
                    roof.name = "roof";
                    roof.transform.parent = environment.transform;
                    roof.transform.rotation = Quaternion.Euler(270, 90, 0);
                    roof.transform.position = new Vector3(80, 46, -80);
                    roof.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.mainTextureScale = new Vector2(1, 1);
                    roof.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.mainTextureOffset = new Vector2(0, 0);
                    roof.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Tools.getImage("temple_floor.png");
                    roof.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.SetTexture("_BumpMap", Tools.getImage("temple_floor_nrm.png"));
                    //roof.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.shaderKeywords = new string[0];
                    roof.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().lightmapIndex = 0;
                    roof.transform.localScale = new Vector3(350, 250, 1);

                    GameObject towerLight = GameObject.Instantiate(GameObject.Find("GameTable").transform.Find("light").gameObject);
                    towerLight.transform.parent = environment.transform;
                    towerLight.transform.position = new Vector3(80, 20, -80);
                    towerLight.GetComponent<Light>().intensity = 0f;
                    towerLight.GetComponent<Light>().type = LightType.Directional;
                    towerLight.transform.rotation = Quaternion.Euler(90, 0, 0);
                    towerLight.GetComponent<Light>().range = 1000;

                    if (dOoor)
                    {
                        GameObject door = GameObject.Instantiate(Resources.Load("prefabs/cabinindoors/Door") as GameObject);
                        door.name = "Door";
                        door.transform.parent = environment.transform;
                        door.transform.localPosition = (towerLevel.Contains("1")) ? new Vector3(-9.3f, -0.7f, -79.75f) : new Vector3(169.3f, -0.7f, -80f);
                        door.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
                        door.transform.localRotation = (towerLevel.Contains("1")) ? Quaternion.Euler(0, 180, 0) : Quaternion.Euler(0, 0, 0);
                        door.transform.Find("FlickerAnim").Find("Objects").GetChild(2).gameObject.SetActive(false);
                        door.transform.Find("HingeAnim").GetChild(0).GetChild(0).gameObject.GetComponent<MeshRenderer>().lightmapIndex = 0;
                        GameObject.DestroyImmediate(door.transform.Find("HingeAnim").GetChild(0).GetChild(0).Find("PastVictoryDeathcards").gameObject);

                        if (towerLevel.Contains("1"))
                            door.transform.Find("FlickerAnim").gameObject.SetActive(false);

                        for (int i = 0; i < door.transform.Find("HingeAnim").GetChild(0).GetChild(0).childCount; i++)
                        {
                            door.transform.Find("HingeAnim").GetChild(0).GetChild(0).GetChild(i).gameObject.GetComponent<MeshRenderer>().lightmapIndex = 0;
                        }

                        door.transform.Find("Shadow").gameObject.SetActive(false);

                        door.transform.Find("HingeAnim").GetChild(0).GetChild(0).GetChild(2).transform.localScale = new Vector3(1, 1.5f, 1);
                        door.transform.Find("HingeAnim").GetChild(0).GetChild(0).GetChild(2).transform.localPosition = new Vector3(0, -42, 0);

                        if (towerLevel.Contains("1"))
                        {
                            GameObject shopDoor = GameObject.Instantiate(door);
                            shopDoor.name = "shopDoor";
                            shopDoor.transform.parent = environment.transform;
                            shopDoor.transform.localPosition = new Vector3(80.1f, -0.7f, -169.3f);
                            shopDoor.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
                            shopDoor.transform.localRotation = Quaternion.Euler(0, 90, 0);
                        }

                    }

                    GameObject.Find("GameTable").transform.Find("light").localPosition = new Vector3(0, 17, 0);
                    GameObject.Find("GameTable").transform.Find("light").gameObject.GetComponent<Light>().intensity = 1.2f;

                    if (level < 4)
                    {
                        GameObject rug = GameObject.Instantiate(GameObject.Find("wall"));
                        rug.name = "rug";
                        rug.transform.rotation = Quaternion.Euler(90, 0, 0);
                        rug.transform.parent = environment.transform;
                        rug.transform.position = new Vector3(80, 0.001f, -90);
                        rug.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.mainTextureScale = new Vector2(1, 1);
                        rug.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.mainTextureOffset = new Vector2(0, 0);
                        rug.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Tools.getImage("templerug" + level + ".png");
                        rug.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().lightmapIndex = 0;
                        //floor.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.shaderKeywords = new string[0];
                        rug.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.SetTexture("_BumpMap", Tools.getImage("templerug_normal.png"));
                        rug.transform.localScale = new Vector3(10, 10, 1);
                    }
                    if (level >= 4)
                    {
                        GameObject tWalls4 = GameObject.Instantiate(GameObject.Find("towerWall4"));
                        tWalls4.transform.parent = environment.transform;
                        tWalls4.transform.rotation = Quaternion.Euler(0, 270, 0);
                        tWalls4.transform.position = new Vector3(80f, 13.5f, -80f);
                        tWalls4.transform.localScale = new Vector3(13f, 8.85f, 13f);
                        tWalls4.transform.GetChild(0).gameObject.GetComponent<MeshRenderer>().material.mainTexture = (Resources.Load("art/generictexture3d/brick/Pavement_Brick_002_COLOR") as Texture2D);
                        tWalls4.transform.GetChild(0).gameObject.GetComponent<MeshRenderer>().lightmapIndex = 1;
                        tWalls4.transform.GetChild(0).gameObject.GetComponent<MeshRenderer>().material.SetTexture("_BumpMap", Resources.Load("art/generictexture3d/brick/Pavement_Brick_002_NRM") as Texture);
                        tWalls4.transform.GetChild(0).gameObject.GetComponent<MeshRenderer>().material.color = new Color(0.7642f, 0.5087f, 0.3641f, 1);
                        tWalls4.transform.GetChild(0).gameObject.GetComponent<MeshRenderer>().material.mainTextureScale = new Vector2(2.5f, 2.5f);
                        floor.transform.localScale = new Vector3(300, 200, 1);
                        floor.transform.rotation = Quaternion.Euler(90, 0, 0);
                        floor.transform.position = new Vector3(80, 0, -80);
                        //floor.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().lightmapIndex = -1;
                        roof.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().lightmapIndex = -1;
                        roof.transform.localScale = new Vector3(180, 185, 1);

                        towerLight.GetComponent<Light>().intensity = 1.5f;
                        towerLight.transform.position = new Vector3(80f, 100f, -20);
                        towerLight.transform.localRotation = Quaternion.Euler(40, 180, 0);
                        towerLight.GetComponent<Light>().color = new Color(0.66f, 0, 0.66f, 1f);
                        towerLight.GetComponent<Light>().range = 2000;
                        towerLight.GetComponent<Light>().type = LightType.Point;
                        /*
						GameObject towerLightPart2 = GameObject.Instantiate(towerLight);
						towerLightPart2.transform.parent = environment.transform;
						towerLightPart2.transform.position = new Vector3(80, 20, -80);
						towerLightPart2.transform.rotation = Quaternion.Euler(270, 0, 0);
						towerLightPart2.GetComponent<Light>().intensity = 0.4f;*/

                        Singleton<FirstPersonController>.Instance.GetComponentInChildren<Camera>().farClipPlane = 900f;
                        Singleton<FirstPersonController>.Instance.GetComponentInChildren<Camera>().backgroundColor = new Color(0, 0, 0, 1f);
                        GameObject towerStars = new GameObject("bgStarParent");
                        towerStars.transform.position = new Vector3(80, -73.5f, -40);
                        towerStars.transform.parent = environment.transform;
                        GameObject towerBg = GameObject.Instantiate(GameObject.Find("wall"));
                        towerBg.transform.parent = towerStars.transform;
                        towerBg.name = "bgStars";
                        towerBg.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Tools.getImage("stars.png");
                        towerBg.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.shaderKeywords = new string[0];
                        towerBg.transform.Find("BrickGround").gameObject.AddComponent<UVScroller>();
                        towerBg.transform.Find("BrickGround").gameObject.GetComponent<UVScroller>().XscrollSpeed = 0.01f;
                        towerBg.transform.localPosition = new Vector3(0.1f, 93.3f, 212.75f);
                        towerBg.transform.rotation = Quaternion.Euler(325, 0, 0);
                        towerBg.transform.localScale = new Vector3(275.5f, 180, 1);
                        GameObject towerBg2 = GameObject.Instantiate(towerBg);
                        towerBg2.transform.parent = towerStars.transform;
                        towerBg2.transform.localPosition = new Vector3(-113f, 91.3f, 79);
                        towerBg2.transform.rotation = Quaternion.Euler(325, 290f, 0);
                        GameObject towerBg3 = GameObject.Instantiate(towerBg);
                        towerBg3.transform.parent = towerStars.transform;
                        towerBg3.transform.localPosition = new Vector3(123f, 91.3f, 79);
                        towerBg3.transform.rotation = Quaternion.Euler(325, 70f, 0);
                        GameObject blockUgley = GameObject.Instantiate(towerBg);
                        blockUgley.transform.parent = towerStars.transform;
                        blockUgley.transform.position = new Vector3(-0.25f, 45f, -2.1f);
                        blockUgley.transform.rotation = Quaternion.Euler(270f, 270, 0);
                        blockUgley.transform.localScale = new Vector3(23f, 22f, 10f);
                        GameObject blockUgley2 = GameObject.Instantiate(blockUgley);
                        blockUgley2.transform.parent = towerStars.transform;
                        blockUgley2.transform.position = new Vector3(158.7f, 45f, -2.3f);
                        blockUgley2.transform.localScale = new Vector3(24f, 32.75f, 10);
                        if (towerLevel.Contains("5"))
                        {
                            tWalls4.transform.Find("THE MOOON").gameObject.SetActive(false);
                        }
                        else
                        {
                            tWalls4.transform.Find("THE MOOON").gameObject.AddComponent<Light>().color = new Color(1f, 0.25f, 0.3875f, 1);
                            tWalls4.transform.Find("THE MOOON").gameObject.GetComponent<Light>().intensity = 5;
                            tWalls4.transform.Find("THE MOOON").gameObject.GetComponent<Light>().range = 200;
                        }

                        floor.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Tools.getImage("temple_topfloor.png");
                        floor.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.SetTexture("_BumpMap", Tools.getImage("temple_topfloor_nrm.png"));
                    }
                    else if (level != 3 || SavedVars.LearnedMechanics.Contains("druid;"))
                    {
                        GameObject tWalls = GameObject.Instantiate(GameObject.Find("towerWalls"));
                        tWalls.transform.parent = environment.transform;
                        tWalls.transform.rotation = Quaternion.Euler(270, 350.75f, 0);
                        tWalls.transform.position = new Vector3(80, 20, -80);
                        tWalls.transform.localScale = new Vector3(1300, 1300, 1300);
                        tWalls.GetComponent<MeshRenderer>().material.mainTexture = (Resources.Load("art/generictexture3d/brick/Pavement_Brick_002_COLOR") as Texture2D);
                        tWalls.GetComponent<MeshRenderer>().material.SetTexture("_BumpMap", Resources.Load("art/generictexture3d/brick/Pavement_Brick_002_NRM") as Texture);
                        tWalls.GetComponent<MeshRenderer>().material.color = new Color(0.7642f, 0.5087f, 0.3641f, 1);
                        tWalls.GetComponent<MeshRenderer>().material.mainTextureScale = new Vector2(2.5f, 2.5f);
                        tWalls.GetComponent<MeshRenderer>().lightmapIndex = 0;
                        /*GameObject shadows = GameObject.Instantiate(GameObject.Find("towerWalls"));
						shadows.name = "shadows";
						shadows.transform.parent = environment.transform;
						shadows.transform.rotation = Quaternion.Euler(270, 350.75f, 0);
						shadows.transform.position = new Vector3(80, 1.5f, -80);
						shadows.transform.localScale = new Vector3(1290f, 1290f, 50);
						shadows.GetComponent<MeshRenderer>().material.shader = GameObject.Find("tbPillar").transform.Find("Shadow").gameObject.GetComponent<MeshRenderer>().material.shader;
						shadows.GetComponent<MeshRenderer>().material.shaderKeywords = GameObject.Find("tbPillar").transform.Find("Shadow").gameObject.GetComponent<MeshRenderer>().material.shaderKeywords;
						shadows.GetComponent<MeshRenderer>().material.mainTexture = Tools.getImage("shadow_glow.png");
						shadows.GetComponent<MeshRenderer>().material.color = new Color(1, 1, 1, 1);
						shadows.GetComponent<MeshRenderer>().material.mainTextureScale = new Vector2(1, 1f);
						shadows.GetComponent<MeshRenderer>().lightmapIndex = 0;*/
                    }
                    else
                    {
                        GameObject tWalls = GameObject.Instantiate(GameObject.Find("towerWall3"));
                        tWalls.transform.parent = environment.transform;
                        tWalls.transform.rotation = Quaternion.Euler(270, 350.75f, 0);
                        tWalls.transform.position = new Vector3(80, 20, -80);
                        tWalls.transform.localScale = new Vector3(1300, 1300, 1300);
                        tWalls.GetComponent<MeshRenderer>().material.mainTexture = (Resources.Load("art/generictexture3d/brick/Pavement_Brick_002_COLOR") as Texture2D);
                        tWalls.GetComponent<MeshRenderer>().material.SetTexture("_BumpMap", Resources.Load("art/generictexture3d/brick/Pavement_Brick_002_NRM") as Texture);
                        tWalls.GetComponent<MeshRenderer>().material.color = new Color(0.7642f, 0.5087f, 0.3641f, 1);
                        tWalls.GetComponent<MeshRenderer>().material.mainTextureScale = new Vector2(2.5f, 2.5f);
                        tWalls.GetComponent<MeshRenderer>().lightmapIndex = 0;

                        GameObject voidWall1 = GameObject.Instantiate(GameObject.Find("wall"));
                        voidWall1.name = "voidwall";
                        voidWall1.transform.parent = GameObject.Find("walls").transform;
                        voidWall1.transform.Find("BrickGround").localPosition = new Vector3(0, 0, 0);
                        voidWall1.transform.position = new Vector3(122.3f, 25f, -172.4f);
                        voidWall1.transform.localRotation = Quaternion.Euler(0, 225, 0);
                        voidWall1.transform.localScale = new Vector3(22, 50, 0);
                        voidWall1.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.color = new Color(0f, 0f, 0f, 1);
                        voidWall1.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Tools.getImage("blank.png");
                        voidWall1.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.shaderKeywords = new string[0];

                        GameObject voidWall2 = GameObject.Instantiate(voidWall1);
                        voidWall2.name = "voidwall2";
                        voidWall2.transform.parent = GameObject.Find("walls").transform;
                        voidWall2.transform.position = new Vector3(148.75f, 22f, -154.1f);
                        voidWall2.transform.localRotation = Quaternion.Euler(0, 83.5f, 0);

                        GameObject voidFloor = GameObject.Instantiate(voidWall1);
                        voidFloor.name = "voidfloor";
                        voidFloor.transform.parent = GameObject.Find("scenery").transform;
                        voidFloor.transform.position = new Vector3(132.8f, 0.1f, -220.8f);
                        voidFloor.transform.localRotation = Quaternion.Euler(90f, 344f, 0);
                        voidFloor.transform.localScale = new Vector3(115f, 114.5f, 1);

                        GameObject voidRoof = GameObject.Instantiate(voidFloor);
                        voidRoof.name = "voidroof";
                        voidRoof.transform.parent = GameObject.Find("scenery").transform;
                        voidRoof.transform.position = new Vector3(132.8f, 45.86f, -220.8f);
                        voidRoof.transform.localRotation = Quaternion.Euler(270f, 344f, 0);
                        voidRoof.transform.localScale = new Vector3(115f, 114.5f, 1);
                    }
                    GameObject.Find("Player").transform.Find("Directional Light").gameObject.SetActive(true);
                    GameObject.Find("Player").transform.Find("Directional Light").GetComponent<Light>().intensity = 0f;
                    Singleton<FirstPersonController>.Instance.GetComponentInChildren<Camera>().farClipPlane = 400f;
                    Singleton<FirstPersonController>.Instance.GetComponentInChildren<Camera>().backgroundColor = new Color(0.9333f, 0.9569f, 0.7765f, 1f);
                    if (level == 3)
                    {
                        GameObject darkWall = GameObject.Instantiate(GameObject.Find("wall"));
                        darkWall.name = "border1";
                        darkWall.transform.localScale = new Vector3(90, 50, 1);
                        darkWall.transform.Find("BrickGround").localPosition = new Vector3(0, 0, 0);
                        darkWall.transform.position = new Vector3(143.75f, 62.4f, -219.18f);
                        darkWall.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.color = new Color(0f, 0f, 0f, 1);
                        darkWall.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Tools.getImage("blank.png");
                        darkWall.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.shaderKeywords = new string[0];
                        GameObject darkWall2 = GameObject.Instantiate(darkWall);
                        darkWall2.transform.position = new Vector3(143.75f, -24.82f, -205);
                        darkWall.transform.parent = environment.transform;
                        darkWall2.transform.parent = environment.transform;
                        Singleton<FirstPersonController>.Instance.GetComponentInChildren<Camera>().backgroundColor = new Color(0f, 0f, 0f, 1f);
                    }
                    if (level >= 4)
                    {
                        Singleton<FirstPersonController>.Instance.GetComponentInChildren<Camera>().backgroundColor = new Color(0, 0, 0, 1f);
                    }

                    //floor.SetActive(false);

                    break;

                case "goobert":

                    List<List<string>> mapId = new List<List<string>>();
                    if (loading)
                    {
                        mapId = RoomGen.DecompileLayout(MagSave.GetLayout());
                    }
                    else
                    {
                        mapId = RoomGen.generateMapId("goobert");
                    }

                    map = RoomGen.generateMap(mapId, "goobert");

                    battleRoom = new List<List<string>>
                    {
                        new List<string> { "W1C", "W2N", "W1C","W1N","W1C","W1N","W1C" },
                        new List<string> { "W1E",  "Wgf",   "Wgf",  "-",  "-",  "Wgf", "W1W" },
                        new List<string> { "W1C",  "-",   "-",  "-",  "-",  "Wgf", "W2C" },
                        new List<string> { "W1E",  "-",   "-",  "-",  "-",  "-", "W1W" },
                        new List<string> { "W1C",  "-",   "-",  "-",  "-",  "-", "W1C" },
                        new List<string> { "W1E",  "-",   "-",  "-",  "-",  "-", "W1W" },
                        new List<string> { "W1C", "W1S","W1S", "W1S","W1S","W1S", "W1W" }
                    };

                    MapElements.makeBattleRoom(battleRoom);

                    environment = GameObject.Instantiate(new GameObject());
                    environment.name = "GameEnvironment";
                    GameObject.Find("battleRoom").transform.parent = environment.transform;

                    walls = GameObject.Instantiate(new GameObject()); walls.name = "walls";
                    walls.transform.parent = environment.transform;
                    scenery = GameObject.Instantiate(new GameObject()); scenery.name = "scenery";
                    scenery.transform.parent = environment.transform;

                    floor = GameObject.Instantiate(GameObject.Find("wall"));
                    floor.name = "floor";
                    floor.transform.parent = environment.transform;

                    /*
					towerLight = GameObject.Instantiate(GameObject.Find("light"));
					towerLight.transform.parent = environment.transform;
					towerLight.transform.position = new Vector3(80, 80, -160);
					towerLight.GetComponent<Light>().intensity = 0.6f;
					towerLight.GetComponent<Light>().type = LightType.Directional;
					towerLight.GetComponent<Light>().color = new Color(1f, 1, 1, 1);
					towerLight.GetComponent<Light>().shadows = LightShadows.Soft;
					towerLight.transform.rotation = Quaternion.Euler(90, 0, 0);
					towerLight.GetComponent<Light>().range = 1000;
					*/
                    GameObject path = GameObject.Instantiate(floor);
                    path.transform.rotation = Quaternion.Euler(90, 0, 0);
                    path.transform.parent = environment.transform;
                    path.transform.position = new Vector3(340, 0, -600);
                    path.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.color = new Color(0.25f, 0.3f, 0.2f);
		    path.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().lightmapIndex = 0;
                    path.transform.localScale = new Vector3(5000, 5000, 1);
                    path.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.mainTexture = (Resources.Load("art/generictexture3d/roughrock/Rough_rock_003_COLOR") as Texture2D);
                    path.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.SetTexture("_BumpMap", Resources.Load("art/generictexture3d/roughrock/Rough_rock_003_NRM") as Texture2D);
                    //path.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.mainTexture = (Resources.Load("art/generictexture3d/goo/Goo_Color") as Texture2D);
                    path.transform.Find("BrickGround").localRotation = Quaternion.Euler(0, 0, 270);
                    path.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.mainTextureScale = new Vector2(150, 150);
                    path.name = "DungeonFloor";

                    GameObject LightSource = new GameObject("LightSource");
                    LightSource.transform.parent = environment.transform;
		    LightSource.transform.position = Vector3.down * 999f;
                    LightSource.transform.localRotation = Quaternion.Euler(0, 0, 0);
                    LightSource.AddComponent<Light>().intensity = 1.95f;
                    LightSource.GetComponent<Light>().range = 180;
                    LightSource.GetComponent<Light>().color = new Color(0.9f, 1, 0.9f, 1);
                    LightSource.GetComponent<Light>().renderMode = LightRenderMode.ForcePixel;
		    
		    GameObject battleRoomLight = GameObject.Instantiate(LightSource);
		    battleRoomLight.transform.parent = GameObject.Find("battleRoom").transform;
		    battleRoomLight.transform.localPosition = new Vector3(60f, 50f, -80f);
                    battleRoomLight.GetComponent<Light>().intensity = 1.25f;
                    battleRoomLight.GetComponent<Light>().range = 300;
                    battleRoomLight.GetComponent<Light>().color = new Color(0.7f, 1, 0.7f, 1);
                    GameObject.Find("battleRoom").SetActive(false);

                    GameObject.Find("deckLight").transform.parent.localPosition = new Vector3(0f, 14f, 5);
                    GameObject.Find("deckLight").transform.parent.gameObject.GetComponent<Light>().color = new Color(0.5f, 1, 0.5f, 1);
                    GameObject.Find("deckLight").transform.parent.gameObject.GetComponent<Light>().intensity = 0.25f;

                    GameObject.Find("deckLight").transform.localPosition = new Vector3(0f, 0, -20);
                    GameObject.Find("deckLight").GetComponent<Light>().color = new Color(0.7f, 1, 0.7f, 1);
                    GameObject.Find("deckLight").GetComponent<Light>().intensity = 0.75f;
                    GameObject.Find("deckLight").GetComponent<Light>().renderMode = LightRenderMode.ForcePixel;
                    GameObject.Find("deckLight").GetComponent<Light>().shadows = LightShadows.Soft;

                    GameObject.Find("Directional Light").GetComponent<Light>().intensity = 0f;
                    Singleton<FirstPersonController>.Instance.GetComponentInChildren<Camera>().farClipPlane = 320 - getClippingPlaneQualityAdjustment();
                    Singleton<FirstPersonController>.Instance.GetComponentInChildren<Camera>().backgroundColor = new Color(0, 0, 0, 1f);
                    GameObject starParent = new GameObject("bgStarParent");
                    starParent.transform.parent = GameObject.Find("Player").transform;
                    starParent.transform.localPosition = new Vector3(0, 0, 0);
                    if (config.isometricMode)
                    {
                        starParent.transform.localPosition = new Vector3(0, 0, -100);
                        starParent.transform.localRotation = Quaternion.Euler(0, 45, 0);
                    }
                    GameObject bgStars = GameObject.Instantiate(GameObject.Find("wall"));
                    bgStars.transform.parent = starParent.transform;
                    bgStars.name = "bgStars";
                    bgStars.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Tools.getImage("stars.png");
                    bgStars.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.shaderKeywords = new string[0];
                    bgStars.transform.Find("BrickGround").gameObject.AddComponent<UVScroller>();
                    bgStars.transform.Find("BrickGround").gameObject.GetComponent<UVScroller>().XscrollSpeed = 0.025f;
                    bgStars.transform.localPosition = new Vector3(0.1f, 93.3f, 212.75f);
                    bgStars.transform.rotation = Quaternion.Euler(325, 0, 0);
                    bgStars.transform.localScale = new Vector3(200, 150, 1);
                    GameObject stars2 = GameObject.Instantiate(bgStars);
                    stars2.transform.parent = starParent.transform;
                    stars2.transform.localPosition = new Vector3(-101.95f, 93.3f, 201.5f);
                    stars2.transform.rotation = Quaternion.Euler(325, 290f, 0);
                    GameObject stars3 = GameObject.Instantiate(bgStars);
                    stars3.transform.parent = starParent.transform;
                    stars3.transform.localPosition = new Vector3(106f, 93.3f, 136.75f);
                    stars3.transform.rotation = Quaternion.Euler(325, 70f, 0);
                    floor.SetActive(false);
                    break;
                case "espeara":
                    mapId = new List<List<string>>();
                    if (loading)
                    {
                        mapId = RoomGen.DecompileLayout(MagSave.GetLayout());
                    }
                    else
                    {
                        mapId = RoomGen.generateMapId("espeara");
                    }

                    map = RoomGen.generateMap(mapId, "espeara");

                    battleRoom = new List<List<string>>
                    {
                        new List<string> { "W4C", "W5N", "W4N","W4N","W4N","W4N","W4C" },
                        new List<string> { "W4E",  "-",   "-",  "-",  "-",  "-", "W4W" },
                        new List<string> { "W4E",  "-",   "-",  "-",  "-",  "-", "W5W" },
                        new List<string> { "W4E",  "-",   "-",  "-","-",  "-", "W4W" },
                        new List<string> { "W4E",  "-",   "-",  "-",  "-",  "-", "W4W" },
                        new List<string> { "W4E",  "-",   "-",  "-",  "-",  "-", "W4W" },
                        new List<string> { "W4C", "W4S","W4S", "W4S","W4S","W4S", "W4W" }
                    };

                    MapElements.makeBattleRoom(battleRoom);

                    environment = GameObject.Instantiate(new GameObject());
                    environment.name = "GameEnvironment";
                    GameObject.Find("battleRoom").transform.parent = environment.transform;

                    walls = GameObject.Instantiate(new GameObject()); walls.name = "walls";
                    walls.transform.parent = environment.transform;
                    scenery = GameObject.Instantiate(new GameObject()); scenery.name = "scenery";
                    scenery.transform.parent = environment.transform;

                    floor = GameObject.Instantiate(GameObject.Find("wall"));

                    floor.name = "floor";
                    floor.transform.localScale = new Vector3(1000, 1000, 1);
                    floor.transform.position = new Vector3(80, -0.25f, -160);
                    floor.transform.rotation = Quaternion.Euler(90, 0, 90);
                    floor.transform.parent = environment.transform;
                    floor.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.mainTextureScale = new Vector2(6, 6);
                    floor.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.mainTextureOffset = new Vector2(0, 0);
                    floor.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.color = new Color(0f, 0f, 0f, 1f);
                    floor.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Tools.getImage("blank.png");

                    /*towerLight = GameObject.Instantiate(GameObject.Find("light"));
					towerLight.transform.parent = environment.transform;
					towerLight.transform.position = new Vector3(80, 80, -160);
					towerLight.GetComponent<Light>().intensity = 0.6f;
					towerLight.GetComponent<Light>().type = LightType.Directional;
					towerLight.GetComponent<Light>().shadows = LightShadows.Soft;
					towerLight.transform.rotation = Quaternion.Euler(90, 0, 0);
					towerLight.GetComponent<Light>().range = 1000;*/

                    path = GameObject.Instantiate(floor);
                    path.transform.parent = environment.transform;
                    path.transform.position = new Vector3(340, 0, -600);
                    path.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.color = new Color(0.25f, 0.25f, 0.25f);
                    path.transform.localScale = new Vector3(5000, 5000, 1);
                    path.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.mainTextureScale = new Vector2(15f, 15f);
                    path.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.mainTexture = (Resources.Load("art/generictexture3d/roughrock/Rough_rock_003_COLOR") as Texture2D);
                    path.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.SetTexture("_BumpMap", Resources.Load("art/generictexture3d/roughrock/Rough_rock_003_NRM") as Texture2D);
                    path.transform.Find("BrickGround").localRotation = Quaternion.Euler(0, 0, 270);
                    path.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.mainTextureScale = new Vector2(55, 55);
                    path.name = "DungeonFloor";

                    GameObject ceiling = GameObject.Instantiate(path);
                    ceiling.transform.rotation = Quaternion.Euler(270, 0, 0);
                    ceiling.name = "ceiling";
                    ceiling.transform.parent = environment.transform;
                    ceiling.transform.position = new Vector3(340, 30.5f, -600);

                    GameObject lantern = GameObject.Instantiate(Resources.Load("prefabs/cabinindoors/HangingLantern") as GameObject);
                    lantern.name = "Lantern";
                    lantern.transform.parent = environment.transform;
                    GameObject.DestroyImmediate(lantern.transform.Find("Light").gameObject.GetComponent<FlickerLight>());
                    lantern.transform.Find("Light").gameObject.GetComponent<Light>().intensity = 2f;
                    lantern.transform.Find("Light").gameObject.GetComponent<Light>().range = 185;
                    lantern.transform.Find("Light").gameObject.GetComponent<Light>().renderMode = LightRenderMode.ForcePixel;
                    lantern.transform.localPosition = new Vector3(-90, -90, 0);

		    GameObject battleRoomLantern = GameObject.Instantiate(lantern);
		    battleRoomLantern.transform.parent = GameObject.Find("battleRoom").transform;
		    battleRoomLantern.transform.localPosition = new Vector3(60f, 22, -75);
                    battleRoomLantern.transform.Find("Light").gameObject.GetComponent<Light>().intensity = 2f;
                    battleRoomLantern.transform.Find("Light").gameObject.GetComponent<Light>().range = 285f;
                    GameObject.Find("battleRoom").SetActive(false);

                    GameObject.Find("Directional Light").GetComponent<Light>().intensity = 0f;
                    Singleton<FirstPersonController>.Instance.GetComponentInChildren<Camera>().farClipPlane = 325 - getClippingPlaneQualityAdjustment();
                    Singleton<FirstPersonController>.Instance.GetComponentInChildren<Camera>().backgroundColor = new Color(0.0784f, 0.1024f, 0.058f, 1);

                    GameObject.Find("deckLight").transform.parent.localPosition = new Vector3(0, 25, 0);
                    GameObject.Find("deckLight").transform.parent.gameObject.GetComponent<Light>().intensity = 0f;
                    GameObject.Find("deckLight").GetComponent<Light>().range = 100;
                    GameObject.Find("deckLight").GetComponent<Light>().color = new Color(0.98f, 0.34f, 0, 1);
                    GameObject.Find("deckLight").GetComponent<Light>().intensity = 0;
                    GameObject.Find("deckLight").GetComponent<Light>().renderMode = LightRenderMode.ForcePixel;
                    floor.SetActive(false);
                    break;
                case "lonely":

                    mapId = new List<List<string>>();
                    if (loading)
                    {
                        mapId = RoomGen.DecompileLayout(MagSave.GetLayout());
                    }
                    else
                    {
                        mapId = RoomGen.generateMapId("lonely");
                    }

                    map = RoomGen.generateMap(mapId, "lonely");

                    battleRoom = new List<List<string>>
                    {
                        new List<string> { "W8C", "W8N", "W8N","W8N","W8N","W8N","W8C" },
                        new List<string> { "W8E",  "-",   "-",  "-",  "-",  "-", "W8W" },
                        new List<string> { "W8E",  "-",   "-",  "-",  "-",  "-", "W8W" },
                        new List<string> { "W8E",  "-",   "-",  "-","-",  "-", "W8W" },
                        new List<string> { "W8E",  "-",   "-",  "-",  "-",  "-", "W8W" },
                        new List<string> { "W8E",  "-",   "-",  "-",  "-",  "-", "W8W" },
                        new List<string> { "W8C", "W8S","W8S", "W8S","W8S","W8S", "W8W" }
                    };

                    MapElements.makeBattleRoom(battleRoom);

                    environment = GameObject.Instantiate(new GameObject());
                    environment.name = "GameEnvironment";
                    GameObject.Find("battleRoom").transform.parent = environment.transform;
                    GameObject.Find("battleRoom").SetActive(false);

                    walls = GameObject.Instantiate(new GameObject()); walls.name = "walls";
                    walls.transform.parent = environment.transform;
                    scenery = GameObject.Instantiate(new GameObject()); scenery.name = "scenery";
                    scenery.transform.parent = environment.transform;

                    floor = GameObject.Instantiate(GameObject.Find("wall"));
                    floor.name = "floor";
                    floor.transform.parent = environment.transform;

                    path = GameObject.Instantiate(floor);
                    path.transform.rotation = Quaternion.Euler(90, 0, 0);
                    path.transform.parent = environment.transform;
                    path.transform.position = new Vector3(340, 0, -600);
                    path.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.color = new Color(0.6f, 0.6f, 0.8f);
                    path.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.mainTextureScale = new Vector2(100f, 100f);
                    path.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().lightmapIndex = 0;
                    path.transform.localScale = new Vector3(5000, 5000, 1);
                    path.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.mainTexture = (Resources.Load("art/assets3d/cabin/floor/woodenFloor_albedo") as Texture2D);
                    path.transform.Find("BrickGround").localRotation = Quaternion.Euler(0, 0, 270);
                    path.name = "DungeonFloor";

                    Singleton<FirstPersonController>.Instance.GetComponentInChildren<Camera>().farClipPlane = 175 - (getClippingPlaneQualityAdjustment() / 2);
                    Singleton<FirstPersonController>.Instance.GetComponentInChildren<Camera>().backgroundColor = new Color(0f, 0f, 0f, 1f);
                    GameObject.Find("Directional Light").GetComponent<Light>().intensity = 1.5f;
                    GameObject.Find("Directional Light").GetComponent<Light>().range = 175f;
                    GameObject.Find("Directional Light").transform.localPosition = new Vector3(0, 3.5f, 0f);

                    GameObject voidParent = new GameObject("bgStarParent");
                    voidParent.transform.parent = GameObject.Find("Player").transform;
                    voidParent.transform.localPosition = new Vector3(0, 0, 125);
                    GameObject bgVoid = GameObject.Instantiate(GameObject.Find("wall"));
                    bgVoid.transform.parent = voidParent.transform;
                    bgVoid.name = "bgVoid";
                    bgVoid.transform.Find("BrickGround").gameObject.SetActive(false);
                    bgVoid.transform.localPosition = new Vector3(0, 0, 0);
                    GameObject fade = new GameObject("starFade");
                    fade.AddComponent<SpriteRenderer>().sprite = Tools.getSprite("stars.png");
                    fade.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 0.5f);
                    fade.transform.parent = bgVoid.transform;
                    fade.transform.localPosition = new Vector3(0f, 0f, 0f);
                    fade.transform.rotation = Quaternion.Euler(0, 0, 0);
                    fade.transform.localScale = new Vector3(200, 150, 1);


                    GameObject voidStars = GameObject.Instantiate(GameObject.Find("wall"));
                    voidStars.transform.parent = voidParent.transform;
                    voidStars.name = "bgStars";
                    voidStars.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Tools.getImage("stars.png");
                    voidStars.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.shaderKeywords = new string[0];
                    voidStars.transform.Find("BrickGround").gameObject.AddComponent<UVScroller>();
                    voidStars.transform.Find("BrickGround").gameObject.GetComponent<UVScroller>().YscrollSpeed = 0.025f;
                    voidStars.transform.localPosition = new Vector3(0f, 52f, 25f);
                    voidStars.transform.rotation = Quaternion.Euler(325, 0, 0);
                    voidStars.transform.localScale = new Vector3(200, 150, 1);
                    if (config.isometricActive)
                    {
                        voidParent.transform.localPosition = new Vector3(50, 0, 50);
                        voidParent.transform.localRotation = Quaternion.Euler(0, 45, 0);
                    }

                    GameObject.Find("deckLight").transform.localPosition = new Vector3(0, 0, -10f);
                    GameObject.Find("deckLight").transform.parent.localPosition = new Vector3(0, 10, 0f);
                    GameObject.Find("deckLight").transform.parent.gameObject.GetComponent<Light>().shadows = LightShadows.Soft;
                    GameObject.Find("deckLight").transform.parent.gameObject.GetComponent<Light>().intensity = 0.75f;
                    GameObject.Find("deckLight").gameObject.GetComponent<Light>().intensity = 0.8f;

                    GameObject floorLight = GameObject.Instantiate(GameObject.Find("deckLight"));
                    floorLight.name = "floorLight";
                    floorLight.transform.parent = GameObject.Find("deckLight").transform.parent;
                    floorLight.transform.localPosition = new Vector3(0, 13, 45);
                    floorLight.GetComponent<Light>().color = new Color(0.6537f, 0.8737f, 0.9137f, 1);
                    floorLight.GetComponent<Light>().intensity = 4;
                    floorLight.GetComponent<Light>().range = 80;
                    break;
                case "depths":
                    map =
                    new List<List<string>> {
                        new List<string>{ "-", "-", "-",  " ",   "EXTD", " ", "-", "-", "-" },
                        new List<string>{ "-", "-", "-",  " ",   "MAGNR",   " ",    "-",  "-", "-" },
                        new List<string>{ "-", "-", "-",  " ",   "-",   " ",    "-",  "-", "-" },
                        new List<string>{ "-", "-", "-",  " ",   "-",   " ",    "-",  "-", "-" },
                        new List<string>{ "-", "-", "-",  " ",   "-",   " ",    "-",  "-", "-" },
                        new List<string>{ "-", "-", "-",  " ",   "-",   " ",    "-",  "-", "-" },
                        new List<string>{ "-", "-", "-",  " ",   "-",  " ",    "-",  "-", "-" },
                        new List<string>{ "-", "-", "-",  " ",   "-",   " ",    "-",  "-", "-" },
                        new List<string>{ "-", "-", "-",  " ",   "-",   " ",    "-",  "-", "-" },
                        new List<string>{ "-", "-", "-",  " ",   "-",   " ",    "-",  "-", "-" },
                        new List<string>{ "-", "-", "-",  " ",   "-",   " ",    "-",  "-", "-" },
                        new List<string>{ "-", "-", "-",  " ",   "-",   " ",    "-",  "-", "-" },
                        new List<string>{ "-", "-", "-",  " ",   " ",  " ",    "-",  "-", "-" },

                    };
                    environment = GameObject.Instantiate(new GameObject());
                    environment.name = "GameEnvironment";

                    GameObject tiltedWall = GameObject.Instantiate(GameObject.Find("wall"));
                    tiltedWall.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.mainTextureScale = new Vector2(10, 10);
                    tiltedWall.transform.rotation = Quaternion.Euler(11.5402f, 177.54f, 0);
                    tiltedWall.transform.localPosition = new Vector3(80f, 3.5f, -280.5195f);
                    tiltedWall.transform.localScale = new Vector3(500f, 150f, 150f);
                    tiltedWall.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.color = new Color(0, 0, 0.25f);

                    path = GameObject.Instantiate(GameObject.Find("wall"));
                    path.name = "floor";
                    path.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.color = new Color(0, 0, 0.25f);
                    path.transform.localPosition = new Vector3(0, 9.72f, 0);
                    path.transform.localScale = new Vector3(5000f, 1f, 5000f);
                    path.transform.Find("BrickGround").transform.rotation = Quaternion.Euler(90, 0, 0);
                    path.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.shaderKeywords = new string[0];
                    path.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.mainTextureScale = new Vector2(15f, 15f);
                    path.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.mainTexture = (Tools.getImage("sandtexture.png"));
                    path.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.mainTextureScale = new Vector2(35, 35);
                    path.name = "DungeonFloor";


                    towerLight = GameObject.Instantiate(GameObject.Find("light"));
                    towerLight.transform.parent = environment.transform;
                    towerLight.transform.position = new Vector3(80, 20, -80);
                    towerLight.GetComponent<Light>().intensity = 0.6f;
                    towerLight.GetComponent<Light>().type = LightType.Directional;
                    towerLight.transform.rotation = Quaternion.Euler(90, 0, 0);
                    towerLight.GetComponent<Light>().range = 1000;
                    GameObject towerLight2 = GameObject.Instantiate(towerLight);
                    towerLight.GetComponent<Light>().shadows = LightShadows.Soft;
                    towerLight2.transform.rotation = Quaternion.Euler(270, 0, 0);
                    towerLight2.transform.parent = environment.transform;//X11 Y5
                    try
                    {
                        GameObject.Find("hammerStuff").SetActive(false);
                    }
                    catch { }
                    GameObject.Find("MagnificusAnim").transform.position = new Vector3(80.3f, 25.42f, -12);


                    Singleton<FirstPersonController>.Instance.GetComponentInChildren<Camera>().farClipPlane = 125f;
                    Singleton<FirstPersonController>.Instance.GetComponentInChildren<Camera>().backgroundColor = new Color(0f, 0f, 0.65f, 1f);

                    GameObject.Find("Directional Light").GetComponent<Light>().intensity = 2.5f;
                    GameObject.Find("Directional Light").GetComponent<Light>().range = 175f;
                    GameObject.Find("Directional Light").transform.localPosition = new Vector3(0, -9f, 0f);

                    break;
                case "finale":
                    map =
                    new List<List<string>> {
                        new List<string>{ "-", "-", "-",  " ",   " ", " ", "-", "-", "-" },
                        new List<string>{ "-", "-", "-",  " ",   "B4",   " ",    "-",  "-", "-" },
                        new List<string>{ "-", "-", "-",  " ",   "-",   " ",    "-",  "-", "-" },
                        new List<string>{ "-", "-", "-",  " ",   "-",   " ",    "-",  "-", "-" },
                        new List<string>{ "-", "-", "-",  " ",   "EN",   " ",    "-",  "-", "-" },
                        new List<string>{ "-", "-", "-",  " ",   "-",   " ",    "-",  "-", "-" },
                        new List<string>{ "-", "-", "-",  " ",   "E",  " ",    "-",  "-", "-" },
                        new List<string>{ "-", "-", "-",  " ",   "-",   " ",    "-",  "-", "-" },
                        new List<string>{ "-", "-", "-",  " ",   "FC",   " ",    "-",  "-", "-" },
                        new List<string>{ "-", "-", "-",  " ",   "-",   " ",    "-",  "-", "-" },
                        new List<string>{ "-", "-", "-",  " ",   "SPWN",   " ",    "-",  "-", "-" },
                        new List<string>{ "-", "-", "-",  " ",   "S",   " ",    "-",  "-", "-" },
                        new List<string>{ "-", "-", "-",  " ",   " ",  " ",    "-",  "-", "-" },

                    };
                    environment = GameObject.Instantiate(new GameObject());
                    environment.name = "GameEnvironment";

		    path = GameObject.Instantiate<GameObject>(GameObject.Find("MagnificusSceneGround"));
                    path.name = "floor";
                    //path.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.color = new Color(0, 0, 0.25f);
                    path.transform.localPosition = new Vector3(81f, 10f, 0);
                    path.transform.localRotation = Quaternion.Euler(90, 90, 0);
                    path.transform.localScale = new Vector3(5000f, 1f, 5000f);
                    path.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.mainTexture = (Resources.Load("art/generictexture3d/brick/Pavement_Brick_002_COLOR") as Texture2D);
                    path.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.SetTexture("_BumpMap", Resources.Load("art/generictexture3d/brick/Pavement_Brick_002_NRM") as Texture);
                    path.transform.Find("BrickGround").localRotation = Quaternion.Euler(0, 0, 270);
                    path.transform.Find("BrickGround").localScale = new Vector3(12.5f, 1, 1);
                    path.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.mainTextureScale = new Vector2(1, 150);
                    path.transform.Find("Floor_Mask").gameObject.SetActive(true);
                    path.transform.Find("Floor_Mask").localScale = new Vector3(1, 27.5f, 1f);
                    path.transform.Find("Floor_Mask").position = new Vector3(80.8f, 10.01f, 0);
                    path.transform.Find("Background").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Tools.getImage("finalefloor.png");
                    path.transform.Find("Background").gameObject.GetComponent<MeshRenderer>().material.color = new Color(0.9333f, 0.9569f, 0.7765f, 1f);
                    path.transform.Find("Background").gameObject.GetComponent<MeshRenderer>().material.shaderKeywords = new string[0];
                    path.transform.Find("Background").position = new Vector3(81f, 9.72f, 0);
                    path.transform.Find("Background").localScale = new Vector3(500f, 500, 1);
                    path.transform.Find("Background").gameObject.SetActive(true);
                    path.transform.Find("Background").gameObject.GetComponent<MeshRenderer>().material.mainTextureScale = new Vector2(1, 150);
                    path.name = "DungeonFloor";


                    towerLight = GameObject.Instantiate(GameObject.Find("light"));
                    towerLight.transform.parent = environment.transform;
                    towerLight.transform.position = new Vector3(80, 20, -80);
                    towerLight.GetComponent<Light>().intensity = 0.4f;
                    towerLight.GetComponent<Light>().type = LightType.Directional;
                    towerLight.transform.rotation = Quaternion.Euler(90, 0, 0);
                    towerLight.GetComponent<Light>().range = 1000;
                    towerLight2 = GameObject.Instantiate(towerLight);
                    towerLight.GetComponent<Light>().shadows = LightShadows.Soft;
                    towerLight2.transform.rotation = Quaternion.Euler(270, 0, 0);
                    towerLight2.transform.parent = environment.transform;//X11 Y5
                    try
                    {
                        GameObject.Find("hammerStuff").SetActive(false);
                    }
                    catch { }
                    GameObject.Find("MagnificusAnim").transform.position = new Vector3(80.65f, 10f, -12f);
                    GameObject.Find("MagnificusAnim").transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);


                    Singleton<FirstPersonController>.Instance.GetComponentInChildren<Camera>().farClipPlane = 200;
                    Singleton<FirstPersonController>.Instance.GetComponentInChildren<Camera>().backgroundColor = new Color(0.9333f, 0.9569f, 0.7765f, 1f);
                    GameObject.Find("Player").transform.Find("Directional Light").gameObject.GetComponent<Light>().intensity = 1.15f;

                    loading = true;
                    break;
            }
            yield return MapElements.generateMap(map, loading);
            yield break;
        }

        public static IEnumerator transition(string location, string transition)
        {
            Singleton<FirstPersonController>.Instance.enabled = false;
            yield return new WaitForSeconds(0.6f);
            if (minimap)
            {
                GameObject.Destroy(GameObject.Find("MapParent"));
            }
            for (int i = 0; i < 5000; i++)
            {
                try
                {
                    GameObject.Destroy(GameObject.Find("New Game Object"));
                }
                catch { Debug.Log("oops"); }
            }
            yield return new WaitForSeconds(0.2f);
            minimap = false;
	    exploredRooms = "";

            switch (transition)
            {
                case "spin":
                    for (int i = 0; i < 11; i++)
                    {
                        switch (Singleton<FirstPersonController>.Instance.LookDirection)
                        {
                            case LookDirection.North:
                                Singleton<FirstPersonController>.Instance.LookAtDirection(LookDirection.East);
                                break;
                            case LookDirection.East:
                                Singleton<FirstPersonController>.Instance.LookAtDirection(LookDirection.South);
                                break;
                            case LookDirection.South:
                                Singleton<FirstPersonController>.Instance.LookAtDirection(LookDirection.West);
                                break;
                            case LookDirection.West:
                                Singleton<FirstPersonController>.Instance.LookAtDirection(LookDirection.North);
                                break;
                        }
                        float modify = 0.1f * i;
                        GameObject.Find("Player").transform.position = new Vector3(GameObject.Find("Player").transform.position.x, 9.5f + modify, GameObject.Find("Player").transform.position.z);
                        Singleton<UIManager>.Instance.Effects.GetEffect<ScreenColorEffect>().SetColor(GameColors.Instance.brightNearWhite);
                        Singleton<UIManager>.Instance.Effects.GetEffect<ScreenColorEffect>().SetIntensity(modify, float.MaxValue);
                        yield return new WaitForSeconds(0.385f - modify);
                    }
                    break;
                case "whiteout":
                    for (int i = 0; i < 101; i++)
                    {
                        float modify = 0.03f * i;
                        Singleton<UIManager>.Instance.Effects.GetEffect<ScreenColorEffect>().SetColor(GameColors.Instance.brightNearWhite);
                        Singleton<UIManager>.Instance.Effects.GetEffect<ScreenColorEffect>().SetIntensity(modify, float.MaxValue);
                        yield return new WaitForSeconds(0.01f);
                    }
                    break;
                case "none":
                    yield return new WaitForSeconds(0.2f);
                    break;
                case "unspin":
                    for (int i = 0; i < 11; i++)
                    {
                        switch (Singleton<FirstPersonController>.Instance.LookDirection)
                        {
                            case LookDirection.North:
                                Singleton<FirstPersonController>.Instance.LookAtDirection(LookDirection.East);
                                break;
                            case LookDirection.East:
                                Singleton<FirstPersonController>.Instance.LookAtDirection(LookDirection.South);
                                break;
                            case LookDirection.South:
                                Singleton<FirstPersonController>.Instance.LookAtDirection(LookDirection.West);
                                break;
                            case LookDirection.West:
                                Singleton<FirstPersonController>.Instance.LookAtDirection(LookDirection.North);
                                break;
                        }
                        float modify = 0.1f * i;
                        GameObject.Find("Player").transform.position = new Vector3(GameObject.Find("Player").transform.position.x, 9.5f - modify, GameObject.Find("Player").transform.position.z);
                        Singleton<UIManager>.Instance.Effects.GetEffect<ScreenColorEffect>().SetColor(GameColors.Instance.nearBlack);
                        Singleton<UIManager>.Instance.Effects.GetEffect<ScreenColorEffect>().SetIntensity(modify, float.MaxValue);
                        yield return new WaitForSeconds(0.385f - modify);
                    }
                    break;
            }
            GameObject.Destroy(GameObject.Find("GameEnvironment"));
            SavedVars.GeneratedEvents = "";
            if (location == "goobert") { RunState.Run.regionTier = 1; }
            if (location == "espeara") { RunState.Run.regionTier = 2; }
            if (location == "lonely") { RunState.Run.regionTier = 3; }
            if (location == "finale") { RunState.Run.regionTier = 4; }
            if (location == "tower") { RunState.Run.regionTier = 0; SavedVars.HasMap = false; SavedVars.HasMapIcons = false; }
            if (location == "depths")
            {
                Singleton<TextDisplayer>.Instance.Clear();

                if (SaveManager.saveFile.ascensionActive)
                {
                    yield return new WaitForSeconds(1.5f);
                    AscensionMenuScreens.ReturningFromSuccessfulRun = false;
                    AscensionMenuScreens.ReturningFromFailedRun = true;
                    KayceeStorage.IsMagRun = false;
                    SaveManager.SaveToFile(false);
                    SceneLoader.Load("Ascension_Configure");
                    yield break;
                }

                if (RunState.Run.currentNodeId == 4 || RunState.Run.currentNodeId == 104)
                {
                    GameObject.Find("DungeonFloor").SetActive(false);
                    GameObject.Find("bgStarParent").SetActive(false);
                    GameObject.Find("MarbleColumn_Player").SetActive(false);
                    GameObject.Find("MarbleColumn_Opponent").SetActive(false);
                }
                RunState.Run.regionTier = 972;
            }
            yield return new WaitForSeconds(0.2f);
            nodes.Clear();
            if (location != "tower")
            {
                yield return new WaitForSeconds(0.6f);
                yield return new WaitForSeconds(0.2f);
            }
            yield return getMap(location, false);
            if (location != "tower")
            {
                yield return new WaitForSeconds(1f);
            }

            List<GameObject> whoToKill = new List<GameObject>();
            foreach (GameObject node in nodes)
            {
                if (node == null)
                    whoToKill.Add(node);
            }
            foreach (GameObject node in whoToKill)
                nodes.Remove(node);

            if (location == "goobert" || location == "espeara" || location == "lonely") { GameObject.Find("walls").transform.position = new Vector3(0, 0, 9); }

            string coords = "x4 y4";
            Vector3 spawn = new Vector3(80, 9.5f, -80);
            switch (location)
            {
                case "tower":
                    //GameObject.Find("GameEnvironment").transform.position = new Vector3(0, -7, 0);
                    setTableClothColor(new Color(0.5f, 0, 0.16f, 1));
                    RunState.Run.regionTier = 0;
                    coords = "x4 y7";
                    spawn = new Vector3(80, 9.5f, -140f);
                    if (MagSave.layout.Contains("5"))
                    {
                        coords = "x4 y3";
                        spawn = new Vector3(80, 9.5f, -60f);
                    }
                    Singleton<FirstPersonController>.Instance.footstepSound = FirstPersonController.FootstepSound.Wood;
                    MapElements.makeLayer(2);
                    yield return new WaitForSeconds(0.25f);
                    GameObject.Find("walls layer 2").transform.localPosition = new Vector3(0, 50, 0);
                    break;
                case "goobert":
                    RunState.Run.regionTier = 1;
                    setTableClothColor(new Color(0f, 0.4f, 0f, 1));
                    coords = GameObject.Find("NavigationGrid").GetComponentInChildren<OcclusionArea>().gameObject.name;
                    GameObject spawnObj = GameObject.Find("NavigationGrid").GetComponentInChildren<OcclusionArea>().gameObject;
                    spawn = new Vector3(spawnObj.transform.position.x, 9.5f, spawnObj.transform.position.z);
                    Singleton<FirstPersonController>.Instance.footstepSound = FirstPersonController.FootstepSound.Stone;
                    break;
                case "espeara":
                    RunState.Run.regionTier = 2;
                    setTableClothColor(new Color(0.5f, 0.15f, 0, 1));
                    coords = GameObject.Find("NavigationGrid").GetComponentInChildren<OcclusionArea>().gameObject.name;
                    spawnObj = GameObject.Find("NavigationGrid").GetComponentInChildren<OcclusionArea>().gameObject;
                    spawn = new Vector3(spawnObj.transform.position.x, 9.5f, spawnObj.transform.position.z);
                    Singleton<FirstPersonController>.Instance.footstepSound = FirstPersonController.FootstepSound.Stone;
                    break;
                case "lonely":
                    RunState.Run.regionTier = 3;
                    setTableClothColor(new Color(0, 0.715f, 0.55f, 1));
                    coords = GameObject.Find("NavigationGrid").GetComponentInChildren<OcclusionArea>().gameObject.name;
                    spawnObj = GameObject.Find("NavigationGrid").GetComponentInChildren<OcclusionArea>().gameObject;
                    spawn = new Vector3(spawnObj.transform.position.x, 9.5f, spawnObj.transform.position.z);
                    Singleton<FirstPersonController>.Instance.footstepSound = FirstPersonController.FootstepSound.Wood;
                    break;
                case "finale":
                    RunState.Run.regionTier = 4;
                    setTableClothColor(new Color(0.5f, 0, 0.4f, 1));
                    coords = GameObject.Find("NavigationGrid").GetComponentInChildren<OcclusionArea>().gameObject.name;
                    spawnObj = GameObject.Find("NavigationGrid").GetComponentInChildren<OcclusionArea>().gameObject;
                    spawn = new Vector3(spawnObj.transform.position.x, 9.5f, spawnObj.transform.position.z);
                    Singleton<FirstPersonController>.Instance.footstepSound = FirstPersonController.FootstepSound.Stone;
                    if (GameObject.Find("x4 y6").GetComponentInChildren<NavigationZone3D>().events.Count < 1)
                    {
                        GameObject icon2 = GameObject.Instantiate<GameObject>(GameObject.Find("nodeIconBase"));
                        icon2.name = "nodeIcon";
                        icon2.transform.Find("Frame").Find("CanvasQuad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = bleachTex;
                        icon2.transform.position = new Vector3(GameObject.Find("x4 y6").transform.position.x, 13f, GameObject.Find("x4 y6").transform.position.z);
                        Generation.nodes.Add(icon2);
                        icon2.transform.position = new Vector3(GameObject.Find("x4 y6").transform.position.x, 13f, GameObject.Find("x4 y6").transform.position.z);
                        GameObject.Find("x4 y6").GetComponentInChildren<NavigationZone3D>().events.Add(Generation.bleach);
                        icon2.transform.parent = GameObject.Find("x4 y6").transform;
                    }
                    if (GameObject.Find("x4 y8").GetComponentInChildren<NavigationZone3D>().events.Count < 1)
                    {
                        bool hasEdaxio = false;
                        foreach (CardInfo card in RunState.Run.playerDeck.Cards)
                        {
                            if (card.name == "mag_edaxioarms")
                            {
                                hasEdaxio = true;
                            }
                        }
                        if (hasEdaxio)
                        {
                            GameObject icon2 = GameObject.Instantiate<GameObject>(GameObject.Find("nodeIconBase"));
                            icon2.name = "nodeIcon";
                            icon2.transform.Find("Frame").Find("CanvasQuad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = edaxioTex;
                            icon2.transform.position = new Vector3(GameObject.Find("x4 y8").transform.position.x, 13f, GameObject.Find("x4 y8").transform.position.z);
                            Generation.nodes.Add(icon2);
                            icon2.transform.position = new Vector3(GameObject.Find("x4 y8").transform.position.x, 13f, GameObject.Find("x4 y8").transform.position.z);
                            GameObject.Find("x4 y8").GetComponentInChildren<NavigationZone3D>().events.Add(Generation.edaxioNode);
                            icon2.transform.parent = GameObject.Find("x4 y8").transform;
                        }
                        else
                        {
                            GameObject icon2 = GameObject.Instantiate<GameObject>(GameObject.Find("nodeIconBase"));
                            icon2.name = "nodeIcon";
                            icon2.transform.Find("Frame").Find("CanvasQuad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = spellTex;
                            icon2.transform.position = new Vector3(GameObject.Find("x4 y8").transform.position.x, 13f, GameObject.Find("x4 y8").transform.position.z);
                            Generation.nodes.Add(icon2);
                            icon2.transform.position = new Vector3(GameObject.Find("x4 y8").transform.position.x, 13f, GameObject.Find("x4 y8").transform.position.z);
                            GameObject.Find("x4 y8").GetComponentInChildren<NavigationZone3D>().events.Add(Generation.spellSelect);
                            icon2.transform.parent = GameObject.Find("x4 y8").transform;
                        }
                    }
                    GameObject.Find("MagnificusAnim").transform.position = new Vector3(GameObject.Find("x4 y1").transform.position.x + 0.575f, 10f, GameObject.Find("x4 y1").transform.position.z + 20);
                    if (GameObject.Find("x4 y1").GetComponentInChildren<NavigationZone3D>().events.Count < 1)
                    {
                        GameObject.Find("x4 y1").GetComponentInChildren<NavigationZone3D>().events.Add(Generation.magBattle);
                    }
                    break;
                case "depths":
                    RunState.Run.regionTier = 972;
                    coords = "x4 y11";
                    spawn = new Vector3(80f, 9.5f, -220f);
                    Singleton<FirstPersonController>.Instance.footstepSound = FirstPersonController.FootstepSound.Grass;
                    GameObject.Find("MagnificusAnim").transform.position = new Vector3(80.3f, 10f, -12f);
                    break;
            }
	    Singleton<FirstPersonController>.Instance.gameObject.GetComponent<NodeFootstepSound>().FootstepSound = Singleton<FirstPersonController>.Instance.footstepSound;
            if (config.isometricActive && (location == "goobert" || location == "espeara" || location == "lonely"))
            {
                IsometricStuff.moveDisabled = true;
                GameObject figure = GameObject.Instantiate(Resources.Load("prefabs/map/CompositeFigurine") as GameObject);
                figure.transform.parent = GameObject.Find("GameEnvironment").transform;
                figure.name = "figure";
                figure.GetComponent<CompositeFigurine>().Generate(RunState.Run.playerAvatarHead, RunState.Run.playerAvatarArms, RunState.Run.playerAvatarBody);
                figure.transform.localScale = new Vector3(20, 20, 20);
                figure.transform.rotation = Quaternion.Euler(0, 0, 0);
                figure.transform.parent = Singleton<FirstPersonController>.Instance.gameObject.transform;
                figure.transform.localPosition = new Vector3(0, -10, 0);
                GameObject transitionIcon = GameObject.Instantiate<GameObject>(GameObject.Find("nodeIconBase"));
                transitionIcon.name = "transitionIcon";
                transitionIcon.transform.parent = GameObject.Find("PixelCameraParent").transform;
                transitionIcon.transform.localPosition = new Vector3(2, 13, 2);
                transitionIcon.transform.Find("Frame").Find("CanvasQuad").localPosition = new Vector3(-0.321f, 0f, -0.013f);
                transitionIcon.transform.localScale = new Vector3(0.13f, 0.13f, 0.13f);
                GameObject figureThruWalls = GameObject.Instantiate(GameObject.Find("ChallengeActivationUI"));
                figureThruWalls.transform.SetParent(GameObject.Find("PerspectiveUICamera").transform);
                GameObject.Destroy(figureThruWalls.GetComponentByName("DiskCardGame.ChallengeActivationUI"));
                figureThruWalls.name = "WallFigure";
                GameObject uiFigure = GameObject.Find("WallFigure").transform.Find("VisibleParent").gameObject;
                uiFigure.SetActive(true);
                uiFigure.transform.Find("Footer").gameObject.SetActive(false);
                uiFigure.transform.Find("Header").Find("IconSprite").Find("Back").gameObject.SetActive(false);
                uiFigure.transform.Find("Header").Find("IconSprite").Find("Activated").gameObject.SetActive(false);
                GameObject.Destroy(uiFigure.transform.Find("Header").Find("IconSprite").gameObject.GetComponentByName("DiskCardGame.AscensionIconBlinkEffect"));
                uiFigure.transform.Find("Header").Find("IconSprite").gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.5f);
                uiFigure.transform.Find("Header").Find("IconSprite").gameObject.GetComponent<SpriteRenderer>().sprite = Tools.getSprite("walloverlay.png");
                uiFigure.transform.Find("Header").Find("IconSprite").localScale = new Vector3(0.24f, 0.2f, 1);
                GameObject.Destroy(uiFigure.transform.Find("Header").gameObject.GetComponent<ViewportRelativePosition>());
                setUpClickToMove();
                uiFigure.transform.Find("Header").Find("IconSprite").localPosition = new Vector3(1.79f, -1.03f, 0);
                uiFigure.transform.Find("Header").localPosition = new Vector3(-3.5356f, 1.77f, 0);
                uiFigure.transform.position = new Vector3(0, 0, 0);
                GameObject.Find("Player").transform.localRotation = Quaternion.Euler(0, 0, 0);
                Singleton<FirstPersonController>.Instance.LookDirection = LookDirection.North;

                GameObject.Find("Pixel Camera").transform.localPosition = new Vector3(0, 3, -38.14f);
                GameObject.Find("Pixel Camera").transform.localRotation = Quaternion.Euler(3, 0, 0);
            }
            MagSave.SaveNode(coords);
            MagSave.clearedNode = new List<string>();
            SavedVars.LastBlueprint = 0;
            File.WriteAllText(SaveManager.SaveFolderPath + "MagnificusModSave.gwsave", SaveManager.ToJSON(MagSave.GetNodeStuff(false, false)));
            GameObject.Find("Player").transform.position = spawn;
            GameObject.Find("Player").transform.Find("PixelCameraParent").transform.localPosition = new Vector3(0, 7, -6.86f);
            switch (transition)
            {
                case "spin":
                    if (location != "tower")
                    {
                        for (int i = 0; i < 11; i++)
                        {
                            float modify = 0.1f * i;
                            if (!(config.isometricActive && (location == "goobert" || location == "espeara" || location == "lonely")))
                            {
                                switch (Singleton<FirstPersonController>.Instance.LookDirection)
                                {
                                    case LookDirection.North:
                                        Singleton<FirstPersonController>.Instance.LookAtDirection(LookDirection.West);
                                        break;
                                    case LookDirection.West:
                                        Singleton<FirstPersonController>.Instance.LookAtDirection(LookDirection.South);
                                        break;
                                    case LookDirection.South:
                                        Singleton<FirstPersonController>.Instance.LookAtDirection(LookDirection.East);
                                        break;
                                    case LookDirection.East:
                                        Singleton<FirstPersonController>.Instance.LookAtDirection(LookDirection.North);
                                        break;
                                }
                                GameObject.Find("Player").transform.position = new Vector3(GameObject.Find("Player").transform.position.x, 10.5f - modify, GameObject.Find("Player").transform.position.z);
                            }
                            else
                            {
                                Tween.LocalPosition(GameObject.Find("Player").transform.Find("figure"), new Vector3(0, 0 - (modify * 10), 0), 0.085f + modify / 3, 0);
                                Tween.Rotation(GameObject.Find("Player").transform.Find("figure"), Quaternion.Euler(0, GameObject.Find("Player").transform.Find("figure").transform.rotation.eulerAngles.y + 90, 0), 0.05f, 0);
                            }
                            Singleton<UIManager>.Instance.Effects.GetEffect<ScreenColorEffect>().SetColor(GameColors.Instance.brightNearWhite);
                            Singleton<UIManager>.Instance.Effects.GetEffect<ScreenColorEffect>().SetIntensity(1 - modify, float.MaxValue);
                            yield return new WaitForSeconds(0.085f + modify / 3);
                        }
                    }
                    break;
                case "whiteout":
                    for (int i = 0; i < 101; i++)
                    {
                        float modify = 0.01f * i;
                        Singleton<UIManager>.Instance.Effects.GetEffect<ScreenColorEffect>().SetColor(GameColors.Instance.brightNearWhite);
                        Singleton<UIManager>.Instance.Effects.GetEffect<ScreenColorEffect>().SetIntensity(1 - modify, float.MaxValue);
                        yield return new WaitForSeconds(0.01f);
                    }
                    break;
                case "none":
                    yield return new WaitForSeconds(0.2f);
                    break;
                case "unspin":
                    for (int i = 0; i < 11; i++)
                    {
                        switch (Singleton<FirstPersonController>.Instance.LookDirection)
                        {
                            case LookDirection.North:
                                Singleton<FirstPersonController>.Instance.LookAtDirection(LookDirection.West);
                                break;
                            case LookDirection.West:
                                Singleton<FirstPersonController>.Instance.LookAtDirection(LookDirection.South);
                                break;
                            case LookDirection.South:
                                Singleton<FirstPersonController>.Instance.LookAtDirection(LookDirection.East);
                                break;
                            case LookDirection.East:
                                Singleton<FirstPersonController>.Instance.LookAtDirection(LookDirection.North);
                                break;
                        }
                        float modify = 0.1f * i;
                        GameObject.Find("Player").transform.position = new Vector3(GameObject.Find("Player").transform.position.x, 16.5f - modify, GameObject.Find("Player").transform.position.z);
                        Singleton<UIManager>.Instance.Effects.GetEffect<ScreenColorEffect>().SetColor(GameColors.Instance.nearBlack);
                        if (!SaveManager.saveFile.ascensionActive)
                        {
                            Singleton<UIManager>.Instance.Effects.GetEffect<ScreenColorEffect>().SetIntensity(1 - modify, float.MaxValue);
                        }
                        yield return new WaitForSeconds(0.085f + modify / 3);
                    }
                    break;
            }
            Singleton<FirstPersonController>.Instance.currentZone = GameObject.Find(coords).GetComponent<NavigationZone3D>();
            yield return new WaitForSeconds(0.2f);
            SaveManager.SaveToFile();
            string text = File.ReadAllText(SaveManager.SaveFolderPath + "MagnificusModSave.gwsave");
            string[] array = text.Split(new char[]
            {
                    'x'
            }, 2);
            string text2 = "x" + array[1];
            string[] array2 = text2.Split(new char[]
            {
                    'C'
            });
            string[] cleared = array2[1].Split(new char[]
            {
                    ','
            });
            yield return new WaitForSeconds(0.2f);
            string levelTitle = "~ ~";

            if (config.isometricActive && (location == "goobert" || location == "espeara" || location == "lonely"))
            {
                IsometricStuff.moveDisabled = false;
                GameObject.Find("Player").transform.Find("clickToMove").localRotation = Quaternion.Euler(0, 0, 0);
                if (config.gridActive) { GameObject.Find("Player").transform.Find("clickGrid").localRotation = Quaternion.Euler(0, 0, 0); }
            }
            if (location == "goobert")
            {
                levelTitle = "~ Goo Dungeon ~";
                if (!config.isometricActive)
                { Tween.LocalRotation(GameObject.Find("bgStarParent").transform, Quaternion.Euler(0, 0, 0), 0.5f, 0); }
                else
                {
                    Tween.LocalRotation(GameObject.Find("bgStarParent").transform, Quaternion.Euler(0, 45, 0), 0.5f, 0);
                    Tween.LocalPosition(GameObject.Find("bgStarParent").transform, new Vector3(0, 0, -100), 0.5f, 0);
                }

                if (!SavedVars.LearnedMechanics.Contains("newgoodungeonintro;"))
                {
                    Singleton<FirstPersonController>.Instance.enabled = false;
                    SavedVars.LearnedMechanics += "newgoodungeonintro;";
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("You land in a sticky puddle of goo, surrounded by a row of steadfast fortifications.", -0.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Green sludge wraps itself around the walls, as if slowly overtaking all in sight.", -0.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("The glistening heavens shine bright, from above this grimy castle.", -0.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("You arrive in the..", -0.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    yield return new WaitForSeconds(0.15f);
                    Singleton<FirstPersonController>.Instance.enabled = true;
                }

            }
            else if (location == "espeara")
            {
                levelTitle = "~ Lava Dungeon ~";

                if (!SavedVars.LearnedMechanics.Contains("lavadungeonintro"))
                {
                    Singleton<FirstPersonController>.Instance.enabled = false;
                    SavedVars.LearnedMechanics += "lavadungeonintro;";
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("A sudden influx of heat surrounds you..", -0.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Dimly lit and dingy chambers spread out as far as you can see.", -0.25f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Long forgotten echoes of ancient sparring fill the room.", -0.15f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("You find yourself in the..", -0.25f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    yield return new WaitForSeconds(0.15f);
                    Singleton<FirstPersonController>.Instance.enabled = true;
                }
            }
            else if (location == "lonely")
            {
                levelTitle = "~ Void Dungeon ~";
                GameObject.Find("bgStarParent").transform.localPosition = new Vector3(0, 500, 125);
                if (!config.isometricActive)
                {
                    Tween.LocalRotation(GameObject.Find("bgStarParent").transform, Quaternion.Euler(0, 0, 0), 0.5f, 0);
                    Tween.LocalPosition(GameObject.Find("bgStarParent").transform, new Vector3(0, 0, 125), 0.5f, 0);
                    Tween.LocalPosition(GameObject.Find("starFade").transform, new Vector3(0, 0, 0), 0.5f, 0);
                }
                else
                {
                    Tween.LocalRotation(GameObject.Find("bgStarParent").transform, Quaternion.Euler(0, 45, 0), 0.5f, 0);
                    Tween.LocalPosition(GameObject.Find("bgStarParent").transform, new Vector3(50, 0, 50), 0.5f, 0);
                    Tween.LocalPosition(GameObject.Find("starFade").transform, new Vector3(0, 0, 0), 0.5f, 0);
                }

                if (!SavedVars.LearnedMechanics.Contains("voiddungeonintro"))
                {
                    Singleton<FirstPersonController>.Instance.enabled = false;
                    SavedVars.LearnedMechanics += "voiddungeonintro;";
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("A dusty old smell fills your nostrills..", -0.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Hundreds of walls containing books, laying untouched for eons, fill the quiet landscape.", -0.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Ethereal runes, containing lost, forbidden knowledge surround you.", -0.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("You awake in the..", -0.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                    yield return new WaitForSeconds(0.15f);
                    Singleton<FirstPersonController>.Instance.enabled = true;
                }

            }
            else if (location == "finale")
            {
                levelTitle = "~ ??? ~";

                if (SaveManager.saveFile.ascensionActive)
                {
                    int cards = 0;
                    foreach (CardInfo card in RunState.Run.playerDeck.Cards)
                    {
                        if (!card.HasTrait(Trait.EatsWarrens)) { cards++; }
                    }
                    //if (cards <= 10) { AchievementManager.Unlock(Achievements.CardofSacrifice); }
                }
            }
            else if (location == "tower")
            {
                SceneLoader.Load(SceneLoader.ActiveSceneName);
            }
            else if (location == "depths")
            {
                levelTitle = SaveManager.saveFile.ascensionActive ? "~ ~" : "~ ??? ~";

                if (!SaveManager.saveFile.ascensionActive)
                {
                    WaitThenEnablePlayer(0f);
                    GameObject.Find("x4 y1").GetComponentInChildren<NavigationZone3D>().events.Add(Generation.gameOver);
                    GameObject.Find("MagnificusAnim").transform.position = new Vector3(80.3f, 9.72f, -12);
                    Singleton<FirstPersonController>.Instance.LookAtDirection(LookDirection.North, false);
                    Singleton<ViewManager>.Instance.SwitchToView(View.FirstPerson, false);
                }
                else
                {
                    SceneLoader.Load("Ascension_Configure");
                }
            }

            if (config.isometricMode && !SavedVars.LearnedMechanics.Contains("isometricTutorial") && RunState.Run.regionTier < 4)
            {
                GameObject.Find("ControlsHint_Left").GetComponent<AnimatingSprite>().frames = new List<Sprite> { Plugin.ControlsHintFrames[2], Plugin.ControlsHintFrames[3] };
                Singleton<UIManager>.Instance.SetControlsHintShown(shown: true, false);
                Singleton<UIManager>.Instance.leftHintShown = true;
                GameObject.Find("ControlsHint_Right").GetComponent<AnimatingSprite>().frames = new List<Sprite> { Tools.convertToSprite(Resources.Load("art/ui/controlshint_wasd") as Texture2D), Tools.convertToSprite(Resources.Load("art/ui/controlshint_wasd") as Texture2D) };
                Singleton<UIManager>.Instance.SetControlsHintShown(shown: true);
            }

            Singleton<FirstPersonController>.Instance.enabled = true;

            if (config.isometricActive)
            {
                GameObject.Find("Pixel Camera").transform.localPosition = Vector3.zero;
                GameObject.Find("Pixel Camera").transform.localRotation = Quaternion.Euler(Vector3.zero);
            }

            if (location != "finale" && location != "tower" && location != "depths")
            {
                minimap = true;
                Minimap.CreateMiniMap(false);
            }

            if (levelTitle != "~ ~") yield return fadeText(levelTitle);
            else yield return new WaitForSeconds(2.5f);

            if (GameObject.Find("GameTable").transform.position.y <= 0 && !config.isometricMode)
            {
                GameObject.Find("Player").transform.Find("PixelCameraParent").transform.localPosition = new Vector3(0, 7, -6.86f);
            }
	    minimap = true;
	    SaveManager.SaveToFile();
            yield break;
        }

        public static IEnumerator warp(string location, string transition)
        {
            Singleton<FirstPersonController>.Instance.enabled = false;
            if (transition != "spin")
            {
                yield return new WaitForSeconds(0.6f);
            }
            else
            {
                yield return new WaitForSeconds(0.2f);
                if (config.isometricMode)
                {
                    GameObject.Find("WallFigure").transform.Find("VisibleParent").Find("Header").Find("IconSprite").gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0f);
                    Tween.LocalPosition(GameObject.Find("reflection").transform, new Vector3(GameObject.Find("reflection").transform.localPosition.x, 2.5f + UnityEngine.Random.Range(-0.50f, 0.50f), GameObject.Find("reflection").transform.localPosition.z), 0.1f, 0);
                    Tween.LocalPosition(GameObject.Find("reflection").transform, new Vector3(GameObject.Find("reflection").transform.localPosition.x, -1.5f, GameObject.Find("reflection").transform.localPosition.z), 0.1f, 0.1f);
                }
            }
            switch (transition)
            {
                case "spin":
                    Singleton<FirstPersonController>.Instance.LookAtDirection(LookDirection.North);
                    RunState.Run.playerAvatarHead = (CompositeFigurine.FigurineType)Random.RandomRangeInt(0, 8);
                    RunState.Run.playerAvatarArms = (CompositeFigurine.FigurineType)Random.RandomRangeInt(0, 8);
                    RunState.Run.playerAvatarBody = (CompositeFigurine.FigurineType)Random.RandomRangeInt(0, 8);
                    for (int i = 0; i < 2; i++)
                    {
                        switch (Singleton<FirstPersonController>.Instance.LookDirection)
                        {
                            case LookDirection.North:
                                Singleton<FirstPersonController>.Instance.LookAtDirection(LookDirection.East);
                                break;
                            case LookDirection.East:
                                Singleton<FirstPersonController>.Instance.LookAtDirection(LookDirection.South);
                                break;
                            case LookDirection.South:
                                Singleton<FirstPersonController>.Instance.LookAtDirection(LookDirection.West);
                                break;
                            case LookDirection.West:
                                Singleton<FirstPersonController>.Instance.LookAtDirection(LookDirection.North);
                                break;
                        }
                        GameObject.Find("Player").transform.position = new Vector3(GameObject.Find("Player").transform.position.x - 10, 9.5f, GameObject.Find("Player").transform.position.z);
                        GameObject.Find("reflection").GetComponent<CompositeFigurine>().Generate(RunState.Run.playerAvatarHead, RunState.Run.playerAvatarArms, RunState.Run.playerAvatarBody);
                        if (config.isometricMode && i == 1)
                        {
                            GameObject.Find("Player").transform.Find("figure").GetComponent<CompositeFigurine>().Generate(RunState.Run.playerAvatarHead, RunState.Run.playerAvatarArms, RunState.Run.playerAvatarBody);
                            Tween.Position(GameObject.Find("Player").transform, new Vector3(GameObject.Find(location).transform.position.x, 9.5f, GameObject.Find(location).transform.position.z), 0.2f, 0f);
                            Tween.LocalRotation(GameObject.Find("Player").transform.Find("figure").transform, Quaternion.Euler(0, 270, 0), 0.2f, 0);
                            Tween.LocalRotation(GameObject.Find("reflection").transform, Quaternion.Euler(0, 90, 0), 0.2f, 0);
                            yield return new WaitForSeconds(0.2f);
                        }
                    }
                    break;
                case "whiteout":
                    for (int i = 0; i < 101; i++)
                    {
                        float modify = 0.03f * i;
                        Singleton<UIManager>.Instance.Effects.GetEffect<ScreenColorEffect>().SetColor(GameColors.Instance.brightNearWhite);
                        Singleton<UIManager>.Instance.Effects.GetEffect<ScreenColorEffect>().SetIntensity(modify, float.MaxValue);
                        if (i == 50)
                        {
                            GameObject.Find("walls").transform.position = new Vector3(0, 0, 9);
                            AudioController.Instance.SetLoopAndPlay("School_of_Magicks", 0, true, true);
                            AudioController.Instance.SetLoopVolumeImmediate(0.55f);
                            GameObject.Find("GameTable").transform.Find("tbPillar").Find("tableCloth").gameObject.SetActive(true);
                            GameObject.Find("GameTable").transform.Find("tbPillar").Find("Anim").gameObject.SetActive(true);
                            if (RunState.Run.regionTier == 1)
                            {
                                GameObject.Find("PixelCameraParent").transform.Find("Pixel Camera").gameObject.GetComponent<Camera>().backgroundColor = new Color(0, 0, 0, 1f);
                                GameObject.Find("PixelCameraParent").transform.Find("Pixel Camera").gameObject.GetComponent<Camera>().farClipPlane = 320 - getClippingPlaneQualityAdjustment();
                                GameObject.Find("DungeonFloor").transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.color = new Color(0.5f, 1f, 0.5f);
                                GameObject.Find("DungeonFloor").transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.mainTexture = (Resources.Load("art/generictexture3d/goo/Goo_Color") as Texture2D);
                                GameObject.Find("Player").transform.Find("Directional Light").gameObject.SetActive(true);
                                Singleton<FirstPersonController>.Instance.footstepSound = FirstPersonController.FootstepSound.Stone;
                                GameObject.Find("Player").transform.Find("bgStarParent").gameObject.SetActive(true);
                                GameObject.Find("GameTable").transform.Find("light").gameObject.SetActive(true);
                            }
                            else if (RunState.Run.regionTier == 2)
                            {
                                GameObject.Find("PixelCameraParent").transform.Find("Pixel Camera").gameObject.GetComponent<Camera>().backgroundColor = new Color(0.07843138f, 0.1023529f, 0.2180392f, 1f);
                                GameObject.Find("PixelCameraParent").transform.Find("Pixel Camera").gameObject.GetComponent<Camera>().farClipPlane = 325f - getClippingPlaneQualityAdjustment();
                                GameObject.Find("PixelCameraParent").transform.Find("Pixel Camera").gameObject.GetComponent<Camera>().backgroundColor = new Color(0.0784f, 0.1024f, 0.058f, 1);
                                GameObject.Find("DungeonFloor").transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.mainTexture = (Resources.Load("art/generictexture3d/roughrock/Rough_rock_003_COLOR") as Texture2D);
                                GameObject.Find("DungeonFloor").transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.color = new Color(0.25f, 0.25f, 0.25f);
                                GameObject.Find("Player").transform.Find("Directional Light").gameObject.SetActive(true);
                                GameObject.Find("lanterns").transform.position = new Vector3(0, 0, 0);
                                Singleton<FirstPersonController>.Instance.footstepSound = FirstPersonController.FootstepSound.Stone;
                                GameObject.Find("GameTable").transform.Find("light").gameObject.SetActive(true);
                            }
                            else if (RunState.Run.regionTier == 3)
                            {
                                Singleton<FirstPersonController>.Instance.GetComponentInChildren<Camera>().farClipPlane = 175 - (getClippingPlaneQualityAdjustment() / 2);
                                Singleton<FirstPersonController>.Instance.GetComponentInChildren<Camera>().backgroundColor = new Color(0f, 0f, 0f, 1f);
                                GameObject.Find("DungeonFloor").transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.color = new Color(0.6f, 0.6f, 0.8f);
                                GameObject.Find("DungeonFloor").transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.mainTexture = (Resources.Load("art/assets3d/cabin/floor/woodenFloor_albedo") as Texture2D);
                                GameObject.Find("Player").transform.Find("Directional Light").gameObject.SetActive(true);
                                Singleton<FirstPersonController>.Instance.footstepSound = FirstPersonController.FootstepSound.Wood;
                                GameObject.Find("GameTable").transform.Find("light").gameObject.SetActive(true);
                            }
                        }
                        yield return new WaitForSeconds(0.01f);
                    }
                    break;
                case "blackout":
                    for (int i = 0; i < 101; i++)
                    {
                        float modify = 0.03f * i;
                        Singleton<UIManager>.Instance.Effects.GetEffect<ScreenColorEffect>().SetColor(GameColors.Instance.nearBlack);
                        Singleton<UIManager>.Instance.Effects.GetEffect<ScreenColorEffect>().SetIntensity(modify, float.MaxValue);
                        float posModify = config.isometricMode ? modify * 10 : modify;
                        GameObject.Find("Player").transform.position = new Vector3(GameObject.Find("Player").transform.position.x, 9.5f - posModify, GameObject.Find("Player").transform.position.z);
                        if (i == 50)
                        {
                            GameObject.Find("walls").transform.position = new Vector3(0, -90, 9);
                            AudioController.Instance.FadeOutLoop(0.75f, Array.Empty<int>());
                            GameObject.Find("PixelCameraParent").transform.Find("Pixel Camera").gameObject.GetComponent<Camera>().backgroundColor = new Color(0, 0, 0, 1);
                            GameObject.Find("PixelCameraParent").transform.Find("Pixel Camera").gameObject.GetComponent<Camera>().farClipPlane = 140;
                            GameObject.Find("DungeonFloor").transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.color = new Color(0, 0, 0.25f);
                            GameObject.Find("DungeonFloor").transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.mainTexture = (Tools.getImage("sandtexture.png"));
                            GameObject.Find("GameTable").transform.Find("tbPillar").Find("tableCloth").gameObject.SetActive(false);
                            GameObject.Find("GameTable").transform.Find("tbPillar").Find("Anim").gameObject.SetActive(false);
                            Singleton<FirstPersonController>.Instance.footstepSound = FirstPersonController.FootstepSound.Grass;
                            if (RunState.Run.regionTier == 1)
                            {
                                GameObject.Find("Player").transform.Find("bgStarParent").gameObject.SetActive(false);
                                GameObject.Find("DungeonFloor").transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.shaderKeywords = new string[0];
                            }
                            else if (RunState.Run.regionTier == 2)
                            {
                                GameObject.Find("lanterns").transform.position = new Vector3(0, 100, 0);
                            }
                        }
                        yield return new WaitForSeconds(0.01f);
                    }
                    break;
                case "unspin":
                    for (int i = 0; i < 11; i++)
                    {
                        if (!config.isometricMode)
                        {
                            switch (Singleton<FirstPersonController>.Instance.LookDirection)
                            {
                                case LookDirection.North:
                                    Singleton<FirstPersonController>.Instance.LookAtDirection(LookDirection.East);
                                    break;
                                case LookDirection.East:
                                    Singleton<FirstPersonController>.Instance.LookAtDirection(LookDirection.South);
                                    break;
                                case LookDirection.South:
                                    Singleton<FirstPersonController>.Instance.LookAtDirection(LookDirection.West);
                                    break;
                                case LookDirection.West:
                                    Singleton<FirstPersonController>.Instance.LookAtDirection(LookDirection.North);
                                    break;
                            }
                        }
                        float modify = 0.1f * i;
                        GameObject.Find("Player").transform.position = new Vector3(GameObject.Find("Player").transform.position.x, 9.5f - modify, GameObject.Find("Player").transform.position.z);
                        Singleton<UIManager>.Instance.Effects.GetEffect<ScreenColorEffect>().SetColor(GameColors.Instance.nearBlack);
                        Singleton<UIManager>.Instance.Effects.GetEffect<ScreenColorEffect>().SetIntensity(modify, float.MaxValue);
                        yield return new WaitForSeconds(0.385f - modify);
                    }
                    break;
            }
	    Singleton<FirstPersonController>.Instance.gameObject.GetComponent<NodeFootstepSound>().FootstepSound = Singleton<FirstPersonController>.Instance.footstepSound;
            Singleton<FirstPersonController>.Instance.currentZone = GameObject.Find(location).GetComponent<NavigationZone3D>();
            GameObject.Find("Player").transform.position = new Vector3(GameObject.Find(location).transform.position.x, 9.5f, GameObject.Find(location).transform.position.z);
            switch (transition)
            {
                case "spin":
                    SaveManager.SaveToFile();
                    /*
					for (int i = 0; i < 11; i++)
					{
						switch (Singleton<FirstPersonController>.Instance.LookDirection)
						{
							case LookDirection.North:
								Singleton<FirstPersonController>.Instance.LookAtDirection(LookDirection.West);
								break;
							case LookDirection.West:
								Singleton<FirstPersonController>.Instance.LookAtDirection(LookDirection.South);
								break;
							case LookDirection.South:
								Singleton<FirstPersonController>.Instance.LookAtDirection(LookDirection.East);
								break;
							case LookDirection.East:
								Singleton<FirstPersonController>.Instance.LookAtDirection(LookDirection.North);
								break;
						}
						float modify = 0.1f * i;
						GameObject.Find("Player").transform.position = new Vector3(GameObject.Find("Player").transform.position.x, 10.5f - modify, GameObject.Find("Player").transform.position.z);
						Singleton<UIManager>.Instance.Effects.GetEffect<ScreenColorEffect>().SetColor(GameColors.Instance.brightNearWhite);
						Singleton<UIManager>.Instance.Effects.GetEffect<ScreenColorEffect>().SetIntensity(1 - modify, float.MaxValue);
						yield return new WaitForSeconds(0.085f + modify / 3);
						Singleton<FirstPersonController>.Instance.enabled = true;
					*/
                    break;
                case "whiteout":
                    for (int i = 0; i < 101; i++)
                    {
                        float modify = 0.01f * i;
                        Singleton<UIManager>.Instance.Effects.GetEffect<ScreenColorEffect>().SetColor(GameColors.Instance.brightNearWhite);
                        Singleton<UIManager>.Instance.Effects.GetEffect<ScreenColorEffect>().SetIntensity(1 - modify, float.MaxValue);
                        yield return new WaitForSeconds(0.01f);
                    }
                    break;
                case "blackout":
                    if (config.isometricMode) { GameObject.Find("WallFigure").transform.Find("VisibleParent").Find("Header").Find("IconSprite").gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0f); }
                    for (int i = 0; i < 101; i++)
                    {
                        float modify = 0.01f * i;
                        Singleton<UIManager>.Instance.Effects.GetEffect<ScreenColorEffect>().SetColor(GameColors.Instance.nearBlack);
                        Singleton<UIManager>.Instance.Effects.GetEffect<ScreenColorEffect>().SetIntensity(1 - modify, float.MaxValue);
                        GameObject.Find("Player").transform.position = new Vector3(GameObject.Find("Player").transform.position.x, 10.5f - modify, GameObject.Find("Player").transform.position.z);
                        yield return new WaitForSeconds(0.01f);
                    }
                    break;
                case "unspin":
                    for (int i = 0; i < 11; i++)
                    {
                        if (!config.isometricMode)
                        {
                            switch (Singleton<FirstPersonController>.Instance.LookDirection)
                            {
                                case LookDirection.North:
                                    Singleton<FirstPersonController>.Instance.LookAtDirection(LookDirection.West);
                                    break;
                                case LookDirection.West:
                                    Singleton<FirstPersonController>.Instance.LookAtDirection(LookDirection.South);
                                    break;
                                case LookDirection.South:
                                    Singleton<FirstPersonController>.Instance.LookAtDirection(LookDirection.East);
                                    break;
                                case LookDirection.East:
                                    Singleton<FirstPersonController>.Instance.LookAtDirection(LookDirection.North);
                                    break;
                            }
                        }
                        float modify = 0.1f * i;
                        GameObject.Find("Player").transform.position = new Vector3(GameObject.Find("Player").transform.position.x, 10.5f - modify, GameObject.Find("Player").transform.position.z);
                        Singleton<UIManager>.Instance.Effects.GetEffect<ScreenColorEffect>().SetColor(GameColors.Instance.nearBlack);
                        Singleton<UIManager>.Instance.Effects.GetEffect<ScreenColorEffect>().SetIntensity(1 - modify, float.MaxValue);
                        yield return new WaitForSeconds(0.085f + modify / 3);
                        Singleton<FirstPersonController>.Instance.enabled = true;
                    }
                    break;
            }
            yield return new WaitForSeconds(0.2f);
            GameObject.Find("Player").transform.position = new Vector3(GameObject.Find(location).transform.position.x, 9.5f, GameObject.Find(location).transform.position.z);
            Singleton<FirstPersonController>.Instance.enabled = false;
            if (!config.isometricMode)
            {
                if (transition != "spin")
                {
                    Singleton<FirstPersonController>.Instance.LookAtDirection(LookDirection.East);
                }
                else
                {
                    Singleton<FirstPersonController>.Instance.LookAtDirection(LookDirection.West);
                }
            }
            Singleton<FirstPersonController>.Instance.enabled = true;
            yield break;
        }

        public static IEnumerator reflectionRotate(GameObject reflection)
        {
            yield return new WaitForSeconds(0.15f);
            if (GameObject.Find("Player").transform.Find("figure").transform.rotation.eulerAngles.y == 270 || GameObject.Find("Player").transform.Find("figure").transform.rotation.eulerAngles.y == 90)
            {
                Tween.Rotation(reflection.transform, new Vector3(0, GameObject.Find("Player").transform.Find("figure").transform.rotation.eulerAngles.y + 180, 0), 0.15f, 0);
            }
            else
            {
                Tween.Rotation(reflection.transform, new Vector3(0, GameObject.Find("Player").transform.Find("figure").transform.rotation.eulerAngles.y, 0), 0.15f, 0);
            }
            yield break;
        }


        public static IEnumerator startHammer()
        {
            yield return new WaitForSeconds(2f);
            if (!SavedVars.LearnedMechanics.Contains("liferace;") && !SaveManager.saveFile.ascensionActive)
            { yield return new WaitForSeconds(3f); }
            GameObject.Find("WizardBattleDuelDisk").transform.Find("hammerStuff").gameObject.SetActive(true);
            GameObject.Find("hammerStuff").GetComponent<SineWaveMovement>().originalPosition = new Vector3(3.74f, 0.5f, 5.1599f);
            GameObject.Find("hammerStuff").GetComponent<SineWaveMovement>().speed = 2;
            GameObject.Find("hammerStuff").GetComponent<SineWaveMovement>().yMagnitude = 0.15f;
            GameObject.Find("hammerStuff").GetComponent<SineWaveMovement>().enabled = true;
            GameObject.Find("hammerStuff").GetComponent<SineWaveMovement>().Start();
            for (int i = 0; i < GameObject.Find("hammerStuff").transform.childCount; i++)
            {
                if (GameObject.Find("hammerStuff").transform.GetChild(i).name == "ConsumableSlot")
                {
                    GameObject.Find("hammerStuff").transform.GetChild(i).gameObject.SetActive(false);

                }

            }
            yield break;
        }

        public static void setTableClothColor(Color color)
        {
            GameObject tableclothObj = GameObject.Find("tableCloth");

            tableclothObj.transform.GetChild(0).gameObject.GetComponent<MeshRenderer>().material.color = color;
            tableclothObj.transform.GetChild(0).gameObject.GetComponent<MeshRenderer>().materials[1].color = color;
        }



        public static IEnumerator SpinThisMan(GameObject who, float rotation)
        {
            float startRot = rotation;
            float startY = who.transform.position.y;
            for (int i = 0; i < 21; i++)
            {
                rotation += 90;
                if (rotation >= 360)
                {
                    rotation = 0;
                }
                Tween.LocalRotation(who.transform, Quaternion.Euler(0, rotation, 0), 0.2f, 0f);
                float modify = 0.1f * i;
                who.transform.position = new Vector3(who.transform.position.x, startY + modify, who.transform.position.z);
                yield return new WaitForSeconds(0.285f - modify);
            }
            Tween.LocalRotation(who.transform, Quaternion.Euler(0, startRot, 0), 0.2f, 0f);
            Tween.Position(who.transform, new Vector3(who.transform.position.x, 50, who.transform.position.z), 0.5f, 0.25f);
            Tween.Position(who.transform, new Vector3(0, -20, 0), 0.01f, 0.95f);
        }

        public static IEnumerator leshyCardGetSequence()
        {
            Singleton<FirstPersonController>.Instance.enabled = false;
            yield return new WaitForSeconds(0.75f);
            if (Singleton<ViewManager>.Instance.CurrentView == View.Candles)
            {
                yield break;
            }
            Singleton<FirstPersonController>.Instance.enabled = false;
            SavedVars.LearnedMechanics += "druid;";
            GameObject gameObject = GameObject.Instantiate<GameObject>(Singleton<SelectableCardArray>.Instance.selectableCardPrefab);
            gameObject.transform.SetParent(GameObject.Find("GameTable").transform);
            SelectableCard component = gameObject.GetComponent<SelectableCard>();
            component.SetInfo(CardLoader.GetCardByName("mag_druid"));
            //component.Initialize(component.Info, new Action<SelectableCard>(Singleton<SelectableCardArray>.Instance.OnCardSelected), null, false, new Action<SelectableCard>(Singleton<SelectableCardArray>.Instance.OnCardInspected));
            component.SetEnabled(false);
            Singleton<SelectableCardArray>.Instance.displayedCards.Add(component);
            Singleton<SelectableCardArray>.Instance.TweenInCard(component.transform, new Vector3(0, 56.5f, 2.5f), 0, false);
            component.gameObject.transform.rotation = Quaternion.Euler(8.5f, 180, 0);
            component.Anim.PlayQuickRiffleSound();
            component.SetCardback(Tools.getImage("magcardback.png"));
            //component.Initialize(component.Info, new Action<SelectableCard>(this.pickUpEdaxio), null, false, null);
            yield return new WaitForSeconds(Time.deltaTime);
            component.GetComponent<Collider>().enabled = true;
            yield return new WaitForSeconds(Time.deltaTime * 0f);
            yield return new WaitForSeconds(Time.deltaTime);
            Singleton<FirstPersonController>.Instance.enabled = false;
            Tween.LocalPosition(component.gameObject.transform, new Vector3(0, 36.5f, 2.5f), 0.75f, 0);
            yield return new WaitForSeconds(0.8f);
            Singleton<FirstPersonController>.Instance.enabled = false;
            component.gameObject.AddComponent<SineWaveMovement>();
            component.gameObject.GetComponent<SineWaveMovement>().originalPosition = new Vector3(0, 35.5f, 2.5f);
            component.gameObject.GetComponent<SineWaveMovement>().speed = 0.7f;
            component.gameObject.GetComponent<SineWaveMovement>().yMagnitude = 0.5f;
            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Look at what you've unleashed..", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Was it truly worth finding?", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
            RunState.Run.playerDeck.AddCard(component.Info);
            SaveManager.SaveToFile();
            Singleton<FirstPersonController>.Instance.enabled = true;
            yield return new WaitForSeconds(0.25f);
            component.gameObject.GetComponent<SineWaveMovement>().enabled = false;
            component.ExitBoard(0.75f, Vector3.zero);
            yield return new WaitForSeconds(0.8f);
            GameObject.Find("GameEnvironment").transform.Find("towerWall3(Clone)").gameObject.SetActive(true);
            GameObject.Find("GameTable").transform.position = new Vector3(0, -50, 0);
            yield break;
        }

        public static IEnumerator getMonocleSequence()
        {
            if (!SavedVars.LearnedMechanics.Contains("monoclemove;"))
            {
                SavedVars.LearnedMechanics += "monoclemove;";
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Looking for something?", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("I'm afraid the object you seek has been.. [c:g1]relocated[c:]..", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                SaveManager.SaveToFile();
            }
            yield break;
        }

        public static IEnumerator dummyWinSequence()
        {
            Singleton<FirstPersonController>.Instance.enabled = false;
            yield return new WaitForSeconds(1f);
            Singleton<FirstPersonController>.Instance.enabled = false;
            if (Singleton<ViewManager>.Instance.CurrentView == View.Candles) { yield break; }
            Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, true);
            Singleton<FirstPersonController>.Instance.enabled = false;
            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("The dummy's hinges creak back into position, and it returns to it's lifeless stare.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
            Singleton<FirstPersonController>.Instance.enabled = false;
            Tween.Position(GameObject.Find("Monocle").transform, new Vector3(81f, 16.65f, -45.8f), 0.5f, 0);
            yield return new WaitForSeconds(0.4f);
            GameObject.Find("ScreenEffects").transform.Find("WizardEyeEffect").gameObject.SetActive(true);
            Singleton<UIManager>.Instance.Effects.GetEffect<WizardEyeEffect>().SetIntensity(1f, 0f);
            RunState.Run.eyeState = EyeballState.Wizard;
            yield return new WaitForSeconds(0.2f);
            GameObject.Destroy(GameObject.Find("Monocle"));
            Singleton<FirstPersonController>.Instance.enabled = true;
            SaveManager.SaveToFile();
            yield break;
        }

        public static IEnumerator dummyFightSequence()
        {
            Singleton<FirstPersonController>.Instance.enabled = false;
            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("The dummy stares lifelessly back at you.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
            yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Then, suddenly it springs to motion!", -1.5f, 0.5f, Emotion.Anger, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
            GameObject.Find("x4 y1 dummy").transform.localRotation = Quaternion.Euler(270.9999f, 180f, 180);
            Tween.LocalRotation(GameObject.Find("x4 y1 dummy").transform, Quaternion.Euler(290, 180, 180), 0.2f, 0);
            Tween.LocalRotation(GameObject.Find("x4 y1 dummy").transform, Quaternion.Euler(270.9999f, 180f, 180), 0.2f, 0.2f);
            Tween.LocalPosition(GameObject.Find("x4 y1 dummy").transform, new Vector3(80, 3.2f, -20), 0.2f, 0.2f);
            Tween.LocalScale(GameObject.Find("x4 y1 dummy").transform, new Vector3(400, 400, 400), 0.2f, 0.2f);
            setupStuff.setupBattle(Singleton<MagnificusGameFlowManager>.Instance, false);

            CardBattleNodeData cardBattleNodeData = new CardBattleNodeData();

            cardBattleNodeData.blueprint = ScriptableObject.CreateInstance<MagnificusMod.BossBlueprints.DummyBlueprint>();

            GameObject.Find("Player").GetComponentInChildren<ViewManager>().SwitchToView(View.FirstPerson, true, false);
            Singleton<MagnificusGameFlowManager>.Instance.StartCoroutine(Singleton<MagnificusGameFlowManager>.Instance.TransitionTo(GameState.CardBattle, cardBattleNodeData, true, true));
            yield return new WaitForSeconds(0.35f);
            GameObject.Find("Player").GetComponentInChildren<ViewManager>().SwitchToView(View.Default, false, false);
            yield break;
        }


        public static IEnumerator refreshLifePaintingAnim(SelectableCard card)
        {
            yield return new WaitForSeconds(2.9f);
            AudioController.Instance.PlaySound2D("magnificus_brush_splatter_color", MixerGroup.None, 0.5f, 0f, null, null, null, null, false);
            RunState.Run.playerLives = 3;
            GameObject.Find("LifePainting").transform.Find("Frame").Find("CanvasQuad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Tools.getImage("lifepainting" + RunState.Run.playerLives + ".png");
            yield return new WaitForSeconds(1.8f);
            Singleton<RareCardChoicesSequencer>.Instance.chosenReward = card;
            yield break;
        }

        //finale fixes

        public static IEnumerator spellBookTutorial()
        {
            if (!SavedVars.LearnedMechanics.Contains("spellbook"))
            {
                Singleton<ViewController>.Instance.LockState = ViewLockState.Locked;
		yield return new WaitForSeconds(0.5f);
                Singleton<ViewManager>.Instance.SwitchToView(View.Consumables, false, true);
                Singleton<SpellPile>.Instance.initializing = true;
                SavedVars.LearnedMechanics += "spellbook;";
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Hmm?", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Are you wondering what this book is for?", -2.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("That is your [c:g1]spell book[c:]. You may use it to draw one of your [c:g3]spell cards[c:].", -2.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("But only [c:g1]one[c:] per turn..", -2.5f, 0.15f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
                Singleton<SpellPile>.Instance.initializing = false;
                Singleton<ViewManager>.Instance.SwitchToView(View.WizardBattleUnits, false, false);
                Singleton<ViewController>.Instance.LockState = ViewLockState.Unlocked;
            }
            yield break;
        }


        public class StartGameMagnificus
        {
            public static IEnumerator GetIn()
            {
                yield return new WaitForSeconds(0.85f);
                LoadingScreenManager.LoadScene("finale_magnificus");
                Time.timeScale = 1f;
                FrameLoopManager.Instance.SetIterationDisabled(false);
                RunState.Run.maxPlayerLives = 3;
                RunState.Run.playerLives = 3;
                SaveManager.SaveToFile();
                yield break;
            }
        }

        public static IEnumerator WaitThenDestroy(GameObject whotokill, float wait)
        {
            yield return new WaitForSeconds(wait);
            GameObject.Destroy(whotokill);
            yield break;
        }

        public static IEnumerator WaitThenDisable(GameObject whotodenable, float wait, bool denable = false)
        {
            yield return new WaitForSeconds(wait);
            try
            {
                whotodenable.SetActive(denable);
            }
            catch { }
            yield break;
        }

        public static IEnumerator WaitThenEnablePlayer(float wait)
        {
            if (config.isometricMode == false) { Singleton<FirstPersonController>.Instance.LookAtDirection(Generation.lastView, false); Generation.lastView = LookDirection.North; }
            yield return new WaitForSeconds(wait);
            if (Singleton<ViewManager>.Instance.CurrentView != View.Candles)
            {
                GameObject.Find("Player").GetComponentInChildren<ViewManager>().CurrentView = View.FirstPerson;
                if (!config.isometricMode)
                {
                    float x = GameObject.Find("PixelCameraParent").transform.position.x;
                    float z = GameObject.Find("PixelCameraParent").transform.position.z;
                    GameObject.Find("PixelCameraParent").transform.position = new Vector3(x, 16.5f, z);
                    Tween.Position(GameObject.Find("PixelCameraParent").transform, new Vector3(x, 16.5f, z), 0f, 0f, null, Tween.LoopType.None, null, null, true);
                }
                Tween.FieldOfView(GameObject.Find("PixelCameraParent").transform.Find("Pixel Camera").gameObject.GetComponent<Camera>(), 65f, 0.05f, 0);
                GameObject.Find("Player").GetComponentInChildren<FirstPersonController>().enabled = true;
                GameObject.Find("Player").GetComponentInChildren<ViewController>().allowedViews = new List<View>();
            }
            yield break;
        }

        public static IEnumerator LifeManagerStuff(int damage, bool toPlayer)
        {
            Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, false);
            if (SaveManager.saveFile.ascensionActive && MagnificusMod.Generation.challenges.Contains("ShieldedMox") && !toPlayer && damage > 4)
            {
                ChallengeActivationUI.TryShowActivation(KayceeFixes.ChallengeManagement.ShieldedMox);
                damage = 4;
            }
            for (int i = 0; i < damage; i++)
            {
                if (toPlayer)
                {
                    Singleton<MagnificusLifeManager>.Instance.playerLife--;
                }
                else
                {
                    Singleton<MagnificusLifeManager>.Instance.opponentLife--;
                }
                (toPlayer ? Singleton<MagnificusLifeManager>.Instance.playerLifeCounter : Singleton<MagnificusLifeManager>.Instance.opponentLifeCounter).ShowValue(toPlayer ? Singleton<MagnificusLifeManager>.Instance.playerLife : Singleton<MagnificusLifeManager>.Instance.opponentLife, false);
                float wait = 0.12f;
                if (damage >= 4) { wait = 0.08f; }
                yield return new WaitForSeconds(wait);
            }
            yield break;
        }


        public static IEnumerator FlashCard(GameObject card, float wait, GemType color = GemType.Orange, bool mana = true)
        {
            yield return new WaitForSeconds(wait);
            if (card == null) { yield break; }
            if (card.GetComponent<Card>() == null)
            {
                card = card.transform.parent.GetChild(6).gameObject;
            }

            if (card != null)
            {
                AudioController.Instance.PlaySound3D("wizard_cast", MixerGroup.TableObjectsSFX, card.transform.position, 0.25f, 0f, new AudioParams.Pitch(AudioParams.Pitch.Variation.Medium), null, new AudioParams.Randomization(noRepeating: false)).spatialBlend = 0.05f;

                Color flashcolor = new Color(1, 1, 1);
                switch (color)
                {
                    case GemType.Orange:
                        if (mana)
                        {
                            flashcolor = new Color(0.392f, 0.0156f, 0.549f, 0.5f);
                            break;
                        }
                        flashcolor = new Color(1, 0.572f, 0.149f, 0.5f);
                        break;
                    case GemType.Green:
                        flashcolor = new Color(0.643f, 0.8f, 0.345f, 0.5f);
                        break;
                    case GemType.Blue:
                        flashcolor = new Color(0, 0.619f, 0.462f, 0.5f);
                        break;
                }
                card.transform.Find("RenderStatsLayer").Find("Quad").gameObject.SetActive(true);
                card.transform.Find("RenderStatsLayer").Find("Quad").GetComponent<MeshRenderer>().material.color = flashcolor;
                yield return new WaitForSeconds(0.25f);
                card.transform.Find("RenderStatsLayer").Find("Quad").gameObject.SetActive(false);//0.9333 0.9569 0.7765 1
                card.transform.Find("RenderStatsLayer").Find("Quad").GetComponent<MeshRenderer>().material.color = new Color(0.9333f, 0.9569f, 0.7765f, 1f);
            }
            yield break;
        }




        public static IEnumerator SummonGoodCard(WizardBattlePortraitSlot instance, PlayableCard card, GameObject cardModel2, bool queuedCardSummon)
        {
            instance.transform.localPosition = new Vector3(instance.transform.localPosition.x, -15, 0);
            instance.transform.Find("Border").localPosition = new Vector3(instance.transform.Find("Border").localPosition.x, 15, -0.205f);
            if (queuedCardSummon)
            {
                instance.queueCard.ClearAppearanceBehaviours();
                instance.queueCardParent.transform.localPosition = new Vector3(instance.queueCardParent.localPosition.x, 22.02f, instance.queueCardParent.localPosition.z);
                if (card.Info.name != "Starvation")
                {
                    instance.queueCardAnim.Play("summon", 0, 0f);
                }
                yield return new WaitForSeconds(0.6f);
                yield return new WaitForSeconds(0.001f);
                instance.gameObject.transform.GetChild(6).position = new Vector3(0, -100, 0);
            }
            if (!card.HasTrait(Trait.Giant))
            {
                cardModel2.transform.localPosition = new Vector3(0, 15f, 0);
                cardModel2.transform.localScale = new Vector3(5, 5, 5.6f);
            }
            else
            {
                cardModel2.transform.localPosition = new Vector3(12.1f, 25f, 8.5f);
                cardModel2.transform.localScale = new Vector3(20f, 17, 5.6f);
            }
            cardModel2.AddComponent<WizardBattle3DPortrait>();
            if (card.Info.HasSpecialAbility(MagnificusMod.Plugin.CustomPortrait))
            {
                cardModel2.AddComponent<MagnificusMod.SpecialAbilities.CustomPortraited>();
            }
            if (card.Info.HasSpecialAbility(MagnificusMod.Plugin.DeathCardPortrait))
            {
                cardModel2.AddComponent<MagnificusMod.SpecialAbilities.MagDeathCard>();
            }
            cardModel2.name = card.Info.displayedName + " Portrait";
            cardModel2.AddComponent<MagnificusMod.DisplayedStats>();

            if (queuedCardSummon)
            {
                Tween.LocalPosition(cardModel2.transform, new Vector3(0, 19.435f, -0.9f), 0.25f, 0);
                Tween.LocalRotation(cardModel2.transform, Quaternion.Euler(61, 0, 0), 0.25f, 0);
                yield return new WaitForSeconds(0.3f);
                instance.queueCardParent.gameObject.SetActive(false);

            }
            else if (!card.OpponentCard)//1.435 0.9924
            {
                Tween.LocalPosition(cardModel2.transform, new Vector3(0, 16.435f, -0.2076f), 0.25f, 0);
                Tween.LocalRotation(cardModel2.transform, Quaternion.Euler(71, 180, 0), 0.25f, 0);
                yield return new WaitForSeconds(0.25f);
            }
            else if (!card.OriginatedFromQueue)
            {
                if (!card.HasTrait(Trait.Giant))
                {
                    Tween.LocalPosition(cardModel2.transform, new Vector3(0, 19.435f, -0.9f), 0.25f, 0);
                }
                else
                {
                    Tween.LocalPosition(cardModel2.transform, new Vector3(12.1f, 7.715f, 8.5f), 0.25f, 0);
                }
                Tween.LocalRotation(cardModel2.transform, Quaternion.Euler(61, 0, 0), 0.5f, 0);
                yield return new WaitForSeconds(0.25f);
            }
            card.gameObject.transform.localRotation = Quaternion.Euler(90, 0, 0);



            instance.transform.localPosition = new Vector3(instance.transform.localPosition.x, 0, 0);
            instance.transform.Find("Border").localPosition = new Vector3(instance.transform.Find("Border").localPosition.x, 0, -0.205f);
            if (!card.OpponentCard)
            {
                cardModel2.transform.localPosition = new Vector3(0, 1.435f, -0.2076f);
            }
            else
            {
                instance.queueCardParent.transform.localPosition = new Vector3(instance.queueCardParent.localPosition.x, 7.02f, instance.queueCardParent.localPosition.z);
                instance.queueCard.gameObject.SetActive(true);
                cardModel2.transform.localPosition = (!card.HasTrait(Trait.Giant)) ? new Vector3(0, 4.435f, -0.9f) : new Vector3(12.1f, 7.715f, 8.5f);
            }

            if (card.HasAbility(Ability.Flying))
            {
                Vector3 flight = cardModel2.transform.position;
                flight.y += (0.75f + ((RunState.Run.regionTier == 4) ? 0.15f : 0f));
                Tween.Position(cardModel2.transform, flight, 0.65f, 0);
                Tween.Rotation(cardModel2.transform, Quaternion.Euler((!card.OpponentCard) ? (RunState.Run.regionTier != 4 ? 45 : 65) : 41, 0, 0), 0.35f, 0);
                yield return new WaitForSeconds(0.35f);
                cardModel2.AddComponent<SineWaveMovement>();
                cardModel2.GetComponent<SineWaveMovement>().originalPosition = cardModel2.transform.localPosition;
                cardModel2.GetComponent<SineWaveMovement>().speed = 1.5f;
                cardModel2.GetComponent<SineWaveMovement>().yMagnitude = 0.46f;

            }
            cardModel2.GetComponent<Card>().RenderCard();
            yield break;
        }



        public static IEnumerator WizardDeathAnim(GameObject model)
        {
            yield return new WaitForSeconds(0.51f);
            for (int i = 5; i < model.transform.parent.childCount; i++)
            {
                if (model.transform.parent.GetChild(i).gameObject.GetComponent<Card>() != null)
                {
                    model = model.transform.parent.GetChild(i).gameObject;

                }
            }
            model.transform.Find("RenderStatsLayer").Find("Quad").gameObject.SetActive(true);
            model.transform.Find("RenderStatsLayer").Find("Quad").GetComponent<MeshRenderer>().material.color = new Color(0.9333f, 0.9569f, 0.7765f, 1f);
            Tween.LocalPosition(model.transform, new Vector3(0, 8, 0.9924f), 0.15f, 0);
            Tween.LocalScale(model.transform.Find("RenderStatsLayer"), new Vector3(0.835f, 1.3f, 0.4378f), 0.15f, 0, null, Tween.LoopType.None, new Action(delegate
            {
                if (!config.oldCardDesigns) model.transform.Find("RenderStatsLayer").Find("cardFrame").gameObject.SetActive(false);
            })
                );
            //yield return new WaitForSeconds(0.4f);
            //GameObject.Destroy(model.gameObject);
            yield break;
        }


        public static IEnumerator currencyTutorial()
        {
            if (!SavedVars.LearnedMechanics.Contains("overkill") && !SaveManager.saveFile.ascensionActive)
            {
                SavedVars.LearnedMechanics += "overkill;";
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("With a blaze of Magick, you end the battle. You managed to deal more damage than needed.", -1.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("The excess Magick you cast turns into [c:g3] Crystals. [c:] You may spend them at any meek store you happen to find.", -2.5f, 0.5f, Emotion.Neutral, TextDisplayer.LetterAnimation.Jitter, DialogueEvent.Speaker.Single, null, true);
            }
            yield break;
        }

        public static int getClippingPlaneQualityAdjustment(int qualityOverride = -5)
        {
            int quality = QualitySettings.GetQualityLevel();
            if (qualityOverride > -5)
                quality = qualityOverride;
            quality -= 2;
            if (quality < 0)
                quality *= -1;
            quality *= 50;
            return quality;
        }
    }
}
