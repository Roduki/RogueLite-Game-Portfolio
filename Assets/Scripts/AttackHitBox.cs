using UnityEngine;
using System.Collections.Generic;

public class AttackHitBox : MonoBehaviour
{
    [SerializeField] private PlayerStatus playerStatus;
    [SerializeField] private PlayerWeapon playerWeapon;

    private readonly HashSet<EnemyStatus> hitEnemies = new HashSet<EnemyStatus>(); // 攻撃が当たった敵のリスト(HashSetは重複しないList)

    void OnEnable()
    {
        hitEnemies.Clear();
    }

    // 当たり判定
    private void OnTriggerEnter2D(Collider2D other)
    {
        EnemyStatus enemy = other.GetComponentInParent<EnemyStatus>();
        if (enemy == null) return;

        // この振りで、一度当たっていたなら攻撃判定にしない
        if (hitEnemies.Contains(enemy)) return;

        // HashSetに記録
        hitEnemies.Add(enemy);

        // ダメージを与える
        int damage = playerStatus.Attack + playerWeapon.CurrentWeapon.attack;
        enemy.TakeDamage(damage);
    }

}
