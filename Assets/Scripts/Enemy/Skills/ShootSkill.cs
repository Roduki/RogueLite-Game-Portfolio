using UnityEngine;
using System.Collections;

[CreateAssetMenu(menuName = "Game/Enemy Skills/ShootSkill")] // スキルの名前置き換え
public class ShootSkill : EnemySkill
{
    [Header("射撃：弾")]
    [Tooltip("発射する弾のプレハブ（EnemyProjectile が付いたもの）")]
    public GameObject projectilePrefab; // 発射する弾のPrefab

    [Tooltip("弾の速さ（1秒に進むマス数）")]
    public float projectileSpeed = 5f; // 弾の速さ

    [Tooltip("狙いをつける高さ。弾の Visual の高さと同じにする")]
    public float shootHeight = 0.75f; // 弾の Visual の高さと同じにする

    [Tooltip("一回のスキルで放つ弾数")]
    public int bulletCount = 3;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
        
    // スキルの中身の処理
    public override IEnumerator Execute(EnemySkillUser user, Hurtbox target)
    {
        for (int i = 0; i < bulletCount; i++)
        {
            Vector2 start = user.Rb.position + Vector2.up * shootHeight; // 見た目が出る位置
            Vector2 dir = ((Vector2)target.Center - start).normalized;
            GameObject projectile = Instantiate(projectilePrefab, user.Rb.position, Quaternion.identity);
            projectile.GetComponent<EnemyProjectile>().Launch(dir * projectileSpeed, user.Attack + damage);

            yield return new WaitForSeconds(0.1f);
        }
        yield break;
    }
}
