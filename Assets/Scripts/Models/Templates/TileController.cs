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
        public static BaseController[,] BuildingTypeStore = new BaseController[40, 40];
        public static void StoreBuilding(Point point, BaseController type)
        {
            BuildingTypeStore[point.x, point.y] = type;
        }

        public static void DeleteBuilding(Point point)
        {
            BuildingTypeStore[point.x, point.y] = null;
        }

        public static BaseController GetBuildingTypeByTpos(Point tpos)
        {
            return BuildingTypeStore[tpos.x, tpos.y];
        }
        
        void Start()
        {
            tilemap = GetComponent<Tilemap>();
        }
        void Update()
        {
        }
    }
}

