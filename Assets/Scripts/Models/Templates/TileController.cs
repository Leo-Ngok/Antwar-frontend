using Helper;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Models
{
    public class TileController : BaseController
    {
        public Tile tile { get; set; }
        public Material tile_self;
        public Material tile_opponent;
        public Material tile_neutral;
        
        public Material Curr { 
            get { return this.GetComponent<MeshRenderer>().material; } 
            set { this.GetComponent<MeshRenderer>().material = value; }
        }
        public GameController GameController { set; private get; }
        /// <summary>
        /// Overrides Position property of base class
        /// </summary>
        public override Point Position
        {
            set
            {
                if (tile == null) tile = new Tile();
                tile.Position = value;
                gameObject.transform.position = Utilities.FromAbsCoordinate(value);
            }
            get { return tile.Position; }
        }
        void Start()
        {  
        }
        /// <summary>
        /// Handle mouse click event for a tile.
        /// Implement animations here.
        /// </summary>
        public void OnMouseDown()
        {
            GameController.OnTileClick(this);
            // TODO: (optional) display animation that the tile is being clicked.
        }

        /// <summary>
        /// Set material (color) of the tile.
        /// </summary>
        /// <param name="tileType"></param>
        public void SetTileStyle(Tile.TileType tileType)
        {
            tile.tileType = tileType;
            
            switch (tile.tileType)
            {
                case Tile.TileType.Self:
                    Curr = tile_self;
                    break;
                case Tile.TileType.Opponent:
                    Curr = tile_opponent;
                    break;
                case Tile.TileType.Neutral:
                    Curr = tile_neutral;
                    break;
                default:
                    throw new KeyNotFoundException("Unknown type key");
            }
        }
    }
}

