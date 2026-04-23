using UnityEngine;

public class ActivityManager : MonoBehaviour
{
    public static ActivityManager Instance;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void SelectActivity(ActivityData activity)
    {
        if (PlayerData.Instance == null) return;

        // อัปเดต stats
        PlayerData.Instance.ApplyActivity(
            activity.energyChange,
            activity.happinessChange,
            activity.healthChange,
            activity.carbonChange,
            activity.moneyChange
        );

        DaySummary.Instance?.AddActivityResult(activity);
        UIManager.Instance?.UpdateStatsUI();

        // เลื่อนเวลา
        if (GameManager.Instance != null)
            GameManager.Instance.NextTimeOfDay();

        Debug.Log("เลือก: " + activity.activityName 
            + " | พลังงาน: " + PlayerData.Instance.energy
            + " | คาร์บอน: " + PlayerData.Instance.carbon);
    }

    
}