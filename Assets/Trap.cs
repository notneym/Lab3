using UnityEngine;

public class Trap : MonoBehaviour
{
    [SerializeField] private float pushBackDistance = 5f;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent<PlayerController>(out var player))
        {
            return;
        }

        if (GlobalGameStorage.Instance != null)
        {
            GlobalGameStorage.Instance.LoseLife();
        }

        Vector3 pos = player.transform.position;
        pos.z -= pushBackDistance;
        player.transform.position = pos;
    }
}