using UnityEngine;

public class RifleGun : WeaponBase
{
    public Transform ShootPoint;
    private float _fireTimer = 0;
    private int _currentMag = 0;

    public override void Fire()
    {
        if (_currentMag == 0)
        {
            return;
        }

        if (_fireTimer >= FireCoolDown)
        {
            var bullet = Instantiate(BulletPrefab, ShootPoint.position, Quaternion.identity).GetComponent<Bullet>();
            bullet.Fire(ShootPoint.forward, WeaponSo.BulletSpeed);
            _currentMag--;
            WeaponSo.Mag = _currentMag;
            _fireTimer = 0;
        }
    }

    void Update()
    {
        if (_fireTimer < FireCoolDown)
        {
            _fireTimer += Time.deltaTime;
        }
    }

    public override void Reload()
    {
        if (WeaponSo.AmmoPool == 0 || _currentMag == WeaponSo.Ammo)
        {
            Debug.Log("out of ammo");
            return;
        }

        Debug.Log("before reload: " + _currentMag);
        int ammo = WeaponSo.Ammo;      // currentMag = 3
        int value = WeaponSo.AmmoPool - (WeaponSo.Ammo - _currentMag); // mag = 4, pool = 2 // value = -1

        if (value > 0)
        {
            var ammoAdd = ammo - _currentMag;
            _currentMag += ammoAdd;
            WeaponSo.Mag = _currentMag; 
            WeaponSo.AmmoPool -= ammoAdd;
        }
        else
        {
            _currentMag += WeaponSo.AmmoPool;
            WeaponSo.Mag = _currentMag;
            WeaponSo.AmmoPool = 0;
        }
        Debug.Log("after reload: " + _currentMag);
    }
}