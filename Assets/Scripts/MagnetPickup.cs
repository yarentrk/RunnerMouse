using UnityEngine;

public class MagnetPickup : MonoBehaviour
{
    [SerializeField] private float duration = 6f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out CharacterController player))
        {
            player.ActivateMagnet(duration);
            Destroy(gameObject);
        }
    }
}