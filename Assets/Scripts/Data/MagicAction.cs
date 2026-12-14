using UnityEngine;

[CreateAssetMenu(menuName = "Game/Weapon/Actions/Magic")]
public class MagicAction : WeaponAction
{
    public float mpCost = 5f;
    public SpellEffect[] effects; // 上から順に実行する効果
    public float spawnDistance = 0.4f;

    public override bool Use(PlayerAttack user, WeaponData weapon)
    {
        if (!user.Status.TryUseMp(mpCost)) return false;

        SpellContext ctx = new SpellContext
        {
            caster = user,
            origin = (Vector2)user.transform.position + user.AimDirection * spawnDistance,
            direction = user.AimDirection,
            targetPoint = user.MouseWorld,
            power = weapon.magicAttack,
        };

        foreach (SpellEffect e in effects) e.Apply(ctx);
        user.WeaponAnimator.SetTrigger("Cast");

        return true;
    }
}
