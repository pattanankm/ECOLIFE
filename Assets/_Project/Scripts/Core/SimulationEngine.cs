using UnityEngine;

public class SimulationEngine : MonoBehaviour
{
    private void OnEnable() => DayManager.OnDayEnded += ProcessDailySimulation;
    private void OnDisable() => DayManager.OnDayEnded -= ProcessDailySimulation;

    void ProcessDailySimulation()
    {
        // กฎ: ถ้ามลพิษ (Carbon) เกิน 70 จะหักค่าสุขภาพ (Health) ทุกสิ้นวัน
        if (PlayerStats.Instance.carbon > 70f)
        {
            float healthPenalty = (PlayerStats.Instance.carbon - 70f) * 0.2f;
            PlayerStats.Instance.ApplyActivity(CreateInvisActivity(0, -healthPenalty, 0, -2));
            Debug.Log($"Pollution Penalty: -{healthPenalty} Health");
        }
    }

    // สร้างข้อมูลชั่วคราวเพื่อหัก Stats โดยไม่ต้องสร้างไฟล์ SO
    private ActivityData CreateInvisActivity(float c, float h, float m, float hap)
    {
        ActivityData temp = ScriptableObject.CreateInstance<ActivityData>();
        temp.carbonEffect = c; temp.healthEffect = h; temp.moneyEffect = m; temp.happinessEffect = hap;
        return temp;
    }
}