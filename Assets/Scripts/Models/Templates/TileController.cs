using Helper;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

namespace Models
{
    public class TileController : BaseController
    {
        // 0 is empty, 1 is tower, 2 is barrack
        public enum BuildingType
        {
            empty, tower, barrack
        }
        public static BuildingType[,] BuildingTypeStore = new BuildingType[40, 40];
        public static void StoreBuilding(Point point, BuildingType type)
        {
            //int x = point.x + 20; int y = point.y + 20;
            Debug.Log("X = "+ point.x + ",Y=" +point.y);
            BuildingTypeStore[point.x, point.y] = type;
        }
        public static void DeleteBuilding(Point point)
        {
            //int x = point.x + 20; int y = point.y + 20;
            BuildingTypeStore[point.x, point.y] = 0;
        }
        public static BuildingType GetBuildingTypeByTpos(Point tpos)
        {
            //int x = tpos.x + 20; int y = tpos.y + 20;
            return BuildingTypeStore[tpos.x, tpos.y];
        }
        
        void Start()
        {
            tilemap = GetComponent<Tilemap>();
        }
        void Update()
        {
            //If click a tile and press space, print the position of the clicked tile
            //For explicit documentation, check "tilemap" and "tile" in Unity docs.
            var mouse = Mouse.current;
            if (mouse == null)
                return;

            /*if (mouse.leftButton.wasPressedThisFrame && Keyboard.current.spaceKey.isPressed)
            {
                Vector3Int tpos = Utilities.ClickGetCellPos(tilemap);
                Debug.Log(tpos);
            }*/
        }
    }
}

