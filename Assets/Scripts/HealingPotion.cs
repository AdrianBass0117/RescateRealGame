using UnityEngine;

public class HealingPotion : MonoBehaviour
{
    [SerializeField] private AudioClip pickupSound;
    private bool collected;

    private void OnTriggerEnter(Collider other)
    {
        if (collected)
            return;

        PlayerHealth player = other.GetComponentInParent<PlayerHealth>();

        if (player == null)
            return;

        collected = true;
        player.AddPotion();

        if (pickupSound != null)
            AudioSource.PlayClipAtPoint(pickupSound, transform.position, 0.8f);

        Destroy(gameObject);
    }
}