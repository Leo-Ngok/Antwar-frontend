using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Models;
using Helper;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;
using UnityEngine.UI;
using static Models.TileController;
using SocketConn;

public class TileButtonSetController : MonoBehaviour
{
    // Start is called before the first frame update
    public Button BuildTowerButton;
    public Button BuildBarrackButton;
    public Button UpgradeTowerButton;
    public Button UpgradeBarrackButton;
    public Button DemolishTowerButton;
    public Button DemolishBarrackButton;
    public Button CancelButton;
    public GameObject Canvas;
    public Tilemap tilemap;
    bool state;
    Point point;
    Transform FatherTransform;
    GameController gameController;
    List<GameObject> ButtonSet;
    ClientController clientController;
    void Start()
    {
        gameController = GetComponent<GameController>();
        FatherTransform = Canvas.GetComponent<Transform>();
        point = new Point();
        ButtonSet = new List<GameObject>();
        state = false;
        clientController = GetComponent<ClientController>();
    }

    // Update is called once per frame
    void Update()
    {
        var mouse = Mouse.current;
        if (mouse == null)
            return;

        if (mouse.leftButton.wasPressedThisFrame && state == false)
        {
            Vector3Int tpos = Utilities.ClickGetCellPos(tilemap);
            // If it's not (100, 100, 0), to get the building type
            if (tpos != new Vector3Int(100, 100, 0))
            {
                Vector3 worldPosition = tilemap.GetCellCenterWorld(tpos);
                point.x = tpos.x; point.y = tpos.y;
                BuildingType type = TileController.GetBuildingTypeByTpos(tpos);
                float offset = 1.5f;
                switch (type)
                {
                    case BuildingType.empty:
                        {
                            Button button1 = Instantiate(BuildTowerButton, worldPosition + new Vector3(-offset, offset, 0), Quaternion.identity, FatherTransform);
                            button1.onClick.AddListener(() => BuildTower());
                            Button button2 = Instantiate(BuildBarrackButton, worldPosition + new Vector3(offset, offset, 0), Quaternion.identity, FatherTransform);
                            button2.onClick.AddListener(() => BuildBarrack());
                            Button button3 = Instantiate(CancelButton, worldPosition + new Vector3(0, -offset, 0), Quaternion.identity, FatherTransform);
                            button3.onClick.AddListener(() => Cancel());
                            ButtonSet.Add(button1.gameObject); ButtonSet.Add(button2.gameObject); ButtonSet.Add(button3.gameObject);
                            break;
                        }

                    case BuildingType.tower:
                        {
                            Button button1 = Instantiate(DemolishTowerButton, worldPosition + new Vector3(-offset, offset, 0), Quaternion.identity, FatherTransform);
                            button1.onClick.AddListener(() => DemolishTower());
                            Button button2 = Instantiate(UpgradeTowerButton, worldPosition + new Vector3(offset, offset, 0), Quaternion.identity, FatherTransform);
                            button2.onClick.AddListener(() => UpgradeTower());
                            Button button3 = Instantiate(CancelButton, worldPosition + new Vector3(0, -offset, 0), Quaternion.identity, FatherTransform);
                            button3.onClick.AddListener(() => Cancel());
                            ButtonSet.Add(button1.gameObject); ButtonSet.Add(button2.gameObject); ButtonSet.Add(button3.gameObject);
                            break;
                        }

                    case BuildingType.barrack:
                        {
                            Button button1 = Instantiate(DemolishBarrackButton, worldPosition + new Vector3(-offset, offset, 0), Quaternion.identity, FatherTransform);
                            button1.onClick.AddListener(() => DemolishBarrack());
                            Button button2 = Instantiate(UpgradeBarrackButton, worldPosition + new Vector3(offset, offset, 0), Quaternion.identity, FatherTransform);
                            button2.onClick.AddListener(() => UpgradeBarrack());
                            Button button3 = Instantiate(CancelButton, worldPosition + new Vector3(0, -offset, 0), Quaternion.identity, FatherTransform);
                            button3.onClick.AddListener(() => Cancel());
                            ButtonSet.Add(button1.gameObject); ButtonSet.Add(button2.gameObject); ButtonSet.Add(button3.gameObject);
                            break;
                        }
                    default:break;
                }
                state = true;
            }
        }
    }

    public void BuildTower()
    {
        // TODO: Let gameController to build a tower
        //gameController.BuildTower(tpos);
        TileController.StoreBuilding(point, BuildingType.tower);
        //sending Action via clientController
        ActionRequest request = new ActionRequest();
        request.Request = ActionRequest.RequestType.Deploy;
        request.Building = ActionRequest.BuildingType.Defense;
        clientController.SendAction(request);

        //debug:
        Debug.Log("BuildTower!");
        Cancel();
    }
    public void BuildBarrack()
    {
        // TODO
        TileController.StoreBuilding(point, BuildingType.barrack);
        Cancel();
    }
    public void UpgradeTower()
    {
        // TODO
        Cancel();
    }
    public void UpgradeBarrack()
    {
        // TODO
        Debug.Log("UpgradeBarrack!");
        Cancel();
    }
    public void DemolishTower()
    {
        // TODO
        TileController.DeleteBuilding(point);
        Cancel();
    }
    public void DemolishBarrack()
    {
        // TODO
        TileController.DeleteBuilding(point);
        Cancel();
    }
    public void Cancel()
    {
        foreach (GameObject button in ButtonSet)
        {
            Destroy(button);
        }
        Debug.Log("Clear!");
        state = false;
    }
}