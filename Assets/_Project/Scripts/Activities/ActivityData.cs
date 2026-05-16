using UnityEngine;

[CreateAssetMenu(fileName = "New Activity", menuName = "EcoLife/Activity")]
public class ActivityData : ScriptableObject
{
    public string activityName;
    [TextArea] public string description;
    public Sprite icon;

    [Header("Effects")]
    public float carbonEffect;
    public float healthEffect;
    public float moneyEffect;
    public float happinessEffect;

    [Header("Requirement")]
    public float moneyCost;
}