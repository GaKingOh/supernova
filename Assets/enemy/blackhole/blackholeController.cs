using UnityEngine;

public class blackholeController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0,0,100f *  Time.deltaTime);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        blackholeTarget target = other.GetComponent<blackholeTarget>();
        if (target == null) return;

        target.SetBlackHole(transform);
        target.isPulled = true;
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        blackholeTarget target = other.GetComponent<blackholeTarget>();
        if (target == null) return;

        target.SetBlackHole(transform);
        target.isPulled = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        blackholeTarget target = other.GetComponent<blackholeTarget>();
        if (target == null) return;

        target.isPulled = false;
        target.SetBlackHole(null);
    }
}
