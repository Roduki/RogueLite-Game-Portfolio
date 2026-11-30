using UnityEngine;

// 効果：弾を飛ばす
[CreateAssetMenu(menuName = "Game/Spell Effects/Projectile")]
public class ProjectileEffect : SpellEffect
{
    public GameObject projectilePrefab;  // 飛ばす弾（PlayerProjectile が付いたプレハブ）
    public float speed = 9f;             // 弾の速さ
    public float damageRate = 1f;        // 威力に対する倍率（1 = そのまま、0.5 = 半分）
    public SpellEffect[] onHit;          // 当たったときに起きる効果（空でもよい）

    public override void Apply(SpellContext ctx)
    {
        // 発射位置(床の上)に弾を作る
        GameObject p = Instantiate(projectilePrefab, ctx.origin, Quaternion.identity);

        // 威力 × 倍率　を整数にしてダメージにする
        int damage = Mathf.RoundToInt(ctx.power * damageRate);

        // 弾に情報を渡して、向きの向かって飛ばす
        p.GetComponent<PlayerProjectile>().Launch(ctx, ctx.direction * speed, damage, onHit);
    }
}
