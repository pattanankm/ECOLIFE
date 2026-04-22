using UnityEngine;

[CreateAssetMenu(fileName = "NewActivity", menuName = "EcoLife/Activity")]
public class ActivityData : ScriptableObject
{
    [Header("Info")]
    public string activityName;
    public string description;
    public Sprite icon;

    [Header("Time")]
    public string timeOfDay; // เช้า / สาย / บ่าย / เย็น / กลางคืน
    public string category;  // อาหาร / การเดินทาง / การทำงาน

    [Header("Effects")]
    public float energyChange;
    public float happinessChange;
    public float healthChange;
    public float carbonChange;
    public float moneyChange;
}