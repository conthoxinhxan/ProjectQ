using UnityEngine;

[CreateAssetMenu(fileName = "WeaponSO", menuName = "Scriptable Objects/WeaponSO")]
public class WeaponSO : ScriptableObject
{
    public string Name;
    public float Damage;
    public float FireRate;
    public float BulletSpeed;
    public int Ammo; // so luong 1 bang dan
    public int Mag; // so luong dan hien co trong sung
    public int AmmoPool; // luong dan con lai trong inventory
    public float ReloadTime;
    public bool CanSpray;
    // public GameObject Bullet;
    public WeaponType WeaponType;

    public Sprite WeaponIcon;
}
