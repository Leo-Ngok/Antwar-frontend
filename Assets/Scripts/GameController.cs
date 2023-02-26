using Frontend;
using Helper;
using Models;
using Newtonsoft.Json;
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
    //public Text text;
    public GameStatus GameStatus { get; set; }
    RemoteController remoteController;
    FrontendController frontendController;
    BaseController baseController;
    List<GameObject> ants;
    public Tilemap tile;
    List<GameObject> barracks;
    List<GameObject> defenseTowers;
    List<ActionRequest> actionRequests;
    List<Models.Prop> props;
    public int PlayerID { get; set; }
    public Toggle debugMode;
    public Toggle guestMode;
    public Point TownHall0absPos = new Point(3, 15);
    public Point TownHall1absPos = new Point(27, 15);

    public int coins;
    // TODO: Modify the two dimensions where necessary.
    const int DimX = 31; //40; //41;
    const int DimY = 31; //40; //41;
    const int Edges = 6;
    private bool isGuest = false;
    // Start is called before the first frame update
    void Start()
    {

        frontendController = GetComponent<FrontendController>();
        ants = new List<GameObject>();  
        barracks = new List<GameObject>();
        defenseTowers = new List<GameObject>();
        actionRequests = new List<ActionRequest>();
    }
    private bool init_complete = false;
    // Update is called once per frame
    void Update()
    {
        if(!init_complete)
        {
            frontendController.DumpInitComplete();
            init_complete = true;
        }   
    }

    /// <summary>
    /// Display GameObjects by given data.
    /// </summary>
    /// <param name="given">objects shown in last frame</param>
    /// <param name="dataset">Gameplay data from Judger/replay data</param>
    /// <param name="objTemplate">Prefab to be made</param>
    private void LoadObject(List<GameObject> given, IEnumerable<Models.Base> dataset, GameObject objTemplate)
    {
        //Temporary:Delete All object before update. TODO:update
        foreach (var dataObject in given)
        {
            Destroy(dataObject);
        }
        given.Clear();
        //Update Object
        foreach (var dataObject in dataset)
        {
            BaseController controller;
            /* if(dataObject.id < given.Count)
            {
                if (given[dataObject.id] != null)
                {
                    controller = given[dataObject.id].GetComponent<BaseController>();
                    controller.Set(dataObject);
                }
            } 
            else
            {*/
                GameObject obj = Instantiate(objTemplate);
                controller = obj.GetComponent<BaseController>();
                controller.Setup(dataObject, tile);
                given.Add(obj);
            //}
        }

        //Delete Object When Playing backward
    }

    public void ClearScene()
    {
        foreach(var ant in ants)
        {
            Destroy(ant);
        }
        ants.Clear();
        foreach (var barrack in barracks)
        {
            Destroy(barrack);
        }
        barracks.Clear();
        foreach (var tower in defenseTowers)
        {
            Destroy(tower);
        }
        defenseTowers.Clear();
    }

    /// <summary>
    /// Interface for RecordHandler to load a frame.
    /// WARNING: Do not call directly in background thread,
    /// instead call in main thread.
    /// </summary>
    /// <param name="datum">Instance of a frame.</param>    
    public void LoadFrame(RenderDatum datum)
    {
        // Check whether gameplay is ended.
        if (IsGameOver(datum))
            return;
        // TODO: read all fields required in datum
        List<Ant> datumAnts = datum.ants;
        List<Building> datumBarracks = datum.barracks;
        List<Building> datumTowers = datum.towers;
        int datumCoins = datum.Coins;

        // TODO: Deploy/Move(call position property setter) an ant
        LoadObject(ants, datumAnts, antTemplate);
        // Deploy/Upgrade/Demolish a tower  
        LoadObject(defenseTowers, datumTowers, towerTemplate);
        // Deploy/Upgrade/Demolish a barrack  
        LoadObject(barracks, datumBarracks, barrackTemplate);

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
        //text.text = datumCoins.ToString();
        coins = datumCoins;

        // Update pheromones
        UpdatePheromones(datum.pheromone);
    }


    /// <summary>
    /// For UI
    /// </summary>
    public int SetupTowerCost()
    {
        int initcost = 10;
        for(int i=0;i< defenseTowers.Count(); i++)
        {
            TowerController controller = defenseTowers[i].GetComponent<TowerController>();
            if (controller.tower.player == PlayerID) initcost = (int)(1.5*initcost);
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
                BarrackController controller = barracks[i].GetComponent<BarrackController>();
                if (controller.barrack.id == PlayerID) initcost = (int)(1.5 * initcost);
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

    /// <summary>
    /// check if build at point is vaild
    /// note:should be deprecated if request sent and received
    /// </summary>
    [System.Obsolete]
    bool checkBuildValid(Point point)
    {
        foreach (var tower in defenseTowers)
        { 
        }
        return true;
    }
    /// <summary>
    /// create gameobject with objTemplate and T
    /// should add more information if request is handled
    /// </summary>
    void createGameObject(List<GameObject> given, Point point, GameObject objTemplate)
    {
        GameObject obj = Instantiate(objTemplate);
        BaseController controller = obj.GetComponent<BaseController>();
        Building T = new Building();
        T.pos = point;
        T.hp = 100;
        controller.Setup(T, tile);
        given.Add(obj);
    }
    private void setBackend()
    {
#if UNITY_EDITOR
        if (debugMode.isOn)
            remoteController = GetComponent<BackendHandler>();
        else
            remoteController = GetComponent<ClientController>();
#else
        remoteController = GetComponent<ClientController>();
#endif
    }
    /// <summary>
    /// send action via remoteController
    /// -1 = null
    /// </summary>
    private void sendAction(ActionRequest.RequestType requestType, Point point,int args,int id)
    {
        ActionRequest request = new ActionRequest();
        request.type = requestType;
        if(point != null) request.pos = point;
        request.args = args;
        request.id = id;
        actionRequests.Add(request);
    }

    //Barrack UI
    public void BuildBarrack(Point point)
    {
        sendAction(ActionRequest.RequestType.BarrackBuild, point, -1, -1);
        //TODO:check request
        createGameObject(barracks, point, barrackTemplate);
    }
    public void DemolishBarrack(Point point)
    {
        int id = -1;
        BarrackController controller = new BarrackController();
        GameObject b = new GameObject();
        // TODO: Use LINQ to simplify search 
        barracks.Where((barrack) =>
        {
            BarrackController barrackController = barrack.GetComponent<BarrackController>();
            return barrackController.Position.x == point.x && barrackController.Position.y == point.y;
        }).ToList().First();
        foreach (var barrack in barracks)
        {
            BarrackController barrackController = barrack.GetComponent<BarrackController>();
            if (barrackController.Position.x == point.x && barrackController.Position.y == point.y)
            {
                id = barrackController.ID;
                controller = barrackController;
                b = barrack;
                break;
            }
        }
        sendAction(ActionRequest.RequestType.BarrackDestroy, null, -1, id);
        //TODO:check request
        controller.Demolish();
        barracks.Remove(b);
    }

    //Tower UI
    public void BuildTower(Point point)
    {
        sendAction(ActionRequest.RequestType.TowerBuild, point, -1, -1);
        //TODO:check request
        createGameObject(defenseTowers, point, towerTemplate);
    }
    public void UpgradeTower(int targetlevel, TowerController towerController)
    {
        sendAction(ActionRequest.RequestType.TowerUpgrade, null, /*1*/ targetlevel, towerController.ID);
        //TODO:check request
        towerController.Upgrade(targetlevel);
    }
    public void DemolishTower(TowerController towerController)
    {
        sendAction(ActionRequest.RequestType.TowerDestroy, null, -1, towerController.ID);
        //TODO:check request
        towerController.Demolish();
        foreach (var tower in defenseTowers)
        {
            TowerController tc = tower.GetComponent<TowerController>();
            if (tc == towerController)
            {
                defenseTowers.Remove(tower);
                break;
            }
        }
    }
    public void DowngradeTower(TowerController towerController)
    {
        sendAction(ActionRequest.RequestType.TowerDestroy, null, -1, towerController.ID);
        //TODO:check request
        towerController.Upgrade(towerController.grade - 1);
    }
    public void EndRound()
    {
        setBackend();
        remoteController.SendAction(actionRequests);

        //TODO:end of round;
        //TODO:request send to logic
    }

    public void LoadProps(List<Models.Prop> __props)
    {
        if(props != null)
        {
            Debug.LogError("Props already loaded");
            return;
        }
        props = __props;
    }


    public int getCoin()
    {
        return coins;
    }

    private void UpdatePheromones(List<List<List<List<double>>>> pheromones)
    {
        for(int ii = 0; ii < DimX; ++ii)
            for(int jj = 0; jj < DimY; ++jj)
                for(int kk = 0; kk < Edges; ++kk)
                {
                    TileController.Pheromones[0, ii, jj, kk] = (float) pheromones[ii][jj][0][kk];
                    TileController.Pheromones[1, ii, jj, kk] = (float) pheromones[ii][jj][1][kk];
                }
    }

    private bool IsGameOver(RenderDatum datum)
    {
        if (datum.winner == -1)
            return false;
        Debug.LogWarning("Game over. Winner is " + (datum.winner == 0 ? "host" : "guest"));
        //List<string> end_cond = Utilities.Deserialize<List<string>>( datum.message ); // Rename to datum.message.
        //Debug.LogWarning("Host exit mode: " + end_cond[0]);
        //Debug.LogWarning("Guest exit mode: " + end_cond[1]);
        Debug.LogWarning("Exit mode: " + datum.message);
        return true;
    }

    public bool IsGuest { 
        private set
        {
            isGuest = value;
        }
        get {
            // return isGuest;
            return guestMode.isOn;
        } 
    }
}
