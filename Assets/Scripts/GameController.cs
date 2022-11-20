using Frontend;
using Helper;
using Models;
using SocketConn;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

public enum GameStatus
{
    Nil, Play, Replay, Spectate
}

public class GameController : MonoBehaviour
{
    //public GameObject tileTemplate;
    public GameObject barrackTemplate;
    public GameObject towerTemplate;
    public GameObject antTemplate;
    public Text text;
    public GameStatus GameStatus { get; set; }
    RemoteController remoteController;
    FrontendController frontendController;
    BaseController baseController;
    List<GameObject> ants;
    public Tilemap tile;
    List<GameObject> barracks;
    List<GameObject> defenseTowers;
    List<ActionRequest> actionRequests;
    //public AntController antController;
    public int PlayerID { get; set; }
    // Start is called before the first frame update
    void Start()
    {
#if UNITY_EDITOR
        remoteController = GetComponent<BackendHandler>();
#else
        remoteController = GetComponent<ClientController>();
#endif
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
    /// Display GameObjects by given data.
    /// </summary>
    /// <param name="given">objects shown in last frame</param>
    /// <param name="dataset">Gameplay data from Judger/replay data</param>
    /// <param name="objTemplate">Prefab to be made</param>
    private void LoadObject(List<GameObject> given, IEnumerable<Models.Base> dataset, GameObject objTemplate)
    {
        foreach(var dataObject in dataset)
        {
            BaseController controller;
            if(dataObject.id< given.Count)
            {
                if (given[dataObject.id] != null)
                {
                    controller = given[dataObject.id].GetComponent<BaseController>();
                    controller.Set(dataObject);
                }
            } 
            else
            {
                GameObject obj = Instantiate(objTemplate);
                controller = obj.GetComponent<BaseController>();
                controller.Setup(dataObject, tile);
                given.Add(obj);
            }
        }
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
        List<Building> datumCamps = datum.camps;
        List<Building> datumTowers = datum.towers;
        int datumCoins = datum.Coins;

        // TODO: Deploy/Move(call position property setter) an ant
        LoadObject(ants, datumAnts, antTemplate);
        // Deploy/Upgrade/Demolish a tower  
        LoadObject(defenseTowers, datumTowers, towerTemplate);
        // Deploy/Upgrade/Demolish a barrack  
        LoadObject(barracks, datumCamps, barrackTemplate);

        //Defense tower attacking an ant 
        
        foreach(var bullet in datum.attacks)
        {
            GameObject tower = defenseTowers[bullet.id];
            TowerController towerController;
            AntController antController;
            if (tower != null)
            {
                towerController = tower.GetComponent<TowerController>();
                antController = ants[bullet.attack].GetComponent<AntController>();
                towerController.Attack(antController, bullet.damage);
            }
        }

        // Update number of coins and show it on screen.
        text.text = datumCoins.ToString();

    }
    public int SetupTowerCost()
    {
        int initcost = 10;
        for(int i=0;i< defenseTowers.Count(); i++)
        {
            if (defenseTowers[i].GetComponent<Building>().player == PlayerID) initcost = (int)(1.5*initcost);
        }
        return initcost;
    }
    public int SetupBarrackCost()
    {
        if (barracks.Count() == 0) return 0;
        else
        {
            int initcost = 50;
            for (int i = 0; i < barracks.Count(); i++)
            {
                if (barracks[i].GetComponent<Building>().player == PlayerID) initcost = (int)(1.5 * initcost);
            }
            return initcost;
        }
    }
    public int BarrackDemolishCost()
    {
        return (int)SetupBarrackCost() / 2;
    }
    public int TowerDemolishCost()
    {
        return (int)SetupTowerCost() / 2;
    }
    public void BuildTower(Point point)
    {
        ActionRequest request = new ActionRequest();
        request.Request = ActionRequest.RequestType.Deploy;
        request.type = ActionRequest.BuildingType.Defense;
        request.pos = point;
        request.args = 1;
        actionRequests.Add(request);
    }
    public void BuildBarrack(Point point)
    {
        ActionRequest request = new ActionRequest();
        request.Request = ActionRequest.RequestType.Deploy;
        request.type = ActionRequest.BuildingType.Barrack;
        request.pos = point;
        actionRequests.Add(request);
    }
    public void UpgradeTower(int targetlevel,TowerController towerController)
    {
        towerController.Upgrade(targetlevel);
        ActionRequest request = new ActionRequest();
        request.Request = ActionRequest.RequestType.Upgrade;
        request.type = ActionRequest.BuildingType.Defense;
        request.id = baseController.ID;
        actionRequests.Add(request);
    }
    public void EndRound()
    {
        //TODO:end of round;
    }
}
