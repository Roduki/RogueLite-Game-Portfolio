using UnityEngine;

public struct SpellContext
{
    public PlayerAttack caster;  // 使った人（ステータスや位置を見るため）
    public Vector2 origin;       // 発動する位置（床の上）
    public Vector2 direction;    // 向き（マウスの方向）
    public Vector2 targetPoint;  // マウスの位置（カーソルに落とす魔法用）
    public int power;            // 威力（プレイヤーの攻撃力 ＋ 杖の攻撃力）
}

public abstract class SpellEffect : ScriptableObject
{
    public abstract void Apply(SpellContext ctx);
}
