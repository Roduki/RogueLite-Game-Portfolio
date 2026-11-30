using UnityEngine;

[CreateAssetMenu(menuName = "Game/Weapon/Actions/Melee")]
public class MeleeAction : WeaponAction
{
    public Vector2 hitboxOffset = new Vector2(1f, 0f);   // 当たり判定の位置
    public Vector2 hitboxSize = new Vector2(1.6f, 0.5f); // 当たり判定の大きさ
    public bool showSlash = true;                        // 斬撃エフェクトを出すか（素手はオフ）

    public override bool Use(PlayerAttack user, WeaponData weapon)
    {
        user.Hitbox.offset = hitboxOffset;
        user.Hitbox.size = hitboxSize;
        user.WeaponAnimator.SetTrigger("Attack");
        if (showSlash)
        {
            user.SlashAnimator.SetTrigger("Slash");
        }
        return true;
    }
}
