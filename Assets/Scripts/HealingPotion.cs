using UnityEngine;

public class HealingPotion : MonoBehaviour
{
    [SerializeField] private string pickupId;
    [SerializeField] private AudioClip pickupSound;

    private void Awake()
    {
        if (PlayerHealth.WasPickupCollected(pickupId))
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerHealth player = other.GetComponentInParent<PlayerHealth>();

        if (player == null)
            return;

        if (string.IsNullOrWhiteSpace(pickupId))
        {
            Debug.LogError("Asigna un Pickup Id único a esta poción.", this);
            return;
        }

        PlayerHealth.MarkPickupCollected(pickupId);
        player.AddPotion();

        if (pickupSound != null)
            AudioSource.PlayClipAtPoint(pickupSound, transform.position, 0.8f);

        Destroy(gameObject);
    }
}