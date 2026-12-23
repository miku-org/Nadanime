using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuHandler : MonoBehaviour
{
    public TMP_InputField nameInput;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameManager.instance.LoadStorageData();

        nameInput.SetTextWithoutNotify(GameManager.instance.Nama);
    }

    public void NewGame()
    {
        GameManager.instance.Nama = nameInput.text;
        GameManager.instance.NewGame();
        SceneManager.LoadScene("Level1Scene");
    }


    public void ContinueGame()
    {
        GameManager.instance.LoadStorageData();

        if (GameManager.instance.Level == 1)
        {
            GameManager.instance.StartTimer();
            SceneManager.LoadScene("Level1Scene");
        }
        else if (GameManager.instance.Level == 2)
        {
            GameManager.instance.StartTimer();
            SceneManager.LoadScene("Level2Scene");
        }
        else
        {
            GameManager.instance.IsFromWin = false;
            GameManager.instance.NewGame();

            SceneManager.LoadScene("Level1Scene");
        }
    }

    public void Leaderboard()
    {
        GameManager.instance.IsFromWin = false;

        SceneManager.LoadScene("LeaderboardScene");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
