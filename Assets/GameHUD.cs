using TMPro;
using UnityEngine;

public class GameHUD : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI statsText;

    private void Start()
    {
        if (GlobalGameStorage.Instance != null)
        {
            GlobalGameStorage.Instance.OnStatsChanged += UpdateHUD;
            GlobalGameStorage.Instance.OnGameLost += UpdateHUD;
            GlobalGameStorage.Instance.OnLevelFinished += UpdateHUD;
        }

        UpdateHUD();
    }

    private void OnDestroy()
    {
        if (GlobalGameStorage.Instance != null)
        {
            GlobalGameStorage.Instance.OnStatsChanged -= UpdateHUD;
            GlobalGameStorage.Instance.OnGameLost -= UpdateHUD;
            GlobalGameStorage.Instance.OnLevelFinished -= UpdateHUD;
        }
    }

    private void UpdateHUD()
    {
        if (statsText == null || GlobalGameStorage.Instance == null)
        {
            return;
        }

        float timeLeft = Mathf.Max(0f, GlobalGameStorage.Instance.LevelTimeLimit - GlobalGameStorage.Instance.LevelTime);

        statsText.text =
            $"Lives: {GlobalGameStorage.Instance.RemainingLives}\n" +
            $"Coins: {GlobalGameStorage.Instance.CollectedCoins}\n" +
            $"Lost Lives: {GlobalGameStorage.Instance.LostLivesCount}\n" +
            $"Time Left: {timeLeft:F1}";
    }
}