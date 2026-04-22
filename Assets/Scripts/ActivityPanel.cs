using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ActivityPanel : MonoBehaviour
{
    public ActivityData activity;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI statsText;
    public Button selectButton;

    void Start()
    {
        nameText.text = activity.activityName;
        statsText.text = FormatStats();
        selectButton.onClick.AddListener(() =>
            ActivityManager.Instance.SelectActivity(activity));
    }

    string FormatStats()
    {
        string s = "";
        if (activity.energyChange != 0)
            s += (activity.energyChange > 0 ? "+" : "") + activity.energyChange + " พลังงาน\n";
        if (activity.carbonChange != 0)
            s += (activity.carbonChange > 0 ? "+" : "") + activity.carbonChange + " คาร์บอน\n";
        if (activity.moneyChange != 0)
            s += (activity.moneyChange > 0 ? "+" : "") + activity.moneyChange + " ฿\n";
        return s;
    }
}