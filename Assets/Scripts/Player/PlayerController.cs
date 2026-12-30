using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float MoveSpeed = 5;
    public Bullet BulletPrefab;
    public Transform ShootPoint;
    public List<WeaponBase> Weapons = new();
    public Action<WeaponBase> OnSelectWeaponChanged;

    private Rigidbody _rb;
    private Vector3 _moveDirection;
    private Vector3 _lookRotation;
    private Camera _cam;
    private WeaponBase _currentWeapon;
    private int _weaponIndex;

    private int _money = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _cam = Camera.main;

        _currentWeapon = Weapons[0];
        _weaponIndex = 0;

        for (int i = 0; i < Weapons.Count; i++)
        {
            Weapons[i].gameObject.SetActive(_weaponIndex == i);
        }

        UIManager.Instance.WeaponHolderPanel.Initialize(Weapons);
        OnSelectWeaponChanged += UIManager.Instance.WeaponHolderPanel.OnSelectedWeaponChanged;
        UIManager.Instance.WeaponHolderPanel.OnSelectedWeaponChanged(_currentWeapon);
    }

    public void SwitchWeapon(int index)
    {
        if (_weaponIndex == index)
        {
            return;
        }

        _currentWeapon.CancelAction();
        _currentWeapon.gameObject.SetActive(false);
        _currentWeapon = Weapons[index];
        _currentWeapon.gameObject.SetActive(true);
        _weaponIndex = index;

        OnSelectWeaponChanged?.Invoke(Weapons[index]);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            SwitchWeapon(0);
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            SwitchWeapon(1);
        }

        if (Input.GetMouseButtonDown(0))
        {
            if (_currentWeapon.WeaponSo.CanSpray)
            {
                InvokeRepeating(nameof(Fire), 0, 1 / _currentWeapon.WeaponSo.FireRate);
            }
            else
            {
                Fire();
            }
        }
        if (Input.GetMouseButtonUp(0))
        {
            if (_currentWeapon.WeaponSo.CanSpray)
            {
                CancelInvoke(nameof(Fire));
            }
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            var reloadPanel = UIManager.Instance.ReloadPanel;
            _currentWeapon.RequireReload(reloadPanel.OnStartReload, reloadPanel.Reloading, reloadPanel.OnReloadDone, reloadPanel.OnCancel);
        }
    }

    void FixedUpdate()
    {
        var horizontal = Input.GetAxis("Horizontal");
        var vertical = Input.GetAxis("Vertical");
        _moveDirection = new Vector3(horizontal, 0, vertical).normalized;
        _rb.MovePosition(_rb.position + _moveDirection * MoveSpeed);
        RotatePlayer();
    }

    public void RotatePlayer()
    {
        Ray ray = _cam.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity))
        {
            var direction = hit.point - transform.position;
            _lookRotation = new Vector3(direction.x, 0, direction.z);
            transform.rotation = Quaternion.LookRotation(_lookRotation);
        }
    }

    public void Fire()
    {
        _currentWeapon.Fire();
    }

    public void CollectItem(ItemSO item)
    {
        switch (item.ItemType) {
            case ItemType.Money :
                _money += item.Ammout;
                Debug.Log(_money.ToString());
                break;
        }

    }
}
