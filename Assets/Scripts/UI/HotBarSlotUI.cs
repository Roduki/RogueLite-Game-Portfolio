using UnityEngine;
using UnityEngine.UI;

public class HotBarSlotUI : MonoBehaviour
{
    [SerializeField] private Image icon;  // 武器の絵（Icon）
    [SerializeField] private Color normalColor = new Color(0f, 0f, 0f, 0.6f);   // 普段の枠の色
    [SerializeField] private Color selectedColor = new Color(1f, 1f, 1f, 0.8f); // 選択中の枠の色

    Image frame; // 枠のImageコンポーネント

    private void Awake()
    {
        frame = GetComponent<Image>();
    }


    public void SetItem(WeaponData weapon, bool selected)
    {
        frame.color = selected ? selectedColor : normalColor;

        bool hasWeapon = weapon != null;
        icon.enabled = hasWeapon;
        if (hasWeapon)
        {
            icon.sprite = weapon.sprite;
        }
    }
}
