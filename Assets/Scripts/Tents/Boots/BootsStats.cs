using UnityEngine;

[CreateAssetMenu(fileName = "Boots Stats", menuName = "Boots Stats")]
public class BootsStats : ScriptableObject
{
    public Sprite bootIcon;
    public int price;
    public string bootName;
    public string description;

    public float speed;
}
