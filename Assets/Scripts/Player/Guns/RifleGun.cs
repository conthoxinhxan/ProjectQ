using System;
using Unity.VisualScripting;
using UnityEngine;

public class RifleGun : WeaponBase
{
    public Transform ShootPoint;
    private float _fireTimer = 0;
    private int _currentMag = 0;
    private bool _isReloading = false;
    private float _reloadTime = 0;
    private Action<float> OnReloading;
    private Action OnCancel;

    public override void Fire()
    {
        if (_currentMag == 0 || _isReloading)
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

        if (_isReloading)
        {
            _reloadTime += Time.deltaTime;
            OnReloading?.Invoke(_reloadTime / WeaponSo.ReloadTime);

            if (_reloadTime >= WeaponSo.ReloadTime)
            {
                _isReloading = false;
                _reloadTime = 0;
                Reload();
            }
        }
    }

    public override void RequireReload(
        Action OnReloadStart = null,
        Action<float> Reloading = null,
        Action OnReloadDone = null,
        Action Cancel = null)
    {
        if (_isReloading)
        {
            Debug.Log("this weapon is reload bro");
            return;
        }

        _isReloading = true;
        if (Reloading != null)
        {
            OnReloading += Reloading;
        }
        if (Cancel != null)
        {
            OnCancel += Cancel;
        }
        OnReloadStart?.Invoke();
    }

    private void Reload(Action OnReloadDone = null)
    {
        if (WeaponSo.AmmoPool == 0 || _currentMag == WeaponSo.Ammo)
        {
            Debug.Log("out of ammo");
            return;
        }

        Debug.Log("before reload: " + _currentMag);
        int ammo = WeaponSo.Ammo;      // currentMag = 3
        int ammoCanAdd = WeaponSo.AmmoPool - (WeaponSo.Ammo - _currentMag); // mag = 4, pool = 2 // value = -1

        if (ammoCanAdd > 0)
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
        OnReloadDone?.Invoke();
        Debug.Log("after reload: " + _currentMag);
    }

    public override void CancelAction()
    {
        OnCancel?.Invoke();

        if (OnReloading != null)
        {
            Delegate[] loadingClients = OnReloading.GetInvocationList();
            foreach (var d in loadingClients)
            {
                OnReloading -= d as Action<float>;
            }
        }

        if (OnCancel != null)
        {
            Delegate[] cancelClient = OnCancel.GetInvocationList();
            foreach (var d in cancelClient)
            {
                OnCancel -= d as Action;
            }
        }
        _isReloading = false;
        _reloadTime = 0;
    }
}