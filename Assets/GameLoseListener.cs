using UnityEngine;

public class GameLoseListener : MonoBehaviour
{
    private void Start()
    {
        if (GlobalGameStorage.Instance != null)
        {
            GlobalGameStorage.Instance.OnGameLost += HandleGameLost;
        }
    }

    private void OnDestroy()
    {
        if (GlobalGameStorage.Instance != null)
        {
            GlobalGameStorage.Instance.OnGameLost -= HandleGameLost;
        }
    }

    private void HandleGameLost()
    {
        Debug.Log("YOU LOST THE GAME");
    }
}