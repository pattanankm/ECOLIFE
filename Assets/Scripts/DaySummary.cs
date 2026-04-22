using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DaySummary : MonoBehaviour
{
    public static DaySummary Instance;

    [Header("UI")]
    public GameObject summaryPanel;
    public TextMeshProUGUI energyChangeText;
    public TextMeshProUGUI happinessChangeText;
    public TextMeshProUGUI healthChangeText;
    public TextMeshProUGUI carbonChangeText;
    public TextMeshProUGUI moneyChangeText;
    public Button nextDayButton;

    // เก็บค่าเปลี่ยนแปลงสะสมทั้งวัน
    float totalEnergy, totalHappiness, totalHealth, totalCarbon, totalMoney;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        summaryPanel.SetActive(false);
        nextDayButton.onClick.AddListener(OnNextDay);
    }

    public void AddActivityResult(ActivityData activity)
    {
        totalEnergy    += activity.energyChange;
        totalHappiness += activity.happinessChange;
        totalHealth    += activity.healthChange;
        totalCarbon    += activity.carbonChange;
        totalMoney     += activity.moneyChange;
    }

    public void ShowSummary()
    {
        summaryPanel.SetActive(true);
        energyChangeText.text    = FormatStat("พลังงาน", totalEnergy);
        happinessChangeText.text = FormatStat("ความสุข", totalHappiness);
        healthChangeText.text    = FormatStat("สุขภาพ", totalHealth);
        carbonChangeText.text    = FormatStat("คาร์บอน", totalCarbon);
        moneyChangeText.text     = FormatStat("เงิน", totalMoney) + " ฿";
    }

    string FormatStat(string label, float value)
    {
        string sign = value >= 0 ? "+" : "";
        return $"{label}  {sign}{value}";
    }

    void OnNextDay()
    {
        summaryPanel.SetActive(false);
        ResetDaily();
        GameManager.Instance.NextDay();
    }

    void ResetDaily()
    {
        totalEnergy = totalHappiness = totalHealth = totalCarbon = totalMoney = 0;
    }
}