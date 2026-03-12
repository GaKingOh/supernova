using UnityEngine;

public class meteoMover : MonoBehaviour
{
    Transform player;
    public float moveSpeed = 0f;
    public float rotateSpeed = 200f;
    public float homingTime = 5f;

    private float timer = 0f;
    private bool isHoming = true;

    Collider2D spaceBound;
    private void Start()
    {
        player = GameObject.Find("player").GetComponent<Transform>();
        spaceBound = GameObject.Find("walkarea").GetComponent<BoxCollider2D>();
        Destroy(gameObject, 20f);
    }
    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= homingTime)
            isHoming = false;

        if (isHoming && player != null)
        {
            Vector2 dir = ((Vector2)player.position - (Vector2)transform.position).normalized;

            // 기본적으로 Atan2는 "오른쪽"을 0도로 봄
            // 그런데 내 스프라이트의 앞은 "아래"이므로 -90도 더 맞춰줌
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + 90f;

            Quaternion targetRot = Quaternion.Euler(0f, 0f, angle);

            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRot,
                rotateSpeed * Time.deltaTime
            );
        }

        // 스프라이트의 앞쪽(아래 방향)으로 이동
        transform.position += -transform.up * moveSpeed * Time.deltaTime;
    }

}
