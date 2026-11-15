using UnityEngine;
using System.Collections;

[CreateAssetMenu(menuName = "Game/Enemy Skills/SkillName")] // スキルの名前置き換え
public class SkillName : EnemySkill
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
        
    // スキルの中身の処理
    public override IEnumerator Execute(EnemySkillUser user, Hurtbox player)
    {
        yield break;
    }
}
