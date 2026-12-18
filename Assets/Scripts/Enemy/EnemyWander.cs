using UnityEngine;

public class EnemyWander : MonoBehaviour
{
    [Header("うろうろ歩き")]
    [Tooltip("歩く速さ。EnemyData があれば、その Move Speed で上書きされる（これは予備の値）")]
    [SerializeField] private float moveSpeed = 2f;                          // 歩く速さ

    [Tooltip("1回に歩く時間（秒）。X〜Y の間からランダムに選ぶ")]
    [SerializeField] private Vector2 moveTimeRange = new Vector2(1f, 2f);   // 歩く時間（最小〜最大）

    [Tooltip("1回に止まる時間（秒）。X〜Y の間からランダムに選ぶ")]
    [SerializeField] private Vector2 idleTimeRange = new Vector2(1f, 3f);   // 止まる時間（最小〜最大）

    [Tooltip("最初の位置から、これ以上離れたら戻る方向へ歩く")]
    [SerializeField] private float wanderRadius = 5f;                       // 最初の位置から離れてよい距離

    [Header("追いかけ")]
    [Tooltip("プレイヤーがこの距離以内にいたら追いかける（0 = 追いかけない）")]
    [SerializeField] private float chaseRange = 0f;     // この距離以内にプレイヤーがいたら追いかける（0 = 追いかけない）

    [Tooltip("プレイヤーにここまで近づいたら止まる（足元どうしの距離）")]
    [SerializeField] private float stopDistance = 0.9f; // ここまで近づいたら止まる

    [Tooltip("追いかけるときの速さ")]
    [SerializeField] private float chaseSpeed = 2.5f;   // 追いかける速さ

    private PlayerStatus player;

    private Rigidbody2D rb;
    private Vector2 homePosition; // 最初の位置
    private Vector2 moveDir;      // 歩く方向
    private bool isMoving;        // 今歩いているか
    private float timer;          // 今の状態の残り時間
    private EnemySkillUser skillUser;

    private HitReaction reaction;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        skillUser = GetComponent<EnemySkillUser>();
        reaction = GetComponent<HitReaction>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        homePosition = rb.position;
        player = FindAnyObjectByType<PlayerStatus>();

        EnemyStatus status = GetComponent<EnemyStatus>();
        if (status != null && status.Data != null) moveSpeed = status.Data.moveSpeed; // 種類ごとの速さを使う
    }

    // Update is called once per frame
    void Update()
    {
        timer -= Time.deltaTime;
        if (timer > 0f) return;

        if (isMoving) StartIdle();
        else StartWalk();
    }

    // 物理の動きはFixedUpdateで行う
    private void FixedUpdate()
    {
        if (reaction != null && reaction.IsActive) return;   // 反応中は歩かない

        // スキル使用中は止まる
        if (skillUser != null && skillUser.IsUsingSkill)
        {
            rb.linearVelocity = Vector2.zero; // スキル使用中は止まる
            return;
        }

        // プレイヤーを追いかける
        if (IsChasing())
        {
            Vector2 toPlayer = (Vector2)player.transform.position - rb.position;
            rb.linearVelocity = toPlayer.magnitude > stopDistance ? toPlayer.normalized * chaseSpeed : Vector2.zero;
        }

        // それ以外はランダムウォーク
        else
            rb.linearVelocity = isMoving ? moveDir * moveSpeed : Vector2.zero;
    }


    void StartWalk()
    {
        isMoving = true;
        timer = Random.Range(moveTimeRange.x, moveTimeRange.y);

        Vector2 toHome = homePosition - rb.position;
        if (toHome.magnitude > wanderRadius){
            // 初期位置から離れすぎた場合、初期位置の方向へ歩く
            moveDir = toHome.normalized;
        }
        else
        {
            // ランダムな方向を選択
            moveDir = Random.insideUnitCircle.normalized;
        }
    }

    void StartIdle()
    {
        isMoving = false;
        timer = Random.Range(idleTimeRange.x, idleTimeRange.y);
    }

    // 壁にぶつかったりすると、止まる
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (isMoving) StartIdle();
    }

    // 置きかけ中か
    bool IsChasing()
    {
        if (chaseRange <= 0f || player == null || player.IsDead) return false;

        return Vector2.Distance(rb.position, player.transform.position) <= chaseRange;
    }

}
