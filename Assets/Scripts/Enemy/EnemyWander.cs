using UnityEngine;

public class EnemyWander : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2f;                          // 歩く速さ
    [SerializeField] private Vector2 moveTimeRange = new Vector2(1f, 2f);   // 歩く時間（最小〜最大）
    [SerializeField] private Vector2 idleTimeRange = new Vector2(1f, 3f);   // 止まる時間（最小〜最大）
    [SerializeField] private float wanderRadius = 5f;                       // 最初の位置から離れてよい距離

    private Rigidbody2D rb;
    private Vector2 homePosition; // 最初の位置
    private Vector2 moveDir;      // 歩く方向
    private bool isMoving;        // 今歩いているか
    private float timer;          // 今の状態の残り時間

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        homePosition = rb.position;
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

}
