using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(Rigidbody))]
public class PlayerHealth : MonoBehaviour
{
    [Header("Salud")]
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private Image[] healthBlocks;
    [SerializeField] private Color fullHealthColor = new Color(0.2f, 0.9f, 0.25f, 1f);
    [SerializeField] private Color emptyHealthColor = new Color(0.25f, 0.25f, 0.25f, 1f);
    [SerializeField] private TMP_Text gameOverText;
    [SerializeField] private ParticleSystem damageParticlesPrefab;
    [SerializeField] private AudioSource damageAudioSource;
    [SerializeField] private AudioClip damageSound;
    [SerializeField, Range(0f, 1f)] private float damageVolume = 0.8f;

    [Header("Pociones")]
    [SerializeField] private TMP_Text potionCountText;
    [SerializeField] private ParticleSystem healingParticlesPrefab;
    [SerializeField] private AudioSource healingAudioSource;
    [SerializeField] private AudioClip healingSound;
    [SerializeField, Range(0f, 1f)] private float healingVolume = 0.8f;

    private static bool hasCheckpoint;
    private static bool restoreCheckpointOnNextLoad;
    private static string checkpointScene;
    private static Vector3 checkpointPosition;
    private static int checkpointHealth;
    private static int checkpointPotions;

    private static readonly HashSet<string> defeatedEnemyKeys =
        new HashSet<string>();

    private static readonly HashSet<string> collectedPickupKeys =
        new HashSet<string>();

    private static readonly HashSet<string> checkpointCollectedPickupKeys =
        new HashSet<string>();

    private int potions;
    private int currentHealth;
    private Rigidbody rb;

    public static bool ShouldRestoreCheckpoint =>
        restoreCheckpointOnNextLoad &&
        hasCheckpoint &&
        checkpointScene == SceneManager.GetActiveScene().name;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        if (ShouldRestoreCheckpoint)
        {
            currentHealth = Mathf.Clamp(checkpointHealth, 1, maxHealth);
            potions = Mathf.Max(checkpointPotions, 0);
            rb.position = checkpointPosition;

            collectedPickupKeys.Clear();
            collectedPickupKeys.UnionWith(checkpointCollectedPickupKeys);

            ScoreManager.RestoreCheckpointScore();
        }
        else
        {
            currentHealth = maxHealth;
            potions = 0;

            defeatedEnemyKeys.Clear();
            collectedPickupKeys.Clear();
            checkpointCollectedPickupKeys.Clear();

            hasCheckpoint = false;
            ScoreManager.ResetRunScore();
        }

        UpdateHealthText();
        UpdatePotionText();

        if (gameOverText == null)
            Debug.LogError("Asigna GameOverText en el componente PlayerHealth.", this);
        else
            gameOverText.gameObject.SetActive(false);
    }

    private void Start()
    {
        restoreCheckpointOnNextLoad = false;
    }

    public static bool WasEnemyDefeated(string enemyId)
    {
        if (string.IsNullOrWhiteSpace(enemyId))
            return false;

        string key = $"{SceneManager.GetActiveScene().name}:{enemyId.Trim()}";
        return defeatedEnemyKeys.Contains(key);
    }

    public static bool WasPickupCollected(string pickupId)
    {
        if (string.IsNullOrWhiteSpace(pickupId))
            return false;

        string key = $"{SceneManager.GetActiveScene().name}:{pickupId.Trim()}";

        return ShouldRestoreCheckpoint
            ? checkpointCollectedPickupKeys.Contains(key)
            : collectedPickupKeys.Contains(key);
    }

    public static void MarkPickupCollected(string pickupId)
    {
        if (string.IsNullOrWhiteSpace(pickupId))
            return;

        string key = $"{SceneManager.GetActiveScene().name}:{pickupId.Trim()}";
        collectedPickupKeys.Add(key);
    }

    public void SaveCheckpoint(string enemyId)
    {
        if (currentHealth <= 0)
            return;

        string activeScene = SceneManager.GetActiveScene().name;

        if (string.IsNullOrWhiteSpace(enemyId))
        {
            Debug.LogError(
                "Asigna un Enemy Id único al enemigo para guardarlo en el checkpoint.",
                this
            );
        }
        else
        {
            defeatedEnemyKeys.Add($"{activeScene}:{enemyId.Trim()}");
        }

        checkpointScene = activeScene;
        checkpointPosition = rb.position;
        checkpointHealth = currentHealth;
        checkpointPotions = potions;
        hasCheckpoint = true;

        checkpointCollectedPickupKeys.Clear();
        checkpointCollectedPickupKeys.UnionWith(collectedPickupKeys);

        ScoreManager.SaveCheckpointScore();

        Debug.Log(
            $"Checkpoint guardado: salud {currentHealth}, pociones {potions}.",
            this
        );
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

    private void UpdateHealthText()
    {
        if (healthText != null)
            healthText.text = $"SALUD: {currentHealth} / {maxHealth}";

        if (healthBlocks == null)
            return;

        for (int i = 0; i < healthBlocks.Length; i++)
        {
            if (healthBlocks[i] != null)
            {
                healthBlocks[i].color = i < currentHealth
                    ? fullHealthColor
                    : emptyHealthColor;
            }
        }
    }

    private void UpdatePotionText()
    {
        if (potionCountText != null)
            potionCountText.text = $"x{potions}";
    }

    private void Update()
    {
        if (currentHealth <= 0 &&
            Keyboard.current != null &&
            Keyboard.current.rKey.wasPressedThisFrame)
        {
            restoreCheckpointOnNextLoad =
                hasCheckpoint &&
                checkpointScene == SceneManager.GetActiveScene().name;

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
}