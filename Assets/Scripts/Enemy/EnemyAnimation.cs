
using UnityEngine;

public class EnemyAnimation : MonoBehaviour
{
    [Header("見た目")]
    [Tooltip("Body の Animator")]
    [SerializeField] private Animator animator;

    [Tooltip("Body の SpriteRenderer（向きを変える）")]
    [SerializeField] private SpriteRenderer body;

    [Tooltip("元の絵が右向きならオン、左向きならオフ")]
    [SerializeField] private bool faceRight = true;

    private static readonly int IsMovingId = Animator.StringToHash("IsMoving");
    private Rigidbody2D rb;

    private HitReaction reaction;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        reaction = GetComponent<HitReaction>();
    }

    void Update()
    {
        Vector2 v = rb.linearVelocity;

        // アニメーションが設定されていない敵（絵が1枚だけ）は、切り替えをしない
        if (animator != null && animator.runtimeAnimatorController != null)
            animator.SetBool(IsMovingId, v.magnitude > 0.05f);

        // 押されている間は、向きを変えない（うしろを向いてしまうので）
        if (reaction != null && reaction.IsActive) return;

        // 横に動いているときだけ向きを変える（止まったら最後の向きのまま）
        if (Mathf.Abs(v.x) > 0.05f)
        {
            bool goingRight = v.x > 0f;
            body.flipX = faceRight ? !goingRight : goingRight;
        }
    }
}
