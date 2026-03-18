using UnityEngine;

public class CoinPickup : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent<PlayerController>(out _))
        {
            return;
        }

        if (GlobalGameStorage.Instance != null)
        {
            GlobalGameStorage.Instance.AddCoin();
        }

        Destroy(gameObject);
    }
}