using UnityEngine;
using UnityEngine.UI;

public class TabManager : MonoBehaviour
{
    public Button[] tabButtons;        // ปุ่ม 5 อัน เช้า/สาย/บ่าย/เย็น/กลางคืน
    public ActivityPanel[] cards;      // การ์ด 3 ใบ

    public ActivityData[] morningActivities;
    public ActivityData[] afternoonActivities;
    public ActivityData[] middayActivities;
    public ActivityData[] eveningActivities;
    public ActivityData[] nightActivities;

    private ActivityData[][] allActivities;

    void Start()
    {
        allActivities = new ActivityData[][]
        {
            morningActivities,
            afternoonActivities,
            middayActivities,
            eveningActivities,
            nightActivities
        };

        // ผูกปุ่มแต่ละอัน
        for (int i = 0; i < tabButtons.Length; i++)
        {
            int index = i;
            tabButtons[i].onClick.AddListener(() => ShowTab(index));
        }

        // เริ่มที่แท็บเช้า
        ShowTab(0);
    }

    void ShowTab(int timeIndex)
    {
        var activities = allActivities[timeIndex];
        for (int i = 0; i < cards.Length; i++)
        {
            if (i < activities.Length && activities[i] != null)
            {
                cards[i].gameObject.SetActive(true);
                cards[i].SetActivity(activities[i]);
            }
            else
            {
                cards[i].gameObject.SetActive(false);
            }
        }
    }

    public void SetActivity(ActivityData data)
    {
    activity = data;
    nameText.text = data.activityName;
    statsText.text = FormatStats();
    }
}