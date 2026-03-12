using UnityEngine;

public class blackholeTarget : MonoBehaviour
{
    Transform blackHole;
    public bool isPulled = false;

    public float pullSpeed = 3f;      // 중심으로 빨리는 속도
    public float rotateSpeed = 2f;    // 옆으로 도는 속도
    public float destroyDistance = 0.3f;

    private void Start()
    {
        blackHole = GameObject.Find("blackhole").GetComponent<Transform>();
    }
    public Transform ReturnBlackHole()
    {
        return blackHole;
    }
    public void SetBlackHole(Transform tmp)
    {
        blackHole = tmp;
    }
    void Update()
    {

        if (!isPulled || blackHole == null) return;
        Vector2 dir = (Vector2)blackHole.position - (Vector2)transform.position;
        float dist = dir.magnitude;

        if (dist <= destroyDistance)
        {
            int cnt = 0;
            if (gameObject.tag == "small") cnt = 1;
            else if (gameObject.tag == "mid") cnt = 10;
            blackHole.GetComponent<blackholeSizeController>().eatParticle(cnt);
            transform.parent.GetComponent<galaxyController>().IsGalaxyRemove();
            Destroy(gameObject);
        }
        Vector2 pullDir = dir.normalized;

        // 시계방향 접선 벡터
        Vector2 tangent = new Vector2(pullDir.y, -pullDir.x);

        // 가까워질수록 더 강하게 빨리도록 약간 보정
        float distanceFactor = 1f / Mathf.Max(dist, 0.5f);

        Vector2 move =
            pullDir * pullSpeed * distanceFactor +
            tangent * rotateSpeed;

        transform.position += (Vector3)(move * Time.deltaTime);

        // 진행 방향 쪽으로 회전시키고 싶으면 사용
        float angle = Mathf.Atan2(move.y, move.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle - 90f);
    }
}
