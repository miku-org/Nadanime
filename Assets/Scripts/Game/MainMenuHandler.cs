using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuHandler : MonoBehaviour
{
    public TMP_InputField nameInput;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        nameInput.onValueChanged.AddListener(SaveName);
    }

    void SaveName(string value)
    {
        GameManager.instance.Nama = value;
        GameManager.instance.SaveStorageData();
    }

    public void NewGame()
    {
        SceneManager.LoadScene("Level1Scene");
        GameManager.instance.Level = 1;
        GameManager.instance.Nama = nameInput.text;
        GameManager.instance.SaveStorageData();
    }

    public void ContinueGame()
    {
        GameManager.instance.LoadStorageData();
        if (GameManager.instance.Level == 1)
        {
            SceneManager.LoadScene("Level1Scene");
        }
        else if (GameManager.instance.Level == 2)
        {
            SceneManager.LoadScene("Level2Scene");
        }
        else if (GameManager.instance.Level == 3)
        {
            SceneManager.LoadScene("Level3Scene");
        }
        else
        {
            SceneManager.LoadScene("Level1Scene");
        }
    }

    public void Leaderboard()
    {
        SceneManager.LoadScene("LeaderboardScene");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
