using UnityEngine;

public class meteoCollision : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag != "Player") return;

        Debug.Log("collision");
        hpController.instance.collisonMeteo();
    }
}
