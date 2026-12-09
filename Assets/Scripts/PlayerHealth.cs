using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody))]
public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private TMP_Text gameOverText;
    [SerializeField] private ParticleSystem damageParticlesPrefab;
    [SerializeField] private AudioSource damageAudioSource;
    [SerializeField] private AudioClip damageSound;
    [SerializeField, Range(0f, 1f)] private float damageVolume = 0.8f;
    [SerializeField] private TMP_Text potionCountText;
    [SerializeField] private ParticleSystem healingParticlesPrefab;
    [SerializeField] private AudioSource healingAudioSource;
    [SerializeField] private AudioClip healingSound;
    [SerializeField, Range(0f, 1f)] private float healingVolume = 0.8f;

    private int potions;
    private int currentHealth;
    private Rigidbody rb;

    private void Awake()
    {
        currentHealth = maxHealth;
        rb = GetComponent<Rigidbody>();
        UpdateHealthText();

        if (gameOverText == null)
            Debug.LogError("Asigna GameOverText en el componente PlayerHealth.", this);
        else
            gameOverText.gameObject.SetActive(false);
    }

    public void TakeDamage(int amount)
    {
        if (currentHealth <= 0 || amount <= 0)
            return;

        currentHealth = Mathf.Max(currentHealth - amount, 0);
        UpdateHealthText();

        if (damageAudioSource != null && damageSound != null)
            damageAudioSource.PlayOneShot(damageSound, damageVolume);

        if (damageParticlesPrefab != null)
        {
            Instantiate(
                damageParticlesPrefab,
                transform.position + Vector3.up * 0.5f,
                Quaternion.identity
            );
        }

        if (currentHealth == 0)
        {
            Debug.Log("Game Over");

            PlayerMovement movement = GetComponent<PlayerMovement>();
            if (movement != null)
                movement.enabled = false;

            PlayerAttack attack = GetComponent<PlayerAttack>();
            if (attack != null)
                attack.enabled = false;

            rb.linearVelocity = Vector3.zero;
            rb.isKinematic = true;

            if (gameOverText != null)
                gameOverText.gameObject.SetActive(true);

            Time.timeScale = 0f;
        }
    }

    public void Heal(int amount)
    {
        if (amount <= 0 || currentHealth <= 0)
            return;

        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        UpdateHealthText();
    }

    private void UpdateHealthText()
    {
        if (healthText != null)
            healthText.text = $"SALUD: {currentHealth} / {maxHealth}";
    }

    private void Update()
    {
        if (currentHealth <= 0 &&
            Keyboard.current != null &&
            Keyboard.current.rKey.wasPressedThisFrame)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        if (currentHealth > 0 &&
            Keyboard.current != null &&
            Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            UsePotion();
        }
    }

    public void AddPotion()
    {
        potions++;
        UpdatePotionText();
    }

    private void UsePotion()
    {
        if (potions <= 0 || currentHealth >= maxHealth)
            return;

        potions--;
        currentHealth = Mathf.Min(currentHealth + 1, maxHealth);

        UpdateHealthText();
        UpdatePotionText();

        if (healingParticlesPrefab != null)
        {
            Instantiate(
                healingParticlesPrefab,
                transform.position + Vector3.up * 0.5f,
                Quaternion.identity
            );
        }

        if (healingAudioSource != null && healingSound != null)
            healingAudioSource.PlayOneShot(healingSound, healingVolume);
            }

    private void UpdatePotionText()
    {
        if (potionCountText != null)
            potionCountText.text = $"POCIONES: {potions}";
    }
}