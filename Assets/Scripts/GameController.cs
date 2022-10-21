using Frontend;
using Helper;
using Models;
using SocketConn;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
    //public GameObject tileTemplate;
    public GameObject barrackTemplate;
    public GameObject towerTemplate;
    public GameObject antTemplate;
    public Text text;

    ClientController clientController;
    FrontendController frontendController;
    List<GameObject> ants;
    public Tilemap tile;
    List<GameObject> barracks;
    List<GameObject> defenseTowers;
    // Start is called before the first frame update
    void Start()
    {
        //text = GameObject.Find("Canvas").transform.GetChild(0).gameObject.GetComponent<Text>();
        clientController = GetComponent<ClientController>();
        frontendController = GetComponent<FrontendController>();
        ants = new List<GameObject>();
        barracks = new List<GameObject>();
        defenseTowers = new List<GameObject>();
        //ConstructTiles();
    }
    
    // Update is called once per frame
    void Update()
    {
        
    }

    /// <summary>
    /// Interface for RecordHandler to load a frame.
    /// WARNING: Do not call directly in background thread,
    /// instead call in main thread.
    /// </summary>
    /// <param name="datum">Instance of a frame.</param>    
    public void LoadFrame(RenderDatum datum)
    {
        // TODO: read all fields required in datum
        List<Ant> datumAnts = datum.ants;
        List<Building> datumCamps = datum.Camps;
        List<Building> datumTowers = datum.Towers;
        int datumCoins = datum.Coins;
        Debug.Log(datumAnts.Count);
        // TODO: Deploy/Move(call position property setter) an ant
        
        for(int i = 0;i < datumAnts.Count; i++)
        {
            AntController antController;
            if (datumAnts[i].id < ants.Count)
            {
                antController = ants[datumAnts[i].id].GetComponent<AntController>();

                antController.Position = datumAnts[i].pos;
            } 
            else
            {
                GameObject ant = Instantiate(antTemplate);
                antController = ant.GetComponent<AntController>();
                antController.Setup(datumAnts[i], tile);
                //TODO:Hitpoint,Player
                ants.Add(ant);
            }
            
        }
        return;
        // TODO: Deploy/Upgrade/Demolish a building
                
        for(int i = 0;i < defenseTowers.Count;i++)
        {
            TowerController towerController = defenseTowers[i].GetComponent<TowerController>();
            switch(datumTowers[i].Type)
            { 
                case Building.Behavior.Demolish:
                    towerController.Demolish();
                    break;
                case Building.Behavior.Nil:
                    break;
                case Building.Behavior.Deploy:
                    towerController.Deploy();
                    break;
             }
            towerController.tower.attack = datumTowers[i].attack;
        }
        for(int i = defenseTowers.Count;i < datumTowers.Count;i++)
        {
            GameObject tower = Instantiate(towerTemplate);
            TowerController towerController = tower.GetComponent<TowerController>();
            switch(datumTowers[i].Type)
            { 
                case Building.Behavior.Demolish:
                    towerController.Demolish();
                    break;
                case Building.Behavior.Nil:
                    break;
                case Building.Behavior.Deploy:
                    towerController.Deploy();
                    break;
             }
            //TODO:
            towerController.tower.attack = datumTowers[i].attack;
            defenseTowers.Add(tower);
        }

        // TODO: Defense tower attacking an ant 
        for(int i = 0;i < defenseTowers.Count;i++)
        {
            GameObject tower = defenseTowers[i];
            TowerController towerController = tower.GetComponent<TowerController>();
            AntController antController = ants[towerController.tower.attack].GetComponent<AntController>();

            towerController.Attack(antController,50);
        }


        // TODO: Update number of coins and show it on screen.
        text.text = datumCoins.ToString();
        
    }

    /// <summary>
    /// Handle click event (for a tile).
    /// </summary>
    /// <param name="controller">instance of the tile controller</param>
    public void OnTileClick(BaseController controller)
    {
        if (!(controller is TileController)) return;
        // TODO: Consider for other key combinations to implement more actions
        if (Input.GetKey(KeyCode.Space) && controller is TileController)
        {
            Point pos = controller.Position;
            Debug.Log("Tile at (" + pos.x + ", " + pos.y + ") clicked, the user has also pressed space key.");
        }
        // TODO: Call ClientController::SendAction to send user action to Judger.
        
    }
}
