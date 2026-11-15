using UnityEngine;

public class HotBarUI : MonoBehaviour
{
    [SerializeField] private Inventory inventory;     // 表示する元のインベントリ
    [SerializeField] private HotBarSlotUI[] slotUIs;  // Slot 〜 Slot (8)

    void OnEnable() { inventory.OnInventoryChanged += RefreshUI; } // お知らせを受け取る
    void OnDisable() { inventory.OnInventoryChanged -= RefreshUI; } // 受け取りをやめる

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        RefreshUI();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // 全てのスロットを非選択状態にする
    void RefreshUI()
    {
        for (int i = 0; i < slotUIs.Length; i++)
        {
            WeaponData weapon = i < inventory.SlotCount ? inventory.GetSlot(i) : null;
            slotUIs[i].SetItem(weapon, i == inventory.SelectedIndex);
        }
    }
}
