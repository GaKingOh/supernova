using UnityEngine;
using UnityEngine.U2D;
using UnityEngine.UI;

[CreateAssetMenu(menuName = "playerData")]
public class evolutionData : ScriptableObject
{
    public float attractBound;
    public float moveSpeed;
    public int ppu;
    public Sprite playerSprite;
}
