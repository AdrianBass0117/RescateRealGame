using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class OscillatingPlatform : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float distance = 2f;
    [SerializeField, Min(0.1f)] private float speed = 1.2f;

    private Rigidbody rb;
    private Vector3 startPosition;
    private float elapsedTime;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        startPosition = rb.position;

        rb.isKinematic = true;
        rb.useGravity = false;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    private void FixedUpdate()
    {
        elapsedTime += Time.fixedDeltaTime;

        float offset = Mathf.Sin(elapsedTime * speed) * distance;
        Vector3 targetPosition = startPosition + Vector3.right * offset;

        rb.MovePosition(targetPosition);
    }
}