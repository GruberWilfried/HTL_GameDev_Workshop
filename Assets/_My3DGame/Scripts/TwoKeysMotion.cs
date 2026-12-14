using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public sealed class TwoKeysMotion : MonoBehaviour
{
    public Vector3 travel;
    [Min(.5f)] public float period = 4;
    Vector3 origin;
    Rigidbody body;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        origin = body.position;
    }

    void FixedUpdate()
    {
        float t = .5f - .5f * Mathf.Cos(Time.fixedTime * 2f * Mathf.PI / period);
        body.MovePosition(origin + t * travel);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        var start = Application.isPlaying ? origin : transform.position;
        Gizmos.DrawLine(start, start + travel);
        Gizmos.DrawWireSphere(start + travel, .18f);
    }
}
