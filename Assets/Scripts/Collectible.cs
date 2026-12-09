using UnityEngine;

public class Collectible : MonoBehaviour
{
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private AudioClip pickupSound;

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<PlayerMovement>() == null)
            return;

        if (scoreManager == null)
        {
            Debug.LogError("Asigna ScoreManager al coleccionable.", this);
            return;
        }

        scoreManager.AddPoints(1);
        if (pickupSound != null)
            AudioSource.PlayClipAtPoint(pickupSound, transform.position, 0.8f);

        Destroy(gameObject);
    }
}