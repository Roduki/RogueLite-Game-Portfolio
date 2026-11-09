using UnityEngine;

// 右クリック → Create の中に「Game/Enemy Data」というメニューを追加する
[CreateAssetMenu(fileName = "WeaponData", menuName = "Game/Weapon Data")]

public class WeaponData : ScriptableObject
{
    public string weaponName;                              // 武器の名前
    public Sprite sprite;                                  // 武器の見た目
    public int attack = 3;                                 // 武器の攻撃力
    public float cooldown = 0.35f;                         // 次に振れるまでの時間
    public Vector2 hitboxOffset = new Vector2(1f, 0f);     // 当たり判定の位置
    public Vector2 hitboxSize = new Vector2(1.6f, 0.5f);   // 当たり判定の大きさ
}
