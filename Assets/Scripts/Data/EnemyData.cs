using UnityEngine;

// 右クリック → Create の中に「Game/Enemy Data」というメニューを追加する
[CreateAssetMenu(fileName = "EnemyData", menuName = "Game/Enemy Data")]

public class EnemyData : ScriptableObject
{
    [Tooltip("敵の名前（今はゲーム中では使っていない）")]
    public string enemyName = "Slime";

    [Tooltip("出現したときの体力。ふつうは Max Hp と同じ値にする")]
    public int hp = 10; // 体力

    [Tooltip("最大体力（HPバーが満タンになる値）")]
    public int maxHp = 10; // 最大体力  

    [Tooltip("基礎攻撃力。実際のダメージ = この値 + スキルの Damage")]
    public int attack = 2; // 基礎攻撃力

    [Tooltip("うろうろ歩く速さ（1秒に進むマス数）。追いかける速さは EnemyWander の Chase Speed で決める")]
    public float moveSpeed = 2f; // 移動速度

}
