using UnityEngine;

// ダメージを受ける判定。当たったら、持ち主にダメージを伝える
public class Hurtbox : MonoBehaviour
{
    [SerializeField] private Team team;

    public Team Team => team;

    private IDamageable owner;

    private Collider2D col;



    // HurtBox判定の中心(敵はここを狙う)
    public Vector2 Center => col.bounds.center;　// Centerが呼ばれるたびにcol.bounds.centerを計算する(setがなくgetのみなので、他の値をCenterに入れることはできない)

    void Awake()
    {
        col = GetComponent<Collider2D>();
        owner = GetComponentInParent<IDamageable>(); // 親をたどって持ち主を探す
    }

    public void TakeHit(int damage)
    {
        owner.TakeDamage(damage);
    }
}
