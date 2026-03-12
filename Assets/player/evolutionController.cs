using UnityEngine;
using UnityEngine.U2D;

public class evolutionController : MonoBehaviour
{
    [SerializeField] evolutionData[] evolutionStep;
    int evolutionIdx = 0;

    public GameObject playerSprite;
    public PixelPerfectCamera pcmamera;

    [Header("playerData")]
    float attractBound = 0;
    float moveSpeed = 0;
    int cameraPPu = 0;
    Sprite sprite;
    void SetPlayerData()
    {
        attractBound = evolutionStep[evolutionIdx].attractBound;
        sprite = evolutionStep[evolutionIdx].playerSprite;
        cameraPPu = evolutionStep[evolutionIdx].ppu;
        moveSpeed = evolutionStep[evolutionIdx].moveSpeed;
    }
    public void Evolve()
    {
        if (evolutionIdx + 1 >= evolutionStep.Length) return;

        evolutionIdx++;
        SetPlayerData();
        playerSprite.GetComponent<SpriteRenderer>().sprite = sprite;
        pcmamera.assetsPPU = cameraPPu;
    }
    public float AttractBound()
    {
        return attractBound;
    }
    public float MoveSpeed()
    {
        return moveSpeed;
    }
    private void Start()
    {
        SetPlayerData();
    }
}
