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
    public AntController antController;
    // Start is called before the first frame update
    void Start()
    {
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
        Debug.Log(datumTowers.Count);
        // TODO: Deploy/Move(call position property setter) an ant

        for (int i = 0; i < datumAnts.Count; i++)
        {
            AntController antController;
            if (datumAnts[i].id < ants.Count)
            {
                if(ants[datumAnts[i].id] != null)
                {
                    antController = ants[datumAnts[i].id].GetComponent<AntController>();

                    //Vector3 pos = Utilities.FromAbsCoordinate(datumAnts[i].pos, tile);
                    //antController.Move(pos);

                    antController.Position = datumAnts[i].pos;
                }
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
        // Deploy/Upgrade/Demolish a tower  
        for(int i = 0;i < datumTowers.Count;i++)
        {
            TowerController towerController;
            if (datumTowers[i].id < defenseTowers.Count)
            {
                if (defenseTowers[datumTowers[i].id] != null)
                {
                    towerController = defenseTowers[datumTowers[i].id].GetComponent<TowerController>();
                    switch (datumTowers[i].Type)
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
                }
                //towerController.tower.attack = datumTowers[i].attack;
            }
            else
            {
                GameObject tower = Instantiate(towerTemplate);
                towerController = tower.GetComponent<TowerController>();
                towerController.Setup(datumTowers[i], tile);
                switch (datumTowers[i].Type)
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
                defenseTowers.Add(tower);
                //towerController.tower.attack = datumTowers[i].attack;
            }
        }

        // Deploy/Upgrade/Demolish a barrack  
        for (int i = 0; i < datumCamps.Count; i++)
        {
            BarrackController barrackController;
            if (datumCamps[i].id < barracks.Count)
            {
                if (barracks[datumCamps[i].id] != null)
                {
                    barrackController = barracks[datumCamps[i].id].GetComponent<BarrackController>();
                    switch (datumCamps[i].Type)
                    {
                        case Building.Behavior.Demolish:
                            barrackController.Demolish();
                            break;
                        case Building.Behavior.Nil:
                            break;
                        case Building.Behavior.Deploy:
                            barrackController.Deploy();
                            break;
                    }
                }
            }
            else
            {
                GameObject barrack = Instantiate(barrackTemplate);
                barrackController = barrack.GetComponent<BarrackController>();
                barrackController.Setup(datumCamps[i], tile);
                switch (datumCamps[i].Type)
                {
                    case Building.Behavior.Demolish:
                        barrackController.Demolish();
                        break;
                    case Building.Behavior.Nil:
                        break;
                    case Building.Behavior.Deploy:
                        barrackController.Deploy();
                        break;
                }
                //TODO:
                barracks.Add(barrack);
            }
        }

        //Defense tower attacking an ant 
        for (int i = 0;i < defenseTowers.Count;i++)
        {
            GameObject tower = defenseTowers[i];
            TowerController towerController;
            if (tower != null) towerController = tower.GetComponent<TowerController>();
            //AntController antController = ants[towerController.tower.attack].GetComponent<AntController>();

            //towerController.Attack(antController,50);
        }

        // Update number of coins and show it on screen.
        text.text = datumCoins.ToString();

    }
    public void DebugBtnClick()
    {
        //antController.demo();
    }

    public void DebugGenerateTower()
    {
        GameObject tower = Instantiate(towerTemplate);
        TowerController towerController = tower.GetComponent<TowerController>();
        Point point = new Point(); point.x = -2; point.y = -15;
        towerController.tower.pos = point;
        towerController.tower.Type = Building.Behavior.Deploy;
        towerController.tower.attack = 1;
        towerController.tower.attackPower = 1;
        towerController.tower.player = 1;
        towerController.tower.id = 1;
        towerController.tower.hp = 100;
    }

}
