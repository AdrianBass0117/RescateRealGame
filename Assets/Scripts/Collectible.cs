using UnityEngine;

public class Collectible : MonoBehaviour
{
    [SerializeField] private string pickupId;
    [SerializeField] private ScoreManager scoreManager;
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
        if (other.GetComponentInParent<PlayerMovement>() == null)
            return;

        if (string.IsNullOrWhiteSpace(pickupId))
        {
            Debug.LogError("Asigna un Pickup Id único a esta moneda.", this);
            return;
        }

        if (scoreManager == null)
        {
            Debug.LogError("Asigna ScoreManager al coleccionable.", this);
            return;
        }

        PlayerHealth.MarkPickupCollected(pickupId);
        scoreManager.AddPoints(1);

        if (pickupSound != null)
            AudioSource.PlayClipAtPoint(pickupSound, transform.position, 0.8f);

        Destroy(gameObject);
    }
}