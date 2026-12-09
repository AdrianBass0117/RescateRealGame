using System.Collections.Generic;
using UnityEngine;

public class EnemyContactDamage : MonoBehaviour
{
    [SerializeField] private int damage = 1;
    [SerializeField, Min(0.1f)] private float damageInterval = 0.5f;
    [SerializeField] private Animator animator;
    [SerializeField] private AudioSource attackAudioSource;
    [SerializeField] private AudioClip attackSound;
    [SerializeField, Range(0f, 1f)] private float attackVolume = 0.7f;

    private readonly HashSet<Collider> playerCollidersInRange =
        new HashSet<Collider>();

    private float nextDamageTime;

    private void Awake()
    {
        if (animator == null)
            animator = GetComponentInChildren<Animator>(true);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<PlayerMovement>() == null)
            return;

        playerCollidersInRange.Add(other);

        if (animator != null)
            animator.SetBool("Charge", true);

        if (attackAudioSource != null && attackSound != null &&
            !attackAudioSource.isPlaying)
        {
            attackAudioSource.clip = attackSound;
            attackAudioSource.volume = attackVolume;
            attackAudioSource.loop = true;
            attackAudioSource.Play();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!playerCollidersInRange.Remove(other) ||
            playerCollidersInRange.Count > 0)
            return;

        if (animator != null)
            animator.SetBool("Charge", false);

        if (attackAudioSource != null)
            attackAudioSource.Stop();
    }

    private void OnCollisionEnter(Collision collision)
    {
        TryDamagePlayer(collision);
    }

    private void OnCollisionStay(Collision collision)
    {
        TryDamagePlayer(collision);
    }

    private void TryDamagePlayer(Collision collision)
    {
        PlayerHealth player =
            collision.gameObject.GetComponentInParent<PlayerHealth>();

        if (player == null || Time.time < nextDamageTime)
            return;

        player.TakeDamage(damage);
        nextDamageTime = Time.time + damageInterval;
    }

    private void OnDisable()
    {
        playerCollidersInRange.Clear();

        if (animator != null)
            animator.SetBool("Charge", false);

        if (attackAudioSource != null)
            attackAudioSource.Stop();
    }
}