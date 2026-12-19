using System.Collections;
using UnityEngine;

// abstract = このままでは使えない「ひな形」。子クラスが中身を書く
public abstract class EnemySkill : ScriptableObject
{
    [Header("基本")]
    [Tooltip("スキルの名前（メモ用）")]
    public string skillName;

    [Tooltip("スキルの攻撃力(基礎攻撃力に加算される)")]
    public int damage = 2;

    [Header("使う条件")]
    [Tooltip("プレイヤーとの距離（足元どうし）がこれ以下なら使う")]
    public float range = 2f;      // プレイヤーがこの距離以内なら使う

    [Header("タイミング（秒）")]
    [Tooltip("攻撃の前に赤く点滅する時間。長いほどプレイヤーが避けやすい")]
    public float windup = 0.5f;   // 予兆（構え）の時間。プレイヤーが避けるための合図

    [Tooltip("攻撃した後に動けない時間。プレイヤーが反撃できる隙")]
    public float recovery = 0.5f; // 使った後の硬直。プレイヤーが反撃できる隙

    [Tooltip("一度使ってから、もう一度使えるまでの時間")]
    public float cooldown = 3f;   // 次に使えるまでの時間

    public abstract IEnumerator Execute(EnemySkillUser user, Hurtbox target);
}
