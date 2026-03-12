using UnityEngine;

public class particleMover : MonoBehaviour
{
    GameObject player;
    GameObject evolution;

    float attractRange = 1f;   // 빨려들기 시작하는 거리
    public float moveSpeed = 3f;      // 빨려드는 속도
    public float absorbRange = 0.2f;  // 이 거리 안이면 흡수

    GameObject particleCounter;
    void Start()
    {
        player = GameObject.Find("player");
        particleCounter = GameObject.Find("particleCounter");
        evolution = GameObject.Find("evolution");
    }

    void Update()
    {
        if (player == null) return;
        attractRange = evolution.GetComponent<evolutionController>().AttractBound();
        moveSpeed = evolution.GetComponent<evolutionController>().MoveSpeed();
        float dis = Vector3.Distance(player.transform.position, transform.position);

        if (dis <= attractRange)
        {
            gameObject.GetComponent<particleFloat>().enabled = false;
            transform.position = Vector3.MoveTowards(
                transform.position,
                player.transform.position,
                moveSpeed * Time.deltaTime
            );
        }

        if (dis <= absorbRange)
        {
            Destroy(gameObject);
            transform.parent.GetComponent<galaxyController>().IsGalaxyRemove();
            int count = 0;
            if(gameObject.CompareTag("small"))
            {
                count = 1;
            }
            else if(gameObject.CompareTag("mid"))
            {
                count = 10;
            }
            else if(gameObject.CompareTag("big"))
            {
                count = 50;
            }
            particleCounter.GetComponent<particleCounter>().DeductParticle(count);
        }
    }
}