using TMPro;
using UnityEngine;

public class HudHandler : MonoBehaviour
{
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text nameText;

    void Start()
    {
        nameText.text = GameManager.instance.Nama;
        UpdateTimerDisplay();
    }

    void Update()
    {
        GameManager.instance.Time += Time.deltaTime;
        UpdateTimerDisplay();
    }

    void UpdateTimerDisplay()
    {
        int totalSeconds = Mathf.FloorToInt(GameManager.instance.Time);
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        timerText.text = $"{minutes:00}:{seconds:00}";
    }
}