using UnityEngine;

public class blackholeSizeController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    float hereScale = 1f;
    float maxScale = 2f;
    int particleCount = 0;
    int maxParticleCount = 1000;
    // Update is called once per frame
    void Update()
    {
        
    }
    public void eatParticle(int n)
    {
        particleCount += n;

        float plus = (float)n / maxParticleCount * 2;

        if(hereScale < maxScale)
        {
            hereScale = Mathf.Min(hereScale+plus,maxScale);
            gameObject.transform.localScale = new Vector3(hereScale, hereScale, gameObject.transform.localScale.z);
        }
        Debug.Log(hereScale);
    }
}
