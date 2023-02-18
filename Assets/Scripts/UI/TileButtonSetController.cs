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
    //public Button BuildTowerButton;
    //public Button BuildBarrackButton;
    //public Button UpgradeTowerButton1;
    //public Button UpgradeTowerButton2;
    //public Button UpgradeTowerButton3;
    //public Button FinishTowerButton0;
    //public Button FinishTowerButton1;
    //public Button UpgradeBarrackButton;
    //public Button DemolishTowerButton;
    //public Button DowngradeTowerButton;
    //public Button DemolishBarrackButton;
    //public Button CancelButton;
    public GameObject Canvas;
    public UIController uiController;
    public Tilemap tilemap;
    public Tilemap pheromonesTilemap;
    public InputActionProperty inputActionProperty;
    public Transform directionSetTransform;
    public SpriteRenderer[] directionSpriteRenderers;
    //bool _state;
    //bool state
    //{
    //    get { return _state; }
    //    set { this._state = value; if (state == false) dt = 0; }
    //}
    Point point;
    TowerController towerController;
    BaseController baseController;
    //Transform FatherTransform;
    public GameController gameController;
    public RemoteController remoteController;
    //float dt = 0;
    void Start()
    {
        inputActionProperty.action.performed += MouseClick;
        //gameController = GetComponent<GameController>();
        //FatherTransform = Canvas.GetComponent<Transform>();
        point = new Point();
        //ButtonSet = new List<GameObject>();
        //state = false;
        //tilemap = GetComponent<Tilemap>();
        //clientController = GetComponent<ClientController>();
    }
    void MouseClick(InputAction.CallbackContext callbackContext)
    {
        if (callbackContext.ReadValueAsButton())
        {
            //if (!state)
            //{
            Point absPos = Utilities.ClickGetAbsCoordinate(tilemap);
            //uiController.Silence();

            // If it's not null, to get the building type
            if (absPos != null)
            {
                //Debug.Log("Click on absPos: (" + absPos.x.ToString() + ", " + absPos.y.ToString() + ")");
                Vector3 worldPosition = tilemap.GetCellCenterWorld(Utilities.AbsCoordinateToTpos(absPos)); //tilemap.GetCellCenterWorld(tpos);


                //highlighting selected tile
                var worldPoint = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
                var tpos = tilemap.WorldToCell(worldPoint);
                tpos.z = 0;
                var color = tilemap.GetColor(tpos);
                tilemap.SetTileFlags(tpos, TileFlags.None);
                tilemap.SetColor(tpos, Color.red);
                Coroutine c = StartCoroutine(ResetTileColor(tilemap, tpos, Color.white));

                point = absPos;
                baseController = GetBuildingTypeByTpos(absPos);
                //float offset = 1.5f;
                if (baseController == null)
                {
                    //Button button1 = Instantiate(BuildTowerButton, worldPosition + new Vector3(-offset, offset, 0), Quaternion.identity, FatherTransform);
                    //button1.onClick.AddListener(() => BuildTower());
                    //Button button2 = Instantiate(BuildBarrackButton, worldPosition + new Vector3(offset, offset, 0), Quaternion.identity, FatherTransform);
                    //button2.onClick.AddListener(() => BuildBarrack());
                    //Button button3 = Instantiate(CancelButton, worldPosition + new Vector3(0, -offset, 0), Quaternion.identity, FatherTransform);
                    //button3.onClick.AddListener(() => Cancel());
                    //ButtonSet.Add(button1.gameObject); ButtonSet.Add(button2.gameObject); ButtonSet.Add(button3.gameObject);
                    uiController.SetEmptyInfo(point);

                }
                else if (baseController.GetType() == typeof(TowerController))
                {
                    towerController = (TowerController)baseController;
                    //if (towerController.grade == 0)
                    //{
                    //    Button button1 = Instantiate(DemolishTowerButton, worldPosition + new Vector3(-offset, offset, 0), Quaternion.identity, FatherTransform);
                    //    button1.onClick.AddListener(() => DemolishTower());
                    //    Button button2 = Instantiate(UpgradeTowerButton1, worldPosition + new Vector3(-0.333f * offset, offset, 0), Quaternion.identity, FatherTransform);
                    //    button2.onClick.AddListener(() => UpgradeTower(1));
                    //    Button button3 = Instantiate(UpgradeTowerButton2, worldPosition + new Vector3(0.333f * offset, offset, 0), Quaternion.identity, FatherTransform);
                    //    button3.onClick.AddListener(() => UpgradeTower(2));
                    //    Button button4 = Instantiate(UpgradeTowerButton3, worldPosition + new Vector3(offset, offset, 0), Quaternion.identity, FatherTransform);
                    //    button4.onClick.AddListener(() => UpgradeTower(3));
                    //    Button button5 = Instantiate(CancelButton, worldPosition + new Vector3(0, -offset, 0), Quaternion.identity, FatherTransform);
                    //    button5.onClick.AddListener(() => Cancel());
                    //    ButtonSet.Add(button1.gameObject); ButtonSet.Add(button2.gameObject); ButtonSet.Add(button3.gameObject); ButtonSet.Add(button4.gameObject); ButtonSet.Add(button5.gameObject);
                    //    uiController.SetTowerInfo(towerController);
                    //}
                    //else if (towerController.grade == 1)
                    //{
                    //    Button button1 = Instantiate(DowngradeTowerButton, worldPosition + new Vector3(-offset, offset, 0), Quaternion.identity, FatherTransform);
                    //    button1.onClick.AddListener(() => DowngradeTower());
                    //    Button button2 = Instantiate(FinishTowerButton0, worldPosition + new Vector3(0, offset, 0), Quaternion.identity, FatherTransform);
                    //    button2.onClick.AddListener(() => UpgradeTower(10));
                    //    Button button3 = Instantiate(FinishTowerButton1, worldPosition + new Vector3(offset, offset, 0), Quaternion.identity, FatherTransform);
                    //    button3.onClick.AddListener(() => UpgradeTower(11));
                    //    Button button4 = Instantiate(CancelButton, worldPosition + new Vector3(0, -offset, 0), Quaternion.identity, FatherTransform);
                    //    button4.onClick.AddListener(() => Cancel());
                    //    ButtonSet.Add(button1.gameObject); ButtonSet.Add(button2.gameObject); ButtonSet.Add(button3.gameObject); ButtonSet.Add(button4.gameObject);
                    //    uiController.SetTowerInfo(towerController);
                    //}
                    //else if (towerController.grade == 2)
                    //{
                    //    Button button1 = Instantiate(DowngradeTowerButton, worldPosition + new Vector3(-offset, offset, 0), Quaternion.identity, FatherTransform);
                    //    button1.onClick.AddListener(() => DowngradeTower());
                    //    Button button2 = Instantiate(FinishTowerButton0, worldPosition + new Vector3(0, offset, 0), Quaternion.identity, FatherTransform);
                    //    button2.onClick.AddListener(() => UpgradeTower(20));
                    //    Button button3 = Instantiate(FinishTowerButton1, worldPosition + new Vector3(offset, offset, 0), Quaternion.identity, FatherTransform);
                    //    button3.onClick.AddListener(() => UpgradeTower(21));
                    //    Button button4 = Instantiate(CancelButton, worldPosition + new Vector3(0, -offset, 0), Quaternion.identity, FatherTransform);
                    //    button4.onClick.AddListener(() => Cancel());
                    //    ButtonSet.Add(button1.gameObject); ButtonSet.Add(button2.gameObject); ButtonSet.Add(button3.gameObject); ButtonSet.Add(button4.gameObject);
                    //    uiController.SetTowerInfo(towerController);
                    //}
                    //else if (towerController.grade == 3)
                    //{
                    //    Button button1 = Instantiate(DowngradeTowerButton, worldPosition + new Vector3(-offset, offset, 0), Quaternion.identity, FatherTransform);
                    //    button1.onClick.AddListener(() => DowngradeTower());
                    //    Button button2 = Instantiate(FinishTowerButton0, worldPosition + new Vector3(0, offset, 0), Quaternion.identity, FatherTransform);
                    //    button2.onClick.AddListener(() => UpgradeTower(30));
                    //    Button button3 = Instantiate(FinishTowerButton1, worldPosition + new Vector3(offset, offset, 0), Quaternion.identity, FatherTransform);
                    //    button3.onClick.AddListener(() => UpgradeTower(31));
                    //    Button button4 = Instantiate(CancelButton, worldPosition + new Vector3(0, -offset, 0), Quaternion.identity, FatherTransform);
                    //    button4.onClick.AddListener(() => Cancel());
                    //    ButtonSet.Add(button1.gameObject); ButtonSet.Add(button2.gameObject); ButtonSet.Add(button3.gameObject); ButtonSet.Add(button4.gameObject);
                    //    uiController.SetTowerInfo(towerController);
                    //}
                    //else
                    //{
                    //    Button button1 = Instantiate(DowngradeTowerButton, worldPosition + new Vector3(0, offset, 0), Quaternion.identity, FatherTransform);
                    //    button1.onClick.AddListener(() => DowngradeTower());
                    //    Button button2 = Instantiate(CancelButton, worldPosition + new Vector3(0, -offset, 0), Quaternion.identity, FatherTransform);
                    //    button2.onClick.AddListener(() => Cancel());
                    //    ButtonSet.Add(button1.gameObject); ButtonSet.Add(button2.gameObject);
                    //    uiController.SetTowerInfo(towerController);
                    //}
                    uiController.SetTowerInfo(towerController);
                }
                else if (baseController.GetType() == typeof(BarrackController))
                {
                    //Button button1 = Instantiate(DemolishBarrackButton, worldPosition + new Vector3(0, offset, 0), Quaternion.identity, FatherTransform);
                    //button1.onClick.AddListener(() => DemolishBarrack());
                    //Button button2 = Instantiate(CancelButton, worldPosition + new Vector3(0, -offset, 0), Quaternion.identity, FatherTransform);
                    //button2.onClick.AddListener(() => Cancel());
                    //ButtonSet.Add(button1.gameObject); ButtonSet.Add(button2.gameObject);
                    uiController.SetBarrackInfo(point);
                }
                else
                {
                    TownHallController townHallController = (TownHallController)baseController;
                    uiController.SetTownHallInfo(townHallController, point);
                }
                //state = true;
                //}
            }
            else
            {
                absPos = Utilities.ClickGetAbsCoordinate(pheromonesTilemap);
                // if click on the pheromonesTilemap
                if (absPos != null)
                {
                    Debug.Log("Click on the pheromonesTilemap!");
                    if (!directionSetTransform.gameObject.activeSelf)
                    {
                        directionSetTransform.gameObject.SetActive(true);
                    }
                    directionSetTransform.position = pheromonesTilemap.GetCellCenterWorld(Utilities.AbsCoordinateToTpos(absPos)); // move directions set to the clicked position
                    // TODO: color the directions
                    for (int e = 0; e < Edges; e++)
                    {
                        directionSpriteRenderers[e].color = new Color(directionSpriteRenderers[e].color.r, directionSpriteRenderers[e].color.g, directionSpriteRenderers[e].color.b, Mathf.Clamp(TileController.Pheromones[gameController.PlayerID, absPos.x, absPos.y, e] / TileController.maxPh, 0.1f, 1f));
                    }
                }
            }
        }

    }

    float Min(float a, float b)
    {
        return a > b ? b : a;
    }

    // Update is called once per frame
    void Update()
    {
        //if (dt > 0)
        //{
        //    dt += Time.deltaTime;
        //    if (dt > 100 * Time.deltaTime)
        //    {
        //        dt = 0;
        //        Cancel();
        //    }
        //}

    }
    //public void UpgradeBarrack()
    //{
    //    // TODO
    //    ActionRequest request = new ActionRequest();
    //    request.Request = ActionRequest.RequestType.Upgrade;
    //    request.type = ActionRequest.BuildingType.Barrack;
    //    request.id = baseController.ID;
    //    remoteController.SendAction(request);
    //    Debug.Log("UpgradeBarrack!");
    //    Cancel();
    //}
    public void Cancel()
    {
        uiController.Silence();
        //state = false;
    }

    public static IEnumerator ResetTileColor(Tilemap tilemap, Vector3Int tpos, Color color)
    {
        yield return new WaitForSeconds(0.5f);
        tilemap.SetColor(tpos, color);
    }
}