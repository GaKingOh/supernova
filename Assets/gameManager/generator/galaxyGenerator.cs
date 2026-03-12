using UnityEngine;

public class galaxyGenerator : MonoBehaviour
{
    public static galaxyGenerator instance;

    [SerializeField] GameObject[] galaxyPrefab;

    public Collider2D col;
    float timer = 0;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    Vector2 GetSpawnPos()
    {
        Bounds b = col.bounds;

        while(true)
        {
            float x = Random.Range(b.min.x, b.max.x);
            float y = Random.Range(b.min.y, b.max.y);

            Vector2 pos = new Vector2(x, y);
            if (col.OverlapPoint(pos))
                return pos;
        }
    }

    void Spawn()
    {
        Vector2 spawnPos = GetSpawnPos();

        if (spawnPos != null)
        {
            int idx = Random.Range(0, galaxyPrefab.Length);

            Instantiate(galaxyPrefab[idx],spawnPos,Quaternion.identity);
        }

    }

    private void Update()
    {
        if(Time.time -  timer > 1f)
        {
            timer = Time.time;
            if(gameObject.GetComponent<galaxyCounter>().canGenerate())
            {
                Spawn();
                gameObject.GetComponent<galaxyCounter>().GalaxyPlus();
            }
        }
    }
}
