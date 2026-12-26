using UnityEngine;

[DefaultExecutionOrder(-10)]
public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float smoothSpeed = 0.05f;
    public Vector3 offset;

    // smoothSpeed was tuned per 50 Hz physics step.
    private const float ReferenceStep = 0.02f;

    private void LateUpdate()
    {
        if (target != null)
        {
            Vector3 desiredPosition = new(target.position.x + offset.x, transform.position.y, transform.position.z);
            Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, 1f - Mathf.Pow(1f - smoothSpeed, Time.deltaTime / ReferenceStep));
            transform.position = smoothedPosition;
        }
    }

    public void SnapToTarget()
    {
        if (target == null)
        {
            return;
        }

        Vector3 snapPosition = new(target.position.x + offset.x, target.position.y + offset.y, transform.position.z);
        transform.position = snapPosition;
    }
}
