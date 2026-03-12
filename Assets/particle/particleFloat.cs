using UnityEngine;

public class particleFloat : MonoBehaviour
{
    float speed = 1f;      // 부유 속도
    float amount = 0.1f;     // 부유 높이
    float offset;          // 시작 위상
    Vector3 startPos;


    void Start()
    {
        startPos = transform.position;
        offset = Random.Range(0f, 10f);
    }

    void Update()
    {
        float y = Mathf.Sin(Time.time * speed + offset) * amount;

        transform.position = new Vector3(
            startPos.x,
            startPos.y + y,
            startPos.z
        );
    }
}