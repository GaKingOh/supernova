using UnityEngine;

public class galaxyController : MonoBehaviour
{

    int childCount = 0;
    private void Start()
    {
        childCount = transform.childCount;
    }
    public void IsGalaxyRemove()
    {
        childCount--;
        if(childCount == 0)
        {
            galaxyGenerator.instance.GetComponent<galaxyCounter>().GalaxyMinus();
            Destroy(gameObject);
        }
    }
}
