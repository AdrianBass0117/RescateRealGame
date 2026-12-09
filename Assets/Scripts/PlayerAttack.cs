using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Animator animator;
    [SerializeField] private AudioSource soundSource;
    [SerializeField] private AudioClip normalAttackSound;
    [SerializeField] private AudioClip strongAttackSound;

    [Header("Ataque")]
    [SerializeField, Range(0f, 1f)] private float attackVolume = 0.8f;
    [SerializeField, Min(0.1f)] private float attackRange = 1.5f;
    [SerializeField, Min(0f)] private float hitDelay = 0.45f;
    [SerializeField, Min(0.1f)] private float attackDuration = 1.3f;
    [SerializeField, Min(1)] private int normalDamage = 1;
    [SerializeField, Min(1)] private int strongDamage = 2;
    [SerializeField, Min(0.1f)] private float strongAttackCooldown = 3f;
    [SerializeField] private ParticleSystem hitEffectPrefab;

    private bool isAttacking;
    private float nextStrongAttackTime;

    private void Awake()
    {
        if (soundSource == null)
            soundSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (isAttacking)
            return;

        bool strongAttackPressed =
            (Keyboard.current != null && Keyboard.current.qKey.wasPressedThisFrame) ||
            (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame);

        bool normalAttackPressed =
            (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame) ||
            (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame);

        if (strongAttackPressed)
        {
            if (Time.time < nextStrongAttackTime)
                return;

            nextStrongAttackTime = Time.time + strongAttackCooldown;
            StartCoroutine(AttackRoutine(strongDamage, strongAttackSound));
        }
        else if (normalAttackPressed)
        {
            StartCoroutine(AttackRoutine(normalDamage, normalAttackSound));
        }
    }
    private IEnumerator AttackRoutine(int damage, AudioClip attackSound)
    {
        isAttacking = true;

        if (animator != null)
            animator.SetTrigger("Attack");

        if (soundSource != null && attackSound != null)
            soundSource.PlayOneShot(attackSound, attackVolume);

        yield return new WaitForSeconds(hitDelay);

        Collider[] hits = Physics.OverlapSphere(transform.position, attackRange);
        HashSet<EnemyHealth> damagedEnemies = new HashSet<EnemyHealth>();

        foreach (Collider hit in hits)
        {
            EnemyHealth enemy = hit.GetComponentInParent<EnemyHealth>();

            if (enemy != null && damagedEnemies.Add(enemy))
            {
                if (hitEffectPrefab != null)
                {
                    Instantiate(
                        hitEffectPrefab,
                        enemy.transform.position + Vector3.up * 0.8f,
                        Quaternion.identity
                    );
                }

                enemy.TakeDamage(damage);
            }
        }

        yield return new WaitForSeconds(Mathf.Max(0f, attackDuration - hitDelay));
        isAttacking = false;
    }
}