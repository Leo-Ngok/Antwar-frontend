using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using Helper;
using Models;
using UnityEngine.WSA;

public class PheromonesController : MonoBehaviour
{
    Tilemap tilemap;
    public UnityEngine.Tilemaps.Tile blue0, blue1, blue2, blue3, blue4, blue5, red0, red1, red2, red3, red4, red5;
    public const float maxPh = TileController.maxPh;

    // Start is called before the first frame update
    void Start()
    {
        tilemap = GetComponent<Tilemap>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void ChangeOriginalTileAtAbsPos(Point absPos, float Ph, int player)
    {
        float alpha = Mathf.Clamp(Ph / maxPh, 0.1f, 1f);
        if (player == 0)
        {
            tilemap.SetTileFlags(Utilities.AbsCoordinateToTpos(absPos), TileFlags.None);
            tilemap.SetColor(Utilities.AbsCoordinateToTpos(absPos), new Color(0, 0, 1, alpha));
        }
        else
        {
            tilemap.SetTileFlags(Utilities.AbsCoordinateToTpos(absPos), TileFlags.None);
            tilemap.SetColor(Utilities.AbsCoordinateToTpos(absPos), new Color(1, 0, 0, alpha));
        }
        //Vector3Int tpos = Utilities.AbsCoordinateToTpos(absPos);
        //if (tpos.x == 0 && tpos.y == 0)
        //{
        //    Debug.Log("Colored center tile, color: " + tilemap.GetColor(tpos));
        //}
    }

    void ChangeTileAtAbsPos(Point absPos, float Ph, int player)
    {
        if (player == 0)
        {
            if (Ph < 0.2 * maxPh)
            {
                tilemap.SetTile(Utilities.AbsCoordinateToTpos(absPos), blue0);
            }
            else if (Ph < 0.4 * maxPh)
            {
                tilemap.SetTile(Utilities.AbsCoordinateToTpos(absPos), blue1);
            }
            else if (Ph < 0.6 * maxPh)
            {
                tilemap.SetTile(Utilities.AbsCoordinateToTpos(absPos), blue2);
            }
            else if (Ph < 0.8 * maxPh)
            {
                tilemap.SetTile(Utilities.AbsCoordinateToTpos(absPos), blue3);
            }
            else if (Ph < maxPh)
            {
                tilemap.SetTile(Utilities.AbsCoordinateToTpos(absPos), blue4);
            }
            else
            {
                tilemap.SetTile(Utilities.AbsCoordinateToTpos(absPos), blue5);
            }
        }
        else
        {
            if (Ph < 0.2 * maxPh)
            {
                tilemap.SetTile(Utilities.AbsCoordinateToTpos(absPos), red0);
            }
            else if (Ph < 0.4 * maxPh)
            {
                tilemap.SetTile(Utilities.AbsCoordinateToTpos(absPos), red1);
            }
            else if (Ph < 0.6 * maxPh)
            {
                tilemap.SetTile(Utilities.AbsCoordinateToTpos(absPos), red2);
            }
            else if (Ph < 0.8 * maxPh)
            {
                tilemap.SetTile(Utilities.AbsCoordinateToTpos(absPos), red3);
            }
            else if (Ph < maxPh)
            {
                tilemap.SetTile(Utilities.AbsCoordinateToTpos(absPos), red4);
            }
            else
            {
                tilemap.SetTile(Utilities.AbsCoordinateToTpos(absPos), red5);
            }
        }
    }

    public void RenderPheromones(int player)
    {
        for (int i = 0; i < TileController.MAX_SIZE; i++)
        {
            for (int j = 0; j < TileController.MAX_SIZE; j++)
            {
                Point absPos = new Point(i, j);
                var tile = tilemap.GetTile(Utilities.AbsCoordinateToTpos(absPos));
                if (!tile) continue;
                float Ph = 0;
                for (int e = 0; e < TileController.Edges; e++)
                    Ph += TileController.Pheromones[player, i, j, e];
                Ph /= TileController.Edges;
                ChangeTileAtAbsPos(absPos, Ph, player);
            }
        }
    }
    
    public void RenderOriginalPheromones(int player)
    {
        for (int i = 0; i < TileController.MAX_SIZE; i++)
        {
            for (int j = 0; j < TileController.MAX_SIZE; j++)
            {
                Point absPos = new Point(i, j);
                var tile = tilemap.GetTile(Utilities.AbsCoordinateToTpos(absPos));
                if (!tile) continue;
                float Ph = 0;
                for (int e = 0; e < TileController.Edges; e++)
                    Ph += TileController.Pheromones[player, i, j, e];
                Ph /= TileController.Edges;
                ChangeOriginalTileAtAbsPos(absPos, Ph, player);
            }
        }
        //Debug.Log("Render origin finished, center color: " + tilemap.GetColor(new Vector3Int(0, 0, 0)));
        //tilemap.RefreshAllTiles();
    }
}
