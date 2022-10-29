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
    //public AntController antController;
    public int PlayerID { get; set; }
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
