using UnityEngine;

public class galaxyCounter : MonoBehaviour
{
    public int galaxyMax = 250;
    public int galaxyCount = 0;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    public void GalaxyPlus()
    {
        galaxyCount++;
    }
    public bool canGenerate()
    {
        return galaxyMax > galaxyCount;
    }
    public void GalaxyMinus()
    {
        if(galaxyCount <= 0) return;

        galaxyCount--;
    }
    public int TotalGalaxy()
    {
        return galaxyCount;
    }
}
