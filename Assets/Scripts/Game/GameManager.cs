using System;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    private bool isTimerRunning = false;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public string Nama { get; set; }
    public int Level { get; set; }
    public float Time { get; set; }
    public float TotalTime { get; set; }
    public string BestName { get; set; }
    public float BestTime { get; set; }

    [Serializable]
    public class StorageData
    {
        public string nama;
        public int level;
        public float time;
        public float totalTime;
        public string bestName;
        public float bestTime;
    }

    public void SaveStorageData()
    {
        StorageData myData = new StorageData();
        myData.nama = Nama;
        myData.level = Level;
        myData.time = Time;
        myData.totalTime = TotalTime;
        myData.bestName = BestName;
        myData.bestTime = BestTime;

        string json = JsonUtility.ToJson(myData);
        File.WriteAllText(Application.dataPath + "/storage.json", json);
    }

    public void LoadStorageData()
    {
        string path = Application.dataPath + "/storage.json";
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            StorageData myData = JsonUtility.FromJson<StorageData>(json);
            Nama = myData.nama;
            Level = myData.level;
            Time = myData.time;
            TotalTime = myData.totalTime;
            BestName = myData.bestName;
            BestTime = myData.bestTime;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (isTimerRunning)
        {
            Time += UnityEngine.Time.deltaTime;
        }
    }

    public void StartTimer()
    {
        isTimerRunning = true;
    }

    public void StopTimer()
    {
        isTimerRunning = false;
    }

    public void NewGame()
    {
        Level = 1;
        Time = 0f;
        TotalTime = 0f;

        StartTimer();
        SaveStorageData();
    }

    public void FinishLevel()
    {
        StopTimer();

        TotalTime += Time;
        Time = 0f;

        if (Level < 3)
        {
            Level++;
            SaveStorageData();

            SceneManager.LoadScene("Level" + Level + "Scene");
        }
        else
        {
            FinishGame();
        }
    }

    void FinishGame()
    {
        if (BestTime <= 0f || TotalTime < BestTime)
        {
            BestTime = TotalTime;
            BestName = Nama;
        }

        Level = 0;

        SaveStorageData();

        SceneManager.LoadScene("LeaderboardScene");
    }
}
