using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("速度")]
    [SerializeField] private float maxSpeed = 6f;          // 最高速度

    [Header("加減速 (単位/秒²)")]
    [SerializeField] private float acceleration = 40f;     // 同じ方向に加速するとき
    [SerializeField] private float deceleration = 30f;     // 入力を離して止まるとき
    [SerializeField] private float turnAcceleration = 60f; // 逆方向に切り返すとき


    [Header("Objectなど")]
    [SerializeField] private SpriteRenderer bodyRenderer; // 体のオブジェクト


    [SerializeField] private Animator bodyAnimator; // 体(キャラクター)のアニメーション
    [SerializeField] private GameObject visual; //playerの見た目のオブジェクト



    Rigidbody2D rb;
    private float inputX, inputY; // -1:左, 1:右, 0:停止
    private bool jumpRequested; // ジャンプ要求
    private bool isGrounded; // 地面に接地しているかどうか

    private HitReaction reaction; // playerについてるHitReaciton script

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        reaction = GetComponent<HitReaction>();
        rb = GetComponent<Rigidbody2D>();
        
    }

    // Update is called once per frame
    void Update()
    {
        var kb = Keyboard.current;

        // キーボードが見つからないとき
        if (kb == null) return;

        // 入力を取得する
        inputX = 0;
        if(kb.aKey.isPressed)
        {
            inputX -= 1f;
            
            //playerの向きの変更
            visual.transform.localScale = new Vector3(-1f, 1f, 1f);

        }
        else if (kb.dKey.isPressed)
        {
            inputX += 1f;

            //playerの向きの変更
            visual.transform.localScale = new Vector3(1f, 1f, 1f);
        }

        inputY = 0;
        if (kb.wKey.isPressed)
        {
            inputY += 1f;
        }
        else if (kb.sKey.isPressed)
        {
            inputY -= 1f;
        }


        // 動きのアニメーションの切替
        bool isMoving = rb.linearVelocity.magnitude > 0.1f;
        bodyAnimator.SetBool("IsMoving", isMoving);
    }

    private void FixedUpdate()
    {
        if (reaction != null && reaction.IsActive) return;   // 反応中は操作できない


        float currentX = rb.linearVelocityX;
        float targetX = inputX * maxSpeed;

        float rateX;　//加速度
        if (inputX == 0f)
        {
            rateX = deceleration;
        }
        else if (currentX != 0f && Mathf.Sign(inputX) != Mathf.Sign(currentX))
        {
            rateX = turnAcceleration;
        }
        else
        {
            rateX = acceleration;
        }


        float currentY = rb.linearVelocityY;
        float targetY = inputY * maxSpeed;

        float rateY;　//加速度
        if (inputY == 0f)
        {
            rateY = deceleration;
        }
        else if (currentY != 0f && Mathf.Sign(inputY) != Mathf.Sign(currentY))
        {
            rateY = turnAcceleration;
        }
        else
        {
            rateY = acceleration;
        }

        float newX = Mathf.MoveTowards(currentX, targetX, rateX * Time.fixedDeltaTime);
        float newY = Mathf.MoveTowards(currentY, targetY, rateY * Time.fixedDeltaTime);
        rb.linearVelocity = new Vector2(newX, newY);

    }
}
