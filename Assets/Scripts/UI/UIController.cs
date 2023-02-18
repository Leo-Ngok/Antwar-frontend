using System.CodeDom;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Models;
using UnityEngine.Experimental.Rendering;
using Helper;
using UnityEngine.Tilemaps;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class UIController : MonoBehaviour
{
    public GameObject Info;
    public GameObject EmptyInfo;
    public GameObject BarrackInfo;
    public GameObject BasicTowerInfo;
    public GameObject OneLevelTowerInfo;
    public GameObject TwoLevelTowerInfo;
    public GameObject UpdateConfirmInfo;
    public GameObject TownHallInfo;
    public GameController gameController;
    public Text BasicTowerCost,BasicBarrackCost,SetupTower, SetupBarrack, BasicTowerUpOrDown, BarrackDemolish, 
            OneLevelTowerCharacs, TwoLevelTowerCharacs, From, To, TownHallDescription, TownHallHP,Coins;
    public Button BuildBarrackButton, BuildTowerButton, UpgradeTowerButton1, UpgradeTowerButton2, UpgradeTowerButton3, DemolishBarrackButton, DemolishTowerButton, FinishTowerButton0, FinishTowerButton1, OneLevelDowngradeTowerButton, TwoLevelDowngradeTowerButton, ConfirmButton, BackButton, ExitButton;
    public Tilemap tilemap, phTilemap;
    Transform tilemapTransform, phTilemapTransform;
    public GameObject directionSet;
    bool isPHView1 = false;
    bool isPHView2 = false;
    public PheromonesController pheromonesController;
    //public SpriteRenderer[] directionSpriteRenderers;

    public string GetBriefByGrade(int grade)
    {
        switch(grade)
        {
            case 0: return "2/1/4";
            case 1: return "1/0.33/5";
            case 2: return "8/2/4";
            case 3: return "2/1/6";
            case 10: return "2/0.33/5";
            case 11: return "2/0.25/4\n目标必须不同";
            case 20: return "25/4/4";
            case 21: return "2/3/4\n冰冻一回合";
            case 30: return "10/2/8\n范围, 延迟一回合";
            case 31: return "1/0.5/9";
            default: return null;
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        directionSet.SetActive(false);
        tilemapTransform = tilemap.transform;
        phTilemapTransform = phTilemap.transform;
        ExitButton.onClick.AddListener(() => { Silence(); });
        Silence();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    // Turn down the right UI
    public void Silence()
    {
        Info.SetActive(false);
        EmptyInfo.SetActive(false);
        BarrackInfo.SetActive(false);
        OneLevelTowerInfo.SetActive(false);
        TwoLevelTowerInfo.SetActive(false);
        BasicTowerInfo.SetActive(false);
        UpdateConfirmInfo.SetActive(false);
        TownHallInfo.SetActive(false);
        // To clean all listeners of the buttons
        BuildBarrackButton.onClick.RemoveAllListeners();
        BuildTowerButton.onClick.RemoveAllListeners();
        UpgradeTowerButton1.onClick.RemoveAllListeners();
        UpgradeTowerButton2.onClick.RemoveAllListeners();
        UpgradeTowerButton3.onClick.RemoveAllListeners();
        DemolishBarrackButton.onClick.RemoveAllListeners();
        DemolishTowerButton.onClick.RemoveAllListeners();
        FinishTowerButton0.onClick.RemoveAllListeners();
        FinishTowerButton1.onClick.RemoveAllListeners();
        OneLevelDowngradeTowerButton.onClick.RemoveAllListeners();
        TwoLevelDowngradeTowerButton.onClick.RemoveAllListeners();
        ConfirmButton.onClick.RemoveAllListeners();
        BackButton.onClick.RemoveAllListeners();
        // Set buttons to original status
        BuildBarrackButton.interactable = true;
        BuildTowerButton.interactable = true;
        UpgradeTowerButton1.interactable = true;
        UpgradeTowerButton2.interactable = true;
        UpgradeTowerButton3.interactable = true;
        FinishTowerButton0.interactable = true;
        FinishTowerButton1.interactable = true;

        //update Coin
        Coins.text = GetCoins().ToString();
    }   

    int GetPlayerID()
    {
        return gameController.PlayerID;
    }

    int GetCoins()
    {
        //#if UNITY_EDITOR
        //        return 50;
        //#endif
        return 1000;
        return gameController.coins;
    }
    
    // 1 is private, 0 is public, -1 is opposite
    int GetRegionType(Point point)
    {
        Vector3Int tpos = Utilities.AbsCoordinateToTpos(point);
        int x = tpos.x;
        int y = tpos.y;
        if (y % 2 != 0 && x >= 7)
        {
            return GetPlayerID() == 0 ? 1 : -1;
        }
        else if (y % 2 == 0 && x >= 8)
        {
            return GetPlayerID() == 0 ? 1 : -1;
        }
        else if (x <= -8)
        {
            if (GetPlayerID() == 0) return -1;
            else return 1;
        }
        else
        {
            return 0;
        }
    }

    // TownHall's right UI
    public void SetTownHallInfo(TownHallController townHallController, Point point)
    {
        Silence();
        Info.SetActive(true);
        TownHallInfo.SetActive(true);
        if (point.x == gameController.TownHall0absPos.x && point.y == gameController.TownHall1absPos.y) TownHallDescription.text = "玩家 0 的大本营";
        else TownHallDescription.text = "玩家 1 的大本营";
        // TODO: HP of the townHall
        TownHallHP.text = "血量: " + townHallController.HP.ToString();
    }

    // Empty position's right UI
    public void SetEmptyInfo(Point point)
    {
        Silence();
        Info.SetActive(true);
        EmptyInfo.SetActive(true);
        //TowerController tc; 
        int cost1 = gameController.SetupTowerCost(); int cost2 = gameController.SetupBarrackCost();
        BasicTowerCost.text = "COST:" + cost1;
        BasicBarrackCost.text = "COST:" + cost2;
        SetupTower.text = "在 (" + point.x.ToString() + "," + point.y.ToString() + ") 建塔\n花费：" + cost1;
        SetupBarrack.text = "建兵营：\n花费：" + cost2;
        BuildTowerButton.onClick.AddListener(() => { SetEmptyConfirmInfo(0,point,cost1); });
        BuildBarrackButton.onClick.AddListener(() => { SetEmptyConfirmInfo(1,point,cost2); });
        //BuildTowerButton.onClick.AddListener(() => { BuildTower(point); });
        //BuildBarrackButton.onClick.AddListener(() => { BuildBarrack(point); });
        if (cost1 > GetCoins() || GetRegionType(point) == -1) BuildTowerButton.interactable = false;
        if (cost2 > GetCoins() || GetRegionType(point) != 1) BuildBarrackButton.interactable = false;
    }
    public void SetEmptyConfirmInfo(int val,Point point,int cost)
    {
        Silence();
        Info.SetActive(true);
        UpdateConfirmInfo.SetActive(true);
        if (val == 0)
        {
            From.text = "在 (" + point.x.ToString() + "," + point.y.ToString() + ") 建塔：" + cost;
            ConfirmButton.onClick.AddListener(() => { BuildTower(point); });
            BackButton.onClick.AddListener(() => { SetEmptyInfo(point); });
        }
        else
        {
            From.text = "在 (" + point.x.ToString() + "," + point.y.ToString() + ")建兵营：" + cost;
            ConfirmButton.onClick.AddListener(() => { BuildBarrack(point); });
            BackButton.onClick.AddListener(() => { SetEmptyInfo(point); });
        }
    }
    // Barrack's right UI
    public void SetBarrackInfo(Point point)
    {
        Silence();
        Info.SetActive(true);
        BarrackInfo.SetActive(true);
        int cost = gameController.BarrackDemolishCost();
        BarrackDemolish.text = "拆除兵营：" + cost;
        DemolishBarrackButton.onClick.AddListener(() => { DemolishBarrack(point); });
    }

    // Tower's right UI
    public void SetTowerInfo(TowerController towerController)
    {
        Silence();
        Info.SetActive(true);
        int grade = towerController.grade;
        if (grade == 0)
        {
            int cost = gameController.TowerDemolishCost();
            BasicTowerUpOrDown.text = "升级：40  拆除：" + cost.ToString();
            BasicTowerInfo.SetActive(true);
            UpgradeTowerButton1.onClick.AddListener(() => { SetUpdateConfirmInfo(1, towerController); });
            UpgradeTowerButton2.onClick.AddListener(() => { SetUpdateConfirmInfo(2, towerController); });
            UpgradeTowerButton3.onClick.AddListener(() => { SetUpdateConfirmInfo(3, towerController); });
            DemolishTowerButton.onClick.AddListener(() => { SetUpdateConfirmInfo(0, towerController); });
            if (GetCoins() < 40)
            {
                UpgradeTowerButton1.interactable = false;
                UpgradeTowerButton2.interactable = false;
                UpgradeTowerButton3.interactable = false;
            }
        }
        else if (grade == 1)
        {
            OneLevelTowerCharacs.text = "1级塔\n攻击：1\n射击间隔：0.33\n射程：5";
            OneLevelTowerInfo.SetActive(true);
            FinishTowerButton0.onClick.AddListener(() => { SetUpdateConfirmInfo(10, towerController); });
            FinishTowerButton1.onClick.AddListener(() => { SetUpdateConfirmInfo(11, towerController); });
            OneLevelDowngradeTowerButton.onClick.AddListener(() => { SetUpdateConfirmInfo(-1,towerController); });
            if (GetCoins() < 150)
            {
                FinishTowerButton0.interactable = false;
                FinishTowerButton1.interactable = false;
            }
        }
        else if (grade == 2)
        {
            OneLevelTowerCharacs.text = "1级塔\n攻击：8\n射击间隔：2\n射程：4";
            OneLevelTowerInfo.SetActive(true);
            FinishTowerButton0.onClick.AddListener(() => { SetUpdateConfirmInfo(20, towerController); });
            FinishTowerButton1.onClick.AddListener(() => { SetUpdateConfirmInfo(21, towerController); });
            OneLevelDowngradeTowerButton.onClick.AddListener(() => { SetUpdateConfirmInfo(-1, towerController); });
            if (GetCoins() < 150)
            {
                FinishTowerButton0.interactable = false;
                FinishTowerButton1.interactable = false;
            }
        }
        else if (grade == 3)
        {
            OneLevelTowerCharacs.text = "1级塔\n攻击：2\n射击间隔：1\n射程：6";
            OneLevelTowerInfo.SetActive(true);
            FinishTowerButton0.onClick.AddListener(() => { SetUpdateConfirmInfo(30, towerController); });
            FinishTowerButton1.onClick.AddListener(() => { SetUpdateConfirmInfo(31, towerController); });
            OneLevelDowngradeTowerButton.onClick.AddListener(() => { SetUpdateConfirmInfo(-1, towerController); });
            if (GetCoins() < 150)
            {
                FinishTowerButton0.interactable = false;
                FinishTowerButton1.interactable = false;
            }
        }
        else if (grade == 10)
        {
            TwoLevelTowerCharacs.text = "2级塔\n攻击：2\n射击间隔：0.33\n射程：5";
            TwoLevelTowerInfo.SetActive(true);
            TwoLevelDowngradeTowerButton.onClick.AddListener(() => { SetUpdateConfirmInfo(-2, towerController); });
        }
        else if (grade == 11)
        {
            TwoLevelTowerCharacs.text = "2级塔\n攻击：2\n射击间隔：0.25\n射程：4";
            TwoLevelTowerInfo.SetActive(true);
            TwoLevelDowngradeTowerButton.onClick.AddListener(() => { SetUpdateConfirmInfo(-2, towerController); });
        }
        else if (grade == 20)
        {
            TwoLevelTowerCharacs.text = "2级塔\n攻击：25\n射击间隔：4\n射程：4";
            TwoLevelTowerInfo.SetActive(true);
            TwoLevelDowngradeTowerButton.onClick.AddListener(() => { SetUpdateConfirmInfo(-2,towerController); });
        }
        else if (grade == 21)
        {
            TwoLevelTowerCharacs.text = "2级塔\n攻击：2\n射击间隔：3\n射程：4";
            TwoLevelTowerInfo.SetActive(true);
            TwoLevelDowngradeTowerButton.onClick.AddListener(() => { SetUpdateConfirmInfo(-2, towerController); });
        }
        else if (grade == 30)
        {
            TwoLevelTowerCharacs.text = "2级塔\n攻击：10\n射击间隔：2\n射程：8";
            TwoLevelTowerInfo.SetActive(true);
            TwoLevelDowngradeTowerButton.onClick.AddListener(() => { SetUpdateConfirmInfo(-2, towerController); });
        }
        else
        {
            TwoLevelTowerCharacs.text = "2级塔\n攻击：1\n射击间隔：0.5\n射程：9";
            TwoLevelTowerInfo.SetActive(true);
            TwoLevelDowngradeTowerButton.onClick.AddListener(() => { SetUpdateConfirmInfo(-2, towerController); });
        }
    }

    public void SetUpdateConfirmInfo(int targetGrade, TowerController towerController)
    {
        Silence();
        Info.SetActive(true);
        UpdateConfirmInfo.SetActive(true);
        if(targetGrade == 0)
        {
            From.text = "拆除防御塔";
            To.text = "";
            ConfirmButton.onClick.AddListener(() => { DemolishTower(towerController); });
            BackButton.onClick.AddListener(() => { SetTowerInfo(towerController); });
            return;
        }
        if (targetGrade < 0)
        {
            if(targetGrade == -1)
            {
                From.text = "降级防御塔至0级";
                To.text = "";
            }
            else
            {
                From.text = "降级防御塔至1级";
                To.text = "";
            }
            ConfirmButton.onClick.AddListener(() => { DowngradeTower(towerController); });
            BackButton.onClick.AddListener(() => { SetTowerInfo(towerController); });
            return;
        }
        From.text = "从：" + GetBriefByGrade(towerController.grade);
        To.text = "升级到：" + GetBriefByGrade(targetGrade);
        ConfirmButton.onClick.AddListener(() => { UpgradeTower(targetGrade, towerController); });
        BackButton.onClick.AddListener(() => { SetTowerInfo(towerController); });
    }

    public void BuildTower(Point point)
    {
        //sending Action via clientController
        Debug.Log("BuildTowerButton pressed!");
        gameController.BuildTower(point);
        Silence();
    }
    public void BuildBarrack(Point point)
    {
        gameController.BuildBarrack(point);
        Silence();
    }
    public void DemolishBarrack(Point point)
    {
        gameController.DemolishBarrack(point);
        Silence();
    }
    public void DemolishTower(TowerController towerController)
    {
        gameController.DemolishTower(towerController);
        Silence();
    }
    public void DowngradeTower(TowerController towerController)
    {
        gameController.DowngradeTower(towerController);
        Silence();
    }
    public void UpgradeTower(int targetGrade, TowerController towerController)
    {
        gameController.UpgradeTower(targetGrade, towerController);
        Silence();
    }
    public void EndRound()
    {
        gameController.EndRound();
    }

    public void ChangePHView1()
    {
        if (!isPHView1 && !isPHView2)
        {
            isPHView1 = !isPHView1;
            tilemapTransform.position = new Vector3(tilemapTransform.position.x, 200 * tilemapTransform.lossyScale.x - tilemapTransform.position.y, tilemapTransform.position.z);
            phTilemapTransform.position = new Vector3(phTilemapTransform.position.x, 200 * tilemapTransform.lossyScale.x - phTilemapTransform.position.y, phTilemapTransform.position.z);
            // TODO: color tilemap and the directions set
            pheromonesController.RenderPheromones(0);
            // color directionSprites to blue
            //foreach (var directionSpriteRenderer in directionSpriteRenderers)
            //{
            //    directionSpriteRenderer.color = new Color(0, 0, 1);
            //}
        }
        else if (isPHView1)
        {
            isPHView1 = !isPHView1;
            tilemapTransform.position = new Vector3(tilemapTransform.position.x, 200 * tilemapTransform.lossyScale.x - tilemapTransform.position.y, tilemapTransform.position.z);
            phTilemapTransform.position = new Vector3(phTilemapTransform.position.x, 200 * tilemapTransform.lossyScale.x - phTilemapTransform.position.y, phTilemapTransform.position.z);
            directionSet.SetActive(false);
        }
        else
        {
            isPHView1 = !isPHView1;
            isPHView2 = !isPHView2;
            // TODO: color it into PHView1
            pheromonesController.RenderPheromones(0);
            //foreach (var directionSpriteRenderer in directionSpriteRenderers)
            //{
            //    directionSpriteRenderer.color = new Color(0, 0, 1);
            //}
            directionSet.SetActive(false);
        }
        Silence();
    }

    public void ChangeOriginalPHView1()
    {
        if (!isPHView1 && !isPHView2)
        {
            isPHView1 = !isPHView1;
            tilemapTransform.position = new Vector3(tilemapTransform.position.x, 200 * tilemapTransform.lossyScale.x - tilemapTransform.position.y, tilemapTransform.position.z);
            phTilemapTransform.position = new Vector3(phTilemapTransform.position.x, 200 * tilemapTransform.lossyScale.x - phTilemapTransform.position.y, phTilemapTransform.position.z);
            // TODO: color tilemap and the directions set
            pheromonesController.RenderOriginalPheromones(0);
            // color directionSprites to blue
            //foreach (var directionSpriteRenderer in directionSpriteRenderers)
            //{
            //    directionSpriteRenderer.color = new Color(0, 0, 1);
            //}
        }
        else if (isPHView1)
        {
            isPHView1 = !isPHView1;
            tilemapTransform.position = new Vector3(tilemapTransform.position.x, 200 * tilemapTransform.lossyScale.x - tilemapTransform.position.y, tilemapTransform.position.z);
            phTilemapTransform.position = new Vector3(phTilemapTransform.position.x, 200 * tilemapTransform.lossyScale.x - phTilemapTransform.position.y, phTilemapTransform.position.z);
            directionSet.SetActive(false);
        }
        else
        {
            isPHView1 = !isPHView1;
            isPHView2 = !isPHView2;
            // TODO: color it into PHView1
            pheromonesController.RenderOriginalPheromones(0);
            //foreach (var directionSpriteRenderer in directionSpriteRenderers)
            //{
            //    directionSpriteRenderer.color = new Color(0, 0, 1);
            //}
            directionSet.SetActive(false);
        }
        Silence();
    }

    public void ChangePHView2()
    {
        if (!isPHView1 && !isPHView2)
        {
            isPHView2 = !isPHView2;
            tilemapTransform.position = new Vector3(tilemapTransform.position.x, 200 * tilemapTransform.lossyScale.x - tilemapTransform.position.y, tilemapTransform.position.z);
            phTilemapTransform.position = new Vector3(phTilemapTransform.position.x, 200 * tilemapTransform.lossyScale.x - phTilemapTransform.position.y, phTilemapTransform.position.z);
            // TODO: color tilemap and the direction set
            pheromonesController.RenderPheromones(1);
            //foreach (var directionSpriteRenderer in directionSpriteRenderers)
            //{
            //    directionSpriteRenderer.color = new Color(1, 0, 0);
            //}
        }
        else if (isPHView2)
        {
            isPHView2 = !isPHView2;
            tilemapTransform.position = new Vector3(tilemapTransform.position.x, 200 * tilemapTransform.lossyScale.x - tilemapTransform.position.y, tilemapTransform.position.z);
            phTilemapTransform.position = new Vector3(phTilemapTransform.position.x, 200 * tilemapTransform.lossyScale.x - phTilemapTransform.position.y, phTilemapTransform.position.z);
            directionSet.SetActive(false);
        }
        else
        {
            isPHView1 = !isPHView1;
            isPHView2 = !isPHView2;
            // TODO: color it into PHView2
            pheromonesController.RenderPheromones(1);
            //foreach (var directionSpriteRenderer in directionSpriteRenderers)
            //{
            //    directionSpriteRenderer.color = new Color(1, 0, 0);
            //}
            directionSet.SetActive(false);
        }
        Silence();
    }

    public void ChangeOriginalPHView2()
    {
        if (!isPHView1 && !isPHView2)
        {
            isPHView2 = !isPHView2;
            tilemapTransform.position = new Vector3(tilemapTransform.position.x, 200 * tilemapTransform.lossyScale.x - tilemapTransform.position.y, tilemapTransform.position.z);
            phTilemapTransform.position = new Vector3(phTilemapTransform.position.x, 200 * tilemapTransform.lossyScale.x - phTilemapTransform.position.y, phTilemapTransform.position.z);
            // TODO: color tilemap and the direction set
            pheromonesController.RenderOriginalPheromones(1);
            //foreach (var directionSpriteRenderer in directionSpriteRenderers)
            //{
            //    directionSpriteRenderer.color = new Color(1, 0, 0);
            //}
        }
        else if (isPHView2)
        {
            isPHView2 = !isPHView2;
            tilemapTransform.position = new Vector3(tilemapTransform.position.x, 200 * tilemapTransform.lossyScale.x - tilemapTransform.position.y, tilemapTransform.position.z);
            phTilemapTransform.position = new Vector3(phTilemapTransform.position.x, 200 * tilemapTransform.lossyScale.x - phTilemapTransform.position.y, phTilemapTransform.position.z);
            directionSet.SetActive(false);
        }
        else
        {
            isPHView1 = !isPHView1;
            isPHView2 = !isPHView2;
            // TODO: color it into PHView2
            pheromonesController.RenderOriginalPheromones(1);
            //foreach (var directionSpriteRenderer in directionSpriteRenderers)
            //{
            //    directionSpriteRenderer.color = new Color(1, 0, 0);
            //}
            directionSet.SetActive(false);
        }
        Silence();
    }
        
#if UNITY_EDITOR
    [MenuItem("Assets/Create/2D/Tile")]
    public static void CreateTile()
    {
        string path = EditorUtility.SaveFilePanelInProject("Save Tile", "New Tile", "asset", "Save Tile", "Assets/Tiles");
        if (path == "")
            return;
        AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<UnityEngine.Tilemaps.Tile>(), path);
    }
#endif
}
