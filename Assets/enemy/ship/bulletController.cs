using UnityEngine;

public class bulletController : MonoBehaviour
{
    private void Start()
    {
        Destroy(gameObject,10f);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag != "Player") return;
        Debug.Log("¿Ó´õ");
        hpController.instance.bulletFireHit();
        Destroy(gameObject);
    }
}
