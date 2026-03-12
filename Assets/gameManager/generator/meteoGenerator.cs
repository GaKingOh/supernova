using UnityEngine;

public class meteoGenerator : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    float time = 0;
    public float coolTime = 5f;

    Camera cam;
    public GameObject meteos;

    [Header("meteo")]
    [SerializeField] GameObject[] meteoPrefab;

    private void Awake()
    {
        cam = Camera.main;
    }
    // Update is called once per frame
    void Update()
    {
        if(Time.time - time > coolTime)
        {
            time = Time.time;

            int idx = Random.Range(0, meteoPrefab.Length);
            int idx2 = Random.Range(0, 4);
            Vector3[] corners = new Vector3[4];
            float z = Mathf.Abs(cam.transform.position.z);

            corners[0] = cam.ViewportToWorldPoint(new Vector3(0, 0, z)); // bottomLeft
            corners[1] = cam.ViewportToWorldPoint(new Vector3(1, 0, z)); // bottomRight
            corners[2] = cam.ViewportToWorldPoint(new Vector3(0, 1, z)); // topLeft
            corners[3] = cam.ViewportToWorldPoint(new Vector3(1, 1, z)); // topRight

            for (int i = 0; i < 4; i++)
            {
                corners[i].z = 0;
            }

            Instantiate(meteoPrefab[idx],corners[idx2],Quaternion.identity,meteos.transform);
        }
    }
}
