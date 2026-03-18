using UnityEngine;

public class FinishTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent<PlayerController>(out var player))
        {
            return;
        }

        player.Finish();

        if (GlobalGameStorage.Instance != null)
        {
            GlobalGameStorage.Instance.FinishLevel();
        }

        Debug.Log("Finish! You win!");
    }
}