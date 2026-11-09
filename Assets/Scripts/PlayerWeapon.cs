using System;
using UnityEngine;

public class PlayerWeapon : MonoBehaviour
{
    [SerializeField] private WeaponData hand;
    [SerializeField] private SpriteRenderer weaponRenderer;
    [SerializeField] private BoxCollider2D hitboxCollider;

    public WeaponData CurrentWeapon { get; private set; }
    public event Action<WeaponData> OnWeaponChanged; // 武器が変わったときに通知するイベント

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        Equip(hand);
    }
    
    public void Equip(WeaponData weapon)
    {
        if (weapon == null) weapon = hand;

        CurrentWeapon = weapon;
        weaponRenderer.sprite = weapon.sprite;
        hitboxCollider.offset = weapon.hitboxOffset;
        hitboxCollider.size = weapon.hitboxSize;

        OnWeaponChanged?.Invoke(weapon); // 武器が変わったことを通知する
    }
}
