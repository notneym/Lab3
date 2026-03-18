using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class GlobalGameStorage : MonoBehaviour
{
    public static GlobalGameStorage Instance { get; private set; }

    [Header("Current Run")]
    [SerializeField] private int maxLives = 3;
    [SerializeField] private float levelTimeLimit = 20f;

    public int RemainingLives { get; private set; }
    public int LostLivesCount { get; private set; }
    public float LevelTime { get; private set; }
    public int CollectedCoins { get; private set; }
    public float LevelTimeLimit => levelTimeLimit;
    public bool IsGameLost { get; private set; }
    public bool IsLevelFinished { get; private set; }

    public event Action OnGameLost;
    public event Action OnStatsChanged;
    public event Action OnLevelFinished;

    [Serializable]
    public class RecordEntry
    {
        public int coins;
        public float time;
    }

    [Serializable]
    public class SaveData
    {
        public List<RecordEntry> records = new List<RecordEntry>();
    }

    public List<RecordEntry> Records { get; private set; } = new List<RecordEntry>();

    private string SavePath => Path.Combine(Application.persistentDataPath, "gameData.json");

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadFromFile();
        ResetCurrentRun();
    }

    private void Update()
    {
        if (IsGameLost || IsLevelFinished)
        {
            return;
        }

        LevelTime += Time.deltaTime;
        OnStatsChanged?.Invoke();

        if (LevelTime >= levelTimeLimit)
        {
            TriggerLose("Time is over");
        }
    }

    public void ResetCurrentRun()
    {
        RemainingLives = maxLives;
        LostLivesCount = 0;
        LevelTime = 0f;
        CollectedCoins = 0;
        IsGameLost = false;
        IsLevelFinished = false;

        Time.timeScale = 1f;
        OnStatsChanged?.Invoke();
    }

    public void LoseLife()
    {
        if (IsGameLost || IsLevelFinished)
        {
            return;
        }

        RemainingLives--;
        LostLivesCount++;

        Debug.Log($"Life lost. Remaining lives: {RemainingLives}. Lost lives: {LostLivesCount}");
        OnStatsChanged?.Invoke();

        if (RemainingLives <= 0)
        {
            TriggerLose("No lives left");
        }
    }

    public void AddCoin()
    {
        if (IsGameLost || IsLevelFinished)
        {
            return;
        }

        CollectedCoins++;
        Debug.Log($"Coin collected. Total coins: {CollectedCoins}");
        OnStatsChanged?.Invoke();
    }

    public void FinishLevel()
    {
        if (IsGameLost || IsLevelFinished)
        {
            return;
        }

        IsLevelFinished = true;
        SaveRunToRecords();

        Debug.Log($"LEVEL FINISHED! Coins: {CollectedCoins}, Time: {LevelTime:F1}");
        OnStatsChanged?.Invoke();
        OnLevelFinished?.Invoke();
    }

    public void SaveRunToRecords()
    {
        Records.Add(new RecordEntry
        {
            coins = CollectedCoins,
            time = LevelTime
        });

        SaveToFile();
    }

    private void TriggerLose(string reason)
    {
        if (IsGameLost || IsLevelFinished)
        {
            return;
        }

        IsGameLost = true;
        SaveRunToRecords();

        Debug.Log($"GAME LOST: {reason}");
        Time.timeScale = 0f;

        OnGameLost?.Invoke();
        OnStatsChanged?.Invoke();
    }

    private void SaveToFile()
    {
        SaveData data = new SaveData
        {
            records = Records
        };

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(SavePath, json);
    }

    private void LoadFromFile()
    {
        if (!File.Exists(SavePath))
        {
            Records = new List<RecordEntry>();
            return;
        }

        string json = File.ReadAllText(SavePath);
        SaveData data = JsonUtility.FromJson<SaveData>(json);

        Records = data != null ? data.records : new List<RecordEntry>();
    }

    private void OnApplicationQuit()
    {
        SaveToFile();
    }
}