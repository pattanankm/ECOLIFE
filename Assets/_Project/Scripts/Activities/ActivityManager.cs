using UnityEngine;

public class ActivityManager : MonoBehaviour
{
    public void PerformActivity(ActivityData data)
    {
        // 1. เช็คว่ามีข้อมูล และเงินพอไหม
        if (data == null) return;

        if (PlayerStats.Instance.money < data.moneyCost)
        {
            Debug.Log("Not enough money!");
            return;
        }

        // 2. เรียกใช้ ApplyActivity ใน PlayerStats (เราเปลี่ยนจาก AddStats เป็น ApplyActivity)
        PlayerStats.Instance.ApplyActivity(data);

        // 3. เลื่อนเวลา (เราเปลี่ยนชื่อจาก AdvanceTime เป็น NextPeriod)
        DayManager.Instance.NextPeriod();
        
        Debug.Log($"Performed: {data.activityName}");
    }
}