using TMPro;
using UnityEngine;

public class particleCounter : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public TextMeshProUGUI countText;
    public int needParticle = 1000;
    public int particle = 0;
    public void DeductParticle(int num)
    {
        particle += num;
    }
    public int CountParticle()
    {
        return particle;
    }
    private void Update()
    {
        countText.text = (needParticle-particle).ToString();
    }
}
