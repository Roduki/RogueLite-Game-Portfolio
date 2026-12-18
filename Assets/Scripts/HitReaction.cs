using UnityEngine;

public class HitReaction: MonoBehaviour
{
    [Header("被弾の反応")]
    [Tooltip("押されやすさ（1 = 普通、0.5 = 半分、0 = 押されない）")]
    [SerializeField] private float knockbackMultiplier = 1f;

    [Tooltip("押されている時間（秒）")]
    [SerializeField] private float knockbackTime = 0.08f;

    [Tooltip("押されたあと、止まっている時間（秒）。0 なら止まらない")]
    [SerializeField] private float stunTime = 0.12f;


    private Rigidbody2D rb;
    private Vector2 velocity;   // 押され始めの速さ
    private float timer;        // 全体の残り時間（押される＋止まる）


    // 今、反応中か（この間は、移動や向きのスクリプトが動かさない）
    public bool IsActive => timer > 0f;


    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // dir の方向へ、force の強さで押して、そのあと一瞬止める
    public void Apply(Vector2 dir, float force)
    {
        velocity = dir.normalized * force * knockbackMultiplier;
        timer = knockbackTime + stunTime;
    }

    void FixedUpdate()
    {
        if (timer <= 0f) return;
        timer -= Time.fixedDeltaTime;

        float pushLeft = timer - stunTime;   // 押される時間の残り
        if (pushLeft > 0f)
            rb.linearVelocity = velocity * (pushLeft / knockbackTime); // 押される（だんだん弱く）
        else
            rb.linearVelocity = Vector2.zero;                          // 止まる
    }

}
