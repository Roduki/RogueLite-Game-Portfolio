using UnityEngine;

// ダメージを受ける判定。当たったら、持ち主にダメージを伝える
public class Hurtbox : MonoBehaviour
{
    [SerializeField] private Team team;

    public Team Team => team;

    private IDamageable owner;

    private Collider2D col;

    private HitReaction reaction;


    // HurtBox判定の中心(敵はここを狙う)
    public Vector2 Center => col.bounds.center;　// Centerが呼ばれるたびにcol.bounds.centerを計算する(setがなくgetのみなので、他の値をCenterに入れることはできない)

    void Awake()
    {
        col = GetComponent<Collider2D>();
        owner = GetComponentInParent<IDamageable>(); // 親をたどって持ち主を探す
        reaction = GetComponentInParent<HitReaction>();   // 付いていなければ null（反応しないだけ）
    }

    // damage:ダメージ、from:攻撃した位置、force:押す強さ
    public void TakeHit(int damage, Vector2 from, float force)
    {
        bool hit = owner.TakeDamage(damage);

        // ダメージを通ったときだけ、攻撃と反対の方向へ押して止める
        if (hit && reaction != null)
        {
            reaction.Apply(Center - from, force);
        }
    }
}
