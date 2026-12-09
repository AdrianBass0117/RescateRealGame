using UnityEngine;

public class EnemyContactDamage : MonoBehaviour
{
    [SerializeField] private int damage = 1;
    [SerializeField, Min(0.1f)] private float damageInterval = 0.5f;

    private Animator animator;
    private PlayerHealth touchingPlayer;
    private float damageTimer;

    private void Awake()
    {
        animator = GetComponentInChildren<Animator>(true);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<PlayerMovement>() != null && animator != null)
            animator.SetTrigger("Charge");
    }

    private void OnCollisionStay(Collision collision)
    {
        PlayerHealth player = collision.gameObject.GetComponentInParent<PlayerHealth>();

        if (player == null)
            return;

        if (touchingPlayer != player)
        {
            touchingPlayer = player;
            damageTimer = 0f;
        }

        damageTimer += Time.fixedDeltaTime;

        if (damageTimer >= damageInterval)
        {
            player.TakeDamage(damage);
            damageTimer = 0f;
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        PlayerHealth player = collision.gameObject.GetComponentInParent<PlayerHealth>();

        if (player == touchingPlayer)
        {
            touchingPlayer = null;
            damageTimer = 0f;
        }
    }
}