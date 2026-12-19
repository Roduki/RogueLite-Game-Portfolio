using UnityEngine;
using System.Collections;

// 近接攻撃(敵): プレイヤーの方向の、少し前を殴る
[CreateAssetMenu(menuName = "Game/Enemy Skills/MeleeSkill")]
public class MeleeSkill : EnemySkill
{
    [Header("近接攻撃：当たり判定")]
    [Tooltip("足元から、どの高さで攻撃を出すか（敵の体の中心くらい）")]
    public float hitHeight = 0.5f;  // 攻撃の高さ（敵の体の中心くらい）

    [Tooltip("体の中心から、プレイヤーの方向へどれだけ前を殴るか")]
    public float reach = 0.6f;      // 体の中心から、どれだけ前を殴るか

    [Tooltip("攻撃範囲（円）の半径。大きいほど当たりやすい")]
    public float hitRadius = 0.5f;  // 攻撃範囲の半径

    [Tooltip("近接攻撃: knockbackの強さ")]
    public float knockback = 6f;

    [Header("近接攻撃：見た目")]
    [Tooltip("攻撃するとき、体（Body）が前に飛び出す距離")]
    public float lungeDistance = 0.4f; // 見た目が飛び出す距離



    public override IEnumerator Execute(EnemySkillUser user, Hurtbox target)
    {
        // 攻撃の中心 = 敵の体の中心から、プレイヤーの方向へ reach だけ前
        Vector2 center = user.Rb.position + Vector2.up * hitHeight;
        Vector2 dir = ((Vector2)target.Center - center).normalized;
        Vector2 hitPoint = center + dir * reach;

        Transform body = user.Body;
        Vector3 basePos = body.localPosition;
        Vector3 lungePos = basePos + (Vector3)(dir * lungeDistance);

        // 速く飛び出す
        yield return MoveBody(body, basePos, lungePos, 0.06f);

        // 一番前に出たとき当たり判定(その円の中にある「プレイヤーのHurtbox」にダメージ)
        foreach (Collider2D c in Physics2D.OverlapCircleAll(hitPoint, hitRadius))
        {
            Hurtbox hb = c.GetComponent<Hurtbox>();
            if (hb != null && hb.Team == Team.Player)
            {
                hb.TakeHit(user.Attack + damage, center, knockback);
            }
        }

        // ゆっくり戻る
        yield return MoveBody(body, lungePos, basePos, 0.15f);

        yield break;
    }

    // 見た目（Body）を from から to へ、time 秒かけて動かす
    IEnumerator MoveBody(Transform body, Vector3 from, Vector3 to, float time)
    {
        float t = 0f;
        while (t < time)
        {
            t += Time.deltaTime;
            body.localPosition = Vector3.Lerp(from, to, t / time);
            yield return null;
        }
        body.localPosition = to;
    }
}
