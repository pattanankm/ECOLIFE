using UnityEngine;
using System;

public class PlayerStats : MonoBehaviour
{
    public static PlayerStats Instance;

    [Header("Current Stats (0-100)")]
    public float carbon = 50f;
    public float health = 100f;
    public float money = 500f;
    public float happiness = 100f;

    public static event Action OnStatsChanged;

    private void Awake() => Instance = this;

    public void ApplyActivity(ActivityData data)
    {
        // คำนวณผลกระทบ
        carbon = Mathf.Clamp(carbon + data.carbonEffect, 0, 100);
        health = Mathf.Clamp(health + data.healthEffect, 0, 100);
        money += data.moneyEffect;
        happiness = Mathf.Clamp(happiness + data.happinessEffect, 0, 100);

        OnStatsChanged?.Invoke();
    }
}