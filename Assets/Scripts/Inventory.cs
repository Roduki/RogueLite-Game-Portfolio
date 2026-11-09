using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Inventory : MonoBehaviour
{
    [SerializeField] private int slotCount = 9; // インベントリのスロットの数
    [SerializeField] private PlayerWeapon playerWeapon; // プレイヤーの武器を管理するスクリプト

    [SerializeField] private WeaponData[] startWeapons; // インベントリの中身を保持する配列]

    private WeaponData[] slots; // インベントリの中身を保持する配列
    public int SelectedIndex { get; private set; } // 選択中のスロットのインデックス
    public int SlotCount => slots.Length;
    public event Action OnInventoryChanged; // インベントリが変化したときに通知するイベント


    void Awake()
    {
        slots = new WeaponData[slotCount];
    }

    void Start()
    {
        foreach(var weapon in startWeapons)
        {
            Add(weapon);
        }
        Select(0);
    }

    // Update is called once per frame
    void Update()
    {
        // キーで選ぶ
        var kb = Keyboard.current;
        if(kb != null)
        {
            if (kb.digit1Key.wasPressedThisFrame) Select(0);
            if (kb.digit2Key.wasPressedThisFrame) Select(1);
            if (kb.digit3Key.wasPressedThisFrame) Select(2);
            if (kb.digit4Key.wasPressedThisFrame) Select(3);
            if (kb.digit5Key.wasPressedThisFrame) Select(4);
            if (kb.digit6Key.wasPressedThisFrame) Select(5);
            if (kb.digit7Key.wasPressedThisFrame) Select(6);
            if (kb.digit8Key.wasPressedThisFrame) Select(7);
            if (kb.digit9Key.wasPressedThisFrame) Select(8);
        }

        //　マウスホイールで選ぶ
        var mouse = Mouse.current;
            
        if (mouse != null)
        {
            float scroll = mouse.scroll.ReadValue().y;
            if (scroll > 0f) Select(SelectedIndex - 1);
            else if (scroll < 0f) Select(SelectedIndex + 1);
        }

    }

    public WeaponData GetSlot(int index) => slots[index];

    // スロットを選ぶ
    public void Select(int index)
    {
        // 端を超えたら反対側に回り込む
        index = (index % slots.Length + slots.Length) % slots.Length;
        SelectedIndex = index;
        
        playerWeapon.Equip(slots[SelectedIndex]);
        OnInventoryChanged?.Invoke(); // ← UI を直接触らず、お知らせするだけ

    }

    // インベントリにアイテムを追加
    public bool Add(WeaponData weapon)
    {
        for(int i = 0; i < slots.Length; i++)
        {
            if (slots[i] == null)
            {
                slots[i] = weapon;

                if (SelectedIndex == i)
                {
                    playerWeapon.Equip(weapon);
                }

                OnInventoryChanged?.Invoke(); // UI にお知らせする

                return true;
            }
        }

        return false;
    }

    // 持っているアイテムを捨てる
    public WeaponData RemoveSelected()
    {
        return null;
    }
}
