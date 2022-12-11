using System.CodeDom;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Models;
using UnityEngine.Experimental.Rendering;
using Helper;

public class UIController : MonoBehaviour
{
    public GameObject EmptyInfo;
    public GameObject BarrackInfo;
    public GameObject BasicTowerInfo;
    public GameObject OneLevelTowerInfo;
    public GameObject TwoLevelTowerInfo;
    public GameObject UpdateConfirmInfo;
    public GameController gameController;
    public Text SetupTower, SetupBarrack, BasicTowerUpOrDown, BarrackDemolish, OneLevelTowerCharacs, TwoLevelTowerCharacs, From, To;
    public Button BuildBarrackButton, BuildTowerButton, UpgradeTowerButton1, UpgradeTowerButton2, UpgradeTowerButton3, DemolishBarrackButton, DemolishTowerButton, FinishTowerButton0, FinishTowerButton1, OneLevelDowngradeTowerButton, TwoLevelDowngradeTowerButton, ConfirmButton, BackButton;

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
        Silence();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    // Turn down the right UI
    public void Silence()
    {
        EmptyInfo.SetActive(false);
        BarrackInfo.SetActive(false);
        OneLevelTowerInfo.SetActive(false);
        TwoLevelTowerInfo.SetActive(false);
        BasicTowerInfo.SetActive(false);
        UpdateConfirmInfo.SetActive(false);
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
    }
    
    // Empty position's right UI
    public void SetEmptyInfo(Point point)
    {
        Silence();
        EmptyInfo.SetActive(true);
        int cost1 = gameController.SetupTowerCost(); int cost2 = gameController.SetupBarrackCost();
        SetupTower.text = "在 (" + point.x.ToString() + "," + point.y.ToString() + ") 建塔：" + cost1;
        SetupBarrack.text = "建兵营：" + cost2;
        BuildTowerButton.onClick.AddListener(() => { BuildTower(point); });
        BuildBarrackButton.onClick.AddListener(() => { BuildBarrack(point); });
    }

    // Barrack's right UI
    public void SetBarrackInfo(Point point)
    {
        Silence();
        BarrackInfo.SetActive(true);
        int cost = gameController.BarrackDemolishCost();
        BarrackDemolish.text = "拆除兵营：" + cost;
        DemolishBarrackButton.onClick.AddListener(() => { DemolishBarrack(point); });
    }

    // Tower's right UI
    public void SetTowerInfo(TowerController towerController)
    {
        Silence();
        int grade = towerController.grade;
        if (grade == 0)
        {
            int cost = gameController.TowerDemolishCost();
            BasicTowerUpOrDown.text = "升级：40  拆除：" + cost.ToString();
            BasicTowerInfo.SetActive(true);
            UpgradeTowerButton1.onClick.AddListener(() => { SetUpdateConfirmInfo(1, towerController); });
            UpgradeTowerButton2.onClick.AddListener(() => { SetUpdateConfirmInfo(2, towerController); });
            UpgradeTowerButton3.onClick.AddListener(() => { SetUpdateConfirmInfo(3, towerController); });
            DemolishTowerButton.onClick.AddListener(() => { DemolishTower(towerController); });
        }
        else if (grade == 1)
        {
            OneLevelTowerCharacs.text = "1级塔\n攻击：1\n射击间隔：0.33\n射程：5";
            OneLevelTowerInfo.SetActive(true);
            FinishTowerButton0.onClick.AddListener(() => { SetUpdateConfirmInfo(10, towerController); });
            FinishTowerButton1.onClick.AddListener(() => { SetUpdateConfirmInfo(11, towerController); });
            OneLevelDowngradeTowerButton.onClick.AddListener(() => { DowngradeTower(towerController); });
        }
        else if (grade == 2)
        {
            OneLevelTowerCharacs.text = "1级塔\n攻击：8\n射击间隔：2\n射程：4";
            OneLevelTowerInfo.SetActive(true);
            FinishTowerButton0.onClick.AddListener(() => { SetUpdateConfirmInfo(20, towerController); });
            FinishTowerButton1.onClick.AddListener(() => { SetUpdateConfirmInfo(21, towerController); });
            OneLevelDowngradeTowerButton.onClick.AddListener(() => { DowngradeTower(towerController); });
        }
        else if (grade == 3)
        {
            OneLevelTowerCharacs.text = "1级塔\n攻击：2\n射击间隔：1\n射程：6";
            OneLevelTowerInfo.SetActive(true);
            FinishTowerButton0.onClick.AddListener(() => { SetUpdateConfirmInfo(30, towerController); });
            FinishTowerButton1.onClick.AddListener(() => { SetUpdateConfirmInfo(31, towerController); });
            OneLevelDowngradeTowerButton.onClick.AddListener(() => { DowngradeTower(towerController); });
        }
        else if (grade == 10)
        {
            TwoLevelTowerCharacs.text = "2级塔\n攻击：2\n射击间隔：0.33\n射程：5";
            TwoLevelTowerInfo.SetActive(true);
            TwoLevelDowngradeTowerButton.onClick.AddListener(() => { DowngradeTower(towerController); });
        }
        else if (grade == 11)
        {
            TwoLevelTowerCharacs.text = "2级塔\n攻击：2\n射击间隔：0.25\n射程：4";
            TwoLevelTowerInfo.SetActive(true);
            TwoLevelDowngradeTowerButton.onClick.AddListener(() => { DowngradeTower(towerController); });
        }
        else if (grade == 20)
        {
            TwoLevelTowerCharacs.text = "2级塔\n攻击：25\n射击间隔：4\n射程：4";
            TwoLevelTowerInfo.SetActive(true);
            TwoLevelDowngradeTowerButton.onClick.AddListener(() => { DowngradeTower(towerController); });
        }
        else if (grade == 21)
        {
            TwoLevelTowerCharacs.text = "2级塔\n攻击：2\n射击间隔：3\n射程：4";
            TwoLevelTowerInfo.SetActive(true);
            TwoLevelDowngradeTowerButton.onClick.AddListener(() => { DowngradeTower(towerController); });
        }
        else if (grade == 30)
        {
            TwoLevelTowerCharacs.text = "2级塔\n攻击：10\n射击间隔：2\n射程：8";
            TwoLevelTowerInfo.SetActive(true);
            TwoLevelDowngradeTowerButton.onClick.AddListener(() => { DowngradeTower(towerController); });
        }
        else
        {
            TwoLevelTowerCharacs.text = "2级塔\n攻击：1\n射击间隔：0.5\n射程：9";
            TwoLevelTowerInfo.SetActive(true);
            TwoLevelDowngradeTowerButton.onClick.AddListener(() => { DowngradeTower(towerController); });
        }
    }

    public void SetUpdateConfirmInfo(int targetGrade, TowerController towerController)
    {
        Silence();
        UpdateConfirmInfo.SetActive(true);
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
}
