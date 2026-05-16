using UnityEngine;
using TMPro; // ต้องมี TextMeshPro ในโปรเจกต์
using UnityEngine.UI;

public class StatBarUI : MonoBehaviour
{
    public TextMeshProUGUI moneyText;
    public TextMeshProUGUI carbonText;
    public Slider healthSlider;

    private void OnEnable() => PlayerStats.OnStatsChanged += UpdateUI;
    private void OnDisable() => PlayerStats.OnStatsChanged -= UpdateUI;

    void Start() => UpdateUI(); // อัปเดตครั้งแรกเมื่อเริ่มเกม

    void UpdateUI()
    {
        moneyText.text = $"$ {PlayerStats.Instance.money}";
        carbonText.text = $"CO2: {PlayerStats.Instance.carbon}%";
        healthSlider.value = PlayerStats.Instance.health / 100f;
    }
}