using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Helper;

public class LeftUIController : MonoBehaviour
{
    public Text Record1, Record2, Record3, Record4, Record5, Record6, Record7;
    Text[] Record = new Text[8];
    int i = 0, j = 0;

    int mod8(int x)
    {
        return (x % 8 + 8) % 8;
    }

    string GetBuildTowerRecord(int player, Point point)
    {
        return string.Format("player {0} 在 ({1},{2}) 建造了{3}", player, point.x, point.y, "塔");
    }
    string GetDemolishTowerRecord(int player, Point point)
    {
        return string.Format("player {0} 在 ({1},{2}) 拆除了{3}", player, point.x, point.y, "塔");
    }
    string GetBuildBarrackRecord(int player, Point point)
    {
        return string.Format("player {0} 在 ({1},{2}) 建造了{3}", player, point.x, point.y, "兵营");
    }
    string GetDemolishBarrackRecord(int player, Point point)
    {
        return string.Format("player {0} 在 ({1},{2}) 拆除了{3}", player, point.x, point.y, "兵营");
    }
    string GetUpgradeTowerRecord(int player, Point point, int level)
    {
        return string.Format("player {0} 在 ({1},{2}) 将{3}升级到了{4}级", player, point.x, point.y, "塔", level);
    }
    string GetDowngradeTowerRecord(int player, Point point, int level)
    {
        return string.Format("player {0} 在 ({1},{2}) 将{3}降级到了{4}级", player, point.x, point.y, "塔", level);
    }
    string GetTowerDestroyedRecord(int player, Point point)
    {
        return string.Format("player {0} 在 ({2},{3}) 的{1}被摧毁了", player, "塔", point.x, point.y);
    }
    string GetBarrackDestroyedRecord(int player, Point point)
    {
        return string.Format("player {0} 在 ({2},{3}) 的{1}被摧毁了", player, "兵营", point.x, point.y);
    }
    string GetTownhallHitRecord(int player, int hit)
    {
        return string.Format("player {0} 的{1}受到了{2}点伤害", player, "大本营", hit);
    }

    //
    // Use following functions to add record to left UI
    //
    public void RecordBuildTower(int player, Point point)
    {
        if (mod8(j + 1) == mod8(i))
        {
            i++;
        }
        Record[mod8(j)].text = GetBuildTowerRecord(player, point);
        j++;
        UpdateRecords();
    }
    public void RecordDemolishTower(int player, Point point)
    {
        if (mod8(j + 1) == mod8(i))
        {
            i++;
        }
        Record[mod8(j)].text = GetDemolishTowerRecord(player, point);
        j++;
        UpdateRecords();
    }
    public void RecordBuildBarrack(int player, Point point)
    {
        if (mod8(j + 1) == mod8(i))
        {
            i++;
        }
        Record[mod8(j)].text = GetBuildBarrackRecord(player, point);
        j++;
        UpdateRecords();
    }
    public void RecordDemolishBarrack(int player, Point point)
    {
        if (mod8(j + 1) == mod8(i))
        {
            i++;
        }
        Record[mod8(j)].text = GetDemolishBarrackRecord(player, point);
        j++;
        UpdateRecords();
    }
    public void RecordUpgradeTower(int player, Point point, int level)
    {
        if (mod8(j + 1) == mod8(i))
        {
            i++;
        }
        Record[mod8(j)].text = GetUpgradeTowerRecord(player, point, level);
        j++;
        UpdateRecords();
    }
    public void RecordDowngradeTower(int player, Point point, int level)
    {
        if (mod8(j + 1) == mod8(i))
        {
            i++;
        }
        Record[mod8(j)].text = GetDowngradeTowerRecord(player, point, level);
        j++;
        UpdateRecords();
    }
    public void RecordTowerDestroyed(int player, Point point)
    {
        if (mod8(j + 1) == mod8(i))
        {
            i++;
        }
        Record[mod8(j)].text = GetTowerDestroyedRecord(player, point);
        j++;
        UpdateRecords();
    }
    public void RecordBarrackDestroyed(int player, Point point)
    {
        if (mod8(j + 1) == mod8(i))
        {
            i++;
        }
        Record[mod8(j)].text = GetBarrackDestroyedRecord(player, point);
        j++;
        UpdateRecords();
    }
    public void RecordTownhallHit(int player, int hit)
    {
        if (mod8(j + 1) == mod8(i))
        {
            i++;
        }
        Record[mod8(j)].text = GetTownhallHitRecord(player, hit);
        j++;
        UpdateRecords();
    }
    void UpdateRecords()
    {
        Record7 = Record[mod8(j - 1)];
        Record6 = Record[mod8(j - 2)];
        Record5 = Record[mod8(j - 3)];
        Record4 = Record[mod8(j - 4)];
        Record3 = Record[mod8(j - 5)];
        Record2 = Record[mod8(j - 6)];
        Record1 = Record[mod8(j - 7)];
    }
}
