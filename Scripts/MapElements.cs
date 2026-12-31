using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BepInEx;
using DiskCardGame;
using Pixelplacement;
using UnityEngine;
using UnityEngine.UIElements;
using System.Reflection;
using UnityEngine.UI;
using Tools = MagnificusMod.Tools;
using MagSave = MagnificusMod.MagCurrentNode;
using Random = UnityEngine.Random;
using SavedVars = MagnificusMod.SaveVariables;
using KayceeStorage = MagnificusMod.KayceeStorage;
using MagNodes = MagnificusMod.MagNodes;
using WallTextures = MagnificusMod.WallTextures;

namespace MagnificusMod
{
    public class MapElements
    {
        /*/the zoomer guide
		 * example: W0E - Wall, Style 0, rotation: east
		 * P(1-3) - Pillar, Arch-CollumBase-ColumnFull :Glee:
		 * " " - nothin'
		 * "-" - walkable tile
		 * "N1" - first node (trader / card choice)
		 * "E" - event (merge, bleach, etc..)
		 * "C" - card choice node
		 * "B" - card battle
		 * "P" - pillar fight (?) 
		 * "S" - shop
		 * "T(NUM)" - tower pedestal (1-3)
		 * "EX" - exit
		 */



        public class conectedNodes : MonoBehaviour
        {
            public int group;
        }

        private static int pedestalClues = 0;

	private static int nodesLoaded = 0;
	private static Dictionary<string, Vector2> spawnableNodes;
	private static string[] allNodes = new string[0];
	private static List<string> connectedNodes = new List<string>();

        public static IEnumerator generateMap(List<List<string>> map, bool loading)
        {
            if (SavedVars.GeneratedEvents == null) { SavedVars.GeneratedEvents = ""; SaveManager.SaveToFile(); }
            if (!loading) { SavedVars.GeneratedEvents = ""; }
	    pedestalClues = 0;
            Generation.nodes.Clear();
            int[] size = { 0, 0 };
            size[1] = map.Count;
            int length = 0;
            for (int i = 0; i < map.Count; i++)
                if (map[i].Count > length)
                    length = map[i].Count;

            size[0] = length;
            GameObject zones = GameObject.Find("NavigationGrid");
            NavigationGrid navigationGrid = zones.GetComponent<NavigationGrid>();
            GameObject.Find("NavigationGrid").GetComponent<NavigationGrid>().zones = new NavigationZone[size[0], size[1]];
            for (int i = 0; i < zones.transform.childCount; i++)
                GameObject.Destroy(zones.transform.GetChild(i).gameObject);
            connectedNodes = new List<string>();
	    nodesLoaded = 0;
	    allNodes = new string[0];
            if (loading)
            {
                allNodes = SavedVars.GeneratedEvents.Split(';');
            }

	    spawnableNodes = new Dictionary<string, Vector2>(); // namae, [weight, maxamt]
	    switch (RunState.Run.regionTier) {
		case 1:
		    spawnableNodes = new Dictionary<string, Vector2> {
			{"bleach",		new Vector2(30, 3)},
			{"enchant",		new Vector2(30, 4)},
			{"costchng",		new Vector2(20, 2)},
			{"goobert",		new Vector2(15,  1)},
			{"painting",		new Vector2(7,  1)},
			{"spellupgrade",	new Vector2(3,  1)},
		    };
		    if (!SavedVars.LearnedMechanics.Contains("beatamber;"))
			spawnableNodes.Remove("spellupgrade");
		    if (!SavedVars.LearnedMechanics.Contains("beatlonely;"))
			spawnableNodes.Remove("painting");
		    break;
		case 2:
		    spawnableNodes = new Dictionary<string, Vector2> {
			{"bleach",		new Vector2(20, 3)},
			{"enchant",		new Vector2(18, 4)},
			{"costchng",		new Vector2(12, 1)},
			{"spellupgrade",	new Vector2(6,  2)},
			{"merge",		new Vector2(7,  2)},
			{"goobert",		new Vector2(3,  1)},
			{"cauldron",		new Vector2(6,  1)},
		    };
		    if (!SavedVars.LearnedMechanics.Contains("beatlonely;"))
			spawnableNodes.Remove("cauldron");
		    break;
		case 3:
		    spawnableNodes = new Dictionary<string, Vector2> {
			{"bleach",		new Vector2(28, 3)},
			{"enchant",		new Vector2(20, 3)},
			{"costchng",		new Vector2(15, 1)},
			{"cauldron",		new Vector2(13, 1)},
			{"painting",		new Vector2(15, 2)},
			{"goobert",		new Vector2(8,  2)},
			{"spellupgrade",	new Vector2(8,  1)},
		    };
		    break;
	    }
	    
            for (int y = 0; y < size[1]; y++)
            {
                for (int x = 0; x < map[y].Count; x++)
                {
		    generateScenery(map, x, y, loading);
                }
            }

            if (RunState.Run.regionTier == 1)
            {
                GameObject lanterns = new GameObject("lights");
                lanterns.transform.parent = GameObject.Find("scenery").transform;
                lanterns.transform.localPosition = new Vector3(0, 0, 0);

		List<List<string>> mapLayout = RoomGen.DecompileLayout(MagSave.layout);
		for (int y = 0; y < mapLayout.Count; y++)
		{
		    for (int x = 0; x < mapLayout[y].Count; x++)
		    {
			if (mapLayout[y][x] == "-" || Utility.IsNullOrWhiteSpace(mapLayout[y][x]) || mapLayout[y][x] == " ")
			    continue;

                        GameObject lantern = GameObject.Instantiate(GameObject.Find("LightSource"));
                        lantern.transform.parent = lanterns.transform;
                        lantern.transform.position = new Vector3(x * 140 + 60, 65f, y * -140 + -60);
                        //lantern.transform.localScale = new Vector3(2, 2, 2);

                    }
                }
            }
            else if (RunState.Run.regionTier == 2 || RunState.Run.regionTier == 3)
            {
                string nodename = GameObject.Find("bossTeleporter").transform.GetChild(5).gameObject.name;
                string[] namey = nodename.Split('x');
                string[] namei = namey[1].Split('y');
                int newY = int.Parse(namei[1]);
                int targetY = int.Parse(namei[1]);
                newY += 1;
                targetY -= 5;
                GameObject.Find("bossTeleporter").transform.Find("Rotators").Find("ZoomInteractable").gameObject.GetComponent<ZoomInteractable>().interactableFromDirections = new List<LookDirection> { LookDirection.North };
                if (config.isometricActive)
                {
                    GameObject.Find("bossTeleporter").transform.Find("Rotators").Find("ZoomInteractable").gameObject.GetComponent<ZoomInteractable>().interactableFromDirections = new List<LookDirection> { LookDirection.North, LookDirection.East, LookDirection.South, LookDirection.West };
                }
                GameObject.Find("bossTeleporter").transform.Find("Rotators").Find("ZoomInteractable").gameObject.GetComponent<ZoomInteractable>().interactableFromZones.Add(GameObject.Find("x" + namei[0] + " y" + newY).GetComponent<NavigationZone3D>());
                GameObject.Find("bossTeleporter").GetComponent<GemPedestal3D>().teleportTarget = GameObject.Find("x" + namei[0] + " y" + targetY).GetComponent<NavigationZone3D>();
                GameObject.Find("bossTeleporter").GetComponent<GemPedestal3D>().teleportReturnTarget = GameObject.Find("x" + namei[0] + " y" + newY).GetComponent<NavigationZone3D>();
                for (int i = 1; i < 5; i++)
                {
                    GameObject.Find("Rotator_Top").transform.GetChild(i).gameObject.GetComponent<MeshRenderer>().material.color = new Color(1, 1, 1, 1);
                    GameObject.Find("Rotator_Mid").transform.GetChild(i).gameObject.GetComponent<MeshRenderer>().material.color = new Color(1, 1, 1, 1);
                    GameObject.Find("Rotator_Bot").transform.GetChild(i).gameObject.GetComponent<MeshRenderer>().material.color = new Color(1, 1, 1, 1);
                }
                if (RunState.Run.regionTier == 2)
                {
                    GameObject lanterns = new GameObject("lanterns");
                    lanterns.transform.parent = GameObject.Find("scenery").transform;
                    lanterns.transform.localPosition = new Vector3(0, 0, 0);

		    List<List<string>> mapLayout = RoomGen.DecompileLayout(MagSave.layout);
		    for (int y = 0; y < mapLayout.Count; y++)
		    {
			for (int x = 0; x < mapLayout[y].Count; x++)
			{
			    if (mapLayout[y][x] == "-" || Utility.IsNullOrWhiteSpace(mapLayout[y][x]) || mapLayout[y][x] == " ")
				continue;

                            GameObject lantern = GameObject.Instantiate(GameObject.Find("Lantern"));
                            lantern.transform.parent = lanterns.transform;
                            lantern.transform.position = new Vector3(x * 140 + 60, 25f, y * -140 + -60);
                            lantern.transform.localScale = new Vector3(2, 2, 2);
                        }
                    }
                }
            }
            yield break;
        }

	public static void generateWall(List<List<string>> map, int x, int y, char wallType, char wallDir, Transform parent) {
	    GameObject gameObject = GameObject.Instantiate(GameObject.Find("wall"));
	    MeshRenderer brickGround = gameObject.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>();
	    brickGround.material = null;
	    gameObject.name = "x" + x.ToString() + " y" + y.ToString();
	    gameObject.transform.parent = parent;
	    gameObject.transform.Find("BrickGround").localPosition = new Vector3(0, 0, 0);
	    gameObject.transform.position = new Vector3((float)(x * 20), 6f, (float)(y * -20 + -9));
	    if (RunState.Run.regionTier == 1)
		gameObject.transform.localScale = new Vector3(20, 40f, 1);
	    switch (wallType)
	    {
		case 'n':
		    brickGround.sharedMaterial = WallTextures.WallMaterials[0];
		    brickGround.lightmapIndex = 0;
		    break;
		case '2':
		case 'g':
		    brickGround.sharedMaterial = WallTextures.WallMaterials[5];
		    brickGround.gameObject.AddComponent<UVScroller>().YscrollSpeed = 0.005f; //No!
		    brickGround.lightmapIndex = 0;
		    break;
		case 'z':
		    brickGround.sharedMaterial = WallTextures.WallMaterials[6];
		    break;
		case '0':
		    //brickGround.material.mainTexture = Tools.getImage("brickwall.png");
		    break;
		case '1':
		    brickGround.sharedMaterial = WallTextures.WallMaterials[1];
		    brickGround.lightmapIndex = 0;
		    break;
		case 'd':
		    brickGround.sharedMaterial = WallTextures.WallMaterials[1];
		    brickGround.lightmapIndex = 0;
		    GameObject gooWall = new GameObject("GooWall");
		    gooWall.transform.parent = gameObject.transform;
		    gooWall.AddComponent<SpriteRenderer>();
		    int rand = Random.RandomRangeInt(0, 11);
		    gooWall.GetComponent<SpriteRenderer>().sprite = WallTextures.gooDrips[rand];
		    gooWall.GetComponent<SpriteRenderer>().receiveShadows = true;
		    gooWall.GetComponent<SpriteRenderer>().lightmapIndex = 0;
		    gooWall.transform.localScale = new Vector3(0.137f, 0.063f, 0.1f);
		    if (rand != 9 && rand != 10)
		    {
			gooWall.GetComponent<SpriteRenderer>().color = new Color(0.5f, 1, 0.5f, 1);
		    }
		    gooWall.transform.localPosition = new Vector3(0, 0.175f, 0f);
		    switch (wallDir)
		    {
			case 'N':
			    gooWall.transform.localPosition = new Vector3(0, 0.175f, -0.01f);
			    break;
			case 'S':
			    gooWall.transform.localPosition = new Vector3(0, 0.175f, -0.01f);
			    break;
			case 'W':
			    gooWall.transform.localPosition = new Vector3(-0, 0.175f, 0.01f);
			    break;
			case 'E':
			    gooWall.transform.localPosition = new Vector3(0, 0.175f, -0.01f);
			    break;
		    }
		    break;
		case '3':
		    brickGround.sharedMaterial = WallTextures.WallMaterials[2];
		    //brickGround.lightmapIndex = 0;
		    break;
		case '4':
		    brickGround.sharedMaterial = WallTextures.WallMaterials[3];
		    brickGround.lightmapIndex = 0;
		    break;
		case '5':
		    brickGround.sharedMaterial = WallTextures.WallMaterials[6];
		    if (UnityEngine.Random.RandomRangeInt(0, 100) > 93 && y > 6)
		    {
			brickGround.sharedMaterial = WallTextures.WallMaterials[3];
			brickGround.lightmapIndex = 0;
			GameObject shrooms = new GameObject("shrooms");
			shrooms.transform.parent = gameObject.transform;
			shrooms.transform.localPosition = new Vector3(0, 0, 0);
			for (int i = 0; i < 3; i++)
			{
			    GameObject shroom = GameObject.Instantiate(GameObject.Find("shroom"));
			    shroom.name = "wallShroom";
			    shroom.transform.parent = shrooms.transform;
			    switch (i)
			    {
				case 0:
				    shroom.transform.localPosition = new Vector3(-2.8f, UnityEngine.Random.RandomRangeInt(-2, 5), 0.58f);
				    break;
				case 1:
				    shroom.transform.localPosition = new Vector3(2.8201f, 1.9f + UnityEngine.Random.RandomRangeInt(-3, 5), 0.58f);
				    break;
				case 2:
				    shroom.transform.localPosition = new Vector3(1.1601f, 6.76f + UnityEngine.Random.RandomRangeInt(-6, 5), 0.58f);
				    break;
			    }
			    shroom.transform.rotation = Quaternion.Euler(UnityEngine.Random.RandomRangeInt(270, 320), UnityEngine.Random.RandomRangeInt(-50, 50), 0);
			}
		    }
		    break;
		case '6':
		    brickGround.sharedMaterial = WallTextures.WallMaterials[3];
		    brickGround.lightmapIndex = 0;
		    GameObject sword = GameObject.Instantiate(GameObject.Find("swordModel"));
		    sword.transform.parent = gameObject.transform;
		    sword.transform.localPosition = new Vector3(0f, 0.3f, -0.2f);
		    sword.transform.rotation = Quaternion.Euler(180, 0, 0);
		    break;
		case '7':
		    brickGround.sharedMaterial = WallTextures.WallMaterials[3];
		    brickGround.lightmapIndex = 0;
		    GameObject pedestalClue = new GameObject("pedestalClue");
		    pedestalClue.transform.parent = gameObject.transform;
		    pedestalClue.transform.localPosition = new Vector3(0, 0, -0.2f);
		    GameObject pedestalSprite = new GameObject("pedestalSprite");
		    pedestalSprite.transform.parent = pedestalClue.transform;
		    pedestalSprite.AddComponent<SpriteRenderer>();
		    pedestalSprite.GetComponent<SpriteRenderer>().sprite = Tools.getSprite("pedestal_clue_dot.png");
		    pedestalSprite.transform.localScale = new Vector3(2, 2, 2);
		    pedestalSprite.transform.localPosition = new Vector3(0, 18, 0);
		    pedestalSprite.transform.rotation = Quaternion.Euler(0, 0, Random.RandomRangeInt(0, 360));
		    float colorE = Random.RandomRangeInt(0, 6);
		    colorE /= 10;
		    if (pedestalClues == 0)
		    {
			makePedestalClue(pedestalSprite, pedestalClues);
		    }
		    pedestalSprite.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 1 - colorE);
		    for (int i = 1; i < 3; i++)
		    {
			GameObject pedestalSprite2 = GameObject.Instantiate(pedestalSprite);
			pedestalSprite2.transform.parent = pedestalClue.transform;
			int offset = 3 * i;
			pedestalSprite2.transform.localScale = new Vector3(2, 2, 2);
			pedestalSprite2.transform.localPosition = new Vector3(0, 18 - offset, 0);
			pedestalSprite2.GetComponent<SpriteRenderer>().sprite = Tools.getSprite("pedestal_clue_dot.png");
			pedestalSprite2.transform.rotation = Quaternion.Euler(0, 0, Random.RandomRangeInt(0, 360));
			if (pedestalClues == i)
			{
			    makePedestalClue(pedestalSprite2, pedestalClues);
			}
			colorE = Random.RandomRangeInt(0, 6);
			colorE /= 10;
			pedestalSprite2.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 1 - colorE);
		    }

		    if (config.isometricMode)
		    {
			GameObject ceilPedestal = GameObject.Instantiate(pedestalSprite);
			ceilPedestal.name = "ceilHint";
			ceilPedestal.transform.parent = pedestalClue.transform;
			ceilPedestal.GetComponent<SpriteRenderer>().sprite = Tools.getSprite("puzzlehint_unknown.png");
			ceilPedestal.transform.localScale = new Vector3(8, 8, 8);
			ceilPedestal.transform.localPosition = new Vector3(0, 26, 10);
			ceilPedestal.transform.rotation = Quaternion.Euler(90, 0, 0);

		    }


		    pedestalClues++;
		    break;
		case '8':
		    brickGround.sharedMaterial = WallTextures.WallMaterials[4];
		    brickGround.lightmapIndex = 0;
		    break;

	    }
	    switch (wallDir)
	    {
		case 'N':
		    gameObject.transform.rotation = Quaternion.Euler(new Vector3(0, 0, 0));
		    gameObject.transform.position += new Vector3(0, 0, -10);
		    break;
		case 'S':
		    gameObject.transform.rotation = Quaternion.Euler(new Vector3(0, 180, 0));
		    gameObject.transform.position += new Vector3(0, 0, 10);
		    break;
		case 'E':
		    gameObject.transform.rotation = Quaternion.Euler(new Vector3(0, 270, 0));
		    gameObject.transform.position += new Vector3(10, 0, 0);
		    break;
		case 'W':
		    gameObject.transform.rotation = Quaternion.Euler(new Vector3(0, 90, 0));
		    gameObject.transform.position += new Vector3(-10, 0, 0);
		    break;
		case 'D':
		case 'd':
		case 'H':
		case 'J'://stupid offsets ugghh
		case 'K':
		case 'L':
		case 'l':
		    if (RunState.Run.regionTier == 1 && gameObject.transform.localScale.y < 54 && (wallDir == 'J' || wallDir == 'H' || wallDir == 'K')) //Parapets! 
			gameObject.transform.localScale += Vector3.up * 15f;
		    for (int i = 0; i < 4; i++)
		    {
			if ( (wallDir == 'D' || wallDir == 'L') && (i == 1 || i == 3) )
			    continue;
			if ( (wallDir == 'd' || wallDir == 'l') && (i == 0 || i == 2) )
			    continue;

			if (wallDir == 'J' && i == 0)
			{
			    gameObject.transform.position -= new Vector3(0, 0, 10);
			    continue;
			}

			GameObject wall = i > 0 ? GameObject.Instantiate(gameObject): gameObject;
			wall.transform.rotation = Quaternion.Euler(new Vector3(0, 90 * i, 0));
			wall.transform.parent = parent;
			wall.transform.position = new Vector3((float)(x * 20), 6f, (float)(y * -20 + -9));
			

			if (i == 3)
			{
			    float xOffset = UnityEngine.Random.RandomRangeInt(-10, 10);
			    xOffset /= 100;
			    wall.transform.position += new Vector3(9.998f + xOffset, 0, 0);
			}
			else if (i == 1)
			{
			    float xOffset = UnityEngine.Random.RandomRangeInt(-10, 10);
			    xOffset /= 100;
			    wall.transform.position -= new Vector3(9.99f + xOffset, 0, -0);
			}
			else if (i == 2)
			{
			    wall.transform.position += new Vector3(0, 0, 9.998f);
			}
			else if (i == 0)
			{
			    wall.transform.position += new Vector3(0, 0, -10);
			}
			if (wallType == 'd')
			{
			    switch (90 * i)
			    {
				case 0:
				    wall.transform.Find("GooWall").localPosition = new Vector3(0, 0.175f, -0.01f);
				    break;
				case 180:
				    wall.transform.Find("GooWall").localPosition = new Vector3(0, 0.175f, -0.01f);
				    break;
				case 270:
				    wall.transform.Find("GooWall").localPosition = new Vector3(-0, 0.175f, 0.01f);
				    break;
				case 90:
				    wall.transform.Find("GooWall").localPosition = new Vector3(0, 0.175f, -0.01f);
				    break;
			    }
			    int rand = Random.RandomRangeInt(0, 11);
			    wall.transform.Find("GooWall").gameObject.GetComponent<SpriteRenderer>().sprite = WallTextures.gooDrips[rand];
			    if (rand == 9 || rand == 10)
			    {
				wall.transform.Find("GooWall").gameObject.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 1);
			    }
			    else
			    {
				wall.transform.Find("GooWall").gameObject.GetComponent<SpriteRenderer>().color = new Color(0.5f, 1, 0.5f, 1);
			    }
			}
		    }
		    break;
		case 'C':
		    for (int i = 0; i < 4; i++)
		    {
			GameObject wall = i < 3 ? GameObject.Instantiate(gameObject): gameObject;
			wall.transform.rotation = Quaternion.Euler(new Vector3(0, 90 * i, 0));
			wall.transform.parent = parent;
			wall.transform.position = new Vector3((float)(x * 20), 6f, (float)(y * -20 + -9));
			if (RunState.Run.regionTier == 1)//Parapets! 
			    wall.transform.localScale += Vector3.up * 15f;

			if (i == 3)
			{
			    wall.transform.position += new Vector3(10, 0, 0);
			}
			else if (i == 1)
			{
			    wall.transform.position -= new Vector3(10, 0, 0);
			}
			else if (i == 2)
			{
			    wall.transform.position += new Vector3(0, 0, 10);
			}
			else if (i == 0)
			{
			    wall.transform.position -= new Vector3(0, 0, 10);
			}
			if (wallType == 'd')
			{
			    switch (90 * i)
			    {
				case 0:
				    wall.transform.Find("GooWall").localPosition = new Vector3(0, 0.175f, -0.01f);
				    break;
				case 180:
				    wall.transform.Find("GooWall").localPosition = new Vector3(0, 0.175f, -0.01f);
				    break;
				case 270:
				    wall.transform.Find("GooWall").localPosition = new Vector3(-0, 0.175f, 0.01f);
				    break;
				case 90:
				    wall.transform.Find("GooWall").localPosition = new Vector3(0, 0.175f, -0.01f);
				    break;
			    }
			    int rand = Random.RandomRangeInt(0, 11);
			    wall.transform.Find("GooWall").gameObject.GetComponent<SpriteRenderer>().sprite = WallTextures.gooDrips[rand];
			    if (rand == 9 || rand == 10)
			    {
				wall.transform.Find("GooWall").gameObject.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 1);
			    }
			    else
			    {
				wall.transform.Find("GooWall").gameObject.GetComponent<SpriteRenderer>().color = new Color(0.5f, 1, 0.5f, 1);
			    }
			}
		    }
		    break;
		case 'P':
		    for (int i = 0; i < 4; i++)
		    {
			GameObject wall = i < 3 ? GameObject.Instantiate(gameObject): gameObject;
			wall.transform.rotation = Quaternion.Euler(new Vector3(0, 90 * i, 0));
			wall.transform.parent = parent;
			wall.transform.position = new Vector3((float)(x * 20), 6f, (float)(y * -20 + -9));
			if (i == 3)
			{
			    wall.transform.localScale = new Vector3(10.5f, gameObject.transform.localScale.y, 1);
			    wall.transform.position += new Vector3(10, 0, 5.1f);
			}
			else if (i == 1)
			{
			    wall.transform.localScale = new Vector3(10.5f, gameObject.transform.localScale.y, 1);
			    wall.transform.position -= new Vector3(10, 0, -5.1f);
			}
			else if (i == 2)
			{
			    wall.transform.position += new Vector3(0, 0, 10);
			}
			if (wallType == 'd')
			{
			    switch (90 * i)
			    {
				case 0:
				    wall.transform.Find("GooWall").localPosition = new Vector3(0, 0.175f, -0.01f);
				    break;
				case 180:
				    wall.transform.Find("GooWall").localPosition = new Vector3(0, 0.175f, -0.01f);
				    break;
				case 270:
				    wall.transform.Find("GooWall").localPosition = new Vector3(0, 0.175f, -0.01f);
				    break;
				case 90:
				    wall.transform.Find("GooWall").localPosition = new Vector3(0, 0.175f, -0.01f);
				    break;
			    }
			    int rand = Random.RandomRangeInt(0, 11);
			    wall.transform.Find("GooWall").gameObject.GetComponent<SpriteRenderer>().sprite = WallTextures.gooDrips[rand];
			    if (rand == 9 || rand == 10)
			    {
				wall.transform.Find("GooWall").gameObject.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 1);
			    }
			    else
			    {
				wall.transform.Find("GooWall").gameObject.GetComponent<SpriteRenderer>().color = new Color(0.5f, 1, 0.5f, 1);
			    }
			}
		    }
		    break;
	        case 'f':
		case 'F':
		    gameObject.transform.rotation = Quaternion.Euler(new Vector3(90, 0, 0));
		    gameObject.transform.localScale = new Vector3(20f, 20f, 1);
		    //if (wallType == 'd')
		    //{
			////gameObject.transform.localScale = new Vector3(20f, 25f, 1);
			//GameObject.Destroy(gameObject.transform.Find("GooWall").gameObject);
		    //}
		    gameObject.transform.position += new Vector3(0f, 0, 0.5f);
		    float offset = UnityEngine.Random.Range(0.001f, .0150f);
		    gameObject.transform.position = new Vector3(gameObject.transform.position.x, offset, gameObject.transform.position.z);
		    if (wallType == 'g' || wallType == 'G') // Goo floor
		    {
			brickGround.sharedMaterial = WallTextures.WallMaterials[8];
			brickGround.lightmapIndex = 0;

			if (wallDir == 'F') { // Dont add navzone to 'f'
			    GameObject node = GameObject.Instantiate(new GameObject());
			    node.name = "x" + x + " y" + y;
			    node.transform.parent = GameObject.Find("NavigationGrid").transform;
			    NavigationZone3D navigationZone3D = node.AddComponent<NavigationZone3D>();
			    node.transform.position = new Vector3((float)(x * 20), -9.72f, (float)(y * -20));
			    node.AddComponent<NodeFootstepSound>().FootstepSound = FirstPersonController.FootstepSound.Goo;
			    GameObject.Find("NavigationGrid").GetComponent<NavigationGrid>().zones[x, y] = navigationZone3D;
			}
			if (wallType == 'G') { // This exists for situations where you want goo under a scenery object, like a painting, or spawn.
			    GameObject downGoo = GameObject.Instantiate(gameObject);
			    downGoo.transform.parent = gameObject.transform.parent;
			    downGoo.transform.position = gameObject.transform.position + new Vector3(0,0,-20);
			    downGoo.name = "downgooFloorx" + x + "y" + y;
			}
			gameObject.name = "gooFloorx" + x + "y" + y;
		    } else {
			brickGround.sharedMaterial = WallTextures.WallMaterials[0];
			if (RunState.Run.regionTier == 2) {
			    brickGround.sharedMaterial = WallTextures.WallMaterials[7];
			    brickGround.lightmapIndex = -1;
			}
		    }
		    break;
	    }
	    if (map[y][x].Length > 3)
	    {
		switch (map[y][x][3])//postfix
		{
		    case 'S':
			gameObject.transform.position += new Vector3(0, 0, 20);
			break;
		}
	    }
	    if (config.isometricMode == true && wallDir != 'F' && wallDir != 'D' && wallDir != 'L')
	    {
		GameObject wallcover = GameObject.Instantiate(gameObject);
		wallcover.name = "x" + x.ToString() + " y" + y.ToString() + " cover";
		wallcover.transform.parent = parent;
		wallcover.transform.Find("BrickGround").localPosition = new Vector3(0, 0, 0);
		Vector3 offset = new Vector3(0, 0, 0);
		if (wallDir == 'P') { offset = new Vector3(0, 0, 5); }

		float yOffset = UnityEngine.Random.Range(0.0000f, .0150f);
		if (RunState.Run.regionTier == 1 && gameObject.transform.localScale.y >= 54f)
		    yOffset += 2.45f; // Parapets!
		else if (RunState.Run.regionTier == 1)
		    yOffset = -5f;
		wallcover.transform.position = new Vector3((float)(x * 20), 31f + yOffset, (float)(y * -20 + -9)) + offset;
		wallcover.transform.localScale = new Vector3(20, 20, 1);
		wallcover.transform.localRotation = Quaternion.Euler(90, 0, 0);
		if (wallDir == 'P') { wallcover.transform.localScale = new Vector3(20, 10, 1); }
		wallcover.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.mainTextureScale = new Vector2(1, 1);
		if (brickGround.lightmapIndex >= 0)
		    wallcover.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().lightmapIndex = 1;
		if (wallcover.transform.childCount >= 2)
		{
		    GameObject.Destroy(wallcover.transform.GetChild(1).gameObject);
		}
		if (wallDir == 'S')
		{
		    GameObject gameObject2 = GameObject.Instantiate(gameObject);
		    gameObject2.name = "x" + x.ToString() + " y" + y.ToString();
		    gameObject2.transform.parent = parent;
		    gameObject2.transform.Find("BrickGround").localPosition = new Vector3(0, 0, 0);
		    gameObject2.transform.position = gameObject.transform.position + new Vector3(0, 0, -20);
		    gameObject2.transform.rotation = Quaternion.Euler(0, 0, 0);
		}
		else if (wallDir == 'E')
		{
		    GameObject gameObject2 = GameObject.Instantiate(gameObject);
		    gameObject2.name = "x" + x.ToString() + " y" + y.ToString();
		    gameObject2.transform.parent = parent;
		    gameObject2.transform.Find("BrickGround").localPosition = new Vector3(0, 0, 0);
		    gameObject2.transform.position = gameObject.transform.position + new Vector3(-20, 0, 0);
		    gameObject2.transform.rotation = Quaternion.Euler(0, 90, 0);
		}
		else if (wallDir == 'N')
		{
		    GameObject gameObject2 = GameObject.Instantiate(gameObject);
		    gameObject2.name = "x" + x.ToString() + " y" + y.ToString();
		    gameObject2.transform.parent = parent;
		    gameObject2.transform.Find("BrickGround").localPosition = new Vector3(0, 0, 0);
		    gameObject2.transform.position = gameObject.transform.position + new Vector3(0, 0, 20);
		    gameObject2.transform.rotation = Quaternion.Euler(0, 180, 0);
		}
		else if (wallDir == 'W')
		{
		    GameObject gameObject2 = GameObject.Instantiate(gameObject);
		    gameObject2.name = "x" + x.ToString() + " y" + y.ToString();
		    gameObject2.transform.parent = parent;
		    gameObject2.transform.Find("BrickGround").localPosition = new Vector3(0, 0, 0);
		    gameObject2.transform.position = gameObject.transform.position + new Vector3(20, 0, 0);
		    gameObject2.transform.rotation = Quaternion.Euler(0, 270, 0);
		}
		else if ((wallDir == 'J' || wallDir == 'H') && map[y][x + 1][0] == 'W')
		{
		    bool ignore = false;
		    if (map[y][x + 1][2] != 'D' && map[y][x + 1][2] != 'L') { ignore = true; }
		    if (!ignore)
		    {
			GameObject cover2 = GameObject.Instantiate(wallcover);
			cover2.name = "x" + x.ToString() + " y" + y.ToString() + " cover2";
			cover2.transform.parent = parent;
			cover2.transform.Find("BrickGround").localPosition = new Vector3(0, 0, 0);
			if (RunState.Run.regionTier == 1)
			    yOffset += 5f;
			cover2.transform.position = wallcover.transform.position + new Vector3(20, -yOffset, 0);
			yOffset = UnityEngine.Random.Range(0, 10);
			yOffset /= 100;
			cover2.transform.position += Vector3.up * yOffset;
			if (cover2.transform.childCount >= 2)
			    GameObject.Destroy(cover2.transform.GetChild(1).gameObject);
		    }
		}
		/*
		  else if (map[y][x][2] == 'C')
		  {
		  bool checkRight = true;
		  bool dontCheck = false;
		  if (map[y].Count <= x + 1 || map[y][x + 1][0] != 'W' || map[y][x + 1][2] == 'C')
		  {
	  checkRight = false;
		  if (map[y][x - 1][0] != 'W') { dontCheck = true;  }
		  }
		  if (!dontCheck)
		  {
		  int checkX = checkRight ? x + 1 : x - 1;
		  if (map[y][checkX][2] == 'N')
		  {
		  wallcover.transform.position += new Vector3(0, 0, 5);
		  wallcover.transform.localScale = new Vector3(20, 30, 1);
		  wallcover.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.mainTextureScale = new Vector2(1, 2);
		  }
		  }
		  }*/
		gameObject.AddComponent<BoxCollider>().size = new Vector3(1, 1f, 1f);
		gameObject.GetComponent<BoxCollider>().center = new Vector3(0, -0.65f, 0);
	    }
	}

	public static void generateScenery(List<List<string>> map, int x, int y, bool loading) {
	    if (map[y][x] == " ")
		return;

	    if (map[y][x][0] == 'W')
	    {
		generateWall(map, x, y, map[y][x][1], map[y][x][2], GameObject.Find("walls").transform);
		return;
	    }
	    else if (map[y][x] == "PK")
	    {
		GameObject pike = GameObject.Instantiate(GameObject.Find("PikeModel"));
		pike.transform.position = new Vector3((float)(x * 20), 9.5f, (float)(y * -20));
		pike.transform.rotation = Quaternion.Euler(UnityEngine.Random.RandomRangeInt(-10, 10), UnityEngine.Random.RandomRangeInt(0, 360), UnityEngine.Random.RandomRangeInt(-10, 10));
		pike.transform.parent = GameObject.Find("scenery").transform;
		return;
	    }
	    else if (map[y][x] == "htr")
	    {
		GameObject huber = GameObject.Instantiate(GameObject.Find("cloth3D"));
		huber.transform.position = new Vector3((float)(x * 20), 0.15f, (float)(y * -20));
		huber.transform.parent = GameObject.Find("scenery").transform;
		return;
	    }
	    else if (map[y][x][0] == 'P')
	    {
		switch (map[y][x][1])
		{
		    case '1':
			GameObject arch = GameObject.Instantiate(GameObject.Find("AncientRuins_ArchBroken"));
			arch.transform.position = new Vector3((float)(x * 20), 0f, (float)(y * -20));
			arch.transform.rotation = Quaternion.Euler(280.2758f, UnityEngine.Random.RandomRangeInt(0, 360), 89.9996f);
			arch.transform.parent = GameObject.Find("scenery").transform;
			if (RunState.Run.regionTier == 1)
			    arch.GetComponent<MeshRenderer>().lightmapIndex = 0;
			break;
		    case '2':
			GameObject ColumnBase = GameObject.Instantiate(GameObject.Find("AncientRuins_ColumnBase"));
			ColumnBase.transform.position = new Vector3((float)(x * 20), 0f, (float)(y * -20));
			ColumnBase.transform.rotation = Quaternion.Euler(280.2758f, UnityEngine.Random.RandomRangeInt(0, 360), 89.9996f);
			ColumnBase.transform.parent = GameObject.Find("scenery").transform;
			if (RunState.Run.regionTier == 1)
			    ColumnBase.GetComponent<MeshRenderer>().lightmapIndex = 0;
			break;
		    case '3':
			GameObject FullColumn = GameObject.Instantiate(GameObject.Find("AncientRuins_FullColumn"));
			FullColumn.transform.position = new Vector3((float)(x * 20), 0f, (float)(y * -20));
			FullColumn.transform.rotation = Quaternion.Euler(280.2758f, UnityEngine.Random.RandomRangeInt(0, 360), 89.9996f);
			FullColumn.transform.parent = GameObject.Find("scenery").transform;
			if (RunState.Run.regionTier == 1)
			    FullColumn.GetComponent<MeshRenderer>().lightmapIndex = 0;
			break;
		    case '4':
			GameObject FullGoldColumn = GameObject.Instantiate(GameObject.Find("AncientRuins_FullColumn"));
			FullGoldColumn.transform.position = new Vector3((float)(x * 20), 0f, (float)(y * -20));
			FullGoldColumn.transform.rotation = Quaternion.Euler(280.2758f, UnityEngine.Random.RandomRangeInt(0, 360), 89.9996f);
			FullGoldColumn.GetComponent<MeshRenderer>().material.color = new Color(1, 1, 0);
			FullGoldColumn.transform.parent = GameObject.Find("scenery").transform;
			break;
		}
		return;
	    }
	    else if (map[y][x][0] == 'A')
	    {
		Vector3 baseRot = new Vector3(0, 0, 0);
		GameObject dunny = GameObject.Find("trainingDummy");
		switch (map[y][x][1])
		{
		    case '1':
			dunny = GameObject.Instantiate(GameObject.Find("trainingDummy"));
			dunny.name = "x" + x + " y" + y + " dummy";
			dunny.transform.position = new Vector3((float)(x * 20), 0f, (float)(y * -20));
			dunny.transform.parent = GameObject.Find("scenery").transform;
			//dunny.transform.rotation.x = 270;
			baseRot = new Vector3(270, 0, 0);
			break;
		    case '2':
			dunny = GameObject.Instantiate(GameObject.Find("archeryDummy"));
			dunny.name = "x" + x + " y" + y + " dummy";
			dunny.transform.position = new Vector3((float)(x * 20), 0f, (float)(y * -20));
			dunny.transform.parent = GameObject.Find("scenery").transform;
			break;
		}
		int rotY = 0;
		switch (map[y][x][2])
		{
		    case 'S':
			rotY = 180;
			break;
		    case 'E':
			rotY = 90;
			break;
		    case 'W':
			rotY = 270;
			break;
		}

		if (RunState.Run.regionTier > 0) { rotY += Random.RandomRangeInt(-30, 30); }
		baseRot.y = rotY;
		if (Generation.dummy.name != "trainingDummy")
		    dunny.transform.rotation = Quaternion.Euler(baseRot);
		return;
	    }
	    else if (map[y][x] == "SK")
	    {
		List<string> shopKeepers = new List<string>
		{
		    "Wizard3DPortrait_JuniorSage",
		    "Wizard3DPortrait_OrangeMage",
		    "Wizard3DPortrait_BlueMage"
		};
		int keeper = RunState.Run.regionTier - 1;
		GameObject shopkeeper = GameObject.Instantiate(Resources.Load("Prefabs/finalemagnificus/" + shopKeepers[keeper]) as GameObject);
		shopkeeper.transform.position = new Vector3((float)(x * 20), 0f, (float)(y * -20));
		if (keeper == 0)
		{
		    for (int i = 0; i < shopkeeper.transform.Find("Anim").gameObject.transform.childCount; i++)
		    {
			shopkeeper.transform.Find("Anim").gameObject.transform.GetChild(i).transform.rotation = Quaternion.Euler(shopkeeper.transform.Find("Anim").gameObject.transform.GetChild(i).transform.eulerAngles.x, 180, shopkeeper.transform.Find("Anim").gameObject.transform.GetChild(i).transform.eulerAngles.z);
		    }
		}
		else if (keeper == 1)
		{
		    shopkeeper.transform.Find("Anim").transform.localRotation = Quaternion.Euler(0, 130, 0);
		}
		else if (keeper == 2)
		{
		    shopkeeper.transform.Find("Anim").transform.localRotation = Quaternion.Euler(0, 180, 0);
		}
		shopkeeper.transform.localScale = new Vector3(2.5f, 2.5f, 2.5f);
		Generation.nodes.Add(shopkeeper);
		shopkeeper.transform.parent = GameObject.Find("scenery").transform;
		shopkeeper.name = "shopKeeper";
		return;
	    }
	    else if (map[y][x] == "SWR")
	    {
		GameObject sword = GameObject.Instantiate(GameObject.Find("swordModel"));
		sword.transform.position = new Vector3((float)(x * 20), 9.5f, (float)(y * -20));
		sword.transform.rotation = Quaternion.Euler(UnityEngine.Random.RandomRangeInt(-10, 10), UnityEngine.Random.RandomRangeInt(0, 360), 180);
		sword.transform.parent = GameObject.Find("scenery").transform;
		return;
	    }
	    else if (map[y][x] == "CRT")
	    {
		GameObject crate = GameObject.Instantiate(GameObject.Find("crates"));
		crate.transform.position = new Vector3((float)(x * 20) + 3, 4.5f, (float)(y * -20));
		crate.transform.localScale = new Vector3(1.25f, 1.25f, 1.25f);
		crate.transform.rotation = Quaternion.Euler(UnityEngine.Random.RandomRangeInt(-5, 5), UnityEngine.Random.RandomRangeInt(0, 360), UnityEngine.Random.RandomRangeInt(-5, 5));
		crate.transform.parent = GameObject.Find("scenery").transform;
		if (crate.transform.childCount > 1)
		{
		    GameObject.Destroy(crate.transform.Find("CratesLeft").gameObject);
		}
		if (RunState.Run.regionTier == 3 || RunState.Run.regionTier == 0 || RunState.Run.regionTier == 1)
		{
		    for (int i = 0; i < crate.transform.Find("CratesRight").childCount; i++)
		    {
			if (RunState.Run.regionTier == 3)
			{
			    crate.transform.Find("CratesRight").GetChild(i).gameObject.GetComponentInChildren<MeshRenderer>().material.color = new Color(0.337f, 0.2943f, 0.2198f, 1);
			}
			crate.transform.Find("CratesRight").GetChild(i).GetChild(0).gameObject.GetComponent<MeshRenderer>().lightmapIndex = 0;
		    }
		}
		return;
	    }
	    else if (map[y][x] == "BAR")
	    {
		GameObject barrel = GameObject.Instantiate(GameObject.Find("barrel"));
		barrel.transform.position = new Vector3((float)(x * 20) + 3, -0.5f, (float)(y * -20));
		barrel.transform.localScale = new Vector3(3.5f, 3.5f, UnityEngine.Random.Range(2.85f, 3.6f));
		barrel.transform.rotation = Quaternion.Euler(270 + UnityEngine.Random.RandomRangeInt(-5, 5), UnityEngine.Random.RandomRangeInt(0, 360), UnityEngine.Random.RandomRangeInt(-5, 5));
		barrel.transform.parent = GameObject.Find("scenery").transform;
		return;
	    }
	    else if (map[y][x] == "EYE")
	    {
		GameObject eye = GameObject.Instantiate(GameObject.Find("eyeball"));
		try
		{
		    GameObject.Destroy(eye.GetComponent<Rigidbody>());
		    GameObject.Destroy(eye.GetComponent<EyeballInteractable>());
		}
		catch { }
		eye.transform.localScale = new Vector3(15f, 15f, 15f);
		GameObject eyeParent = new GameObject("eyeBallParent");
		eyeParent.transform.parent = GameObject.Find("scenery").transform;
		eye.transform.parent = eyeParent.transform;
		eyeParent.transform.position = new Vector3((float)(x * 20), 9.5f, (float)(y * -20));
		eye.transform.localPosition = new Vector3(0, 0, 0);
		eye.transform.localRotation = Quaternion.Euler(0, 90, 0);
		Generation.nodes.Add(eyeParent);
		return;
	    }
	    else if (map[y][x] == "RUNE")
	    {
		GameObject runes = new GameObject("runes");
		runes.transform.parent = GameObject.Find("scenery").transform;
		float yOff = Random.Range(-2f, 2f);
		runes.transform.position = new Vector3((float)(x * 20), 16.5f + yOff, (float)(y * -20));
		runes.transform.localRotation = Quaternion.Euler(0, 90, 0);
		runes.transform.localScale = new Vector3(2.5f, 2.5f, 2.5f);
		runes.AddComponent<SineWaveMovement>();
		runes.GetComponent<SineWaveMovement>().originalPosition = new Vector3((float)(x * 20), 16.5f + yOff, (float)(y * -20));
		runes.GetComponent<SineWaveMovement>().speed = 0.1f + (Random.RandomRangeInt(1, 2) / 10f);
		runes.GetComponent<SineWaveMovement>().yMagnitude = 1;
		runes.AddComponent<SpriteRenderer>();
		runes.GetComponent<SpriteRenderer>().sprite = WallTextures.runes[Random.RandomRangeInt(0, WallTextures.runes.Count)];
		Generation.nodes.Add(runes);
		return;
	    }
	    else if (map[y][x].Contains("RUNEH"))
	    {
		string id = map[y][x].Split(';')[1];
		Debug.Log("runeh id: " + id);
		GameObject pedestalClue = new GameObject("pedestalClue" + id);
		pedestalClue.AddComponent<RuneHint>();
		pedestalClue.transform.parent = GameObject.Find("scenery").transform;
		pedestalClue.transform.localRotation = Quaternion.Euler(0, 90, 0);
		pedestalClue.transform.position = new Vector3((float)(x * 20), 2f, (float)(y * -20));
		GameObject pedestalSprite = new GameObject("pedestalSprite");
		pedestalSprite.transform.parent = pedestalClue.transform;
		pedestalSprite.AddComponent<SpriteRenderer>();
		pedestalSprite.GetComponent<SpriteRenderer>().sprite = Tools.getSprite("puzzlehint_unknown.png");
		pedestalSprite.transform.localScale = new Vector3(5.5f, 5.5f, 5.5f);
		pedestalSprite.transform.localPosition = new Vector3(0, 18, 0);
		pedestalSprite.transform.localRotation = Quaternion.Euler(0, 0, Random.RandomRangeInt(-25, 25));
		float colorE = Random.RandomRangeInt(0, 6);
		colorE /= 10;
		if (pedestalClues == 0)
		{
		    pedestalClue.GetComponent<RuneHint>().solutionIdx = 0;
		    makePedestalClue(pedestalSprite, pedestalClues);
		}
		pedestalSprite.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 1 - colorE);
		for (int i = 1; i < 3; i++)
		{
		    GameObject pedestalSprite2 = GameObject.Instantiate(pedestalSprite);
		    pedestalSprite2.transform.parent = pedestalClue.transform;
		    int offset = 3 * i;
		    pedestalSprite2.GetComponent<SpriteRenderer>().sprite = Tools.getSprite("puzzlehint_unknown.png");
		    pedestalSprite2.transform.localScale = new Vector3(5.5f, 5.5f, 5.5f);
		    pedestalSprite2.transform.localPosition = new Vector3(0, 18 - offset, 0);
		    pedestalSprite2.transform.localRotation = Quaternion.Euler(0, 0, Random.RandomRangeInt(-25, 25));
		    if (pedestalClues == i)
		    {
			pedestalClue.GetComponent<RuneHint>().solutionIdx = i;
			makePedestalClue(pedestalSprite2, pedestalClues);
		    }
		    colorE = Random.RandomRangeInt(0, 6);
		    colorE /= 10;
		    pedestalSprite2.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 1 - colorE);
		}
		pedestalClues++;
		pedestalClue.AddComponent<SineWaveMovement>();
		pedestalClue.GetComponent<SineWaveMovement>().originalPosition = new Vector3((float)(x * 20), 1.5f, (float)(y * -20));
		pedestalClue.GetComponent<SineWaveMovement>().speed = 0.1f;
		pedestalClue.GetComponent<SineWaveMovement>().yMagnitude = 1;
		Generation.nodes.Add(pedestalClue);
		return;
	    }
	    else if (map[y][x] == "CRT1")
	    {
		GameObject crate = GameObject.Instantiate(GameObject.Find("crates"));
		crate.transform.position = new Vector3((float)(x * 20), 4.8f, (float)(y * -20));
		crate.transform.rotation = Quaternion.Euler(UnityEngine.Random.RandomRangeInt(-5, 5), UnityEngine.Random.RandomRangeInt(0, 360), UnityEngine.Random.RandomRangeInt(-5, 5));
		crate.transform.parent = GameObject.Find("scenery").transform;
		if (crate.transform.childCount > 1)
		{
		    GameObject.Destroy(crate.transform.Find("CratesLeft").gameObject);
		}
		if (RunState.Run.regionTier == 0)
		{
		    for (int i = 0; i < crate.transform.Find("CratesRight").childCount; i++)
		    {
			crate.transform.Find("CratesRight").GetChild(i).GetChild(0).gameObject.GetComponent<MeshRenderer>().lightmapIndex = 0;
		    }
		}
		return;
	    }
	    else if (map[y][x] == "CRTG")
	    {
		GameObject crate = GameObject.Instantiate(GameObject.Find("crates"));
		crate.transform.position = new Vector3((float)(x * 20) + 3, 4.5f, (float)(y * -20));
		crate.transform.localScale = new Vector3(1.25f, 1.25f, 1.25f);
		crate.transform.rotation = Quaternion.Euler(UnityEngine.Random.RandomRangeInt(-5, 5), UnityEngine.Random.RandomRangeInt(0, 360), UnityEngine.Random.RandomRangeInt(-5, 5));
		crate.transform.parent = GameObject.Find("scenery").transform;
		if (crate.transform.childCount > 1)
		{
		    GameObject.Destroy(crate.transform.Find("CratesLeft").gameObject);
		}
		GameObject bottle = GameObject.Instantiate(GameObject.Find("gooBottle"));
		bottle.transform.parent = crate.transform;
		bool isOrigin = true;
		float yOffset = Random.RandomRangeInt(-2, 2);
		yOffset /= 10;
		bottle.transform.localPosition = new Vector3(5.8f, 5.7f + yOffset, 0);
		if (Random.RandomRangeInt(0, 100) > 50)
		{
		    isOrigin = false;
		    bottle.transform.localPosition = new Vector3(-0.55f, 5.7f + yOffset, 3.5f);
		}
		bottle.transform.rotation = Quaternion.Euler(Random.RandomRangeInt(-5, 5), Random.RandomRangeInt(0, 360), Random.RandomRangeInt(-5, 5));
		if (Random.RandomRangeInt(0, 100) > 50)
		{
		    GameObject bottle2 = GameObject.Instantiate(GameObject.Find("gooBottle"));
		    bottle2.transform.parent = crate.transform;
		    bottle2.transform.localPosition = new Vector3(-0.52f, 5.8f, 3.25f);
		    if (!isOrigin)
		    {
			bottle2.transform.localPosition = new Vector3(5.3f, 5.6f, 0.25f);
		    }
		    bottle2.transform.rotation = Quaternion.Euler(Random.RandomRangeInt(-5, 5), Random.RandomRangeInt(0, 360), Random.RandomRangeInt(-5, 5));
		}
		if (RunState.Run.regionTier <= 1)
		{
		    for (int i = 0; i < crate.transform.Find("CratesRight").childCount; i++)
		    {
			crate.transform.Find("CratesRight").GetChild(i).GetChild(0).gameObject.GetComponent<MeshRenderer>().lightmapIndex = 0;
		    }
		}
		return;
	    }
	    else if (map[y][x].Contains("TO"))
	    {
		switch (map[y][x][2])
		{
		    case '1':
			GameObject bottles = new GameObject("gooBottles");
			bottles.transform.parent = GameObject.Find("scenery").transform;
			bottles.transform.localPosition = new Vector3((float)(x * 20), -0.25f, (float)(y * -20));
			GameObject bottle = GameObject.Instantiate(GameObject.Find("gooBottle"));
			bottle.transform.parent = bottles.transform;
			bottle.transform.localScale = new Vector3(2.8f, 2.8f, 2.8f);
			bottle.transform.localPosition = new Vector3(0, -0.2f, 0);
			bottle.transform.rotation = Quaternion.Euler(Random.RandomRangeInt(-12, 12), Random.RandomRangeInt(0, 360), Random.RandomRangeInt(-9, 9));
			GameObject bottle2 = GameObject.Instantiate(GameObject.Find("gooBottle"));
			bottle2.transform.parent = bottles.transform;
			bottle2.transform.localPosition = new Vector3(-1.7f, -0.2f, -3.25f);
			bottle2.transform.rotation = Quaternion.Euler(Random.RandomRangeInt(-12, 12), Random.RandomRangeInt(0, 360), Random.RandomRangeInt(-9, 9));
			GameObject bottle3 = GameObject.Instantiate(GameObject.Find("gooBottle"));
			bottle3.transform.parent = bottles.transform;
			bottle3.transform.localPosition = new Vector3(2.4f, -0.2f, -3.25f);
			bottle3.transform.rotation = Quaternion.Euler(Random.RandomRangeInt(-12, 12), Random.RandomRangeInt(0, 360), Random.RandomRangeInt(-9, 9));
			bottles.transform.rotation = Quaternion.Euler(Random.RandomRangeInt(-5, 5), Random.RandomRangeInt(0, 360), Random.RandomRangeInt(-5, 5));
			break;
		    case '2':
			GameObject flyingbooks = GameObject.Instantiate(GameObject.Find("floatingBook"));
			flyingbooks.transform.parent = GameObject.Find("scenery").transform;
			flyingbooks.transform.localPosition = new Vector3((float)(x * 20), 9.5f, (float)(y * -20));
			flyingbooks.transform.rotation = Quaternion.Euler(Random.RandomRangeInt(-10, 10), Random.RandomRangeInt(0, 360), Random.RandomRangeInt(-10, 10));
			for (int i = 0; i < flyingbooks.transform.childCount; i++)
			{
			    flyingbooks.transform.GetChild(i).gameObject.GetComponent<SineWaveMovement>().originalPosition.x += Random.RandomRangeInt(-3, 3);
			    flyingbooks.transform.GetChild(i).gameObject.GetComponent<SineWaveMovement>().originalPosition.y += Random.RandomRangeInt(-3, 3);
			    flyingbooks.transform.GetChild(i).gameObject.GetComponent<SineWaveMovement>().originalPosition.z += Random.RandomRangeInt(-3, 3);
			    List<Color> colors = new List<Color> { new Color(1, 1, 1, 1), new Color(0.65f, 1, 0.65f, 1), new Color(1, 0.65f, 0.65f, 1), new Color(0.65f, 0.65f, 1, 1) };
			    flyingbooks.transform.GetChild(i).gameObject.GetComponent<MeshRenderer>().material.color = colors[Random.RandomRangeInt(0, colors.Count)];
			}
			break;
		    case '3':
			GameObject gameObject = GameObject.Instantiate(GameObject.Find("wall"));
			gameObject.name = "x" + x.ToString() + " y" + y.ToString();
			gameObject.transform.parent = GameObject.Find("walls").transform;
			gameObject.transform.Find("BrickGround").localPosition = new Vector3(0, 0, 0);
			gameObject.transform.position = new Vector3((float)(x * 20), 6f, (float)(y * -20 + -9));
			flyingbooks = GameObject.Instantiate(GameObject.Find("floatingBook"));
			flyingbooks.transform.parent = GameObject.Find("scenery").transform;
			flyingbooks.transform.localPosition = new Vector3((float)(x * 20), 9.5f, (float)(y * -20));
			flyingbooks.transform.rotation = Quaternion.Euler(Random.RandomRangeInt(-10, 10), Random.RandomRangeInt(0, 360), Random.RandomRangeInt(-10, 10));
			for (int i = 0; i < flyingbooks.transform.childCount; i++)
			{
			    flyingbooks.transform.GetChild(i).gameObject.GetComponent<SineWaveMovement>().originalPosition.x += Random.RandomRangeInt(-3, 3);
			    flyingbooks.transform.GetChild(i).gameObject.GetComponent<SineWaveMovement>().originalPosition.y += Random.RandomRangeInt(-3, 3);
			    flyingbooks.transform.GetChild(i).gameObject.GetComponent<SineWaveMovement>().originalPosition.z += Random.RandomRangeInt(-3, 3);
			    List<Color> colors = new List<Color> { new Color(1, 1, 1, 1), new Color(0.65f, 1, 0.65f, 1), new Color(1, 0.65f, 0.65f, 1), new Color(0.65f, 0.65f, 1, 1) };
			    flyingbooks.transform.GetChild(i).gameObject.GetComponent<MeshRenderer>().material.color = colors[Random.RandomRangeInt(0, colors.Count)];
			}
			gameObject.transform.rotation = Quaternion.Euler(new Vector3(90, 0, 0));
			gameObject.transform.localScale = new Vector3(20f, 20f, 1);
			gameObject.transform.position += new Vector3(0f, 0, 0.5f);
			float offset = UnityEngine.Random.Range(0.001f, .0150f);
			gameObject.transform.position = new Vector3(gameObject.transform.position.x, offset, gameObject.transform.position.z);
			gameObject.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.color = new Color(0, 0, 0, 1);
			gameObject.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.mainTexture = WallTextures.none;
			gameObject.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.shaderKeywords = new string[0];
			break;
		    case '4':
			GameObject easel = GameObject.Instantiate(GameObject.Find("easel"));
			easel.transform.position = new Vector3((float)(x * 20) + 3, 11f, (float)(y * -20));
			easel.transform.localScale = new Vector3(7.5f, 7.5f, 7.5f);
			easel.transform.rotation = Quaternion.Euler(0, 222, 0);
			easel.transform.Find("Easel").Find("EaselAnim").GetChild(3).gameObject.GetComponent<BoxCollider>().size = new Vector3(0, 0, 0);
			easel.transform.Find("Easel").Find("EaselAnim").GetChild(3).Find("Quad").Find("CardBase").Find("RenderStatsLayer").Find("BendableCard").Find("Mesh").gameObject.GetComponent<SkinnedMeshRenderer>().materials[0].mainTexture = Tools.getImage("finalecardback.png");
			easel.transform.Find("Easel").Find("EaselAnim").GetChild(3).Find("Quad").Find("CardBase").Find("RenderStatsLayer").Find("BendableCard").Find("Mesh").gameObject.GetComponent<SkinnedMeshRenderer>().materials[1].mainTexture = Tools.getImage("finalecardbacknobars.png");
			easel.transform.parent = GameObject.Find("scenery").transform;
			easel.transform.Find("Easel").Find("EaselAnim").GetChild(3).gameObject.name = "DeathCard";
			break;
		    case '5':
			GameObject magnificus = GameObject.Find("MagnificusAnim");
			magnificus.transform.position = new Vector3((float)(x * 20) + 0.3f, 15f, (float)(y * -20));
			magnificus.transform.localScale = new Vector3(2.75f, 2.75f, 2.75f);
			magnificus.transform.rotation = Quaternion.Euler(0, 0, 0);
			break;
		}
		return;
	    }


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
	    GameObject node = GameObject.Instantiate(new GameObject());
	    node.name = "x" + x.ToString() + " y" + y.ToString();
	    node.transform.parent = GameObject.Find("NavigationGrid").transform;
	    NavigationZone3D navigationZone3D = node.AddComponent<NavigationZone3D>();
	    node.transform.position = new Vector3((float)(x * 20), -9.72f, (float)(y * -20));
	    GameObject.Find("NavigationGrid").GetComponent<NavigationGrid>().zones[x, y] = navigationZone3D;

	    if (map[y][x] == "-")
	    {
		node.GetComponent<NavigationZone3D>().events = new List<NavigationEvent>();
		return;
	    }

	    if (map[y][x] == "MCL")
	    {
		/*GameObject monocle = new GameObject("Monocle");
		  monocle.transform.parent = GameObject.Find("GameEnvironment").transform;
		  monocle.AddComponent<SpriteRenderer>();
		  monocle.GetComponent<SpriteRenderer>().sprite = Tools.getSprite("monocle.png");
		  monocle.transform.localScale = new Vector3(5, 5, 5);
		  monocle.transform.rotation = Quaternion.Euler(89.5f, 262, 0);
		  monocle.transform.position = new Vector3(25.35f, 11.02f, -16.75f);*/
		node.GetComponent<NavigationZone3D>().events.Add(Generation.getMonocle);
	    }
	    else if (map[y][x] == "DMY" && !cleared.Contains("x" + x + " y" + y))
	    {
		GameObject monocle = new GameObject("Monocle");
		monocle.transform.parent = GameObject.Find("x4 y1 dummy").transform;
		monocle.AddComponent<SpriteRenderer>();
		monocle.GetComponent<SpriteRenderer>().sprite = Tools.getSprite("monocle.png");
		monocle.transform.localScale = new Vector3(0.006f, 0.006f, 0.006f);
		monocle.transform.rotation = Quaternion.Euler(0f, 353f, 0f);
		monocle.transform.position = new Vector3(81.25f, 19.2f, -21.5f);
		node.GetComponent<NavigationZone3D>().events.Add(Generation.dummyFight);
	    }

	    if (map[y][x].Contains("EX"))
	    {
		if (map[y][x] == "EX1")
		{
		    GameObject gameObject = GameObject.Instantiate(GameObject.Find("wall"));
		    gameObject.name = "trapdoor";
		    gameObject.transform.parent = GameObject.Find("walls").transform;
		    gameObject.transform.Find("BrickGround").localPosition = new Vector3(0, 0, 0);
		    gameObject.transform.position = new Vector3((float)(x * 20), 6f, (float)(y * -20) - 9);
		    gameObject.transform.rotation = Quaternion.Euler(new Vector3(90, 90, 0));
		    gameObject.transform.localScale = new Vector3(15f, 15f, 1);
		    gameObject.transform.position += new Vector3(-2.5f, 0, 0f);
		    gameObject.transform.position = new Vector3(gameObject.transform.position.x, 0.01f, gameObject.transform.position.z);
		    gameObject.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.color = new Color(1, 1, 1, 1);
		    gameObject.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.mainTextureOffset = new Vector2(0, 0);
		    gameObject.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.mainTextureScale = new Vector2(1, 1);
		    gameObject.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.mainTexture = WallTextures.trapdoor;
		    gameObject.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.SetTexture("_BumpMap", Tools.getImage("trapdoornormal.png"));
		    node.GetComponentInChildren<NavigationZone3D>().events.Add(Generation.edaxioTrapdoor);
		}
		else if (map[y][x] == "EXA")
		{
		    GameObject icon2 = GameObject.Instantiate<GameObject>(GameObject.Find("nodeIconBase"));
		    icon2.name = "nodeIcon";
		    icon2.transform.Find("Frame").Find("CanvasQuad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Generation.edaxioTex;
		    icon2.transform.position = new Vector3(node.transform.position.x, 13f, node.transform.position.z);
		    Generation.nodes.Add(icon2);
		    icon2.transform.position = new Vector3(node.transform.position.x + 1f, 13f, node.transform.position.z);
		    node.GetComponentInChildren<NavigationZone3D>().events.Add(Generation.edaxioNode);
		    icon2.transform.parent = node.transform;
		}
	    }
	    else if (map[y][x] == "MRR")
	    {
		GameObject gameObject = GameObject.Instantiate(GameObject.Find("wall"));
		gameObject.name = "x" + x.ToString() + " y" + y.ToString();
		gameObject.transform.parent = GameObject.Find("walls").transform;
		gameObject.transform.Find("BrickGround").localPosition = new Vector3(0, 0, 0);
		gameObject.transform.position = new Vector3((float)(x * 20), 15.15f, (float)(y * -20 + -9));
		gameObject.transform.rotation = Quaternion.Euler(new Vector3(0, 90, 0));
		gameObject.transform.position += new Vector3(-10, 0, 0);
		gameObject.transform.localScale = new Vector3(20, 30.5f, 20.4f);
		GameObject.Destroy(gameObject.transform.Find("BrickGround").gameObject);
		GameObject mirrorFrame = new GameObject("mirrorFrame");
		mirrorFrame.transform.parent = gameObject.transform;
		mirrorFrame.transform.localPosition = new Vector3(0, 0.015f, 0);
		mirrorFrame.transform.localScale = new Vector3(0.825f, 0.54f, 1);
		mirrorFrame.transform.rotation = Quaternion.Euler(0, 0, 0);
		gameObject.transform.Find("mirrorFrame").gameObject.AddComponent<SpriteRenderer>();
		gameObject.transform.Find("mirrorFrame").gameObject.GetComponent<SpriteRenderer>().sprite = Tools.getSprite("mirror.png");
		mirrorFrame.transform.localRotation = Quaternion.Euler(0, 0, 0);
		GameObject reflection = GameObject.Instantiate(Resources.Load("prefabs/map/CompositeFigurine") as GameObject);
		reflection.transform.parent = GameObject.Find("GameEnvironment").transform;
		reflection.name = "reflection";
		reflection.transform.localScale = new Vector3(25, 25, 25);
		reflection.transform.position = new Vector3((float)(x * 20), -1.5f, (float)(y * -40));
		reflection.transform.rotation = Quaternion.Euler(0, 270, 0);
		node.name = "mirror";
		reflection.GetComponent<CompositeFigurine>().Generate(RunState.Run.playerAvatarHead, RunState.Run.playerAvatarArms, RunState.Run.playerAvatarBody);
		node.GetComponent<NavigationZone3D>().events.Add(Generation.mirrorIn);
		if (config.isometricMode)
		{
		    GameObject wallcover = GameObject.Instantiate(gameObject);
		    wallcover.name = "x" + x.ToString() + " y" + y.ToString() + " cover";
		    wallcover.transform.parent = GameObject.Find("walls").transform;
		    wallcover.transform.Find("BrickGround").localPosition = new Vector3(0, 0, 0);
		    Vector3 offset = new Vector3(10, 0, 0);
		    float yOffset = UnityEngine.Random.Range(0.0000f, .0150f);
		    wallcover.transform.position = new Vector3((float)(x * 20), 31f + yOffset, (float)(y * -20 + -9)) + offset;
		    wallcover.transform.localScale = new Vector3(20, 20, 1);
		    wallcover.transform.localRotation = Quaternion.Euler(90, 0, 0);
		    wallcover.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.mainTextureScale = new Vector2(1, 1);
		    wallcover.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.color = new Color(0.3f, 0.3f, 0.3f, 1);
		    wallcover.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.mainTexture = WallTextures.dungeon;
		    wallcover.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.SetTexture("_BumpMap", WallTextures.dungeonNormal);
		    wallcover.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().lightmapIndex = 1;
		    GameObject.Destroy(wallcover.transform.GetChild(1).gameObject);

		    GameObject ceiling = GameObject.Instantiate(GameObject.Find("DungeonFloor"));
		    ceiling.name = "mirrorCeiling";
		    ceiling.transform.parent = mirrorFrame.transform;

		    ceiling.transform.localRotation = Quaternion.Euler(90, 0, 0);
		    ceiling.transform.localPosition = new Vector3(-2.5f, 0.95f, 3);
		    ceiling.transform.localScale = new Vector3(6.5f, 4.5f, 1);
		    ceiling.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.mainTextureScale = new Vector2(5, 5);

		}
	    }
	    else if (map[y][x] == "MR1")
	    {
		node.GetComponent<NavigationZone3D>().events.Add(Generation.mirrorClose);
	    }
	    else if (map[y][x] == "MR2")
	    {
		node.GetComponent<NavigationZone3D>().events.Add(Generation.mirrorExit);
	    }
	    /*
	      if (Random.RandomRangeInt(0, 100) > 35 && RunState.Run.regionTier == 1)
	      {
	      GameObject theHole = GameObject.Instantiate(GameObject.Find("wall"));
	      theHole.name = "x" + x.ToString() + " y" + y.ToString() + " floor";
	      theHole.transform.parent = GameObject.Find("walls").transform;
	      theHole.transform.Find("BrickGround").localPosition = new Vector3(0, 0, 0);
	      theHole.transform.position = new Vector3((float)(x * 20), 6f, (float)(y * -20 + -9));
	      theHole.transform.rotation = Quaternion.Euler(new Vector3(90, 0, 0));
	      theHole.transform.localScale = new Vector3(20f, 20f, 1);
	      theHole.transform.position += new Vector3(0f, 0, 0f);
	      int yModif = Random.RandomRangeInt(0, 50);
	      float yModif2 = yModif /= 100;
	      theHole.transform.position = new Vector3(theHole.transform.position.x, 0.01f + yModif, theHole.transform.position.z);
	      theHole.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.color = new Color(0.4f, 0.4f, 0.4f, 1);
	      theHole.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.mainTexture = (Resources.Load("art/generictexture3d/roughrock/Rough_rock_003_COLOR") as Texture2D);
	      theHole.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.shaderKeywords = new string[0];
	      node.GetComponent<NodeFootstepSound>().FootstepSound = FirstPersonController.FootstepSound.Stone;
	      }
	    */
	    if (cleared.Contains("x" + x + " y" + y))
	    {
		if (map[y][x] == "EVN" || map[y][x] == "CR")
		{
		    nodesLoaded++;
		}
		if (map[y][x].Contains("BRUNE"))
		{
		    string id = map[y][x].Split(';')[1];
		    Debug.Log(id);
		    node.AddComponent<RuneBattle>().runes = GameObject.Find("pedestalClue" + (id)).GetComponent<RuneHint>();
		    node.GetComponent<RuneBattle>().runes.revealSolution();
		}
		return;
	    }
	    switch (map[y][x])
	    {
		case "S":
		    GameObject icon2 = GameObject.Instantiate<GameObject>(GameObject.Find("nodeIconBase"));
		    icon2.name = "nodeIcon";
		    icon2.transform.localRotation = Quaternion.Euler(0, 180, 0);
		    icon2.transform.Find("Frame").Find("CanvasQuad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Generation.shopTex;
		    icon2.transform.position = new Vector3(node.transform.position.x, 13f, node.transform.position.z);
		    Generation.nodes.Add(icon2);
		    icon2.transform.position = new Vector3(node.transform.position.x + 1f, 13f, node.transform.position.z);
		    node.GetComponentInChildren<NavigationZone3D>().events.Add(Generation.shop);
		    icon2.transform.parent = node.transform;
		    break;
		case "B":
		    icon2 = GameObject.Instantiate<GameObject>(GameObject.Find("nodeIconBase"));
		    icon2.name = "nodeIcon";
		    icon2.transform.Find("Frame").Find("CanvasQuad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Generation.battleTex;
		    icon2.transform.position = new Vector3(node.transform.position.x, 13f, node.transform.position.z);
		    Generation.nodes.Add(icon2);
		    icon2.transform.position = new Vector3(node.transform.position.x + 1f, 13f, node.transform.position.z);
		    node.GetComponentInChildren<NavigationZone3D>().events.Add(Generation.cardBattle);
		    icon2.transform.parent = node.transform;
		    if (RunState.Run.regionTier == 0 && MagSave.layout.Contains("3"))
		    {
			icon2.transform.position = new Vector3(node.transform.position.x, 34.28f, node.transform.position.z);
		    }
		    break;
		case "B1":
		    icon2 = GameObject.Instantiate<GameObject>(GameObject.Find("nodeIconBase"));
		    icon2.name = "nodeIcon";
		    icon2.transform.Find("Frame").Find("CanvasQuad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Generation.goobossTex;
		    icon2.transform.position = new Vector3(node.transform.position.x, 13f, node.transform.position.z);
		    Generation.nodes.Add(icon2);
		    icon2.transform.position = new Vector3(node.transform.position.x + 1f, 13f, node.transform.position.z);
		    node.GetComponentInChildren<NavigationZone3D>().events.Add(Generation.gooBattle);
		    icon2.transform.parent = node.transform;
		    break;
		case "B2":
		    icon2 = GameObject.Instantiate<GameObject>(GameObject.Find("nodeIconBase"));
		    icon2.name = "nodeIcon";
		    icon2.transform.Find("Frame").Find("CanvasQuad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Generation.pikebossTex;
		    icon2.transform.position = new Vector3(node.transform.position.x, 13f, node.transform.position.z);
		    Generation.nodes.Add(icon2);
		    icon2.transform.position = new Vector3(node.transform.position.x + 1f, 13f, node.transform.position.z);
		    node.GetComponentInChildren<NavigationZone3D>().events.Add(Generation.pikeBattle);
		    icon2.transform.parent = node.transform;
		    break;
		case "B3":
		    icon2 = GameObject.Instantiate<GameObject>(GameObject.Find("nodeIconBase"));
		    icon2.name = "nodeIcon";
		    icon2.transform.Find("Frame").Find("CanvasQuad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Generation.stimbossTex;
		    icon2.transform.position = new Vector3(node.transform.position.x, 13f, node.transform.position.z);
		    Generation.nodes.Add(icon2);
		    icon2.transform.position = new Vector3(node.transform.position.x + 1f, 13f, node.transform.position.z);
		    node.GetComponentInChildren<NavigationZone3D>().events.Add(Generation.stimBattle);
		    icon2.transform.parent = node.transform;
		    break;
		case "B4":
		    GameObject.Find("MagnificusAnim").transform.position = new Vector3(node.transform.position.x + 0.575f, 25.7f, node.transform.position.z + 20);
		    node.GetComponentInChildren<NavigationZone3D>().events.Add(Generation.magBattle);
		    break;
		case "DEATH":
		    node.GetComponentInChildren<NavigationZone3D>().events = new List<NavigationEvent> { Generation.deathCard };
		    break;
		case "E":
		    icon2 = GameObject.Instantiate<GameObject>(GameObject.Find("nodeIconBase"));
		    icon2.name = "nodeIcon";
		    icon2.transform.Find("Frame").Find("CanvasQuad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Generation.bleachTex;
		    icon2.transform.position = new Vector3(node.transform.position.x, 13f, node.transform.position.z);
		    Generation.nodes.Add(icon2);
		    icon2.transform.position = new Vector3(node.transform.position.x + 1f, 13f, node.transform.position.z);
		    node.GetComponentInChildren<NavigationZone3D>().events.Add(Generation.bleach);
		    icon2.transform.parent = node.transform;
		    break;
		case "EN":
		    icon2 = GameObject.Instantiate<GameObject>(GameObject.Find("nodeIconBase"));
		    icon2.name = "nodeIcon";
		    icon2.transform.Find("Frame").Find("CanvasQuad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Generation.enchantTex;
		    icon2.transform.position = new Vector3(node.transform.position.x, 13f, node.transform.position.z);
		    Generation.nodes.Add(icon2);
		    icon2.transform.position = new Vector3(node.transform.position.x + 1f, 13f, node.transform.position.z);
		    node.GetComponentInChildren<NavigationZone3D>().events.Add(Generation.enchant);
		    icon2.transform.parent = node.transform;
		    break;
		case "EVN":
		    icon2 = GameObject.Instantiate<GameObject>(GameObject.Find("nodeIconBase"));
		    icon2.name = "nodeIcon";
		    icon2.transform.position = new Vector3(node.transform.position.x, 13f, node.transform.position.z);
		    Generation.nodes.Add(icon2);
		    icon2.transform.position = new Vector3(node.transform.position.x + 1f, 13f, node.transform.position.z);
		    icon2.transform.parent = node.transform;
		    string spawnNodeName = "bleach";

		    if (!loading)
		    {
			List<string> nodesPool = new List<string>();
			foreach(KeyValuePair<string,Vector2> spawnNode in spawnableNodes) {
			    Debug.Log(spawnNode.Key + " is weight: " + spawnNode.Value.x + " with remaining: " + spawnNode.Value.y);
			    for (int i = 0; i < spawnNode.Value.x; i++) {
				nodesPool.Add(spawnNode.Key);
			    }
			}
			int random = UnityEngine.Random.RandomRangeInt(0, nodesPool.Count);
			if (nodesPool.Count <= 0) {
			    Debug.Log("Chaos!!");   
			    foreach(KeyValuePair<string,Vector2> spawnNode in spawnableNodes)
				nodesPool.Add(spawnNode.Key);
			    random = UnityEngine.Random.RandomRangeInt(0, nodesPool.Count);
			}
			spawnNodeName = nodesPool[random];
		    } else {
			spawnNodeName = allNodes[nodesLoaded];
		    }

		    switch (spawnNodeName)
		    {
			default:
			case "bleach":
			    icon2.transform.Find("Frame").Find("CanvasQuad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Generation.bleachTex;
			    node.GetComponentInChildren<NavigationZone3D>().events.Add(Generation.bleach);
			    break;
			case "enchant":
			    icon2.transform.Find("Frame").Find("CanvasQuad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Generation.enchantTex;
			    node.GetComponentInChildren<NavigationZone3D>().events = new List<NavigationEvent> { Generation.enchant };
			    break;
			case "costchng":
			    icon2.transform.Find("Frame").Find("CanvasQuad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Generation.costchngTex;
			    node.GetComponentInChildren<NavigationZone3D>().events = new List<NavigationEvent> { Generation.costChange };
			    break;
			case "goobert":
			    icon2.transform.Find("Frame").Find("CanvasQuad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Generation.copyTex;
			    node.GetComponentInChildren<NavigationZone3D>().events = new List<NavigationEvent> { Generation.copyCard };
			    break;
			case "merge":
			    icon2.transform.Find("Frame").Find("CanvasQuad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Generation.mergeTex;
			    node.GetComponentInChildren<NavigationZone3D>().events = new List<NavigationEvent> { Generation.mergeCard };
			    break;
			case "spellupgrade":
			    icon2.transform.Find("Frame").Find("CanvasQuad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Generation.spellUpgradeTex;
			    node.GetComponentInChildren<NavigationZone3D>().events = new List<NavigationEvent> { Generation.spellUpgrade };
			    break;
			case "cauldron":
			    icon2.transform.Find("Frame").Find("CanvasQuad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Generation.cauldronTex;
			    node.GetComponentInChildren<NavigationZone3D>().events = new List<NavigationEvent> { Generation.cauldronEvent };
			    break;
			case "painting":
			    icon2.transform.Find("Frame").Find("CanvasQuad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Generation.paintTex;
			    node.GetComponentInChildren<NavigationZone3D>().events = new List<NavigationEvent> { Generation.cardPainting };
			    break;
		    }
		    if (!loading) {
			Vector2 weightVector = spawnableNodes[spawnNodeName];
			weightVector.y -= 1;
			if (weightVector.y <= 0)
			    weightVector.x = 0;
			else
			    weightVector.x -= weightVector.x / (weightVector.y + 1);
			spawnableNodes[spawnNodeName] = weightVector;
			SavedVars.GeneratedEvents += spawnNodeName + ";";
		    }
		    nodesLoaded++;
		    break;
		case "N1":
		    if (SaveManager.saveFile.ascensionActive)
		    {
			icon2 = GameObject.Instantiate<GameObject>(GameObject.Find("nodeIconBase"));
			icon2.name = "nodeIcon";
			icon2.transform.Find("Frame").Find("CanvasQuad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Generation.draftingTex;
			icon2.transform.position = new Vector3(node.transform.position.x, 13f, node.transform.position.z);
			Generation.nodes.Add(icon2);
			icon2.transform.position = new Vector3(node.transform.position.x + 1f, 13f, node.transform.position.z);
			node.GetComponentInChildren<NavigationZone3D>().events.Add(Generation.drafting);
			icon2.transform.parent = node.transform;
		    }
		    else
		    {
			icon2 = GameObject.Instantiate<GameObject>(GameObject.Find("nodeIconBase"));
			icon2.name = "nodeIcon";
			icon2.transform.Find("Frame").Find("CanvasQuad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Generation.cardTex;
			icon2.transform.position = new Vector3(node.transform.position.x, 13f, node.transform.position.z);
			Generation.nodes.Add(icon2);
			icon2.transform.position = new Vector3(node.transform.position.x + 1f, 13f, node.transform.position.z);
			node.GetComponentInChildren<NavigationZone3D>().events.Add(Generation.cardSelect);
			icon2.transform.parent = node.transform;
		    }
		    break;
		case "N2":
		    if (SaveManager.saveFile.ascensionActive)
		    {
			icon2 = GameObject.Instantiate<GameObject>(GameObject.Find("nodeIconBase"));
			icon2.name = "nodeIcon";
			icon2.transform.Find("Frame").Find("CanvasQuad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Generation.draftingTex;
			icon2.transform.position = new Vector3(node.transform.position.x, 13f, node.transform.position.z);
			Generation.nodes.Add(icon2);
			icon2.transform.position = new Vector3(node.transform.position.x + 1f, 13f, node.transform.position.z);
			node.GetComponentInChildren<NavigationZone3D>().events.Add(Generation.drafting);
			icon2.transform.parent = node.transform;
		    }
		    break;
		case "C":
		    icon2 = GameObject.Instantiate<GameObject>(GameObject.Find("nodeIconBase"));
		    icon2.name = "nodeIcon";
		    icon2.transform.Find("Frame").Find("CanvasQuad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Generation.cardTex;
		    icon2.transform.position = new Vector3(node.transform.position.x, 13f, node.transform.position.z);
		    Generation.nodes.Add(icon2);
		    icon2.transform.position = new Vector3(node.transform.position.x + 1f, 13f, node.transform.position.z);
		    node.GetComponentInChildren<NavigationZone3D>().events.Add(Generation.cardSelect);
		    icon2.transform.parent = node.transform;
		    break;
		case "FC":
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
			icon2 = GameObject.Instantiate<GameObject>(GameObject.Find("nodeIconBase"));
			icon2.name = "nodeIcon";
			icon2.transform.Find("Frame").Find("CanvasQuad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Generation.edaxioTex;
			icon2.transform.position = new Vector3(node.transform.position.x, 13f, node.transform.position.z);
			Generation.nodes.Add(icon2);
			icon2.transform.position = new Vector3(node.transform.position.x + 1f, 13f, node.transform.position.z);
			node.GetComponentInChildren<NavigationZone3D>().events.Add(Generation.edaxioNode);
			icon2.transform.parent = node.transform;
		    }
		    else
		    {
			icon2 = GameObject.Instantiate<GameObject>(GameObject.Find("nodeIconBase"));
			icon2.name = "nodeIcon";
			icon2.transform.Find("Frame").Find("CanvasQuad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Generation.spellTex;
			icon2.transform.position = new Vector3(node.transform.position.x, 13f, node.transform.position.z);
			Generation.nodes.Add(icon2);
			icon2.transform.position = new Vector3(node.transform.position.x + 1f, 13f, node.transform.position.z);
			node.GetComponentInChildren<NavigationZone3D>().events.Add(Generation.spellSelect);
			icon2.transform.parent = node.transform;
		    }
		    break;
		case "CC":
		    icon2 = GameObject.Instantiate<GameObject>(GameObject.Find("nodeIconBase"));
		    icon2.name = "nodeIcon";
		    icon2.transform.Find("Frame").Find("CanvasQuad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Generation.costTex;
		    icon2.transform.position = new Vector3(node.transform.position.x, 13f, node.transform.position.z);
		    Generation.nodes.Add(icon2);
		    icon2.transform.position = new Vector3(node.transform.position.x + 1f, 13f, node.transform.position.z);
		    node.GetComponentInChildren<NavigationZone3D>().events.Add(Generation.costSelect);
		    icon2.transform.parent = node.transform;
		    break;
		case "CS":
		    icon2 = GameObject.Instantiate<GameObject>(GameObject.Find("nodeIconBase"));
		    icon2.name = "nodeIcon";
		    icon2.transform.Find("Frame").Find("CanvasQuad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Generation.spellTex;
		    icon2.transform.position = new Vector3(node.transform.position.x, 13f, node.transform.position.z);
		    Generation.nodes.Add(icon2);
		    icon2.transform.position = new Vector3(node.transform.position.x + 1f, 13f, node.transform.position.z);
		    node.GetComponentInChildren<NavigationZone3D>().events.Add(Generation.spellSelect);
		    icon2.transform.parent = node.transform;
		    break;
		case "CR":
		    icon2 = GameObject.Instantiate<GameObject>(GameObject.Find("nodeIconBase"));
		    icon2.name = "nodeIcon";
		    icon2.transform.position = new Vector3(node.transform.position.x, 13f, node.transform.position.z);
		    Generation.nodes.Add(icon2);
		    icon2.transform.position = new Vector3(node.transform.position.x + 1f, 13f, node.transform.position.z);
		    icon2.transform.parent = node.transform;
		    int rand = UnityEngine.Random.RandomRangeInt(0, 100);
		    if (loading)
		    {
			switch (allNodes[nodesLoaded])
			{
			    case "spellselect":
				icon2.transform.Find("Frame").Find("CanvasQuad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Generation.spellTex;
				node.GetComponentInChildren<NavigationZone3D>().events.Add(Generation.spellSelect);
				break;
			    case "costselect":
				icon2.transform.Find("Frame").Find("CanvasQuad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Generation.costTex;
				node.GetComponentInChildren<NavigationZone3D>().events.Add(Generation.costSelect);
				break;
			    default:
				icon2.transform.Find("Frame").Find("CanvasQuad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Generation.cardTex;
				node.GetComponentInChildren<NavigationZone3D>().events.Add(Generation.cardSelect);
				break;
			}
			nodesLoaded++;
			break;
		    }
		    if (rand < 7)
		    {
			icon2.transform.Find("Frame").Find("CanvasQuad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Generation.spellTex;
			node.GetComponentInChildren<NavigationZone3D>().events.Add(Generation.spellSelect);
			if (!loading) { SavedVars.GeneratedEvents += "spellselect;"; }
		    }
		    else if (rand < 34)
		    {
			icon2.transform.Find("Frame").Find("CanvasQuad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Generation.costTex;
			node.GetComponentInChildren<NavigationZone3D>().events.Add(Generation.costSelect);
			if (!loading) { SavedVars.GeneratedEvents += "costselect;"; }
		    }
		    else if (rand < 101)
		    {
			icon2.transform.Find("Frame").Find("CanvasQuad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Generation.cardTex;
			node.GetComponentInChildren<NavigationZone3D>().events.Add(Generation.cardSelect);
			if (!loading) { SavedVars.GeneratedEvents += "cardselect;"; }
		    }
		    nodesLoaded++;
		    break;
		case "T1":
		case "T2":
		case "T3":
		    GameObject goobertWarp = GameObject.Instantiate<GameObject>(ResourceBank.Get<GameObject>("prefabs/factoryindoors/GemPedestal3D"));
		    goobertWarp.AddComponent<BossTeleporter3D>();
		    goobertWarp.transform.parent = GameObject.Find("GameEnvironment").transform;
		    goobertWarp.transform.position = new Vector3((float)(x * 20), 5.4975f, (float)(y * -20));
		    goobertWarp.transform.rotation = Quaternion.Euler(0, 270, 0);
		    goobertWarp.transform.Find("Rotators").gameObject.SetActive(false);
		    goobertWarp.transform.Find("Shadow").gameObject.SetActive(true);
		    goobertWarp.transform.Find("Shadow").gameObject.GetComponent<MeshRenderer>().material.color = new Color(0, 0, 0, 1);
		    goobertWarp.transform.Find("Shadow").localRotation = Quaternion.Euler(90, 0, 0);
		    goobertWarp.transform.Find("Shadow").position = new Vector3(80f, 0f, -80);
		    goobertWarp.transform.Find("Gem").gameObject.SetActive(false);
		    goobertWarp.transform.localScale = new Vector3(1, 1, 1);
		    string prefab = "emeraldMoxPref";
		    Color lightColor = new Color(0.8f, 1, 0.8f, 1);
		    if (map[y][x] == "T2")
		    {
			prefab = "rubyMoxPref";
			lightColor = new Color(1f, 0.9f, 0.8f, 1);
		    }
		    else if (map[y][x] == "T3")
		    {
			prefab = "sapphireMoxPref";
			lightColor = new Color(0.8f, 0.8f, 0.1f, 1);
		    }
		    GameObject mox = GameObject.Instantiate(GameObject.Find(prefab));
		    mox.name = "pedestalMox";
		    mox.transform.parent = goobertWarp.transform;
		    mox.transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
		    if (map[y][x] == "T3")
		    {
			mox.transform.localScale = new Vector3(1.8f, 1.8f, 1.8f);
		    }
		    mox.transform.localPosition = new Vector3(0, 13.63f, 0);

		    GameObject frontMox = GameObject.Instantiate(mox);
		    frontMox.transform.parent = goobertWarp.transform;
		    frontMox.transform.localPosition = new Vector3(-2.15f, 5f, 0);
		    frontMox.transform.localRotation = Quaternion.Euler(new Vector3(0, 90, 0));
		    frontMox.transform.localScale = new Vector3(0.75f, 0.75f, 0.75f);
		    frontMox.transform.Find("Gem").gameObject.GetComponent<MeshRenderer>().material = (Resources.Load("art/assets3d/gametable/robomodules/Unlit_Gems") as Material);

		    mox.AddComponent<SineWaveMovement>();
		    mox.GetComponent<SineWaveMovement>().originalPosition = new Vector3(0, 13.63f, 0);
		    mox.GetComponent<SineWaveMovement>().speed = 1;
		    mox.GetComponent<SineWaveMovement>().yMagnitude = 1;
		    mox.AddComponent<Light>().shadows = LightShadows.Hard;
		    mox.GetComponent<Light>().type = LightType.Point;
		    mox.GetComponent<Light>().intensity = 1;
		    mox.GetComponent<Light>().range = 250;
		    mox.GetComponent<Light>().color = lightColor;
		    if (map[y][x] == "T3") { mox.GetComponent<Light>().range = 200; }
		    mox.GetComponent<Light>().color = new Color(1, 1, 1, 1);
		    goobertWarp.GetComponent<ActiveIfStoryFlag>().enabled = false;
		    goobertWarp.SetActive(true);
		    GameObject.Destroy(node.GetComponent<NavigationZone3D>());
		    Generation.nodes.Add(mox);
		    goobertWarp.transform.Find("Shadow").position = new Vector3(80, 0.01f, -80);
		    goobertWarp.transform.Find("Shadow").localScale = new Vector3(30, 30, 42);
		    break;
		case "T21":
		case "T22":
		    GameObject bossWarp = GameObject.Instantiate<GameObject>(ResourceBank.Get<GameObject>("prefabs/factoryindoors/GemPedestal3D"));
		    bossWarp.AddComponent<BossTeleporter3D>();
		    GemPedestal3D instance = bossWarp.GetComponent<GemPedestal3D>();
		    List<MagnificusMod.BossPedestalRotator> rotators2 = new List<MagnificusMod.BossPedestalRotator>();
		    for (int i = 0; i < 3; i++)
		    {
			GameObject rotator = bossWarp.gameObject.transform.Find("Rotators").GetChild(i).gameObject;
			rotator.AddComponent<MagnificusMod.BossPedestalRotator>();

			List<Texture> textureOverrides = new List<Texture>(rotator.GetComponent<GemPedestalRotator3D>().iconTextures);

			textureOverrides[1] = Singleton<MagnificusMod.BossTeleporter3D>.Instance.textureOverrides[0];
			textureOverrides[6] = Singleton<MagnificusMod.BossTeleporter3D>.Instance.textureOverrides[1];
			textureOverrides[7] = Singleton<MagnificusMod.BossTeleporter3D>.Instance.textureOverrides[2];
			textureOverrides[9] = Singleton<MagnificusMod.BossTeleporter3D>.Instance.textureOverrides[3];
			textureOverrides[11] = Singleton<MagnificusMod.BossTeleporter3D>.Instance.textureOverrides[4];

			rotator.GetComponent<MagnificusMod.BossPedestalRotator>().iconTextures = textureOverrides;

			rotator.GetComponent<MagnificusMod.BossPedestalRotator>().startIndex = Random.RandomRangeInt(0, rotator.GetComponent<MagnificusMod.BossPedestalRotator>().iconTextures.Count);
			rotator.GetComponent<MagnificusMod.BossPedestalRotator>().IconIndex = rotator.GetComponent<MagnificusMod.BossPedestalRotator>().startIndex;

			rotator.GetComponent<MagnificusMod.BossPedestalRotator>().rotator = instance.gameObject.transform.Find("Rotators").GetChild(i).gameObject.GetComponent<GemPedestalRotator3D>().rotator;
			rotator.GetComponent<MagnificusMod.BossPedestalRotator>().iconRenderers = instance.gameObject.transform.Find("Rotators").GetChild(i).gameObject.GetComponent<GemPedestalRotator3D>().iconRenderers;
			rotator.GetComponent<MagnificusMod.BossPedestalRotator>().startIndex = instance.gameObject.transform.Find("Rotators").GetChild(i).gameObject.GetComponent<GemPedestalRotator3D>().startIndex;
			rotator.GetComponent<GemPedestalRotator3D>().enabled = false;

			rotator.transform.Find("Icon_1").gameObject.GetComponent<MeshRenderer>().material.mainTexture = rotator.GetComponent<MagnificusMod.BossPedestalRotator>().iconTextures[rotator.GetComponent<MagnificusMod.BossPedestalRotator>().startIndex];

			rotators2.Add(rotator.GetComponent<MagnificusMod.BossPedestalRotator>());
		    }
		    rotators2.ForEach(delegate (MagnificusMod.BossPedestalRotator x)
				      {
					  x.Rotated = (Action)Delegate.Combine(x.Rotated, new Action(instance.OnAnyRotatorPressed));
					  x.UpdateIcon();
				      });
		    bossWarp.GetComponent<BossTeleporter3D>().rotators2 = rotators2;
		    bossWarp.GetComponent<BossTeleporter3D>().Solution = SavedVars.BossTeleportSolution;
		    bossWarp.transform.parent = GameObject.Find("GameEnvironment").transform;
		    bossWarp.transform.position = new Vector3((float)(x * 20), 5.4975f, (float)(y * -20));
		    bossWarp.transform.rotation = Quaternion.Euler(0, 270, 0);
		    //bossWarp.transform.Find("Rotators").gameObject.SetActive(false);
		    bossWarp.transform.Find("Shadow").gameObject.SetActive(false);
		    bossWarp.transform.Find("Gem").gameObject.SetActive(false);
		    bossWarp.transform.localScale = new Vector3(1, 1, 1);
		    prefab = "emeraldMoxPref";
		    if (map[y][x] == "T21")
		    {
			prefab = "rubyMoxPref";
		    }
		    else if (map[y][x] == "T22")
		    {
			prefab = "sapphireMoxPref";
		    }
		    mox = GameObject.Instantiate(GameObject.Find(prefab));
		    mox.name = "pedestalMox";
		    mox.transform.parent = bossWarp.transform;
		    mox.transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
		    mox.transform.localPosition = new Vector3(0, 13.63f, 0);
		    mox.AddComponent<SineWaveMovement>();
		    mox.GetComponent<SineWaveMovement>().originalPosition = new Vector3(0, 13.63f, 0);
		    mox.GetComponent<SineWaveMovement>().speed = 1;
		    mox.GetComponent<SineWaveMovement>().yMagnitude = 1;
		    bossWarp.GetComponent<ActiveIfStoryFlag>().enabled = false;
		    bossWarp.SetActive(true);
		    GameObject.Destroy(node.GetComponent<NavigationZone3D>());
		    Generation.nodes.Add(mox);
		    bossWarp.name = "bossTeleporter";
		    GameObject nodeName = new GameObject("x" + x + "y" + y);
		    nodeName.transform.parent = bossWarp.transform;
		    break;
		case "TR1":
		    node.GetComponentInChildren<NavigationZone3D>().events.Add(Generation.towerWarp);
		    break;
		case "TR2":
		    node.GetComponentInChildren<NavigationZone3D>().events.Add(Generation.towerWarpTwo);
		    break;
		case "TR3":
		    node.GetComponentInChildren<NavigationZone3D>().events.Add(Generation.towerWarpThree);
		    break;
		case "TR4":
		    node.GetComponentInChildren<NavigationZone3D>().events.Add(Generation.finalWarp);
		    break;
		case "1v1":
		    node.GetComponentInChildren<NavigationZone3D>().events.Add(Generation.leshyCardDialogue);
		    break;
		case "MXPDG":
		    node.GetComponentInChildren<NavigationZone3D>().events.Add(Generation.pedestalGuide);
		    break;
		case "SPWN":
		    node.AddComponent<OcclusionArea>();
		    break;
		case "MAGNR":

		    node.GetComponentInChildren<NavigationZone3D>().events.Add(Generation.gameOver);
		    break;
		case "EXTD":
		    GameObject gameObject = GameObject.Instantiate(GameObject.Find("wall"));
		    gameObject.name = "door";
		    gameObject.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.shaderKeywords = new string[0];
		    gameObject.transform.Find("BrickGround").localPosition = new Vector3(0, 0, 0);
		    gameObject.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.mainTextureOffset = new Vector2(0, 0);
		    gameObject.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.mainTextureScale = new Vector2(1, 1);
		    gameObject.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.color = new Color(1, 1, 1, 0);
		    gameObject.transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>().material.mainTexture = WallTextures.none;
		    gameObject.transform.position = new Vector3((float)(x * 20), 4.72f, (float)(y * -20 + -9));
		    gameObject.transform.localScale = new Vector3(7.25f, 10, 1);
		    gameObject.transform.rotation = Quaternion.Euler(0, 0, 0);
		    Generation.nodes.Add(gameObject);
		    break;
	    }
	    if (map[y][x].Contains("BL"))
	    {
		string[] ah = map[y][x].Split('L');
		string group = ah[1];
		GameObject icon2 = GameObject.Instantiate<GameObject>(GameObject.Find("nodeIconBase"));
		if (!connectedNodes.Contains(group))
		{
		    connectedNodes.Add(group);
		    connectedNodes.Add("N1");
		}
		else
		{
		    int num = int.Parse(connectedNodes[connectedNodes.IndexOf(group) + 1].Split('N')[1]);
		    num++;
		    connectedNodes[connectedNodes.IndexOf(group) + 1] = "N" + num;

		}
		string connectNodeNum = connectedNodes[connectedNodes.IndexOf(group) + 1].ToString();
		icon2.name = "nodeIconBL" + group + ";" + connectNodeNum;
		icon2.AddComponent<conectedNodes>();
		icon2.GetComponent<conectedNodes>().group = int.Parse(group);
		icon2.transform.Find("Frame").Find("CanvasQuad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Generation.battleTex;
		icon2.transform.position = new Vector3(node.transform.position.x, 13f, node.transform.position.z);
		Generation.nodes.Add(icon2);
		icon2.transform.position = new Vector3(node.transform.position.x + 1f, 13f, node.transform.position.z);
		node.GetComponentInChildren<NavigationZone3D>().events.Add(Generation.cardBattle);
		icon2.transform.parent = node.transform;
	    }
	    else if (map[y][x].Contains("BRUNE"))
	    {
		string id = map[y][x].Split(';')[1];
		Debug.Log("brune id: " + id);
		GameObject icon2 = GameObject.Instantiate<GameObject>(GameObject.Find("nodeIconBase"));
		icon2.name = "nodeIcon";
		icon2.transform.Find("Frame").Find("CanvasQuad").gameObject.GetComponent<MeshRenderer>().material.mainTexture = Generation.bleachbattleTex;
		icon2.transform.position = new Vector3(node.transform.position.x, 13f, node.transform.position.z);
		Generation.nodes.Add(icon2);
		icon2.transform.position = new Vector3(node.transform.position.x + 1f, 13f, node.transform.position.z);
		node.GetComponentInChildren<NavigationZone3D>().events.Add(Generation.bleachBattle);
		icon2.transform.parent = node.transform;
		node.AddComponent<RuneBattle>().runes = GameObject.Find("pedestalClue" + (id)).GetComponent<RuneHint>();
	    }
	}

        public static void makePedestalClue(GameObject pedestalSprite, int pedestalClues)
        {
            pedestalSprite.transform.localRotation = Quaternion.Euler(0, 0, 0);
            int[] solution = SavedVars.BossTeleportSolution;
            int solutionSprite = solution[pedestalClues];
            pedestalSprite.transform.localScale = new Vector3(6, 6, 6);
            string solutionName = Singleton<GemPedestalRotator3D>.Instance.iconTextures[solutionSprite].name;
            if (solutionName.Contains("_black"))
            {
                string[] splitName = solutionName.Split(new string[] { "_black" }, StringSplitOptions.None);
                solutionName = splitName[0] + splitName[1];
            }
            pedestalSprite.GetComponent<SpriteRenderer>().sprite = (RunState.Run.regionTier != 3) ? Tools.getSprite(solutionName + ".png") : Tools.getSprite("puzzlehint_unknown.png");
        }

        public static void makeBattleRoom(List<List<string>> map)
        {
            int[] size = { 0, 0 };
            size[1] = map.Count;
            int length = 0;
            for (int i = 0; i < map.Count; i++)
            {
                if (map[i].Count > length)
                {
                    length = map[i].Count;
                }
            }
            size[0] = length;
            GameObject battleRoom = GameObject.Instantiate(new GameObject());
            battleRoom.name = "battleRoom";
            for (int y = 0; y < size[1]; y++)
            {
                for (int x = 0; x < map[y].Count; x++)
                {
                    if (map[y][x][0] == 'W')
                    {
			generateWall(map, x, y, map[y][x][1], map[y][x][2], battleRoom.transform);
                    }
                }
            }

            battleRoom.transform.position = new Vector3(0, -100, 0);
        }

        public static void makeLayer(int layers)
        {
            for (int i = 1; i < layers; i++)
            {
                GameObject walls = GameObject.Instantiate(GameObject.Find("walls"));
                int oi = i + 1;
                walls.name = "walls layer " + oi;
                walls.transform.position = new Vector3(0, 50, 0);
                walls.transform.parent = GameObject.Find("GameEnvironment").transform;
            }
        }

    }
}
