using UnityEngine;

[CreateAssetMenu(fileName = "WeaponSO", menuName = "Items/ItemSO")]
public class ItemSO : ScriptableObject
{
    public int Ammout;
    public Sprite Icon;
    public ItemType ItemType;
}
