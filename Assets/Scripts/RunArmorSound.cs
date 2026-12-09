using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(AudioSource))]
public class RunArmorSound : MonoBehaviour
{
    [SerializeField] private AudioClip runningClip;
    [SerializeField, Range(0f, 1f)] private float volume = 0.35f;

    private Rigidbody rb;
    private AudioSource audioSource;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();

        audioSource.clip = runningClip;
        audioSource.loop = true;
        audioSource.playOnAwake = false;
        audioSource.volume = volume;
        audioSource.spatialBlend = 0f;
    }

    private void Update()
    {
        bool isRunningOnGround =
            Time.timeScale > 0f &&
            runningClip != null &&
            Mathf.Abs(rb.linearVelocity.x) > 0.15f &&
            Mathf.Abs(rb.linearVelocity.y) < 0.1f;

        if (isRunningOnGround && !audioSource.isPlaying)
            audioSource.Play();
        else if (!isRunningOnGround && audioSource.isPlaying)
            audioSource.Stop();
    }
}