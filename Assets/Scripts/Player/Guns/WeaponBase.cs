using System;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;

public enum WeaponType
{
    Pistol,
    Rifle,
    Shotgun,
    Melee,
}

public abstract class WeaponBase : MonoBehaviour
{
    public WeaponSO WeaponSo;
    // public int BulletCount { get; set; }
    public GameObject BulletPrefab;
    public float FireCoolDown {get ; private set; }
    void Start()
    {
        // BulletCount = WeaponSo.Ammo;
        FireCoolDown = 1 / WeaponSo.FireRate;
    }

    public abstract void Fire();
    public abstract void RequireReload(Action OnReloadStart = null, Action<float> Reloading = null, Action OnReloadDone = null, Action OnCancel = null);
    public abstract void CancelAction();
}