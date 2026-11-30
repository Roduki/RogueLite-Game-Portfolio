// ダメージを受けられるもの（PlayerStatus と EnemyStatus が持つ約束）
public interface IDamageable
{
    void TakeDamage(int damage);
}

// どちらの陣営か
public enum Team
{
    Player,
    Enemy
}
