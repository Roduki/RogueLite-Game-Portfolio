using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    [SerializeField] private float lifeTime = 3f; // 弾の寿命

    private Rigidbody2D rb;
    private int damage;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    // 撃った側から、速さとダメージを教えてもらう
    public void Launch(Vector2 velocity, int damage)
    {
        this.damage = damage;
        rb.linearVelocity = velocity;
        Destroy(gameObject, lifeTime);

    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // ① Hurtbox判定に当たった → ダメージを与えて消える
        Hurtbox hurtbox = other.GetComponent<Hurtbox>();
        if (hurtbox != null)
        {
            if (hurtbox.Team != Team.Player) return; // 敵（自分たち）の Hurtbox は無視

            hurtbox.TakeHit(damage);
            Destroy(gameObject);
            return;
        }

        // ② それ以外のトリガー（剣の Hitbox、床の武器の範囲など）は無視
        if (other.isTrigger) return;

        // ③ 敵とプレイヤーの「体の判定」はすり抜ける（ダメージは Hurtbox が担当）
        if (other.GetComponentInParent<EnemyStatus>() != null) return; // 敵(撃った本人も含む)はすり抜ける
        if (other.GetComponentInParent<PlayerStatus>() != null) return;

        // ④ 残りは壁 → 消える
        Destroy(gameObject); // 標的に当たると消滅する
    }
}
