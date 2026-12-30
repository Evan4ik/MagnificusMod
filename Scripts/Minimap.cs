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
    public class Minimap
    {

	public static void CreateMiniMap(bool wIcons = false) 
        {
	    Generation.exploredRooms = SavedVars.ExploredRooms;
            SavedVars.HasMap = true;
            Generation.minimap = true;
	    if (GameObject.Find("MapParent") != null) { GameObject.DestroyImmediate(GameObject.Find("MapParent")); }
            if (wIcons)
            {
                SavedVars.HasMapIcons = true;
            }
            GameObject mapParent = GameObject.Instantiate(GameObject.Find("ChallengeActivationUI"));
            mapParent.transform.SetParent(GameObject.Find("PerspectiveUICamera").transform);
            GameObject.Destroy(mapParent.GetComponentByName("DiskCardGame.ChallengeActivationUI"));
            mapParent.name = "MapParent";
	    mapParent.transform.position = new Vector3(0f, 0f, 1.002f);
            GameObject mapNode = GameObject.Find("MapParent").transform.Find("VisibleParent").gameObject;
            mapNode.SetActive(true);
            mapNode.transform.Find("Header").gameObject.layer = 5;
            mapNode.transform.Find("Header").Find("IconSprite").gameObject.layer = 5;
            mapNode.transform.Find("Header").Find("IconSprite").Find("Back").gameObject.SetActive(false);
            mapNode.transform.Find("Header").Find("IconSprite").Find("Activated").gameObject.SetActive(false);
            mapNode.transform.Find("Header").Find("IconSprite").gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.5f);
            mapNode.transform.Find("Header").Find("IconSprite").gameObject.GetComponent<SpriteRenderer>().sprite = WallTextures.minimapNode;
            mapNode.transform.Find("Header").Find("IconSprite").localScale = new Vector3(0.0215f, 0.0215f, 0.1f);
            mapNode.transform.Find("Header").Find("IconSprite").localPosition = new Vector3(1.66f, -0.835f, 0);
	    GameObject.DestroyImmediate(mapNode.transform.Find("Header").gameObject.GetComponent<ViewportRelativePosition>());

	    /*mapParent.AddComponent<UnityEngine.UI.CanvasScaler>();
	    mapParent.GetComponent<UnityEngine.UI.CanvasScaler>().uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
	    mapParent.GetComponent<UnityEngine.UI.CanvasScaler>().referenceResolution = new Vector2(1920f, 1080f);
	    mapParent.GetComponent<UnityEngine.UI.CanvasScaler>().screenMatchMode = UnityEngine.UI.CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
	    mapParent.GetComponent<UnityEngine.UI.CanvasScaler>().matchWidthOrHeight = 0.5f; // balance width and height
	    if (mapParent.GetComponent<UnityEngine.Canvas>() == null)
		mapParent.AddComponent<UnityEngine.Canvas>();
		mapParent.GetComponent<UnityEngine.Canvas>().worldCamera = GameObject.Find("PerspectiveUICamera").GetComponent<Camera>();*/


            GameObject.DestroyImmediate(mapNode.transform.Find("Header").Find("IconSprite").gameObject.GetComponentByName("DiskCardGame.AscensionIconBlinkEffect"));
            //mapNode.transform.Find("Header").gameObject.AddComponent<UnityEngine.UI.CanvasScaler>();
            //mapNode.transform.Find("Header").gameObject.AddComponent<UnityEngine.Canvas>().worldCamera = GameObject.Find("PerspectiveUiCamera").GetComponent<Camera>();
            mapNode.transform.Find("Header").Find("IconSprite").gameObject.GetComponent<PixelSnapSprite>().enabled = false;
            mapNode.transform.position = new Vector3(0, 0, 0);
            GameObject.DestroyImmediate(mapNode.transform.Find("Footer").gameObject);
            mapNode.name = "mapNodeBase";

            List<List<string>> map = RoomGen.DecompileLayout(MagSave.layout);
	    int nodeAmt = 0;
            for (int y = 0; y < map.Count; y++)
            {
                for (int x = 0; x < map[y].Count; x++)
                {
                    if (map[y][x] == "-" || Utility.IsNullOrWhiteSpace(map[y][x]) || map[y][x] == " ")
			continue;
		    int adjacency = GetRoomAdjacency(x, y);
		    ++nodeAmt;
		    if (adjacency == 0 && map[y][x] != "0")
			continue;
		    CreateMapNode(y, x, map, adjacency, mapNode, wIcons, false);
                }
            }
            string nodeName = Singleton<FirstPersonController>.Instance.currentZone.gameObject.name;
            string[] x1 = nodeName.Split('x');
            string[] x2 = x1[1].Split(' ');
            int xP = int.Parse(x2[0]);
            string[] y2 = x2[1].Split('y');
            int yP = int.Parse(y2[1]);
            xP /= 7;
            yP /= 7;
	    float yPos2 = 0.0305f * yP;
	    float xPos2 = 0.032f  * xP;
            GameObject playerIcon = GameObject.Instantiate(mapNode);
            playerIcon.name = "playerMapNode";
            playerIcon.transform.SetParent(GameObject.Find("MapParent").transform);
            playerIcon.transform.position = new Vector3(0, 0, 1);
	    playerIcon.transform.Find("Header").transform.localPosition = new Vector3(-3.5356f, 1.77f, 0);
            playerIcon.transform.Find("Header").Find("IconSprite").gameObject.GetComponent<SpriteRenderer>().sprite = Tools.getSprite("mapplayer.png");
            playerIcon.transform.Find("Header").Find("IconSprite").localPosition = new Vector3(1.66f + xPos2, -0.835f - yPos2, 0);
            playerIcon.transform.Find("Header").Find("IconSprite").gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 1f);
            playerIcon.transform.localScale = new Vector3(1, 1, 1);

	    UpdateMapResolution((float)GameObject.Find("PerspectiveUICamera").GetComponent<Camera>().pixelWidth, (float)GameObject.Find("PerspectiveUICamera").GetComponent<Camera>().pixelHeight);
	    //if (nodeAmt > 15) { // Small Map
	    //mapParent.transform.position = new Vector3(0, 0, 1.201f);
	    //mapParent.transform.localScale = new Vector3(0.935f, 0.935f, 1f);
	    //playerIcon.transform.position = new Vector3(0, 0, 1.199f);
	    //} else {
		//}


	    /*foreach (Transform node in mapParent.transform) {
		Debug.Log(node.gameObject.name);
		if (node.childCount < 1)
		    continue;
		Debug.Log(node.GetChild(0).gameObject.name);
		foreach (Transform icon in node) {
		    icon.gameObject.GetComponent<ViewportRelativePosition>().offset = new Vector2(0.5f * offsetScale, -0.5f * offsetScale);
		}
		}*/
        }

	public static void UpdateMiniMap(bool doAnimation = false) 
        {
	    if (GameObject.Find("MapParent") == null) {return;}
            GameObject mapNode = GameObject.Find("MapParent").transform.Find("mapNodeBase").gameObject;

            List<List<string>> map = RoomGen.DecompileLayout(MagSave.layout);
            for (int y = 0; y < map.Count; y++)
            {
                for (int x = 0; x < map[y].Count; x++)
                {
                    if (map[y][x] == "-" || Utility.IsNullOrWhiteSpace(map[y][x]) || map[y][x] == " ")
			continue;
		    int adjacency = GetRoomAdjacency(x, y);
		    if (adjacency == 0 && map[y][x] != "0")
			continue;
		    CreateMapNode(y, x, map, adjacency, mapNode, false, doAnimation);
                }
            }
        }

	public static void UpdateMapResolution(float width, float height) {
	    GameObject mapParent = GameObject.Find("MapParent");
	    float referenceAspect = 1920f / 1080f;
	    float currentAspect = width / height;
	    float aspectScale = currentAspect / referenceAspect;
	    float xPos = -0.75f;
	    if (aspectScale < 1)
		xPos = -1.1f;

	    mapParent.transform.position = new Vector3(xPos, 0.425f, 1.002f);
	    GameObject.Find("playerMapNode").transform.position = new Vector3(xPos, 0.425f, 1f);
	}


	private static void CreateMapNode(int y, int x, List<List<string>> map, int adjacency, GameObject mapNode, bool wIcons, bool doAnimation = false)
	{
	    float yPos = 0.0305f * y;
	    float xPos = 0.032f * x;
	    GameObject node = null;
	    bool wasNull = true;
	    string node_name = "mapnode x" + x + " y" + y;
	    if (GameObject.Find(node_name) == null)  {
		node = GameObject.Instantiate(mapNode);
		node.transform.SetParent(GameObject.Find("MapParent").transform);
		node.transform.position = GameObject.Find("MapParent").transform.position;
		node.transform.Find("Header").Find("IconSprite").localPosition = new Vector3(1.66f + xPos, -0.835f - yPos, 0);
		node.transform.Find("Header").transform.localPosition = new Vector3(-3.5356f, 1.77f, 0); // This is required because yes.
		node.name = node_name;
	    } else {
		node = GameObject.Find(node_name);
		if (adjacency == 5)
		    node.transform.Find("Header").Find("IconSprite").gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.5f);
		wasNull = false;
	    }
	    if (x != map[y].Count - 1 && node.transform.Find("xBridge") == null)
	    {
		if (map[y][x + 1] != "-" && !Utility.IsNullOrWhiteSpace(map[y][x + 1]) && map[y][x + 1] != " " && map[y][x] != "e" && (adjacency == 1 || adjacency >= 5))
		{
		    GameObject xBridge = GameObject.Instantiate(node.transform.Find("Header").gameObject);
		    xBridge.name = "xBridge";
		    xBridge.transform.parent = node.transform;
		    xBridge.transform.Find("IconSprite").localScale = new Vector3(0.0035f, 0.005f, 0.1f);
		    xBridge.transform.Find("IconSprite").position = new Vector3(node.transform.Find("Header").Find("IconSprite").transform.position.x + 0.032f, node.transform.Find("Header").Find("IconSprite").transform.position.y, 1);
		    xBridge.transform.Find("IconSprite").gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.5f);
		    if (map[y][x + 1].Contains("bl") && (SavedVars.HasMapIcons || wIcons) || map[y][x].Contains("bl") && (SavedVars.HasMapIcons || wIcons))
		    {
			xBridge.transform.Find("IconSprite").gameObject.GetComponent<SpriteRenderer>().color = new Color(0.5f, 0f, 0f, 1);
		    }
		}
	    }
	    if (y != map.Count - 1 && x < map[y + 1].Count && node.transform.Find("yBridge") == null)
	    {
		if (map[y + 1][x] != "-" && !Utility.IsNullOrWhiteSpace(map[y + 1][x]) && map[y + 1][x] != " " && map[y][x] != "e" && map[y + 1][x] != "e" && map[y + 1][x] != "p0" && (adjacency == 3 || adjacency >= 5))
		{
		    GameObject yBridge = GameObject.Instantiate(node.transform.Find("Header").gameObject);
		    yBridge.name = "yBridge";
		    yBridge.transform.parent = node.transform;
		    yBridge.transform.Find("IconSprite").localScale = new Vector3(0.008f, 0.0025f, 0.1f);
		    yBridge.transform.Find("IconSprite").position = new Vector3(node.transform.Find("Header").Find("IconSprite").transform.position.x - 0.001f, node.transform.Find("Header").Find("IconSprite").transform.position.y - 0.0304f, 1);
		    yBridge.transform.Find("IconSprite").gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.5f);
		    if (map[y + 1][x].Contains("bl") && (SavedVars.HasMapIcons || wIcons) || map[y][x].Contains("bl") && (SavedVars.HasMapIcons || wIcons))
		    {
			yBridge.transform.Find("IconSprite").gameObject.GetComponent<SpriteRenderer>().color = new Color(0.5f, 0f, 0f, 1);
		    }
		}
	    }
	    if (adjacency != 5 && !wasNull)
		return;
	    GameObject mapIcon = null;
	    if (map[y][x] == "0")
	    {
		node.transform.Find("Header").Find("IconSprite").gameObject.GetComponent<SpriteRenderer>().color = new Color(0.75f, 0.75f, 1f, 0.75f);
	    }
	    else if (map[y][x] == "s")
	    {
		node.transform.Find("Header").Find("IconSprite").gameObject.GetComponent<SpriteRenderer>().color = new Color(1, 0.65f, 0, 0.75f);
		if (!wasNull)
		    return;
		SetUpMapIcon(node, mapIcon, "shopIcon", "shop_icon", doAnimation);
	    }
	    else if (map[y][x] == "e")
	    {
		node.transform.Find("Header").Find("IconSprite").gameObject.GetComponent<SpriteRenderer>().color = new Color(0, 0f, 0, 1);
	    }
	    else if (map[y][x] == "p0" && RunState.Run.eyeState == EyeballState.Wizard && wasNull)
	    {
		SetUpMapIcon(node, mapIcon, "gemPillarRoom", "puzzleicon0", doAnimation);
	    }
	    else if (map[y][x].Contains("p") && RunState.Run.eyeState == EyeballState.Wizard && wasNull)
	    {
		SetUpMapIcon(node, mapIcon, "gemSigilRoom", "puzzleicon1", doAnimation);

	    }
	    else if (map[y][x] == "b")
	    {
		string icon_sprite = "boss goo_icon";
		if (RunState.Run.regionTier == 1)
		{
		    node.transform.Find("Header").Find("IconSprite").gameObject.GetComponent<SpriteRenderer>().color = new Color(0, 1f, 0, 0.75f);
		}
		else if (RunState.Run.regionTier == 2)
		{
		    node.transform.Find("Header").Find("IconSprite").gameObject.GetComponent<SpriteRenderer>().color = new Color(1, 0, 0, 0.75f);
		    icon_sprite = "boss pike_icon";
		}
		else if (RunState.Run.regionTier == 3)
		{
		    node.transform.Find("Header").Find("IconSprite").gameObject.GetComponent<SpriteRenderer>().color = new Color(0, 0.5f, 1f, 0.75f);
		    icon_sprite = "boss stim_icon";
		}
		if (!wasNull)
		    return;
		SetUpMapIcon(node, mapIcon, "bossIcon", icon_sprite, doAnimation);
	    }
	    else if (SavedVars.HasMapIcons == true || wIcons)
	    {
		if (!wasNull)
		    return;
		string mapId = map[y][x];
		if (mapId.Contains("bl"))
		{
		    mapId = mapId.Split('b')[0];
		}
		bool puzzle = false;
		if (mapId.Contains('p'))
		{
		    puzzle = true;
		    mapId = mapId.Split('p')[1];
		}
		int roomId = int.Parse(mapId);
		List<List<List<string>>> rooms = RoomGen.GooRooms;
		if (RunState.Run.regionTier == 2)
		{
		    rooms = RoomGen.LavaRooms;
		    if (puzzle) { rooms = RoomGen.LavaPuzzleRooms; }
		}
		else if (RunState.Run.regionTier == 3)
		{
		    rooms = RoomGen.VoidRooms;
		    if (puzzle) { rooms = RoomGen.VoidPuzzleRooms; }
		}
		List<NavigationEvent> cevent = new List<NavigationEvent>();

		string text = File.ReadAllText(SaveManager.SaveFolderPath + "MagnificusModSave.gwsave");
		string proto = text.Split('C')[1];
		string proto2 = proto.Split('R')[0];
		string[] cleared = proto2.Split(',');
		for (int rY = 0; rY < rooms[roomId].Count; rY++)
		{
		    for (int rX = 0; rX < rooms[roomId][rY].Count; rX++)
		    {
			int trueX = x * 7 + rX;
			int trueY = y * 7 + rY;
			if ((rooms[roomId][rY][rX] == "EVN" || rooms[roomId][rY][rX] == "EN" || rooms[roomId][rY][rX] == "E" || rooms[roomId][rY][rX] == "CR" || rooms[roomId][rY][rX] == "C" || rooms[roomId][rY][rX] == "CC" || rooms[roomId][rY][rX] == "CS") && !cleared.Contains("x" + trueX + " y" + trueY) && cevent.Count < 1)
			{
			    cevent = GameObject.Find("x" + trueX + " y" + trueY).GetComponent<NavigationZone3D>().events;
			}
		    }
		}
		if (cevent.Count > 0)
		{
		    string icon_sprite = "";
		    if (cevent.Contains(Generation.enchant))
			icon_sprite = "map_enchant";
		    else if (cevent.Contains(Generation.bleach))
			icon_sprite = "map_bleach";
		    else if (cevent.Contains(Generation.costChange))
			icon_sprite = "map_costchange";
		    else if (cevent.Contains(Generation.copyCard))
			icon_sprite = "map_copycard";
		    else if (cevent.Contains(Generation.spellUpgrade))
			icon_sprite = "map_spellupgrade";
		    else if (cevent.Contains(Generation.cauldronEvent))
			icon_sprite = "map_potion";
		    else if (cevent.Contains(Generation.mergeCard))
			icon_sprite = "map_merge";
		    else if (cevent.Contains(Generation.cardPainting))
			icon_sprite = "map_painting";
		    else if (cevent.Contains(Generation.spellSelect))
			icon_sprite = "map_spellchoice";
		    else if (cevent.Contains(Generation.costSelect))
			icon_sprite = "map_costchoice";
		    else
			icon_sprite = "map_cardchoice";
		    SetUpMapIcon(node, mapIcon, "nodeIcon", icon_sprite, doAnimation, true);
		}
	    }
	    if (adjacency < 5)
		node.transform.Find("Header").Find("IconSprite").gameObject.GetComponent<SpriteRenderer>().color = new Color(0.25f, 0.25f, 0.25f, 0.5f);
	    if (!wasNull)
		return;
	    node.transform.Find("Header").Find("IconSprite").localScale = doAnimation ? new Vector3(0, 0, 0.1f) : new Vector3(0.0215f, 0.0215f, 0.1f);
	    if (doAnimation) {
		Tween.LocalScale(node.transform.Find("Header").Find("IconSprite"), new Vector3(0.0215f, 0.0215f, 0.1f), 0.5f, y * 0.15f, Tween.EaseIn);
	    }
	}

	private static void SetUpMapIcon(GameObject node, GameObject mapIcon, string icon_name, string sprite, bool doAnimation, bool big = false) {
	    mapIcon = GameObject.Instantiate(GameObject.Find("MapParent").transform.Find("mapNodeBase").gameObject);
	    mapIcon.name = icon_name;

	    mapIcon.transform.SetParent(GameObject.Find("MapParent").transform);
	    mapIcon.transform.position = GameObject.Find("MapParent").transform.position;
	    mapIcon.transform.localScale = new Vector3(1, 1, 1);
	    Vector3 tarScale = !big ? new Vector3(0.0215f, 0.0215f, 0.1f) : new Vector3(0.05f, 0.05f, 0.1f);
	    mapIcon.transform.Find("Header").transform.localPosition = new Vector3(-3.5356f, 1.77f, 0);
	    mapIcon.transform.Find("Header").Find("IconSprite").localScale = doAnimation ? new Vector3(0, 0, 0.1f) : tarScale;
	    mapIcon.transform.Find("Header").Find("IconSprite").localPosition = node.transform.Find("Header").Find("IconSprite").localPosition;

	    mapIcon.transform.Find("Header").Find("IconSprite").gameObject.GetComponent<SpriteRenderer>().sprite = Tools.getSprite(sprite + ".png");
	    mapIcon.transform.Find("Header").Find("IconSprite").gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 1f);
	    if (doAnimation)
		Tween.LocalScale(mapIcon.transform.Find("Header").Find("IconSprite"), tarScale, 0.5f, 1f, Tween.EaseIn);
	}

	private static int GetRoomAdjacency(int x, int y) { // 0 -> not, 1 -> horizontally left, 3-> vertically down, 4-> both directions, but not explored, 5-> explored
	    if (Generation.exploredRooms.Contains("all") || Generation.exploredRooms.Contains(";" + x + "," + y + ";"))
		return 5;
	    string[] rooms = Generation.exploredRooms.Split(';');
	    int best = 0;

	    foreach (string room in rooms) {
		if (room == "")
		    continue;
		int roomX = int.Parse(room.Split(',')[0]);
		int roomY = int.Parse(room.Split(',')[1]);

		int current = 0;
		if (roomY == y && x + 1 == roomX)
		    current = 1;
		if (roomY == y && x - 1 == roomX)
		    current = current = 2;
		if (roomX == x && y + 1 == roomY) 
		    current = 3;
		if (roomX == x && y - 1 == roomY) 
		    current = 4;
		if (best == current || current == 0)
		    continue;
		if (best > 0 && current > 0)
		    return 6;
		best = current;
	    }
	    return best;
	}

    }
}
