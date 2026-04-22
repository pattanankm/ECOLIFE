using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Time")]
    public int currentDay = 1;
    public int maxDays = 30;
    public string currentTimeOfDay = "เช้า"; 
    // เช้า / สาย / บ่าย / เย็น / กลางคืน

    [Header("Game State")]
    public bool isGameOver = false;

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

    public void NextTimeOfDay()
    {
        switch (currentTimeOfDay)
        {
            case "เช้า":      currentTimeOfDay = "สาย"; break;
            case "สาย":       currentTimeOfDay = "บ่าย"; break;
            case "บ่าย":      currentTimeOfDay = "เย็น"; break;
            case "เย็น":      currentTimeOfDay = "กลางคืน"; break;
            case "กลางคืน":   NextDay(); break;
        }
    }

    public void NextDay()
    {
        currentDay++;
        currentTimeOfDay = "เช้า";

        if (currentDay > maxDays)
        {
            isGameOver = true;
            Debug.Log("Game Over! Day " + currentDay);
        }
        else
        {
            Debug.Log("วันที่ " + currentDay + " เริ่มแล้ว!");
        }
    }
}