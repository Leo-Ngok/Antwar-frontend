using System.CodeDom;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Models;
using UnityEngine.Experimental.Rendering;

public class UIController : MonoBehaviour
{
    public GameObject EmptyInfo;
    public GameObject BarrackInfo;
    public GameObject TowerInfo;
    public GameController gameController;
    public Text SetupTower, SetupBarrack, TowerCharacs, TowerUpOrDown, BarrackDemolish;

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
        TowerInfo.SetActive(false);
    }
    
    // Empty position's right UI
    public void SetEmptyInfo()
    {
        Silence();
        EmptyInfo.SetActive(true);
        // TODO, need SetupTowerCost() and SetupBarrackCost()
        //int cost1 = gameController.SetupTowerCost(); int cost2 = gameController.SetupBarrackCost();
        //SetupTower.text = "建塔：" + cost1;
        //SetupBarrack.text = "建兵营：" + cost2;
    }

    // Barrack's right UI
    public void SetBarrackInfo()
    {
        Silence();
        BarrackInfo.SetActive(true);
        // TODO, need BarrackDemolishCost()
        //int cost = gameController.BarrackDemolishCost();
        //BarrackDemolish.text = "拆除兵营：" + cost;
    }

    // Tower's right UI
    public void SetTowerInfo(TowerController towerController)
    {
        Silence();
        TowerInfo.SetActive(true);
        int grade = towerController.grade;
        if (grade == 0)
        {
            int cost = 0;
            // int cost = gameController.TowerDemolishCost();
            TowerCharacs.text = "基础塔\n攻击：2\n射击间隔：1\n射程：4";
            TowerUpOrDown.text = "升级：40  拆除：" + cost.ToString();
        }
        else if (grade == 1)
        {
            TowerCharacs.text = "1级塔\n攻击：1\n射击间隔：0.33\n射程：5";
            TowerUpOrDown.text = "升级：150  降级：20";
        }
        else if (grade == 2)
        {
            TowerCharacs.text = "1级塔\n攻击：8\n射击间隔：2\n射程：4";
            TowerUpOrDown.text = "升级：150  降级：20";
        }
        else if (grade == 3)
        {
            TowerCharacs.text = "1级塔\n攻击：2\n射击间隔：1\n射程：6";
            TowerUpOrDown.text = "升级：150  降级：20";
        }
        else if (grade == 10)
        {
            TowerCharacs.text = "2级塔\n攻击：2\n射击间隔：0.33\n射程：5";
            TowerUpOrDown.text = "降级：75";
        }
        else if (grade == 11)
        {
            TowerCharacs.text = "2级塔\n攻击：2\n射击间隔：0.25\n射程：4";
            TowerUpOrDown.text = "降级：75";
        }
        else if (grade == 20)
        {
            TowerCharacs.text = "2级塔\n攻击：25\n射击间隔：4\n射程：4";
            TowerUpOrDown.text = "降级：75";
        }
        else if (grade == 21)
        {
            TowerCharacs.text = "2级塔\n攻击：2\n射击间隔：3\n射程：4";
            TowerUpOrDown.text = "降级：75";
        }
        else if (grade == 30)
        {
            TowerCharacs.text = "2级塔\n攻击：10\n射击间隔：2\n射程：8";
            TowerUpOrDown.text = "降级：75";
        }
        else
        {
            TowerCharacs.text = "2级塔\n攻击：1\n射击间隔：0.5\n射程：9";
            TowerUpOrDown.text = "降级：75";
        }
    }
}
