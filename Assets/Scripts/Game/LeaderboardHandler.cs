using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LeaderboardHandler : MonoBehaviour
{
    [Header("UI Objects")]
    [SerializeField] private GameObject playAgainButton;
    [SerializeField] private GameObject nameObject;
    [SerializeField] private GameObject totalTimeObject;

    [Header("UI Text")]
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text currentNameText;
    [SerializeField] private TMP_Text currentTimeText;
    [SerializeField] private TMP_Text bestNameText;
    [SerializeField] private TMP_Text bestTimeText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bool isFromWin = GameManager.instance.IsFromWin;

        GameManager.instance.LoadStorageData();

        // Current result hanya tampil setelah menang.
        nameObject.SetActive(isFromWin);
        totalTimeObject.SetActive(isFromWin);

        // Play Again hanya tampil setelah menang.
        playAgainButton.SetActive(isFromWin);

        if (isFromWin)
            titleText.text = "You Win!";
        else
            titleText.text = "Leaderboard";

        // Current result
        currentNameText.text = GameManager.instance.Nama;
        currentTimeText.text = $"Total Time: {FormatTime(GameManager.instance.TotalTime)}";

        // Best result
        if (GameManager.instance.BestTime > 0f)
        {
            bestNameText.text = GameManager.instance.BestName;
            bestTimeText.text = $"Best Total Time: {FormatTime(GameManager.instance.BestTime)}";
        }
        else
        {
            bestNameText.text = "Belum ada yang terbaik";
            bestTimeText.text = "Belum ada yang terbaik";
        }

        GameManager.instance.IsFromWin = false;
    }

    string FormatTime(float time)
    {
        int totalSeconds = Mathf.FloorToInt(time);
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        return $"{minutes:00}:{seconds:00}";
    }

    public void PlayAgain()
    {
        GameManager.instance.NewGame();
        GameManager.instance.IsFromWin = false;

        SceneManager.LoadScene("Level1Scene");
    }

    public void MainMenu()
    {
        GameManager.instance.StopTimer();

        SceneManager.LoadScene("MainMenuScene");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
