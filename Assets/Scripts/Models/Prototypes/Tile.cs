
using Helper;

namespace Models
{
    /// <summary>
    /// Data members of a tile.
    /// 
    /// </summary>
    public class Tile
    {
        public enum TileType
        {
            Self, Opponent, Neutral
        }
        public TileType tileType { get; set; }
        public Point Position { get; set; }
        // TODO: Expose any member that facilitates implementations.
    }
}

