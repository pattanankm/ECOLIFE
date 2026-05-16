using UnityEngine;
using System;

public class DayManager : MonoBehaviour
{
    public static DayManager Instance;
    public enum TimePeriod { Morning, Afternoon, Evening, Night }

    [Header("Current Status")]
    public int dayCount = 1;
    public TimePeriod currentPeriod = TimePeriod.Morning;

    public static event Action OnPeriodChanged;
    public static event Action OnDayEnded;

    private void Awake() => Instance = this;

    public void NextPeriod()
    {
        if (currentPeriod == TimePeriod.Night)
        {
            currentPeriod = TimePeriod.Morning;
            dayCount++;
            OnDayEnded?.Invoke(); // แจ้ง SimulationEngine ให้คำนวณผลรายวัน
        }
        else
        {
            currentPeriod++;
        }
        OnPeriodChanged?.Invoke();
    }
}