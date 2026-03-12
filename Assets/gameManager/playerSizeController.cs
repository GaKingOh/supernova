using UnityEngine;

public class playerSizeController : MonoBehaviour
{
    public GameObject particleCounter;
    particleCounter script;
    public int evolutionNum = 5;
    public GameObject evolution;

    void Start()
    {
        script = particleCounter.GetComponent<particleCounter>();
    }

    // Update is called once per frame
    void Update()
    {
        if(evolutionNum<=script.CountParticle())
        {
            Debug.Log("help!");
            evolution.GetComponent<evolutionController>().Evolve();
            evolutionNum *= 2;
        }
    }
}
