using UnityEngine;

public class PlayerProjectile : MonoBehaviour
{
    [SerializeField] private float lifeTime = 2f; // 弾の寿命
    private Rigidbody2D rb;
    private int damage;
    private SpellContext ctx;      // 撃ったときの情報（威力・撃った人など）
    private SpellEffect[] onHit;   // 当たったときに起きる効果
    private bool hasHit;           // もう当たったか（2回当たらないように）

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Launch(SpellContext ctx, Vector2 velocity, int damage, SpellEffect[] onHit)
    {
        this.ctx = ctx;
        this.onHit = onHit;
        this.damage = damage;
        rb.linearVelocity = velocity;
        Destroy(gameObject, lifeTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit) return; // 既に当たっていれば何もしない

        // ① 敵の Hurtbox → ダメージ
        Hurtbox hb = other.GetComponent<Hurtbox>();
        if (hb != null)
        {
            if (hb.Team != Team.Enemy) return; // 自分の Hurtbox は無視
            hb.TakeHit(damage);
            Hit();
            return;
        }

        // ② ほかのトリガー（剣の Hitbox、床の武器の範囲など）は無視
        if (other.isTrigger) return;


        // ③ 体の判定はすり抜ける
        if (other.GetComponentInParent<IDamageable>() != null) return;


        // ④ 残りは壁
        Hit();

    }

    void Hit()
    {
        hasHit = true;
        if (onHit != null)
        {
            SpellContext hitCtx = ctx;
            hitCtx.origin = transform.position;
            foreach (SpellEffect e in onHit)
            {
                if (e != null) e.Apply(hitCtx);
            }
        }
        Destroy(gameObject);
    }
}
