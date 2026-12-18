using UnityEngine;

// 右クリック → Create の中に「Game/Enemy Data」というメニューを追加する
[CreateAssetMenu(fileName = "WeaponData", menuName = "Game/Weapon Data")]

public class WeaponData : ScriptableObject
{
    public string weaponName;                              // 武器の名前
    public Sprite sprite;                                  // 武器の見た目
    public int attack = 3;                                 // 武器の攻撃力
    public int magicAttack = 0;                            // 魔法攻撃力
    public float cooldown = 0.35f;                         // 次に振れるまでの時間

    public float knockback = 8f;

    public WeaponAction action;                            // 武器(アイテム)を使ったときの動き（追加）
}
