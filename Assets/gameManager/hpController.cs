using UnityEngine;
using UnityEngine.UI;
public class hpController : MonoBehaviour
{
    public static hpController instance;
    public Image hpBar;

    float hp = 1f;
    void Awake()
    {
        instance = this;
    }
    // Update is called once per frame
    void Update()
    {
        Debug.Log(hpBar.fillAmount);
    }

    void checkGameOver()
    {
        
    }
    public void collisonMeteo() // 운석 충돌
    {
        hpBar.fillAmount -= 0.01f;
        checkGameOver();
    }

    public void bulletFireHit()
    {
        hpBar.fillAmount -= 0.005f;
        checkGameOver();
    }
    
}
