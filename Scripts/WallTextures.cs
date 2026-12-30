using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using Tools = MagnificusMod.Tools;

namespace MagnificusMod
{
    public class WallTextures
    {
        public static Texture2D none;
        public static Texture2D goo;
        public static Texture gooNormal;
        public static List<Sprite> gooDrips = new List<Sprite>();
        public static Texture2D dungeon;
        public static Texture dungeonNormal;
        public static Texture2D castle;
        public static Texture castleNormal;
        public static Texture2D lava;
        public static Texture2D lavaNormal;
        public static Texture2D bookShelf;
        public static Texture2D lavafloor;
        public static Sprite manhole;
        public static Texture2D trapdoor;
        public static List<Sprite> runes = new List<Sprite>();
        public static Sprite minimapNode;
        public static List<Sprite> gridTiles = new List<Sprite>();
        public static List<Texture2D> cardBackTextures = new List<Texture2D>();

	public static Material[] WallMaterials = new Material[9];

        public static void getImages()
        {
            none = Tools.getImage("blank.png");
            goo = (Resources.Load("art/generictexture3d/goo/Goo_Color") as Texture2D);
            gooNormal = (Resources.Load("art/generictexture3d/goo/Goo_Normal") as Texture);
            gooDrips = new List<Sprite>();
            for (int i = 1; i < 12; i++)
            {
                gooDrips.Add(Tools.getSprite("goo_drip" + i + ".png"));
            }
            runes = new List<Sprite>();
            for (int i = 1; i < 17; i++)
            {
                runes.Add(Tools.getSprite("runes" + i + ".png"));
            }
            castle = Tools.getImage("castlewall.png");
            castleNormal = Tools.getImage("castlewallnormal.png");
            lava = Tools.getImage("LavaWall.png");
            lavaNormal = Tools.getImage("LavaWallNormal.png");
            dungeon = (Resources.Load("art/generictexture3d/stonewall/Stone_Wall_001_COLOR") as Texture2D);
            dungeonNormal = (Resources.Load("art/generictexture3d/stonewall/Stone_Wall_001_NRM") as Texture);
            bookShelf = Tools.getImage("Bookshelf.png");
            lavafloor = Tools.getImage("LavaFloor.png");
            manhole = Tools.getSprite("manhole.png");
            trapdoor = Tools.getImage("trapdoor.png");
            minimapNode = Tools.getSprite("node.png");
            gridTiles.Add(Tools.getSprite("gridtile.png"));
            gridTiles.Add(Tools.getSprite("gridtile1.png"));

            cardBackTextures.Add(Tools.getImage("model_default.png"));
            cardBackTextures.Add(Tools.getImage("model_rare.png"));
            cardBackTextures.Add(Tools.getImage("model_terrain.png"));
        }

	public static void SetupWallMaterials() {
	    MeshRenderer brickGround = GameObject.Find("wall").transform.Find("BrickGround").gameObject.GetComponent<MeshRenderer>();

	    // 0
	    Material noneMaterial = new Material(brickGround.material);
	    noneMaterial.enableInstancing = true;
	    noneMaterial.color = new Color(0f, 0f, 0f, 1);
	    noneMaterial.mainTexture = WallTextures.none;
	    noneMaterial.shaderKeywords = new string[0];
	    WallMaterials[0] = noneMaterial;

	    // 1
	    Material defaultWall = new Material(brickGround.material);
	    defaultWall.enableInstancing = true;
	    defaultWall.color = new Color(1, 0.6866f, 0.1936f, 1);
	    defaultWall.mainTexture = WallTextures.castle;
	    defaultWall.SetTexture("_BumpMap", WallTextures.castleNormal);
	    WallMaterials[1] = defaultWall;

	    // 2
	    Material shopWall = new Material(brickGround.material);
	    shopWall.enableInstancing = true;
	    shopWall.color = new Color(0.7f, 0.55f, 0.1f, 1);
	    shopWall.mainTexture = WallTextures.castle;
	    shopWall.SetTexture("_BumpMap", WallTextures.castleNormal);
	    WallMaterials[2] = shopWall;

	    /*
	      OLD
	    // 1
	    Material defaultWall = new Material(brickGround.material);
	    defaultWall.enableInstancing = true;
	    defaultWall.color = new Color(1, 0.6866f, 0.1936f, 1);
	    WallMaterials[1] = defaultWall;

	    // 2
	    Material shopWall = new Material(brickGround.material);
	    shopWall.enableInstancing = true;
	    shopWall.color = new Color(1f, 0.7487f, 0.1241f, 1);
	    WallMaterials[2] = shopWall;
	    */

	    // 3
	    Material dungeonWall = new Material(brickGround.material);
	    dungeonWall.enableInstancing = true;
	    dungeonWall.color = new Color(0.3f, 0.3f, 0.3f, 1);
	    dungeonWall.mainTexture = WallTextures.dungeon;
	    dungeonWall.SetTexture("_BumpMap", WallTextures.dungeonNormal);
	    WallMaterials[3] = dungeonWall;

	    // 4
	    Material libraryWall = new Material(brickGround.material);
	    libraryWall.enableInstancing = true;
	    libraryWall.color = new Color(1f, 1f, 1f, 1);
	    libraryWall.mainTexture = WallTextures.bookShelf;
	    libraryWall.shaderKeywords = new string[0];
	    WallMaterials[4] = libraryWall;

	    // 5
	    Material gooMaterial = new Material(brickGround.material);
	    gooMaterial.enableInstancing = true;
	    gooMaterial.color = new Color(0.51f, 1f, 0.51f, 1);
	    gooMaterial.mainTexture = WallTextures.goo;
	    gooMaterial.SetTexture("_BumpMap", WallTextures.gooNormal);
	    //
	    WallMaterials[5] = gooMaterial;

	    // 6
	    Material lavaMaterial = new Material(brickGround.material);
	    lavaMaterial.enableInstancing = true;
	    lavaMaterial.mainTexture = WallTextures.lava;
	    lavaMaterial.SetTexture("_BumpMap", WallTextures.lavaNormal);
	    lavaMaterial.mainTextureOffset = new Vector2(0, 0);
	    WallMaterials[6] = lavaMaterial;

	    // 7
	    Material lavaFloorMaterial = new Material(brickGround.material);
	    lavaFloorMaterial.enableInstancing = true;
	    lavaFloorMaterial.mainTexture = WallTextures.lavafloor;
	    lavaFloorMaterial.mainTextureOffset = new Vector2(0, 0);
	    lavaFloorMaterial.mainTextureScale = new Vector2(1, 1);
	    lavaFloorMaterial.shaderKeywords = new string[0];
	    WallMaterials[7] = lavaFloorMaterial;

	    // 8
	    Material gooFloorMaterial = new Material(brickGround.material);
	    gooFloorMaterial.enableInstancing = true;
	    gooFloorMaterial.mainTexture = WallTextures.goo;
	    gooFloorMaterial.mainTextureOffset = new Vector2(0, 0);
	    gooFloorMaterial.mainTextureScale = new Vector2(1, 1);
	    gooFloorMaterial.color = new Color(0.51f, 1f, 0.51f, 1);
	    gooFloorMaterial.SetTexture("_BumpMap", WallTextures.gooNormal);
	    WallMaterials[8] = gooFloorMaterial;
	}
    }
}
