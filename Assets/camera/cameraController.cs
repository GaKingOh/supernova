using UnityEngine;

public class cameraController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Transform player;
    public float followSpeed = 5f;
    public float moveOffset = 1.5f;
    Vector3 baseOffset;
    void Start()
    {
        baseOffset = transform.position - player.position;
    }

    void LateUpdate()
    {
        Rigidbody2D rb = player.GetChild(1).GetComponent<Rigidbody2D>();

        Vector3 targetOffset = baseOffset;

        if (rb.linearVelocity.magnitude > 0.1f)
        {
            Vector3 dir = rb.linearVelocity.normalized;
            targetOffset -= dir * moveOffset;
        }

        Vector3 targetPos = player.position + targetOffset;

        transform.position = Vector3.Lerp(transform.position, targetPos, followSpeed * Time.deltaTime);
    }
}
