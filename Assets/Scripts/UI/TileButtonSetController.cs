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
    Tilemap tilemap;
    public InputActionProperty inputActionProperty;
    bool _state;
    bool state { get { return _state; }
        set { this._state = value; if (state == false) dt = 0; } }
    Point point;
    Transform FatherTransform;
    public GameController gameController;
    List<GameObject> ButtonSet;
    public ClientController clientController;
    float dt = 0;
    void Start()
    {
        inputActionProperty.action.performed += MouseClick;
        //gameController = GetComponent<GameController>();
        FatherTransform = Canvas.GetComponent<Transform>();
        point = new Point();
        ButtonSet = new List<GameObject>();
        state = false;
        tilemap = GetComponent<Tilemap>();
        //clientController = GetComponent<ClientController>();
    }
    void MouseClick(InputAction.CallbackContext callbackContext)
    {
        if (callbackContext.ReadValueAsButton())
        {
            if (!state)
            {
                Point tpos = Utilities.ClickGetCellPos(tilemap);
                // If it's not (100, 100, 0), to get the building type
                if (tpos != null)
                {
                    Vector3 worldPosition = Utilities.FromAbsCoordinate(tpos, tilemap); //tilemap.GetCellCenterWorld(tpos);
                    point.x = tpos.x; point.y = tpos.y;
                    BuildingType type = GetBuildingTypeByTpos(tpos);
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
                        default: break;
                    }
                    state = true;
                }
            }
            else
            {
                dt = Time.deltaTime;
            }
        }
    }
   
    // Update is called once per frame
    void Update()
    {
        if(dt > 0)
        {
            dt += Time.deltaTime;
            if(dt > 50 * Time.deltaTime)
            {
                dt = 0;
                Cancel();
            }
        }

    }
    public void BuildTower()
    {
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
        ActionRequest request = new ActionRequest();
        request.Request = ActionRequest.RequestType.Deploy;
        request.Building = ActionRequest.BuildingType.Barrack;
        clientController.SendAction(request);
        Cancel();
    }
    public void UpgradeTower()
    {
        // TODO
        ActionRequest request = new ActionRequest();
        request.Request = ActionRequest.RequestType.Upgrade;
        request.Building = ActionRequest.BuildingType.Defense;
        clientController.SendAction(request);
        Cancel();
    }
    public void UpgradeBarrack()
    {
        // TODO
        ActionRequest request = new ActionRequest();
        request.Request = ActionRequest.RequestType.Upgrade;
        request.Building = ActionRequest.BuildingType.Barrack;
        clientController.SendAction(request);
        Debug.Log("UpgradeBarrack!");
        Cancel();
    }
    public void DemolishTower()
    {
        // TODO
        TileController.DeleteBuilding(point);
        ActionRequest request = new ActionRequest();
        request.Request = ActionRequest.RequestType.Demolish;
        request.Building = ActionRequest.BuildingType.Defense;
        clientController.SendAction(request);
        Cancel();
    }
    public void DemolishBarrack()
    {
        // TODO
        ActionRequest request = new ActionRequest();
        request.Request = ActionRequest.RequestType.Demolish;
        request.Building = ActionRequest.BuildingType.Barrack;
        clientController.SendAction(request);
        TileController.DeleteBuilding(point);
        Cancel();
    }
    public void Cancel()
    {
        foreach (GameObject button in ButtonSet)
        {
            Destroy(button);
        }
        ButtonSet.Clear();
        Debug.Log("Clear!");
        state = false;
    }
}