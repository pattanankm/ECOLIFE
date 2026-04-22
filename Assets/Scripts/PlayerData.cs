using UnityEngine;

public class PlayerData : MonoBehaviour
{
    public static PlayerData Instance;

    [Header("Stats")]
    public float energy = 100f;
    public float happiness = 100f;
    public float health = 100f;
    public float carbon = 0f;
    public float money = 1250f;

    [Header("Progress")]
    public int level = 1;
    public int exp = 0;
    public int day = 1;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void ApplyActivity(float energyChange, float happinessChange, 
                               float healthChange, float carbonChange, float moneyChange)
    {
        energy = Mathf.Clamp(energy + energyChange, 0, 100);
        happiness = Mathf.Clamp(happiness + happinessChange, 0, 100);
        health = Mathf.Clamp(health + healthChange, 0, 100);
        carbon = Mathf.Clamp(carbon + carbonChange, 0, 100);
        money += moneyChange;
    }
}