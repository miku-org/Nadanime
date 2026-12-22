using System;
using System.IO;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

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

    [Serializable]
    public class StorageData
    {
        public string nama;
        public int level;
    }

    public void SaveStorageData()
    {
        StorageData myData = new StorageData();
        myData.nama = Nama;
        myData.level = Level;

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
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
