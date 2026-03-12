using UnityEngine;

public class shoot : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] Transform player;

    [Header("Bullet")]
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] float bulletSpeed = 10f;
    [SerializeField] Transform firePoint;

    [Header("Shoot")]
    [SerializeField] float coolTime = 2f;

    float lastShootTime;
    Camera cam;

    void Awake()
    {
        cam = Camera.main;
    }

    void Update()
    {
        if (player == null || bulletPrefab == null || cam == null) return;

        if (!IsInCamera()) return;

        if (Time.time - lastShootTime > coolTime)
        {
            lastShootTime = Time.time;
            Shoot();
        }
    }

    bool IsInCamera()
    {
        Vector3 viewPos = cam.WorldToViewportPoint(transform.position);

        return viewPos.z > 0 &&
               viewPos.x >= 0 && viewPos.x <= 1 &&
               viewPos.y >= 0 && viewPos.y <= 1;
    }

    void Shoot()
    {
        Vector2 dir = (player.position - transform.position).normalized;

        Vector3 spawnPos = transform.position;
        if (firePoint != null)
            spawnPos = firePoint.position;

        GameObject bullet = Instantiate(bulletPrefab, spawnPos, Quaternion.identity);

        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = dir * bulletSpeed;
        }
    }
}