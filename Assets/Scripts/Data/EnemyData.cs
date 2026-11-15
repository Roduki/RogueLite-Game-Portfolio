using UnityEngine;

// 右クリック → Create の中に「Game/Enemy Data」というメニューを追加する
[CreateAssetMenu(fileName = "EnemyData", menuName = "Game/Enemy Data")]

public class EnemyData : ScriptableObject
{
    public string enemyName = "Slime";
    public int hp = 10; // 体力
    public int maxHp = 10; // 最大体力  
    public int attack = 2; // 攻撃力
    public float moveSpeed = 2f; // 移動速度

}
