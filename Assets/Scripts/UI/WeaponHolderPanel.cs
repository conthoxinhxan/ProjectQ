using System.Collections.Generic;
using UnityEngine;

public class WeaponHolderPanel : MonoBehaviour
{
    public Transform Container;
    public WeaponItemPanel ItemPrefab;
    public GameObject Outline;
    private List<WeaponItemPanel> _weaponHolder = new();

    public void Initialize(List<WeaponBase> weapons)
    {
        foreach (var w in weapons)
        {
            var item = Instantiate(ItemPrefab, Container).GetComponent<WeaponItemPanel>();
            item.Initalize(w);
            _weaponHolder.Add(item);
        }
    }

    public void OnSelectedWeaponChanged(WeaponBase weapon)
    { 
        foreach (var w in _weaponHolder)
        {
            if (weapon.WeaponSo.Name == w.Weapon.WeaponSo.Name)
            {
                SetSelect(w);  
                return;  
            }
        }
    }

    public void SetSelect(WeaponItemPanel panel)
    {
        Outline.transform.SetParent(panel.transform);
        Outline.transform.SetAsFirstSibling();
        var rect = Outline.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero; // (0, 0)
        rect.anchorMax = Vector2.one;  // (1, 1)
        rect.offsetMin = new Vector2(-3f, -3f);
        rect.offsetMax = new Vector2(3f, 3f);
        Outline.SetActive(true);
    }
}