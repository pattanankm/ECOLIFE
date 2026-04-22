using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("Stats UI")]
    public Slider energySlider;
    public Slider happinessSlider;
    public Slider healthSlider;
    public Slider carbonSlider;
    public TextMeshProUGUI moneyText;
    public TextMeshProUGUI dayText;
    public TextMeshProUGUI levelText;
    public Slider expSlider;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void UpdateStatsUI()
    {
        var p = PlayerData.Instance;
        if (p == null) return;

        energySlider.value = p.energy / 100f;
        happinessSlider.value = p.happiness / 100f;
        healthSlider.value = p.health / 100f;
        carbonSlider.value = p.carbon / 100f;
        moneyText.text = p.money + " ฿";
        dayText.text = "วันที่ " + p.day;
        levelText.text = "LV. " + p.level;
        expSlider.value = (float)p.exp / (p.level * 100);
    }
}