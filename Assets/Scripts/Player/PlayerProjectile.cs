using UnityEngine;

public class PlayerProjectile : MonoBehaviour
{
    [SerializeField] private float lifeTime = 2f; // 弾の寿命
    private Rigidbody2D rb;
    private int damage;
    private SpellContext ctx;      // 撃ったときの情報（威力・撃った人など）
    private SpellEffect[] onHit;   // 当たったときに起きる効果
    private bool hasHit;           // もう当たったか（2回当たらないように）
    [SerializeField] private Transform visual;         // 見た目（ダメージ判定の中心）
    [SerializeField] private float hitRadius = 0.35f;  // ダメージ判定の半径（見た目の大きさに合わせる）

    [Tooltip("近接攻撃: knockbackの強さ")]
    [SerializeField] private float knockback = 4f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }


    // ダメージ判定：見た目の位置に Hurtbox が重なっているか、毎回調べる
    void FixedUpdate()
    {
        if (hasHit) return;

        Collider2D[] hits = Physics2D.OverlapCircleAll(visual.position, hitRadius); // 見た目の中心から半径hitRadiusの円の中にあるコライダーをすべて取得
        foreach (Collider2D h in hits)
        {
            Hurtbox hb = h.GetComponent<Hurtbox>();
            if (hb == null || hb.Team != Team.Enemy) continue; // 敵の Hurtbox 以外は無視
            hb.TakeHit(damage, visual.position, knockback); // ダメージを与える
            Hit(); // 当たったときの効果の処理
            break;
        }
    }

    public void Launch(SpellContext ctx, Vector2 velocity, int damage, SpellEffect[] onHit)
    {
        this.ctx = ctx;
        this.onHit = onHit;
        this.damage = damage;
        rb.linearVelocity = velocity;
        Destroy(gameObject, lifeTime);

        // 弾の見た目の向きを、飛んでいく方向に合わせる
        float angle = Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg;
        visual.rotation = Quaternion.Euler(0, 0, angle);
    }


    // 壁の判定：床の上の Collider が、壁にぶつかったら消える
    void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit) return; // 既に当たっていれば何もしない


        // ② ほかのトリガー（剣の Hitbox、床の武器の範囲など）は無視
        if (other.isTrigger) return;

        // Hurtbox などのトリガーは無視（ダメージは上で調べる）
        if (other.GetComponentInParent<IDamageable>() != null) return;  // 体はすり抜け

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


    // Sceneビューで見やすいように、ダメージ判定の範囲を表示する
    void OnDrawGizmosSelected()
    {
        if (visual == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(visual.position, hitRadius);
    }
}
