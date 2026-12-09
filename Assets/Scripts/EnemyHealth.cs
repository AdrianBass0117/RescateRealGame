using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private int startingHealth = 2;
    [SerializeField] private string enemyId;

    private int currentHealth;

    private void Awake()
    {
        if (PlayerHealth.ShouldRestoreCheckpoint &&
            PlayerHealth.WasEnemyDefeated(enemyId))
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
            return;
        }

        currentHealth = startingHealth;
    }

    public void TakeDamage(int amount)
    {
        if (amount <= 0 || currentHealth <= 0)
            return;

        currentHealth -= amount;

        if (currentHealth <= 0)
        {
            PlayerHealth player = FindAnyObjectByType<PlayerHealth>();

            if (player != null)
                player.SaveCheckpoint(enemyId);
            else
                Debug.LogError("No se encontró PlayerHealth para guardar el checkpoint.", this);

            Destroy(gameObject);
        }
    }
}