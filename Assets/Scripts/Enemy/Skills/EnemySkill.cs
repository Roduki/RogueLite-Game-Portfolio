using System.Collections;
using UnityEngine;

// abstract = このままでは使えない「ひな形」。子クラスが中身を書く
public abstract class EnemySkill : ScriptableObject
{
    public string skillName;
    public float cooldown = 3f;   // 次に使えるまでの時間
    public float range = 2f;      // プレイヤーがこの距離以内なら使う
    public float windup = 0.5f;   // 予兆（構え）の時間。プレイヤーが避けるための合図
    public float recovery = 0.5f; // 使った後の硬直。プレイヤーが反撃できる隙
    public int damage = 2;

    public abstract IEnumerator Execute(EnemySkillUser user, Hurtbox target);
}
