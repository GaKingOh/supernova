using UnityEngine;

public class moveController : MonoBehaviour
{
    float speed = 5f;
    public Collider2D boundary;
    public GameObject player;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float w = Input.GetAxis("Horizontal");
        float h = Input.GetAxis("Vertical");


        Vector3 next = player.transform.position;
        next.y += h * speed * Time.deltaTime;
        next.x += w * speed * Time.deltaTime;

        if(boundary.bounds.Contains(next)) {
            player.transform.position = next;
        }
    }
}
