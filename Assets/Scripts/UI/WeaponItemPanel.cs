using UnityEngine;
using UnityEngine.UI;

public class WeaponItemPanel : MonoBehaviour
{
    public Image WeaponImage;

    public WeaponSO WeaponSo { get ; private set; }
    public WeaponBase Weapon;

    public void Initalize(WeaponBase weapon)
    {
        Weapon = weapon;
        WeaponImage.sprite = weapon.WeaponSo.WeaponIcon;
    }
}