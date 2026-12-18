using UnityEngine;
using System.Collections.Generic;

public class AttackHitBox : MonoBehaviour
{
    [SerializeField] private PlayerStatus playerStatus;
    [SerializeField] private PlayerWeapon playerWeapon;

    private readonly HashSet<Hurtbox> hitEnemies = new HashSet<Hurtbox>(); // 攻撃が当たった敵のリスト(HashSetは重複しないList)

    void OnEnable()
    {
        hitEnemies.Clear();
    }

    // 当たり判定
    private void OnTriggerEnter2D(Collider2D other)
    {
        Hurtbox hb = other.GetComponent<Hurtbox>();
        if (hb == null || hb.Team != Team.Enemy) { return; }

        // HashSetに記録, この振りで、一度当たっていたなら攻撃判定にしない
        if (!hitEnemies.Add(hb)) return;


        // ダメージを与える
        int damage = playerStatus.Attack + playerWeapon.CurrentWeapon.attack;
        hb.TakeHit(damage, playerStatus.transform.position, playerWeapon.CurrentWeapon.knockback);

    }

}
