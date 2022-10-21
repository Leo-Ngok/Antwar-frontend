using Helper;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

namespace Models
{
    public class TileController : BaseController
    {
        //TODO
        //Use "tile" class and eventSystem to realize the thing that
        //if one click a tile, and press space, the program will report the color of the clicked tile.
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

            if (mouse.leftButton.wasPressedThisFrame && Keyboard.current.spaceKey.isPressed)
            {
                var worldPoint = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
                Debug.Log("Concrete position: "+worldPoint);
                var tpos = tilemap.WorldToCell(worldPoint);
                tpos.z = 0;
                Debug.Log("Abstract position: " + tpos);
                var tile = tilemap.GetTile(tpos);
                if (tile)
                {
                    //Debug.Log("tile!");
                    //Debug.Log(tilemap.GetColor(tpos));
                }
            }
        }
    }
}

