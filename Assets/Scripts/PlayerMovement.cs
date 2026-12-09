using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 7f;
    [SerializeField] private Transform visual;
    [SerializeField] private ParticleSystem jumpDustPrefab;

    [Header("Sonidos de movimiento")]
    [SerializeField] private AudioSource movementAudioSource;
    [SerializeField] private AudioClip firstJumpSound;
    [SerializeField] private AudioClip doubleJumpSound;
    [SerializeField] private AudioClip landingSound;
    [SerializeField, Range(0f, 1f)] private float movementSoundVolume = 0.8f;

    private Quaternion visualStartRotation;
    private Rigidbody rb;
    private Animator animator;
    private float horizontalInput;
    private int jumpsRemaining = 2;
    private bool hasLeftGround;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        if (visual != null)
            visualStartRotation = visual.localRotation;

        animator = GetComponentInChildren<Animator>();

        if (movementAudioSource == null)
            Debug.LogWarning("Asigna MovementAudio en PlayerMovement.", this);
    }

    private void Update()
    {
        horizontalInput = 0f;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
                horizontalInput -= 1f;

            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
                horizontalInput += 1f;

            bool jumpPressed =
                Keyboard.current.spaceKey.wasPressedThisFrame ||
                Keyboard.current.upArrowKey.wasPressedThisFrame;

            if (jumpPressed && jumpsRemaining > 0)
            {
                if (jumpsRemaining == 2)
                {
                    PlayMovementSound(firstJumpSound);

                    if (jumpDustPrefab != null)
                    {
                        Instantiate(
                            jumpDustPrefab,
                            transform.position + Vector3.down * 0.9f,
                            Quaternion.identity
                        );
                    }
                }
                else
                {
                    PlayMovementSound(doubleJumpSound);
                }

                Vector3 velocity = rb.linearVelocity;
                velocity.y = 0f;
                rb.linearVelocity = velocity;
                rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
                jumpsRemaining--;
            }

            if (visual != null && horizontalInput != 0f)
            {
                float angle = horizontalInput < 0f ? 180f : 0f;
                visual.localRotation =
                    Quaternion.Euler(0f, angle, 0f) * visualStartRotation;
            }
        }

        if (animator != null)
            animator.SetFloat("Speed", Mathf.Abs(horizontalInput));
    }

    private void FixedUpdate()
    {
        Vector3 velocity = rb.linearVelocity;
        velocity.x = horizontalInput * moveSpeed;
        rb.linearVelocity = velocity;

        if (rb.linearVelocity.y > 0.01f)
            hasLeftGround = true;
    }

    private void OnCollisionEnter(Collision collision)
    {
        TryLand(collision);
    }

    private void OnCollisionStay(Collision collision)
    {
        TryLand(collision);
    }

    private void TryLand(Collision collision)
    {
        if (!hasLeftGround || rb.linearVelocity.y > 0.1f)
            return;

        foreach (ContactPoint contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                PlayMovementSound(landingSound);
                jumpsRemaining = 2;
                hasLeftGround = false;
                return;
            }
        }
    }

    private void PlayMovementSound(AudioClip clip)
    {
        if (movementAudioSource != null && clip != null)
            movementAudioSource.PlayOneShot(clip, movementSoundVolume);
    }
}