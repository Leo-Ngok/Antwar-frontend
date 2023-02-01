using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using Helper;

public class PheromonesController : MonoBehaviour
{
    Tilemap tilemap;
    public Tile blue0, blue1, blue2, blue3, blue4, blue5, red0, red1, red2, red3, red4, red5;
    float maxPh = 100f;

    // Start is called before the first frame update
    void Start()
    {
        tilemap = GetComponent<Tilemap>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void ChangeAlphaAtAbsPos(Point absPos, float alpha)
    {
        tilemap.SetColor(Utilities.AbsCoordinateToTpos(absPos), new Color(0, 1, 0, alpha));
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
}
