using UnityEngine;

public class HealingPotion : MonoBehaviour
{
    [SerializeField] private int healingAmount = 1;
    [SerializeField] private AudioClip pickupSound;

    private void OnTriggerEnter(Collider other)
    {
        PlayerHealth player = other.GetComponentInParent<PlayerHealth>();

        if (player == null)
            return;

        player.Heal(healingAmount);
        
        if (pickupSound != null)
            AudioSource.PlayClipAtPoint(pickupSound, transform.position, 0.8f);
            
        Destroy(gameObject);
    }
}