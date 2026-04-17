using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "Sword Stats", menuName = "Swords Stats")]
public class SwordsStats : ScriptableObject
{
    public Sprite swordIcon;
    public int price;
    public string swordName;
    public string description;

    public int damage;
    public float cooldown;
    public float forceSpeed;
}
