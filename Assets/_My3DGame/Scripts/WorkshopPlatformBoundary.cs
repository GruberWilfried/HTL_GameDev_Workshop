using UnityEngine;

[DisallowMultipleComponent]
public sealed class WorkshopPlatformBoundary : MonoBehaviour
{
    [SerializeField] private BoxCollider platform;

    private Rigidbody body;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
    }

    private void LateUpdate()
    {
        if (!platform)
            return;

        Transform deck = platform.transform;
        Vector3 position = body ? body.position : transform.position;
        Vector3 local = deck.InverseTransformPoint(position) - platform.center;
        Vector3 half = platform.size * 0.5f;
        Vector3 scale = deck.lossyScale;
        float limitX = Mathf.Max(0f, half.x - 0.25f / Mathf.Abs(scale.x));
        float limitZ = Mathf.Max(0f, half.z - 0.25f / Mathf.Abs(scale.z));
        Vector3 confined = new Vector3(
            Mathf.Clamp(local.x, -limitX, limitX),
            Mathf.Max(local.y, half.y),
            Mathf.Clamp(local.z, -limitZ, limitZ));

        if ((local - confined).sqrMagnitude < 0.00000001f)
            return;

        Vector3 target = deck.TransformPoint(confined + platform.center);
        if (!body)
        {
            transform.position = target;
            return;
        }

        body.position = target;
        if (body.isKinematic)
            return;

        Vector3 velocity = deck.InverseTransformDirection(body.linearVelocity);
        if ((local.x - confined.x) * velocity.x > 0f)
            velocity.x = 0f;
        if ((local.y - confined.y) * velocity.y > 0f)
            velocity.y = 0f;
        if ((local.z - confined.z) * velocity.z > 0f)
            velocity.z = 0f;
        body.linearVelocity = deck.TransformDirection(velocity);
    }
}
